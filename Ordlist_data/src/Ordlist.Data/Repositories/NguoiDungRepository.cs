using System.Data;
using Microsoft.Data.SqlClient;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Interfaces;

namespace Ordlist.Data.Repositories;

public class NguoiDungRepository : INguoiDungRepository
{
    private const string CauChon =
        """
        SELECT MaNguoiDung, HoTen, TenDangNhap, MatKhauHash, MatKhauSalt, VaiTro, TrangThai, PhaiDoiMatKhau,
               NgaySinh, DiaChi, DienThoai, Email, CCCD, NgayVaoLam
        FROM dbo.NguoiDung
        """;

    // Kiểm tra ngay trong câu UPDATE và giữ khóa, để hai máy thao tác cùng lúc không làm mất Chủ quán cuối cùng.
    private const string ConChuQuanKhac =
        """
        EXISTS (SELECT 1 FROM dbo.NguoiDung AS k WITH (UPDLOCK, HOLDLOCK)
                WHERE k.VaiTro = N'Chủ quán' AND k.TrangThai = 1 AND k.MaNguoiDung <> @MaNguoiDung)
        """;

    private readonly DbHelper _dbHelper;

    public NguoiDungRepository(DbHelper dbHelper)
    {
        _dbHelper = dbHelper;
    }

    public NguoiDung? LayTheoTenDangNhap(string tenDangNhap) => _dbHelper.ThucThi(connection =>
    {
        using var command = new SqlCommand(CauChon + " WHERE TenDangNhap = @TenDangNhap", connection);
        // Kích thước lớn hơn cột (50) để tên quá dài không bị cắt thành một tên khác.
        command.Parameters.Add("@TenDangNhap", SqlDbType.NVarChar, 200).Value = tenDangNhap;
        return DocDanhSach(command).SingleOrDefault();
    });

    public NguoiDung? LayTheoMa(int maNguoiDung) => _dbHelper.ThucThi(connection =>
    {
        using var command = new SqlCommand(CauChon + " WHERE MaNguoiDung = @MaNguoiDung", connection);
        command.Parameters.Add("@MaNguoiDung", SqlDbType.Int).Value = maNguoiDung;
        return DocDanhSach(command).SingleOrDefault();
    });

    public IReadOnlyList<NguoiDung> LayTatCa() => _dbHelper.ThucThi(connection =>
    {
        using var command = new SqlCommand(CauChon + " ORDER BY MaNguoiDung", connection);
        return DocDanhSach(command);
    });

    public void CapNhatMatKhau(int maNguoiDung, string hash, string salt, bool phaiDoiMatKhau, int? maNguoiDatLai) => _dbHelper.ThucThi(connection =>
    {
        using var transaction = connection.BeginTransaction();
        using var command = new SqlCommand(
            """
            UPDATE dbo.NguoiDung
            SET MatKhauHash = @Hash, MatKhauSalt = @Salt, PhaiDoiMatKhau = @PhaiDoi
            OUTPUT INSERTED.HoTen, INSERTED.TenDangNhap
            WHERE MaNguoiDung = @MaNguoiDung
            """, connection, transaction);
        command.Parameters.Add("@Hash", SqlDbType.VarChar, 128).Value = hash;
        command.Parameters.Add("@Salt", SqlDbType.VarChar, 64).Value = salt;
        command.Parameters.Add("@PhaiDoi", SqlDbType.Bit).Value = phaiDoiMatKhau;
        command.Parameters.Add("@MaNguoiDung", SqlDbType.Int).Value = maNguoiDung;

        string taiKhoan;
        using (var reader = command.ExecuteReader())
        {
            if (!reader.Read())
                throw new InvalidOperationException($"Không tìm thấy người dùng có mã {maNguoiDung}.");
            taiKhoan = TenTaiKhoan(reader.GetString(0), reader.GetString(1));
        }
        if (maNguoiDatLai is { } maNguoi)
            NhatKyRepository.Ghi(connection, transaction, maNguoi, LoaiNhatKy.DatLaiMatKhau, taiKhoan);
        transaction.Commit();
        return true;
    });

    public KetQuaLuu Them(NguoiDung nguoiDung, int maNguoiThucHien) => _dbHelper.ThucThi(connection =>
    {
        using var transaction = connection.BeginTransaction();
        using var command = new SqlCommand(
            """
            INSERT INTO dbo.NguoiDung (HoTen, NgaySinh, DiaChi, DienThoai, Email, CCCD, NgayVaoLam, TenDangNhap,
                                       VaiTro, TrangThai, MatKhauHash, MatKhauSalt, PhaiDoiMatKhau)
            VALUES (@HoTen, @NgaySinh, @DiaChi, @DienThoai, @Email, @Cccd, @NgayVaoLam, @TenDangNhap,
                    @VaiTro, @TrangThai, @Hash, @Salt, @PhaiDoi)
            """, connection, transaction);
        ThemThamSoThongTin(command, nguoiDung);
        command.Parameters.Add("@TrangThai", SqlDbType.Bit).Value = nguoiDung.TrangThai;
        command.Parameters.Add("@Hash", SqlDbType.VarChar, 128).Value = nguoiDung.MatKhauHash;
        command.Parameters.Add("@Salt", SqlDbType.VarChar, 64).Value = nguoiDung.MatKhauSalt;
        command.Parameters.Add("@PhaiDoi", SqlDbType.Bit).Value = nguoiDung.PhaiDoiMatKhau;
        try
        {
            command.ExecuteNonQuery();
        }
        catch (SqlException ex) when (LaTrung(ex))
        {
            return KetQuaLuu.TrungTenDangNhap;
        }
        NhatKyRepository.Ghi(connection, transaction, maNguoiThucHien, LoaiNhatKy.ThemTaiKhoan,
            TenTaiKhoan(nguoiDung.HoTen, nguoiDung.TenDangNhap), null, nguoiDung.TenVaiTro);
        transaction.Commit();
        return KetQuaLuu.ThanhCong;
    });

    public KetQuaLuu CapNhatThongTin(NguoiDung nguoiDung, NguoiDung cu, int maNguoiThucHien) => _dbHelper.ThucThi(connection =>
    {
        using var transaction = connection.BeginTransaction();
        if (nguoiDung.VaiTro != cu.VaiTro && DangMoCa(connection, transaction, nguoiDung.MaNguoiDung))
            return KetQuaLuu.DangMoCa;
        using var command = new SqlCommand(
            $"""
            UPDATE dbo.NguoiDung
            SET HoTen = @HoTen, NgaySinh = @NgaySinh, DiaChi = @DiaChi, DienThoai = @DienThoai, Email = @Email,
                CCCD = @Cccd, NgayVaoLam = @NgayVaoLam, TenDangNhap = @TenDangNhap, VaiTro = @VaiTro
            WHERE MaNguoiDung = @MaNguoiDung
              AND EXISTS (SELECT HoTen, NgaySinh, NULLIF(DiaChi, N''), NULLIF(DienThoai, ''), NULLIF(Email, ''), NULLIF(CCCD, ''), NgayVaoLam, TenDangNhap, VaiTro
                          INTERSECT -- So được cả hai bên đều NULL.
                          SELECT @CuHoTen, @CuNgaySinh, @CuDiaChi, @CuDienThoai, @CuEmail, @CuCccd, @CuNgayVaoLam, @CuTenDangNhap, @CuVaiTro)
              AND (@VaiTro = N'Chủ quán' OR VaiTro <> N'Chủ quán' OR TrangThai = 0 OR {ConChuQuanKhac})
            """, connection, transaction);
        ThemThamSoThongTin(command, nguoiDung);
        ThemThamSoThongTin(command, cu, "Cu");
        command.Parameters.Add("@MaNguoiDung", SqlDbType.Int).Value = nguoiDung.MaNguoiDung;
        try
        {
            if (command.ExecuteNonQuery() != 1)
            {
                // Tài khoản không bao giờ bị xóa: hoặc máy khác vừa sửa, hoặc đây là Chủ quán cuối cùng.
                using var docLai = new SqlCommand(CauChon + " WHERE MaNguoiDung = @Ma", connection, transaction);
                docLai.Parameters.Add("@Ma", SqlDbType.Int).Value = nguoiDung.MaNguoiDung;
                return DocDanhSach(docLai).SingleOrDefault() is { } nay && CungThongTin(nay, cu)
                    ? KetQuaLuu.KhongConChuQuan
                    : KetQuaLuu.NguoiKhacDaSua;
            }
        }
        catch (SqlException ex) when (LaTrung(ex))
        {
            return KetQuaLuu.TrungTenDangNhap;
        }
        if ((cu.TenDangNhap, cu.VaiTro) != (nguoiDung.TenDangNhap, nguoiDung.VaiTro))
            NhatKyRepository.Ghi(connection, transaction, maNguoiThucHien, LoaiNhatKy.DoiTaiKhoan,
                TenTaiKhoan(nguoiDung.HoTen, cu.TenDangNhap), $"{cu.TenDangNhap}, {cu.TenVaiTro}", $"{nguoiDung.TenDangNhap}, {nguoiDung.TenVaiTro}");
        transaction.Commit();
        return KetQuaLuu.ThanhCong;
    });

    public KetQuaLuu DatTrangThai(int maNguoiDung, bool hoatDong, int maNguoiThucHien) => _dbHelper.ThucThi(connection =>
    {
        using var transaction = connection.BeginTransaction();
        if (!hoatDong && DangMoCa(connection, transaction, maNguoiDung))
            return KetQuaLuu.DangMoCa;
        var ketQua = DatTrangThai(connection, transaction, maNguoiDung, hoatDong, maNguoiThucHien);
        if (ketQua == KetQuaLuu.ThanhCong)
            transaction.Commit();
        return ketQua;
    });

    /// <summary>Khóa hoặc mở khóa trong giao dịch của nơi gọi, không xét ca đang mở.</summary>
    internal static KetQuaLuu DatTrangThai(SqlConnection connection, SqlTransaction transaction, int maNguoiDung, bool hoatDong, int maNguoiThucHien)
    {
        using var command = new SqlCommand(
            $"""
            UPDATE dbo.NguoiDung SET TrangThai = @TrangThai
            OUTPUT INSERTED.HoTen, INSERTED.TenDangNhap, DELETED.TrangThai
            WHERE MaNguoiDung = @MaNguoiDung
              AND (@TrangThai = 1 OR VaiTro <> N'Chủ quán' OR {ConChuQuanKhac})
            """, connection, transaction);
        command.Parameters.Add("@TrangThai", SqlDbType.Bit).Value = hoatDong;
        command.Parameters.Add("@MaNguoiDung", SqlDbType.Int).Value = maNguoiDung;
        string taiKhoan;
        bool dangHoatDong;
        using (var reader = command.ExecuteReader())
        {
            if (!reader.Read())
                return KetQuaLuu.KhongConChuQuan; // Tài khoản không bao giờ bị xóa, nên chỉ có thể vướng điều kiện này.
            (taiKhoan, dangHoatDong) = (TenTaiKhoan(reader.GetString(0), reader.GetString(1)), reader.GetBoolean(2));
        }
        if (dangHoatDong != hoatDong)
            NhatKyRepository.Ghi(connection, transaction, maNguoiThucHien,
                hoatDong ? LoaiNhatKy.MoKhoaTaiKhoan : LoaiNhatKy.KhoaTaiKhoan, taiKhoan);
        return KetQuaLuu.ThanhCong;
    }

    /// <summary>
    /// Giữ khóa cả khi chưa có ca, để máy khác không mở ca được cho tới khi giao dịch này xong.
    /// Phải gọi trước khi sửa NguoiDung: mọi nơi đều khóa CaLam trước, nhờ vậy không có khóa chéo.
    /// </summary>
    private static bool DangMoCa(SqlConnection connection, SqlTransaction transaction, int maNguoiDung)
    {
        using var command = new SqlCommand(
            "SELECT COUNT(*) FROM dbo.CaLam WITH (UPDLOCK, HOLDLOCK) WHERE MaThuNgan = @Ma AND DongLuc IS NULL", connection, transaction);
        command.Parameters.Add("@Ma", SqlDbType.Int).Value = maNguoiDung;
        return (int)command.ExecuteScalar() > 0;
    }

    internal static string TenTaiKhoan(string hoTen, string tenDangNhap) => $"{hoTen} ({tenDangNhap})";

    private static bool LaTrung(SqlException ex) => ex.Number is 2627 or 2601;

    private static bool CungThongTin(NguoiDung a, NguoiDung b) =>
        (a.HoTen, a.NgaySinh, a.DiaChi, a.DienThoai, a.Email, a.Cccd, a.NgayVaoLam, a.TenDangNhap, a.VaiTro)
        == (b.HoTen, b.NgaySinh, b.DiaChi, b.DienThoai, b.Email, b.Cccd, b.NgayVaoLam, b.TenDangNhap, b.VaiTro);

    /// <param name="dau">Thêm vào trước tên tham số, để một câu lệnh nhận được cả thông tin mới lẫn cũ.</param>
    private static void ThemThamSoThongTin(SqlCommand command, NguoiDung nguoiDung, string dau = "")
    {
        void Them(string ten, SqlDbType kieu, int dai, object giaTri) => command.Parameters.Add($"@{dau}{ten}", kieu, dai).Value = giaTri;

        Them("HoTen", SqlDbType.NVarChar, 100, nguoiDung.HoTen);
        Them("NgaySinh", SqlDbType.Date, 0, (object?)nguoiDung.NgaySinh ?? DBNull.Value);
        Them("DiaChi", SqlDbType.NVarChar, 250, ChuHoacNull(nguoiDung.DiaChi));
        Them("DienThoai", SqlDbType.VarChar, 15, ChuHoacNull(nguoiDung.DienThoai));
        Them("Email", SqlDbType.VarChar, 100, ChuHoacNull(nguoiDung.Email));
        Them("Cccd", SqlDbType.VarChar, 12, ChuHoacNull(nguoiDung.Cccd));
        Them("NgayVaoLam", SqlDbType.Date, 0, (object?)nguoiDung.NgayVaoLam ?? DBNull.Value);
        Them("TenDangNhap", SqlDbType.VarChar, 50, nguoiDung.TenDangNhap);
        Them("VaiTro", SqlDbType.NVarChar, 30, nguoiDung.VaiTro.TenHienThi());
    }

    private static object ChuHoacNull(string giaTri) => giaTri.Length == 0 ? DBNull.Value : giaTri;

    private static List<NguoiDung> DocDanhSach(SqlCommand command)
    {
        var danhSach = new List<NguoiDung>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            danhSach.Add(new NguoiDung
            {
                MaNguoiDung = reader.GetInt32(0),
                HoTen = reader.GetString(1),
                TenDangNhap = reader.GetString(2),
                MatKhauHash = reader.GetString(3),
                MatKhauSalt = reader.GetString(4),
                VaiTro = DocVaiTro(reader.GetString(5)),
                TrangThai = reader.GetBoolean(6),
                PhaiDoiMatKhau = reader.GetBoolean(7),
                NgaySinh = DocNgay(reader, 8),
                DiaChi = DocChu(reader, 9),
                DienThoai = DocChu(reader, 10),
                Email = DocChu(reader, 11),
                Cccd = DocChu(reader, 12),
                NgayVaoLam = DocNgay(reader, 13)
            });
        }
        return danhSach;
    }

    private static string DocChu(SqlDataReader reader, int cot) =>
        reader.IsDBNull(cot) ? string.Empty : reader.GetString(cot);

    private static DateOnly? DocNgay(SqlDataReader reader, int cot) =>
        reader.IsDBNull(cot) ? null : DateOnly.FromDateTime(reader.GetDateTime(cot));

    private static VaiTro DocVaiTro(string giaTri)
    {
        foreach (var vaiTro in Enum.GetValues<VaiTro>())
        {
            if (vaiTro.TenHienThi() == giaTri)
                return vaiTro;
        }
        throw new InvalidOperationException($"Vai trò không hợp lệ trong CSDL: {giaTri}");
    }
}
