using System.Data;
using Microsoft.Data.SqlClient;
using Ordlist.Core.Enums;
using Ordlist.Core.Interfaces;

namespace Ordlist.Data.Repositories;

public class MaKhoiPhucRepository(DbHelper dbHelper) : IMaKhoiPhucRepository
{
    private const string LaChuQuan = "VaiTro = N'Chủ quán' AND TrangThai = 1";

    public bool LuuMa(int maNguoiDung, string hash, string salt) => dbHelper.ThucThi(connection =>
    {
        using var giaoDich = connection.BeginTransaction();
        using var lenh = new SqlCommand(
            $"""
            UPDATE dbo.NguoiDung
            SET MaKhoiPhucHash = @Hash, MaKhoiPhucSalt = @Salt, MaKhoiPhucSoLanSai = 0, MaKhoiPhucKhoaDen = NULL
            OUTPUT INSERTED.HoTen + N' (' + INSERTED.TenDangNhap + N')'
            WHERE MaNguoiDung = @Ma AND {LaChuQuan}
            """, connection, giaoDich);
        lenh.Parameters.Add("@Ma", SqlDbType.Int).Value = maNguoiDung;
        ThemBam(lenh, "@Hash", hash, "@Salt", salt);
        return GhiNhatKyVaLuu(lenh, maNguoiDung, LoaiNhatKy.TaoMaKhoiPhuc);
    });

    public MaKhoiPhucDaLuu? TinhMotLanThu(string tenDangNhap, int soLanToiDa, int soPhutKhoa) => dbHelper.ThucThi(connection =>
    {
        // Hết hạn chờ thì đếm lại từ 1. Lần cuối được phép vẫn so mã, nhưng đặt sẵn hạn chờ; nhập đúng thì hạn này bị xóa.
        using var lenh = new SqlCommand(
            $"""
            UPDATE n
            SET MaKhoiPhucSoLanSai = d.Lan,
                MaKhoiPhucKhoaDen = CASE WHEN d.Lan >= @ToiDa THEN DATEADD(MINUTE, @PhutKhoa, GETDATE()) END
            OUTPUT INSERTED.MaNguoiDung, INSERTED.MaKhoiPhucHash, INSERTED.MaKhoiPhucSalt
            FROM dbo.NguoiDung AS n
            CROSS APPLY (SELECT CASE WHEN n.MaKhoiPhucKhoaDen IS NULL THEN n.MaKhoiPhucSoLanSai + 1 ELSE 1 END AS Lan) AS d
            WHERE n.TenDangNhap = @Ten AND {LaChuQuan} AND n.MaKhoiPhucHash IS NOT NULL
              AND (n.MaKhoiPhucKhoaDen IS NULL OR n.MaKhoiPhucKhoaDen <= GETDATE())
            """, connection);
        ThemTen(lenh, tenDangNhap);
        lenh.Parameters.Add("@ToiDa", SqlDbType.Int).Value = soLanToiDa;
        lenh.Parameters.Add("@PhutKhoa", SqlDbType.Int).Value = soPhutKhoa;
        using var doc = lenh.ExecuteReader();
        return doc.Read() ? new MaKhoiPhucDaLuu(doc.GetInt32(0), doc.GetString(1), doc.GetString(2)) : null;
    });

    public int SoPhutConKhoa(string tenDangNhap) => dbHelper.ThucThi(connection =>
    {
        using var lenh = new SqlCommand(
            $"""
            SELECT DATEDIFF(SECOND, GETDATE(), MaKhoiPhucKhoaDen) FROM dbo.NguoiDung
            WHERE TenDangNhap = @Ten AND {LaChuQuan} AND MaKhoiPhucKhoaDen > GETDATE()
            """, connection);
        ThemTen(lenh, tenDangNhap);
        return lenh.ExecuteScalar() is int giay ? Math.Max(1, (giay + 59) / 60) : 0;
    });

    public bool DatMatKhau(MaKhoiPhucDaLuu maCu, string matKhauHash, string matKhauSalt, string maMoiHash, string maMoiSalt) =>
        dbHelper.ThucThi(connection =>
        {
            using var giaoDich = connection.BeginTransaction();
            // So lại mã cũ trong câu UPDATE, nên hai máy cùng nhập một mã thì chỉ một máy dùng được.
            using var lenh = new SqlCommand(
                $"""
                UPDATE dbo.NguoiDung
                SET MatKhauHash = @MkHash, MatKhauSalt = @MkSalt, PhaiDoiMatKhau = 0,
                    MaKhoiPhucHash = @Hash, MaKhoiPhucSalt = @Salt, MaKhoiPhucSoLanSai = 0, MaKhoiPhucKhoaDen = NULL
                OUTPUT INSERTED.HoTen + N' (' + INSERTED.TenDangNhap + N')'
                WHERE MaNguoiDung = @Ma AND MaKhoiPhucHash = @HashCu AND {LaChuQuan}
                """, connection, giaoDich);
            lenh.Parameters.Add("@Ma", SqlDbType.Int).Value = maCu.MaNguoiDung;
            lenh.Parameters.Add("@HashCu", SqlDbType.VarChar, 128).Value = maCu.Hash;
            ThemBam(lenh, "@MkHash", matKhauHash, "@MkSalt", matKhauSalt);
            ThemBam(lenh, "@Hash", maMoiHash, "@Salt", maMoiSalt);
            return GhiNhatKyVaLuu(lenh, maCu.MaNguoiDung, LoaiNhatKy.KhoiPhucMatKhau);
        });

    private static bool GhiNhatKyVaLuu(SqlCommand lenh, int maNguoi, LoaiNhatKy loai)
    {
        if (lenh.ExecuteScalar() is not string taiKhoan)
            return false;
        NhatKyRepository.Ghi(lenh.Connection, lenh.Transaction, maNguoi, loai, taiKhoan);
        lenh.Transaction.Commit();
        return true;
    }

    // Kích thước lớn hơn cột (50) để tên quá dài không bị cắt thành một tên khác.
    private static void ThemTen(SqlCommand lenh, string ten) => lenh.Parameters.Add("@Ten", SqlDbType.NVarChar, 200).Value = ten;

    private static void ThemBam(SqlCommand lenh, string tenHash, string hash, string tenSalt, string salt)
    {
        lenh.Parameters.Add(tenHash, SqlDbType.VarChar, 128).Value = hash;
        lenh.Parameters.Add(tenSalt, SqlDbType.VarChar, 64).Value = salt;
    }
}
