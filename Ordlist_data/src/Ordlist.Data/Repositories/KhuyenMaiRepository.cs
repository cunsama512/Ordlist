using System.Data;
using Microsoft.Data.SqlClient;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Interfaces;

namespace Ordlist.Data.Repositories;

public class KhuyenMaiRepository(DbHelper dbHelper) : IKhuyenMaiRepository
{
    public IReadOnlyList<GiamGia> LayGiamGia() => dbHelper.ThucThi(connection => DocGiamGia(connection, null, null));

    private static List<GiamGia> DocGiamGia(SqlConnection connection, SqlTransaction? transaction, int? ma)
    {
        using var command = new SqlCommand(
            """
            SELECT MaGiamGia, MaCode, TenGiamGia, PhamViApDung, LoaiGiam, GiaTri, GiamToiDa, TrangThai, PhienBan,
                   NgayHetHan, DonToiThieu,
                   CONVERT(BIT, CASE WHEN NgayHetHan < CONVERT(DATE, GETDATE()) THEN 1 ELSE 0 END)
            FROM dbo.GiamGia WHERE @Ma IS NULL OR MaGiamGia = @Ma ORDER BY TrangThai DESC, MaCode
            """, connection, transaction);
        command.Parameters.Add("@Ma", SqlDbType.Int).Value = (object?)ma ?? DBNull.Value;
        using var reader = command.ExecuteReader();
        var danhSach = new List<GiamGia>();
        while (reader.Read())
        {
            danhSach.Add(new GiamGia
            {
                MaGiamGia = reader.GetInt32(0),
                MaCode = reader.GetString(1),
                TenGiamGia = reader.GetString(2),
                PhamVi = Enum.Parse<PhamViGiam>(reader.GetString(3)),
                Loai = Enum.Parse<LoaiGiaTri>(reader.GetString(4)),
                GiaTri = reader.GetDecimal(5),
                GiamToiDa = reader.IsDBNull(6) ? null : reader.GetDecimal(6),
                TrangThai = reader.GetBoolean(7),
                PhienBan = reader.GetSqlBinary(8).Value,
                NgayHetHan = reader.IsDBNull(9) ? null : DateOnly.FromDateTime(reader.GetDateTime(9)),
                DonToiThieu = reader.GetDecimal(10),
                DaHetHan = reader.GetBoolean(11)
            });
        }
        return danhSach;
    }

    public KetQuaGhi ThemGiamGia(GiamGia giamGia, int maNguoi) => dbHelper.ThucThi(connection =>
    {
        using var transaction = connection.BeginTransaction();
        using var command = new SqlCommand(
            """
            INSERT INTO dbo.GiamGia (MaCode, TenGiamGia, PhamViApDung, LoaiGiam, GiaTri, GiamToiDa, TrangThai,
                                     NgayHetHan, DonToiThieu)
            VALUES (@MaCode, @Ten, @PhamVi, @Loai, @GiaTri, @GiamToiDa, @TrangThai, @NgayHetHan, @DonToiThieu)
            """, connection, transaction);
        command.Parameters.Add("@MaCode", SqlDbType.VarChar, 30).Value = giamGia.MaCode;
        ThemThamSo(command, giamGia);
        try
        {
            command.ExecuteNonQuery();
            GhiNhatKy(connection, transaction, maNguoi, $"Thêm mã {giamGia.MaCode}", null, MoTaNhatKy.MaGiam(giamGia));
            ThayDoiRepository.Ghi(connection, transaction, maNguoi, giamGia.TrangThai ? $"Mã giảm giá mới: {giamGia.MaCode}, {giamGia.TenGiamGia}" : null);
            transaction.Commit();
            return KetQuaGhi.ThanhCong;
        }
        catch (SqlException ex) when (ex.Number is 2627 or 2601)
        {
            return KetQuaGhi.BiTrung;
        }
    });

    public KetQuaGhi SuaGiamGia(GiamGia giamGia, int maNguoi) => dbHelper.ThucThi(connection =>
    {
        using var transaction = connection.BeginTransaction();
        var cu = DocGiamGia(connection, transaction, giamGia.MaGiamGia).FirstOrDefault();
        using var command = new SqlCommand(
            """
            UPDATE dbo.GiamGia
            SET TenGiamGia = @Ten, PhamViApDung = @PhamVi, LoaiGiam = @Loai, GiaTri = @GiaTri,
                GiamToiDa = @GiamToiDa, TrangThai = @TrangThai, NgayHetHan = @NgayHetHan, DonToiThieu = @DonToiThieu
            WHERE MaGiamGia = @Ma AND PhienBan = @PhienBan
            """, connection, transaction);
        command.Parameters.Add("@Ma", SqlDbType.Int).Value = giamGia.MaGiamGia;
        ThemThamSo(command, giamGia);
        if (Sua(command, giamGia.PhienBan) is not KetQuaGhi.ThanhCong and var loi)
            return loi;
        GhiNhatKy(connection, transaction, maNguoi, $"Mã {cu!.MaCode}", MoTaNhatKy.MaGiam(cu), MoTaNhatKy.MaGiam(giamGia));
        ThayDoiRepository.Ghi(connection, transaction, maNguoi,
            CauBao($"Mã {cu.MaCode}", cu.TrangThai, giamGia.TrangThai, MoTaNhatKy.MaGiam(cu) != MoTaNhatKy.MaGiam(giamGia)));
        transaction.Commit();
        return KetQuaGhi.ThanhCong;
    });

    public IReadOnlyList<PhuPhi> LayPhuPhi() => dbHelper.ThucThi(connection => DocPhuPhi(connection, null, null));

    private static List<PhuPhi> DocPhuPhi(SqlConnection connection, SqlTransaction? transaction, int? ma)
    {
        using var command = new SqlCommand(
            """
            SELECT MaPhuPhi, TenPhuPhi, NhomPhuPhi, LoaiPhuPhi, GiaTri, TrangThai, PhienBan,
                   ApDungTaiCho, ApDungMangDi, ApDungGiaoHang
            FROM dbo.PhuPhi WHERE @Ma IS NULL OR MaPhuPhi = @Ma ORDER BY TrangThai DESC, NhomPhuPhi, MaPhuPhi
            """, connection, transaction);
        command.Parameters.Add("@Ma", SqlDbType.Int).Value = (object?)ma ?? DBNull.Value;
        using var reader = command.ExecuteReader();
        var danhSach = new List<PhuPhi>();
        while (reader.Read())
        {
            danhSach.Add(new PhuPhi
            {
                MaPhuPhi = reader.GetInt32(0),
                TenPhuPhi = reader.GetString(1),
                Nhom = Enum.Parse<NhomPhuPhi>(reader.GetString(2)),
                Loai = Enum.Parse<LoaiGiaTri>(reader.GetString(3)),
                GiaTri = reader.GetDecimal(4),
                TrangThai = reader.GetBoolean(5),
                PhienBan = reader.GetSqlBinary(6).Value,
                ApDung = DocApDung(reader, 7)
            });
        }
        return danhSach;
    }

    /// <summary>Đọc ba cột ApDungTaiCho, ApDungMangDi, ApDungGiaoHang liền nhau.</summary>
    internal static LoaiDonApDung DocApDung(SqlDataReader reader, int cot) =>
        (reader.GetBoolean(cot) ? LoaiDonApDung.TaiCho : 0)
        | (reader.GetBoolean(cot + 1) ? LoaiDonApDung.MangDi : 0)
        | (reader.GetBoolean(cot + 2) ? LoaiDonApDung.GiaoHang : 0);

    public void ThemPhuPhi(PhuPhi phuPhi, int maNguoi) => dbHelper.ThucThi(connection =>
    {
        using var transaction = connection.BeginTransaction();
        using var command = new SqlCommand(
            """
            INSERT INTO dbo.PhuPhi (KyHieu, TenPhuPhi, NhomPhuPhi, LoaiPhuPhi, GiaTri, TrangThai,
                                    ApDungTaiCho, ApDungMangDi, ApDungGiaoHang)
            VALUES (@KyHieu, @Ten, @Nhom, @Loai, @GiaTri, @TrangThai, @TaiCho, @MangDi, @GiaoHang)
            """, connection, transaction);
        // Cột KyHieu bắt buộc và không được trùng, nhưng người dùng không cần tới nên app tự đặt.
        command.Parameters.Add("@KyHieu", SqlDbType.VarChar, 30).Value = $"PP_{Guid.NewGuid():N}"[..19];
        ThemThamSo(command, phuPhi);
        command.ExecuteNonQuery();
        GhiNhatKy(connection, transaction, maNguoi, $"Thêm phụ phí {phuPhi.TenPhuPhi}", null, MoTaNhatKy.PhuPhi(phuPhi));
        ThayDoiRepository.Ghi(connection, transaction, maNguoi, phuPhi.TrangThai ? $"Phụ phí mới: {phuPhi.TenPhuPhi}" : null);
        transaction.Commit();
        return true;
    });

    public KetQuaGhi SuaPhuPhi(PhuPhi phuPhi, int maNguoi) => dbHelper.ThucThi(connection =>
    {
        using var transaction = connection.BeginTransaction();
        var cu = DocPhuPhi(connection, transaction, phuPhi.MaPhuPhi).FirstOrDefault();
        using var command = new SqlCommand(
            """
            UPDATE dbo.PhuPhi
            SET TenPhuPhi = @Ten, NhomPhuPhi = @Nhom, LoaiPhuPhi = @Loai, GiaTri = @GiaTri, TrangThai = @TrangThai,
                ApDungTaiCho = @TaiCho, ApDungMangDi = @MangDi, ApDungGiaoHang = @GiaoHang
            WHERE MaPhuPhi = @Ma AND PhienBan = @PhienBan
            """, connection, transaction);
        command.Parameters.Add("@Ma", SqlDbType.Int).Value = phuPhi.MaPhuPhi;
        ThemThamSo(command, phuPhi);
        if (Sua(command, phuPhi.PhienBan) is not KetQuaGhi.ThanhCong and var loi)
            return loi;
        GhiNhatKy(connection, transaction, maNguoi, $"Phụ phí {cu!.TenPhuPhi}", MoTaNhatKy.PhuPhi(cu), MoTaNhatKy.PhuPhi(phuPhi));
        ThayDoiRepository.Ghi(connection, transaction, maNguoi,
            CauBao($"Phụ phí {cu.TenPhuPhi}", cu.TrangThai, phuPhi.TrangThai, MoTaNhatKy.PhuPhi(cu) != MoTaNhatKy.PhuPhi(phuPhi)));
        transaction.Commit();
        return KetQuaGhi.ThanhCong;
    });

    /// <summary>Null khi nhân viên không cần biết: không đổi gì, hoặc sửa một khoản đang tắt.</summary>
    private static string? CauBao(string ten, bool dangBat, bool bat, bool coDoi) =>
        dangBat != bat ? $"{ten} {(bat ? "đã bật lại" : "đã tắt")}" : bat && coDoi ? $"{ten} vừa được sửa" : null;

    private static void GhiNhatKy(SqlConnection connection, SqlTransaction transaction, int maNguoi, string doiTuong, string? cu, string moi)
    {
        if (cu != moi)
            NhatKyRepository.Ghi(connection, transaction, maNguoi, LoaiNhatKy.KhuyenMai, doiTuong, cu, moi);
    }

    // Mã và phụ phí không bao giờ bị xóa, nên không dòng nào đổi nghĩa là phiên bản đã khác.
    private static KetQuaGhi Sua(SqlCommand command, byte[] phienBan)
    {
        command.Parameters.Add("@PhienBan", SqlDbType.Binary, 8).Value = phienBan;
        return command.ExecuteNonQuery() == 1 ? KetQuaGhi.ThanhCong : KetQuaGhi.NguoiKhacDaSua;
    }

    private static void ThemThamSo(SqlCommand command, GiamGia g)
    {
        command.Parameters.Add("@Ten", SqlDbType.NVarChar, 120).Value = g.TenGiamGia;
        command.Parameters.Add("@PhamVi", SqlDbType.NVarChar, 20).Value = g.PhamVi.ToString();
        ThemGiaTri(command, g.Loai, g.GiaTri, g.TrangThai);
        command.Parameters.Add("@GiamToiDa", SqlDbType.Decimal).Value = (object?)g.GiamToiDa ?? DBNull.Value;
        command.Parameters.Add("@NgayHetHan", SqlDbType.Date).Value = (object?)g.NgayHetHan ?? DBNull.Value;
        command.Parameters.Add("@DonToiThieu", SqlDbType.Decimal).Value = g.DonToiThieu;
    }

    private static void ThemThamSo(SqlCommand command, PhuPhi p)
    {
        command.Parameters.Add("@Ten", SqlDbType.NVarChar, 120).Value = p.TenPhuPhi;
        command.Parameters.Add("@Nhom", SqlDbType.NVarChar, 20).Value = p.Nhom.ToString();
        ThemGiaTri(command, p.Loai, p.GiaTri, p.TrangThai);
        command.Parameters.Add("@TaiCho", SqlDbType.Bit).Value = p.ApDung.Gom(LoaiDon.TaiCho);
        command.Parameters.Add("@MangDi", SqlDbType.Bit).Value = p.ApDung.Gom(LoaiDon.MangDi);
        command.Parameters.Add("@GiaoHang", SqlDbType.Bit).Value = p.ApDung.Gom(LoaiDon.GiaoHang);
    }

    private static void ThemGiaTri(SqlCommand command, LoaiGiaTri loai, decimal giaTri, bool trangThai)
    {
        command.Parameters.Add("@Loai", SqlDbType.NVarChar, 20).Value = loai.ToString();
        command.Parameters.Add(new SqlParameter("@GiaTri", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = giaTri });
        command.Parameters.Add("@TrangThai", SqlDbType.Bit).Value = trangThai;
    }
}
