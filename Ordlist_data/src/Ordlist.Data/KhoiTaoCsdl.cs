using System.Data;
using Microsoft.Data.SqlClient;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;

namespace Ordlist.Data;

/// <summary>
/// Chạy mỗi lần mở ứng dụng. Máy giữ dữ liệu gọi <see cref="ChuanBi"/>: CSDL chưa có thì tạo, đã có thì chỉ
/// chạy các cập nhật còn thiếu. Máy nối qua mạng gọi <see cref="KiemTra"/>: chỉ đọc, không tạo gì.
/// Lớp này không có câu lệnh nào xóa bảng, xóa dữ liệu hay ghi đè CSDL cũ.
/// </summary>
public sealed class KhoiTaoCsdl
{
    // SQL Server có thể còn đang khởi động khi máy vừa bật, nên chờ lâu hơn lúc dùng bình thường.
    private const int GiayChoKetNoi = 15;
    private const int GiayChoLenh = 300;

    private const string CauLayBang = "SELECT name FROM sys.tables WHERE is_ms_shipped = 0";

    private static readonly string[] BangBatBuoc = ["CauHinh", "NguoiDung", "MonAn", "DonHang"];

    private readonly SqlConnectionStringBuilder _ketNoi;
    private readonly IReadOnlyList<(string Ten, IReadOnlyList<string> CacLo)> _capNhat;
    private readonly string _ten;

    /// <param name="chuoiKetNoi">Tên CSDL lấy từ chuỗi này.</param>
    /// <param name="capNhat">Chỉ dùng khi test; bình thường lấy các file nhúng trong ứng dụng.</param>
    public KhoiTaoCsdl(string chuoiKetNoi,
        IReadOnlyList<(string Ten, IReadOnlyList<string> CacLo)>? capNhat = null)
    {
        try
        {
            // Không dùng pool: sau một lần lỗi, pool trả lại lỗi cũ trong vài giây và nút Thử lại sẽ vô ích.
            _ketNoi = new SqlConnectionStringBuilder(chuoiKetNoi) { Pooling = false };
        }
        catch (ArgumentException ex)
        {
            throw new LoiCsdlException("Chuỗi kết nối trong appsettings.json không hợp lệ.", ex);
        }
        _ketNoi.ConnectTimeout = Math.Max(_ketNoi.ConnectTimeout, GiayChoKetNoi);
        _ten = _ketNoi.InitialCatalog;
        if (_ten.Length == 0 || _ten.ToLowerInvariant() is "master" or "model" or "msdb" or "tempdb")
            throw new LoiCsdlException("Chuỗi kết nối trong appsettings.json phải có Database là tên CSDL của Ordlist.");
        _capNhat = capNhat ?? KichBanSql.CapNhat();
    }

    public void ChuanBi(BanCaiDat ban)
    {
        Buoc("kết nối và tạo cơ sở dữ liệu", TaoCsdlNeuChuaCo);
        using var ketNoi = Buoc("mở cơ sở dữ liệu", () => Mo(_ten));
        Buoc("tạo bảng", () => TaoBangNeuTrong(ketNoi, ban));
        Buoc("đọc danh sách cập nhật", () => TrongGiaoDich(ketNoi, TaoBangPhienBan));
        foreach (var (ten, cacLo) in _capNhat)
            Buoc($"cập nhật {ten}", () => ChayCapNhat(ketNoi, ten, cacLo));
    }

    /// <summary>Dành cho máy nối tới máy khác. Báo lỗi nếu máy giữ dữ liệu chưa sẵn sàng.</summary>
    public void KiemTra() => Buoc("kiểm tra cơ sở dữ liệu", () =>
    {
        using var ketNoi = Mo(_ten);
        var bang = DocCotChu(ketNoi, null, CauLayBang);
        YeuCauDuBang(bang);

        var daChay = bang.Contains("PhienBanCsdl")
            ? DocCotChu(ketNoi, null, "SELECT TenCapNhat FROM dbo.PhienBanCsdl")
            : [];
        if (_capNhat.Any(c => !daChay.Contains(c.Ten)))
            throw new LoiCsdlException("Máy giữ dữ liệu đang dùng bản Ordlist cũ hơn máy này. " +
                                       "Hãy cập nhật và mở Ordlist ở máy đó trước, rồi thử lại.");
        if (DocCotChu(ketNoi, null, "SELECT TOP (1) TenDangNhap FROM dbo.NguoiDung").Count == 0)
            throw new LoiCsdlException("Quán chưa được thiết lập. Hãy mở Ordlist ở máy giữ dữ liệu và nhập thông tin quán trước.");
    });

    private void TaoCsdlNeuChuaCo()
    {
        for (var lan = 1; ; lan++)
        {
            try
            {
                ThuTaoCsdl();
                return;
            }
            catch (SqlException ex) when (ex.Number == 0 && lan < 3)
            {
                // SQL Server cắt ngang kết nối giữa lúc tạo ("A severe error occurred"): nối lại, xem CSDL đã có chưa.
                Thread.Sleep(500 * lan);
            }
        }
    }

    private void ThuTaoCsdl()
    {
        using var master = Mo("master");
        if (LayTrangThai(master) is null)
        {
            // Nhiều cửa sổ mở cùng lúc thì chỉ một bên tạo. Khóa tự nhả khi đóng kết nối này.
            Chay(master, null,
                """
                DECLARE @KetQua INT;
                EXEC @KetQua = sp_getapplock @Resource = N'Ordlist.TaoCsdl', @LockMode = 'Exclusive', @LockOwner = 'Session', @LockTimeout = 60000;
                IF @KetQua < 0 THROW 50001, N'Máy khác đang tạo cơ sở dữ liệu.', 1;
                """);
        }
        if (LayTrangThai(master) is not { } trangThai)
        {
            try
            {
                Chay(master, null, $"CREATE DATABASE {TenTrongNgoac(_ten)}");
            }
            catch (SqlException ex) when (ex.Number == 1801)
            {
                // Máy khác vừa tạo xong cùng lúc: dùng luôn CSDL đó.
            }
            return;
        }
        if (trangThai != "ONLINE")
            throw new LoiCsdlException(
                $"Cơ sở dữ liệu {_ten} đang ở trạng thái {trangThai}, chưa dùng được. Dữ liệu không bị thay đổi. " +
                "Hãy chờ một phút rồi bấm Thử lại.");
    }

    private string? LayTrangThai(SqlConnection master)
    {
        using var lenh = new SqlCommand("SELECT state_desc FROM sys.databases WHERE name = @Ten", master);
        lenh.Parameters.Add("@Ten", SqlDbType.NVarChar, 128).Value = _ten;
        return lenh.ExecuteScalar() as string;
    }

    private void TaoBangNeuTrong(SqlConnection ketNoi, BanCaiDat ban) => TrongGiaoDich(ketNoi, giaoDich =>
    {
        var bang = DocCotChu(ketNoi, giaoDich, CauLayBang);
        if (bang.Count > 0)
        {
            YeuCauDuBang(bang);
            return;
        }

        // Cấu trúc và dữ liệu mẫu nằm chung một giao dịch: mất điện giữa chừng thì lần sau làm lại từ đầu.
        foreach (var lo in KichBanSql.CauTruc())
            Chay(ketNoi, giaoDich, lo);
        if (ban == BanCaiDat.Demo)
        {
            foreach (var lo in KichBanSql.DuLieuMau())
                Chay(ketNoi, giaoDich, lo);
        }
    });

    private void YeuCauDuBang(HashSet<string> bang)
    {
        var thieu = BangBatBuoc.Where(b => !bang.Contains(b)).ToList();
        if (thieu.Count > 0)
            throw new LoiCsdlException(
                $"Cơ sở dữ liệu {_ten} không phải của Ordlist (thiếu bảng {string.Join(", ", thieu)}). " +
                "Ordlist không thay đổi gì trong đó.");
    }

    private static HashSet<string> DocCotChu(SqlConnection ketNoi, SqlTransaction? giaoDich, string sql)
    {
        var ketQua = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        using var lenh = new SqlCommand(sql, ketNoi, giaoDich);
        using var reader = lenh.ExecuteReader();
        while (reader.Read())
            ketQua.Add(reader.GetString(0));
        return ketQua;
    }

    private static void TaoBangPhienBan(SqlConnection ketNoi, SqlTransaction giaoDich) => Chay(ketNoi, giaoDich,
        """
        IF OBJECT_ID(N'dbo.PhienBanCsdl', N'U') IS NULL
            CREATE TABLE dbo.PhienBanCsdl (
                TenCapNhat NVARCHAR(200) NOT NULL CONSTRAINT PK_PhienBanCsdl PRIMARY KEY,
                NgayChay DATETIME NOT NULL CONSTRAINT DF_PhienBanCsdl_NgayChay DEFAULT (GETDATE())
            );
        """);

    private void ChayCapNhat(SqlConnection ketNoi, string ten, IReadOnlyList<string> cacLo) => TrongGiaoDich(ketNoi, giaoDich =>
    {
        using (var lenh = new SqlCommand("SELECT COUNT(*) FROM dbo.PhienBanCsdl WHERE TenCapNhat = @Ten", ketNoi, giaoDich))
        {
            lenh.Parameters.Add("@Ten", SqlDbType.NVarChar, 200).Value = ten;
            if ((int)lenh.ExecuteScalar() > 0)
                return;
        }

        foreach (var lo in cacLo)
        {
            Chay(ketNoi, giaoDich, lo);
            if (!ketNoi.Database.Equals(_ten, StringComparison.OrdinalIgnoreCase))
                throw new LoiCsdlException($"File cập nhật {ten} chuyển sang cơ sở dữ liệu khác nên đã bị dừng.");
        }

        using var ghi = new SqlCommand("INSERT INTO dbo.PhienBanCsdl (TenCapNhat) VALUES (@Ten)", ketNoi, giaoDich);
        ghi.Parameters.Add("@Ten", SqlDbType.NVarChar, 200).Value = ten;
        ghi.ExecuteNonQuery();
    });

    /// <summary>Khóa để hai máy mở cùng lúc không cùng tạo bảng. Có lỗi thì hoàn tác toàn bộ.</summary>
    private static void TrongGiaoDich(SqlConnection ketNoi, Action<SqlTransaction> viec)
    {
        Chay(ketNoi, null, "SET XACT_ABORT ON");
        using var giaoDich = ketNoi.BeginTransaction();
        KhoaKhoiTao(ketNoi, giaoDich);
        viec(giaoDich);
        giaoDich.Commit();
    }

    private static void TrongGiaoDich(SqlConnection ketNoi, Action<SqlConnection, SqlTransaction> viec) =>
        TrongGiaoDich(ketNoi, giaoDich => viec(ketNoi, giaoDich));

    internal static void KhoaKhoiTao(SqlConnection ketNoi, SqlTransaction giaoDich) => Chay(ketNoi, giaoDich,
        """
        DECLARE @KetQua INT;
        EXEC @KetQua = sp_getapplock @Resource = N'Ordlist.KhoiTao', @LockMode = 'Exclusive', @LockTimeout = 60000;
        IF @KetQua < 0 THROW 50001, N'Máy khác đang chuẩn bị cơ sở dữ liệu.', 1;
        """);

    // Chỉ máy nối qua mạng mới dùng tài khoản SQL; máy giữ dữ liệu dùng tài khoản Windows.
    private bool QuaMang => !_ketNoi.IntegratedSecurity;

    private SqlConnection Mo(string tenCsdl)
    {
        var chuoi = new SqlConnectionStringBuilder(_ketNoi.ConnectionString) { InitialCatalog = tenCsdl };
        var ketNoi = new SqlConnection(chuoi.ConnectionString);
        try
        {
            ketNoi.Open();
            return ketNoi;
        }
        catch
        {
            ketNoi.Dispose();
            throw;
        }
    }

    private static void Chay(SqlConnection ketNoi, SqlTransaction? giaoDich, string sql)
    {
        using var lenh = new SqlCommand(sql, ketNoi, giaoDich) { CommandTimeout = GiayChoLenh };
        lenh.ExecuteNonQuery();
    }

    private void Buoc(string ten, Action viec) => Buoc(ten, () =>
    {
        viec();
        return true;
    });

    private T Buoc<T>(string ten, Func<T> viec)
    {
        try
        {
            return viec();
        }
        catch (SqlException ex)
        {
            throw new LoiCsdlException(MoTaLoi(ten, ex), ex);
        }
    }

    private string MoTaLoi(string buoc, SqlException ex)
    {
        // Lỗi từ mức 20 trở lên là lỗi đường kết nối, chưa chạm tới dữ liệu.
        if (ex.Class >= 20 || ex.Number == -2 && !ex.Message.Contains("Execution", StringComparison.OrdinalIgnoreCase))
            return $"Không kết nối được SQL Server \"{_ketNoi.DataSource}\".\n" + (QuaMang
                ? "Hãy kiểm tra: máy giữ dữ liệu đang bật, hai máy cùng một mạng, địa chỉ nhập đúng, " +
                  "và máy đó đã bật kết nối mạng cùng tường lửa theo hướng dẫn."
                : _ketNoi.DataSource.StartsWith("(localdb)", StringComparison.OrdinalIgnoreCase)
                ? "LocalDB đã cài nhưng chưa mở được. Bấm Thử lại; nếu vẫn lỗi, hãy khởi động lại máy hoặc cài lại LocalDB.\n" +
                  $"Chi tiết: {ex.Message}"
                : "Hãy kiểm tra: máy này đã cài SQL Server Express, và dịch vụ SQL Server đang chạy " +
                  "(bấm phím Windows, gõ services.msc, tìm dòng SQL Server).");
        return ex.Number switch
        {
            18456 when QuaMang => "Máy giữ dữ liệu từ chối đăng nhập. Hãy kiểm tra mật khẩu kết nối, " +
                                  "và máy đó đã cho đăng nhập bằng mật khẩu (bước 1 trong hướng dẫn).",
            18456 or 4060 => $"SQL Server \"{_ketNoi.DataSource}\" không cho tài khoản này mở cơ sở dữ liệu {_ten}. " +
                             "Hãy kiểm tra chuỗi kết nối trong appsettings.json.",
            262 => $"Tài khoản kết nối không có quyền tạo cơ sở dữ liệu {_ten}. Hãy mở Ordlist lần đầu bằng tài khoản Windows đã cài SQL Server.",
            _ => $"Chưa chuẩn bị xong cơ sở dữ liệu {_ten} (bước: {buoc}). Dữ liệu đã có được giữ nguyên.\nLỗi {ex.Number}: {ex.Message}"
        };
    }

    internal static string TenTrongNgoac(string ten) => $"[{ten.Replace("]", "]]")}]";
}
