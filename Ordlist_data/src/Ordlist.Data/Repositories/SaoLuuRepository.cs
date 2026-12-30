using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.Core.Interfaces;

namespace Ordlist.Data.Repositories;

/// <summary>
/// Sao lưu vào thư mục Backup mặc định của SQL Server, vì tài khoản chạy dịch vụ luôn ghi được ở đó,
/// còn Desktop hay Documents thì thường bị Windows từ chối.
/// </summary>
public class SaoLuuRepository : ISaoLuuRepository
{
    private const int ThoiGianChoToiDa = 1800;
    private const string KhongDuQuyen =
        "Máy này nối SQL Server bằng tài khoản không có quyền sao lưu và phục hồi. Hãy mở app trên máy chủ dữ liệu.";
    private const string KieuThoiGian = "yyyyMMdd_HHmmss";
    private const string DauTuDong = "_tu-dong_";

    private readonly string _tenCsdl;
    private readonly DbHelper _master;
    private readonly DbHelper _dbHelper;

    public SaoLuuRepository(DbHelper dbHelper)
    {
        _dbHelper = dbHelper;
        try
        {
            var chuoi = new SqlConnectionStringBuilder(dbHelper.ConnectionString);
            _tenCsdl = chuoi.InitialCatalog;
            // Nối vào master để không tự giữ khóa trên CSDL đang được phục hồi.
            chuoi.InitialCatalog = "master";
            _master = new DbHelper(chuoi.ConnectionString);
        }
        catch (ArgumentException)
        {
            // Chuỗi kết nối sai: để màn hình đăng nhập báo lỗi như thường, không làm app tắt lúc khởi động.
            _tenCsdl = string.Empty;
            _master = dbHelper;
        }
    }

    public (string May, string ThuMuc) LayNoiLuu() => ChayTrenMaster(connection =>
    {
        using var command = Lenh(connection, "SELECT CONVERT(NVARCHAR(128), SERVERPROPERTY('MachineName'))");
        return (command.ExecuteScalar() as string ?? connection.DataSource, LayThuMuc(connection));
    });

    public IReadOnlyList<string> LayMayDangNoi() => ChayTrenMaster(connection =>
    {
        using var command = Lenh(connection,
            """
            SELECT DISTINCT RTRIM(host_name) FROM sys.dm_exec_sessions
            WHERE database_id = DB_ID(@Ten) AND host_name IS NOT NULL AND host_name <> HOST_NAME()
            """);
        command.Parameters.Add("@Ten", SqlDbType.NVarChar, 128).Value = _tenCsdl;
        using var reader = command.ExecuteReader();
        var ketQua = new List<string>();
        while (reader.Read())
            ketQua.Add(reader.GetString(0));
        return ketQua;
    });

    // Không có quyền này thì SQL Server trả về danh sách tệp rỗng thay vì báo lỗi, nên phải hỏi trước.
    public bool CoQuyenPhucHoi() => ChayTrenMaster(connection =>
    {
        using var command = Lenh(connection, "SELECT IS_SRVROLEMEMBER('sysadmin')");
        return command.ExecuteScalar() is 1;
    });

    public IReadOnlyList<BanSaoLuu> LayDanhSach() => ChayTrenMaster(connection =>
        LayTenTep(connection)
            .Select(ten => LaTepTuDong(ten)
                ? new BanSaoLuu(ten, DocThoiGianTrongTep(connection, ten), LaTuDong: true)
                : new BanSaoLuu(ten, DocThoiGian(ten)))
            .OrderByDescending(b => b.ThoiGian ?? DateTime.MinValue)
            .ToList());

    public string SaoLuu(string hauTo = "") => ChayTrenMaster(connection => SaoLuu(connection, hauTo));

    // Máy Thu ngân chỉ có quyền BACKUP, không xóa được tệp trên máy chủ. Vì vậy dùng số tệp cố định và ghi đè
    // tệp cũ nhất. Nhật ký nằm ở msdb nên không bị lùi lại khi phục hồi CSDL của quán.
    public string SaoLuuTuDong(int soBan) => ChayTrenMaster(connection => KhiGiuKhoa(connection, () =>
    {
        var thuMuc = LayThuMuc(connection);
        var (nhatKy, homNay) = DocNhatKyTuDong(connection);
        var cacTep = Enumerable.Range(1, soBan).Select(so => $"{_tenCsdl}{DauTuDong}{so:00}.bak").ToList();
        DateTime LanCuoi(string ten) => nhatKy.GetValueOrDefault(GhepDuongDan(thuMuc, ten), DateTime.MinValue);

        // Chốt ca lần hai trong ngày thì thay bản của chính ngày đó, để 30 bản luôn là 30 ngày khác nhau.
        var tenTep = cacTep.FirstOrDefault(ten => LanCuoi(ten).Date == homNay) ?? cacTep.MinBy(LanCuoi)!;
        GhiBanSaoLuu(connection, GhepDuongDan(thuMuc, tenTep));
        return tenTep;
    }));

    /// <summary>Hai máy chốt ca cùng lúc thì máy sau chờ máy trước, vì cả hai sẽ chọn cùng một tệp.</summary>
    private string KhiGiuKhoa(SqlConnection connection, Func<string> viec)
    {
        void ChayKhoa(string cau)
        {
            using var command = Lenh(connection, cau);
            command.Parameters.Add("@Khoa", SqlDbType.NVarChar, 255).Value = $"Ordlist.TuSaoLuu.{_tenCsdl}";
            command.ExecuteNonQuery();
        }

        ChayKhoa($"""
                  DECLARE @KetQua INT;
                  EXEC @KetQua = sp_getapplock @Resource = @Khoa, @LockMode = 'Exclusive', @LockOwner = 'Session', @LockTimeout = {ThoiGianChoToiDa * 1000};
                  IF @KetQua < 0 THROW 50002, N'Máy khác đang sao lưu quá lâu.', 1;
                  """);
        try
        {
            return viec();
        }
        finally
        {
            // Mất kết nối thì SQL Server đã tự nhả khóa.
            if (connection.State == ConnectionState.Open)
                ChayKhoa("EXEC sp_releaseapplock @Resource = @Khoa, @LockOwner = 'Session'");
        }
    }

    public DateTime? LayLanTuDongGanNhat() => ChayTrenMaster(connection =>
        DocNhatKyTuDong(connection).NhatKy.Values.Select(t => (DateTime?)t).Max());

    public string PhucHoi(string tenTep, int maNguoi)
    {
        if (!CoQuyenPhucHoi())
            throw new LoiCsdlException(KhongDuQuyen);
        var tenNguoi = _dbHelper.ThucThi(connection => LenhSql.Doc(connection, null,
            "SELECT HoTen FROM dbo.NguoiDung WHERE MaNguoiDung = @Ma", r => r.GetString(0), ("@Ma", maNguoi)).Single());

        var banTruocDo = ChayTrenMaster(connection =>
        {
            // Chỉ nhận tên có trong danh sách, không nhận đường dẫn tùy ý.
            if (!LayTenTep(connection).Contains(tenTep))
                throw new LoiCsdlException("Không còn thấy tệp sao lưu này. Hãy bấm Tải lại.");
            var duongDan = GhepDuongDan(LayThuMuc(connection), tenTep);

            KiemTraTep(connection, duongDan);
            var cacTep = GhepTepCsdl(connection, duongDan);
            var truocDo = SaoLuu(connection, "_truoc-phuc-hoi");

            try
            {
                // OFFLINE ngắt mọi máy đang nối và không cho nối lại giữa chừng, khác với SINGLE_USER.
                Chay(connection, $"ALTER DATABASE {Ngoac(_tenCsdl)} SET OFFLINE WITH ROLLBACK IMMEDIATE");
                PhucHoiTu(connection, duongDan, cacTep);
            }
            catch (SqlException)
            {
                KhoiPhucHienTrang(connection, truocDo);
                throw;
            }
            return truocDo;
        });

        SqlConnection.ClearAllPools(); // Các kết nối cũ đã bị ngắt.
        // CSDL đã có nên chỉ các cập nhật mà bản sao lưu cũ còn thiếu được chạy, không thêm dữ liệu mẫu.
        new KhoiTaoCsdl(_dbHelper.ConnectionString).ChuanBi(BanCaiDat.NhaHang);
        // Ghi sau khi phục hồi, vì nhật ký của dữ liệu cũ đã bị thay cùng các bảng khác.
        // Mã người có thể thuộc về người khác trong bản cũ, nên chỉ gắn mã khi tên cũng khớp.
        _dbHelper.ThucThi(connection => LenhSql.Chay(connection, null,
            """
            INSERT INTO dbo.NhatKy (MaNguoi, TenNguoi, Loai, DoiTuong, LyDo)
            VALUES ((SELECT MaNguoiDung FROM dbo.NguoiDung WHERE MaNguoiDung = @Ma AND HoTen = @Ten), @Ten, @Loai, @Tep, @GhiChu)
            """,
            ("@Ma", maNguoi), ("@Ten", tenNguoi), ("@Loai", nameof(LoaiNhatKy.PhucHoi)), ("@Tep", $"Bản {tenTep}"),
            ("@GhiChu", $"Dữ liệu và nhật ký ngay trước đó nằm trong tệp {banTruocDo}")));
        return banTruocDo;
    }

    private string SaoLuu(SqlConnection connection, string hauTo)
    {
        var tenTep = $"{_tenCsdl}_{DateTime.Now.ToString(KieuThoiGian, CultureInfo.InvariantCulture)}{hauTo}.bak";
        GhiBanSaoLuu(connection, GhepDuongDan(LayThuMuc(connection), tenTep));
        return tenTep;
    }

    // FORMAT để ghi đè được cả tệp hỏng do lần trước mất điện giữa chừng; INIT thì báo lỗi với tệp như vậy.
    private void GhiBanSaoLuu(SqlConnection connection, string duongDan) =>
        Chay(connection, $"BACKUP DATABASE {Ngoac(_tenCsdl)} TO DISK = {Chu(duongDan)} WITH COPY_ONLY, FORMAT, CHECKSUM");

    /// <summary>Lần ghi thành công gần nhất của từng tệp tự động, và ngày hôm nay theo đồng hồ máy chủ.</summary>
    private (Dictionary<string, DateTime> NhatKy, DateTime HomNay) DocNhatKyTuDong(SqlConnection connection)
    {
        using var command = Lenh(connection,
            """
            SELECT CAST(GETDATE() AS DATE);
            SELECT f.physical_device_name, MAX(s.backup_finish_date)
            FROM msdb.dbo.backupset s JOIN msdb.dbo.backupmediafamily f ON f.media_set_id = s.media_set_id
            WHERE s.database_name = @Ten AND s.type = 'D' AND CHARINDEX(@Dau, f.physical_device_name) > 0
            GROUP BY f.physical_device_name;
            """);
        command.Parameters.Add("@Ten", SqlDbType.NVarChar, 128).Value = _tenCsdl;
        command.Parameters.Add("@Dau", SqlDbType.NVarChar, 200).Value = _tenCsdl + DauTuDong;
        using var reader = command.ExecuteReader();
        reader.Read();
        var homNay = reader.GetDateTime(0);
        reader.NextResult();
        var nhatKy = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);
        while (reader.Read())
            nhatKy[reader.GetString(0)] = reader.GetDateTime(1);
        return (nhatKy, homNay);
    }

    /// <summary>Đọc trong chính tệp, vì cài lại SQL Server thì nhật ký mất mà tệp vẫn còn.</summary>
    private DateTime? DocThoiGianTrongTep(SqlConnection connection, string tenTep)
    {
        try
        {
            using var command = Lenh(connection,
                $"RESTORE HEADERONLY FROM DISK = {Chu(GhepDuongDan(LayThuMuc(connection), tenTep))}");
            using var reader = command.ExecuteReader();
            return reader.Read() ? reader["BackupFinishDate"] as DateTime? : null;
        }
        catch (SqlException)
        {
            return null; // Một tệp hỏng không được làm mất cả danh sách.
        }
    }

    private bool LaTepTuDong(string tenTep) => tenTep.StartsWith(_tenCsdl + DauTuDong, StringComparison.OrdinalIgnoreCase);

    private void KiemTraTep(SqlConnection connection, string duongDan)
    {
        using (var command = Lenh(connection, $"RESTORE HEADERONLY FROM DISK = {Chu(duongDan)}"))
        using (var reader = command.ExecuteReader())
        {
            // BackupType 1 là bản đầy đủ.
            if (!reader.Read() || Convert.ToInt32(reader["BackupType"]) != 1
                || !string.Equals(reader["DatabaseName"] as string, _tenCsdl, StringComparison.OrdinalIgnoreCase))
                throw new LoiCsdlException($"Tệp này không phải bản sao lưu đầy đủ của cơ sở dữ liệu {_tenCsdl}.");
        }
        Chay(connection, $"RESTORE VERIFYONLY FROM DISK = {Chu(duongDan)}");
    }

    /// <summary>Ghép tệp trong bản sao lưu với tệp CSDL trên máy này, vì bản từ máy khác có thể ghi đường dẫn khác.</summary>
    private List<(string TenLogic, string DuongDan)> GhepTepCsdl(SqlConnection connection, string duongDan)
    {
        var trongBan = new List<(string Ten, string Loai)>();
        using (var command = Lenh(connection, $"RESTORE FILELISTONLY FROM DISK = {Chu(duongDan)}"))
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
                trongBan.Add(((string)reader["LogicalName"], reader["Type"].ToString()!));
        }

        var tepData = new Queue<string>();
        var tepLog = new Queue<string>();
        using (var command = Lenh(connection,
                   "SELECT physical_name, type FROM sys.master_files WHERE database_id = DB_ID(@Ten) ORDER BY file_id"))
        {
            command.Parameters.Add("@Ten", SqlDbType.NVarChar, 128).Value = _tenCsdl;
            using var reader = command.ExecuteReader();
            while (reader.Read())
                (Convert.ToInt32(reader["type"]) == 1 ? tepLog : tepData).Enqueue(reader.GetString(0));
        }

        if (trongBan.Count(t => t.Loai == "D") != tepData.Count || trongBan.Count(t => t.Loai == "L") != tepLog.Count)
            throw new LoiCsdlException("Bản sao lưu có số tệp dữ liệu khác với cơ sở dữ liệu trên máy này.");
        return trongBan.Select(t => (t.Ten, (t.Loai == "L" ? tepLog : tepData).Dequeue())).ToList();
    }

    private void PhucHoiTu(SqlConnection connection, string duongDan, IEnumerable<(string TenLogic, string DuongDan)> cacTep) =>
        Chay(connection,
            $"RESTORE DATABASE {Ngoac(_tenCsdl)} FROM DISK = {Chu(duongDan)} WITH REPLACE, "
            + string.Join(", ", cacTep.Select(t => $"MOVE {Chu(t.TenLogic)} TO {Chu(t.DuongDan)}")));

    /// <summary>Phục hồi hỏng giữa chừng thì đưa CSDL về đúng dữ liệu trước khi bấm.</summary>
    private void KhoiPhucHienTrang(SqlConnection connection, string banTruocDo)
    {
        try
        {
            Chay(connection, $"ALTER DATABASE {Ngoac(_tenCsdl)} SET ONLINE");
        }
        catch (SqlException)
        {
            try
            {
                var duongDan = GhepDuongDan(LayThuMuc(connection), banTruocDo);
                PhucHoiTu(connection, duongDan, GhepTepCsdl(connection, duongDan));
            }
            catch (SqlException ex)
            {
                throw new LoiCsdlException(
                    $"Phục hồi không thành và cơ sở dữ liệu đang không mở được. Dữ liệu trước đó còn nguyên trong tệp {banTruocDo}, "
                    + "hãy dùng SSMS để phục hồi tệp này.", ex);
            }
        }
    }

    private List<string> LayTenTep(SqlConnection connection)
    {
        // xp_dirtree lặng lẽ trả thiếu tệp khi trong thư mục có tệp khác vừa bị xóa, nên chỉ dùng cho SQL Server 2016 trở về trước.
        using var command = Lenh(connection,
            """
            IF OBJECT_ID(N'sys.dm_os_enumerate_filesystem') IS NOT NULL
                EXEC sp_executesql N'SELECT file_or_directory_name, 1, 1 FROM sys.dm_os_enumerate_filesystem(@ThuMuc, N''*.bak'') WHERE level = 0 AND is_directory = 0',
                    N'@ThuMuc NVARCHAR(260)', @ThuMuc;
            ELSE
                EXEC master.sys.xp_dirtree @ThuMuc, 1, 1;
            """);
        command.Parameters.Add("@ThuMuc", SqlDbType.NVarChar, 260).Value = LayThuMuc(connection);
        using var reader = command.ExecuteReader();
        var ketQua = new List<string>();
        while (reader.Read())
        {
            var ten = reader.GetString(0);
            if (Convert.ToInt32(reader.GetValue(2)) == 1
                && Regex.IsMatch(ten, $@"\A{Regex.Escape(_tenCsdl)}(_\d{{8}}_\d{{6}}.*|_tu-dong_\d+)?\.bak\z", RegexOptions.IgnoreCase))
                ketQua.Add(ten);
        }
        return ketQua;
    }

    private static string LayThuMuc(SqlConnection connection)
    {
        // SERVERPROPERTY chỉ có từ SQL Server 2019, bản cũ hơn đọc trong registry.
        using var command = Lenh(connection,
            """
            DECLARE @ThuMuc NVARCHAR(4000) = CONVERT(NVARCHAR(4000), SERVERPROPERTY('InstanceDefaultBackupPath'));
            IF @ThuMuc IS NULL
                EXEC master.dbo.xp_instance_regread N'HKEY_LOCAL_MACHINE',
                    N'Software\Microsoft\MSSQLServer\MSSQLServer', N'BackupDirectory', @ThuMuc OUTPUT;
            SELECT @ThuMuc;
            """);
        return command.ExecuteScalar() as string
               ?? throw new LoiCsdlException("Không xác định được thư mục sao lưu của SQL Server.");
    }

    private T ChayTrenMaster<T>(Func<SqlConnection, T> thaoTac) => _master.ThucThi(connection =>
    {
        try
        {
            return thaoTac(connection);
        }
        catch (SqlException ex) when (MoTaLoi(ex) is { } moTa)
        {
            throw new LoiCsdlException(moTa, ex);
        }
    });

    private static string? MoTaLoi(SqlException ex)
    {
        var cacMa = ex.Errors.Cast<SqlError>().Select(e => e.Number).ToHashSet();
        if (cacMa.Overlaps([262, 3110, 5011, 916]))
            return KhongDuQuyen;
        if (cacMa.Overlaps([3201, 3202, 3203]))
            return "SQL Server không đọc hoặc ghi được tệp sao lưu. Hãy kiểm tra quyền thư mục và dung lượng ổ đĩa.";
        if (cacMa.Overlaps([3241, 3242, 3183, 3189, 3243]))
            return "Tệp sao lưu bị hỏng hoặc không đúng định dạng.";
        if (cacMa.Contains(50002))
            return "Máy khác đang sao lưu quá lâu nên máy này chưa sao lưu được.";
        if (cacMa.Contains(3169))
            return "Bản sao lưu được tạo từ SQL Server mới hơn bản trên máy này nên không phục hồi được.";
        return null;
    }

    private DateTime? DocThoiGian(string tenTep) =>
        tenTep.Length >= _tenCsdl.Length + 1 + KieuThoiGian.Length
        && DateTime.TryParseExact(tenTep.Substring(_tenCsdl.Length + 1, KieuThoiGian.Length), KieuThoiGian,
            CultureInfo.InvariantCulture, DateTimeStyles.None, out var thoiGian)
            ? thoiGian
            : null;

    // Thư mục nằm trên máy chạy SQL Server, nên dùng dấu ngăn của chính đường dẫn đó.
    internal static string GhepDuongDan(string thuMuc, string tenTep)
    {
        var dau = thuMuc.Contains('\\') ? '\\' : '/';
        return thuMuc.TrimEnd(dau) + dau + tenTep;
    }

    private static void Chay(SqlConnection connection, string cau)
    {
        using var command = Lenh(connection, cau);
        command.ExecuteNonQuery();
    }

    private static SqlCommand Lenh(SqlConnection connection, string cau) =>
        new(cau, connection) { CommandTimeout = ThoiGianChoToiDa };

    private static string Ngoac(string ten) => $"[{ten.Replace("]", "]]")}]";

    private static string Chu(string giaTri) => $"N'{giaTri.Replace("'", "''")}'";
}
