using System.Data;
using Microsoft.Data.SqlClient;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Interfaces;

namespace Ordlist.Data.Repositories;

public class ThietLapRepository : IThietLapRepository
{
    private readonly DbHelper _dbHelper;

    public ThietLapRepository(DbHelper dbHelper)
    {
        _dbHelper = dbHelper;
    }

    public bool CanThietLap() => _dbHelper.ThucThi(connection => ChuaCoTaiKhoan(connection, null));

    public bool Luu(ThongTinQuan quan, NguoiDung chuQuan) => _dbHelper.ThucThi(connection =>
    {
        using var giaoDich = connection.BeginTransaction();
        KhoiTaoCsdl.KhoaKhoiTao(connection, giaoDich);
        // Kiểm tra lại trong khóa: form này không được thêm Chủ quán vào quán đã có tài khoản.
        if (!ChuaCoTaiKhoan(connection, giaoDich))
            return false;

        using var lenh = new SqlCommand(
            """
            DELETE FROM dbo.CauHinh WHERE MaCauHinh = 1;
            INSERT INTO dbo.CauHinh (MaCauHinh, TenQuan, DiaChi, DienThoai, ThuMucXuat, VATMacDinh)
            VALUES (1, @TenQuan, @DiaChi, @DienThoai, N'Exports', @Vat);
            INSERT INTO dbo.NguoiDung (HoTen, TenDangNhap, MatKhauHash, MatKhauSalt, VaiTro, TrangThai, PhaiDoiMatKhau)
            VALUES (@HoTen, @TenDangNhap, @Hash, @Salt, @VaiTro, 1, 0);
            """, connection, giaoDich);
        lenh.Parameters.Add("@TenQuan", SqlDbType.NVarChar, 150).Value = quan.TenQuan;
        lenh.Parameters.Add("@DiaChi", SqlDbType.NVarChar, 250).Value = quan.DiaChi;
        lenh.Parameters.Add("@DienThoai", SqlDbType.VarChar, 20).Value = quan.DienThoai;
        lenh.Parameters.Add(new SqlParameter("@Vat", SqlDbType.Decimal) { Precision = 5, Scale = 2, Value = quan.VatMacDinh });
        lenh.Parameters.Add("@HoTen", SqlDbType.NVarChar, 100).Value = chuQuan.HoTen;
        lenh.Parameters.Add("@TenDangNhap", SqlDbType.VarChar, 50).Value = chuQuan.TenDangNhap;
        lenh.Parameters.Add("@Hash", SqlDbType.VarChar, 128).Value = chuQuan.MatKhauHash;
        lenh.Parameters.Add("@Salt", SqlDbType.VarChar, 64).Value = chuQuan.MatKhauSalt;
        lenh.Parameters.Add("@VaiTro", SqlDbType.NVarChar, 30).Value = VaiTro.ChuQuan.TenHienThi();
        lenh.ExecuteNonQuery();
        giaoDich.Commit();
        return true;
    });

    private static bool ChuaCoTaiKhoan(SqlConnection connection, SqlTransaction? giaoDich)
    {
        using var lenh = new SqlCommand("SELECT COUNT(*) FROM dbo.NguoiDung", connection, giaoDich);
        return (int)lenh.ExecuteScalar() == 0;
    }
}
