using System.Data;
using Microsoft.Data.SqlClient;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Interfaces;

namespace Ordlist.Data.Repositories;

public class CauHinhRepository(DbHelper dbHelper) : ICauHinhRepository
{
    public CauHinhQuan Lay() => dbHelper.ThucThi(connection => Doc(connection, null));

    private static CauHinhQuan Doc(SqlConnection connection, SqlTransaction? transaction)
    {
        using var command = new SqlCommand(
            """
            SELECT TenQuan, DiaChi, DienThoai, LogoAnh, AnhQR, MauHoaDon, ThuMucXuat, VATMacDinh, PhienBan, GhiChuCuoi, AmBaoDonMoi, Slogan
            FROM dbo.CauHinh WHERE MaCauHinh = 1
            """, connection, transaction);
        using var reader = command.ExecuteReader();
        if (!reader.Read())
            return new CauHinhQuan();

        byte[]? Tep(int cot) => reader.IsDBNull(cot) ? null : reader.GetSqlBinary(cot).Value;
        return new CauHinhQuan
        {
            TenQuan = reader.GetString(0),
            DiaChi = reader.GetString(1),
            DienThoai = reader.GetString(2),
            LogoAnh = Tep(3),
            AnhQR = Tep(4),
            MauHoaDon = Tep(5),
            ThuMucXuat = reader.IsDBNull(6) ? null : reader.GetString(6),
            VatMacDinh = reader.GetDecimal(7),
            PhienBan = reader.GetSqlBinary(8).Value,
            GhiChuCuoi = reader.IsDBNull(9) ? string.Empty : reader.GetString(9),
            AmBaoDonMoi = reader.GetBoolean(10),
            Slogan = reader.IsDBNull(11) ? string.Empty : reader.GetString(11)
        };
    }

    public KetQuaGhi Luu(CauHinhQuan c, int maNguoi) => dbHelper.ThucThi(connection =>
    {
        using var transaction = connection.BeginTransaction();
        var cu = Doc(connection, transaction);
        using var command = new SqlCommand(
            """
            UPDATE dbo.CauHinh
            SET TenQuan = @TenQuan, DiaChi = @DiaChi, DienThoai = @DienThoai, LogoAnh = @Logo,
                AnhQR = @AnhQR, MauHoaDon = @MauHoaDon, VATMacDinh = @Vat, GhiChuCuoi = @GhiChuCuoi,
                AmBaoDonMoi = @AmBao, Slogan = @Slogan
            WHERE MaCauHinh = 1 AND PhienBan = @PhienBan;
            SELECT @@ROWCOUNT;
            """, connection, transaction);
        // Bản nhà hàng có thể bắt đầu bằng bảng trống: lần lưu đầu tiên thêm dòng duy nhất.
        if (c.PhienBan.Length == 0)
            command.CommandText =
                """
                INSERT INTO dbo.CauHinh (MaCauHinh, TenQuan, DiaChi, DienThoai, LogoAnh, AnhQR, MauHoaDon, VATMacDinh, GhiChuCuoi, AmBaoDonMoi, Slogan)
                SELECT 1, @TenQuan, @DiaChi, @DienThoai, @Logo, @AnhQR, @MauHoaDon, @Vat, @GhiChuCuoi, @AmBao, @Slogan
                WHERE NOT EXISTS (SELECT 1 FROM dbo.CauHinh WITH (UPDLOCK, HOLDLOCK));
                SELECT @@ROWCOUNT;
                """;
        command.Parameters.Add("@TenQuan", SqlDbType.NVarChar, 150).Value = c.TenQuan;
        command.Parameters.Add("@DiaChi", SqlDbType.NVarChar, 250).Value = c.DiaChi;
        command.Parameters.Add("@DienThoai", SqlDbType.VarChar, 20).Value = c.DienThoai;
        command.Parameters.Add("@Logo", SqlDbType.VarBinary, -1).Value = (object?)c.LogoAnh ?? DBNull.Value;
        command.Parameters.Add("@AnhQR", SqlDbType.VarBinary, -1).Value = (object?)c.AnhQR ?? DBNull.Value;
        command.Parameters.Add("@MauHoaDon", SqlDbType.VarBinary, -1).Value = (object?)c.MauHoaDon ?? DBNull.Value;
        command.Parameters.Add(new SqlParameter("@Vat", SqlDbType.Decimal) { Precision = 5, Scale = 2, Value = c.VatMacDinh });
        command.Parameters.Add("@GhiChuCuoi", SqlDbType.NVarChar, 500).Value =
            c.GhiChuCuoi.Length == 0 ? DBNull.Value : c.GhiChuCuoi;
        command.Parameters.Add("@Slogan", SqlDbType.NVarChar, 100).Value = c.Slogan.Length == 0 ? DBNull.Value : c.Slogan;
        command.Parameters.Add("@AmBao", SqlDbType.Bit).Value = c.AmBaoDonMoi;
        command.Parameters.Add("@PhienBan", SqlDbType.Binary, 8).Value = c.PhienBan;
        // Lưu được nghĩa là phiên bản khớp, nên "cu" đúng là giá trị ngay trước lần lưu này.
        if ((int)command.ExecuteScalar() != 1)
            return KetQuaGhi.NguoiKhacDaSua;
        if (cu.VatMacDinh != c.VatMacDinh)
            NhatKyRepository.Ghi(connection, transaction, maNguoi, LoaiNhatKy.DoiVat, "VAT mặc định",
                MoTaNhatKy.PhanTram(cu.VatMacDinh), MoTaNhatKy.PhanTram(c.VatMacDinh));
        foreach (var (ten, giaTriCu, giaTriMoi) in MoTaNhatKy.CaiDat(cu, c))
            NhatKyRepository.Ghi(connection, transaction, maNguoi, LoaiNhatKy.DoiCaiDat, ten, giaTriCu, giaTriMoi);
        ThayDoiRepository.Ghi(connection, transaction, maNguoi, cu.VatMacDinh == c.VatMacDinh ? null : $"VAT đổi thành {MoTaNhatKy.PhanTram(c.VatMacDinh)}");
        transaction.Commit();
        return KetQuaGhi.ThanhCong;
    });
}
