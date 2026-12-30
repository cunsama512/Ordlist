using Microsoft.Data.SqlClient;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Interfaces;
using static Ordlist.Data.LenhSql;

namespace Ordlist.Data.Repositories;

public class NhatKyRepository(DbHelper dbHelper) : INhatKyRepository
{
    public IReadOnlyList<DongNhatKy> Tim(DateOnly tuNgay, DateOnly denNgay, int? maNguoi, LoaiNhatKy? loai, int toiDa) =>
        dbHelper.ThucThi(connection => Doc(connection, null,
            """
            SELECT TOP (@ToiDa) Luc, TenNguoi, Loai, DoiTuong, GiaTriCu, GiaTriMoi, LyDo
            FROM dbo.NhatKy
            WHERE Luc >= @Tu AND Luc < @Het AND (@Nguoi IS NULL OR MaNguoi = @Nguoi) AND (@Loai IS NULL OR Loai = @Loai)
            ORDER BY MaNhatKy DESC
            """,
            r => new DongNhatKy(r.GetDateTime(0), r.GetString(1), Enum.Parse<LoaiNhatKy>(r.GetString(2)), r.GetString(3),
                Chu(r, 4), Chu(r, 5), Chu(r, 6)),
            ("@ToiDa", toiDa), ("@Tu", tuNgay.ToDateTime(TimeOnly.MinValue)), ("@Het", denNgay.AddDays(1).ToDateTime(TimeOnly.MinValue)),
            ("@Nguoi", maNguoi), ("@Loai", loai?.ToString())));

    /// <summary>Gọi trong giao dịch đang đổi dữ liệu, để thay đổi và dòng nhật ký cùng được lưu hoặc cùng không.</summary>
    internal static void Ghi(SqlConnection connection, SqlTransaction tran, int maNguoi, LoaiNhatKy loai, string doiTuong,
        string? cu = null, string? moi = null, string? lyDo = null)
    {
        var soDong = Chay(connection, tran,
            """
            INSERT INTO dbo.NhatKy (MaNguoi, TenNguoi, Loai, DoiTuong, GiaTriCu, GiaTriMoi, LyDo)
            SELECT MaNguoiDung, HoTen, @Loai, @DoiTuong, @Cu, @Moi, @LyDo FROM dbo.NguoiDung WHERE MaNguoiDung = @Nguoi
            """,
            ("@Nguoi", maNguoi), ("@Loai", loai.ToString()), ("@DoiTuong", doiTuong), ("@Cu", cu), ("@Moi", moi), ("@LyDo", lyDo));
        if (soDong != 1)
            throw new InvalidOperationException($"Không tìm thấy người dùng có mã {maNguoi} để ghi nhật ký.");
    }
}
