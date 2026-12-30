using Ordlist.Core.Enums;

namespace Ordlist.Core.BanHang;

/// <summary>Một dòng báo cho bếp. Số dương là thêm, số âm là hủy.</summary>
public sealed record DongBep(int MaMonAn, string TenMonAn, int SoLuong, string? GhiChu);

/// <summary>Phiếu trong hàng chờ in. Dong chỉ gồm phần thay đổi so với lần gửi trước.</summary>
public sealed record PhieuBep(int MaPhieuBep, string SoDon, int LanGui, bool LaHuyDon, LoaiDon LoaiDon, string? Ban, string? GhiChu,
    string TenNguoiGui, DateTime NgayGui, TrangThaiInBep TrangThai, string? LoiIn, IReadOnlyList<DongBep> Dong)
{
    public string SoThuTu => DonHang.RutGonSoDon(SoDon);
}

public static class SoSanhBep
{
    /// <summary>
    /// Phần bếp chưa được báo: đơn hiện tại trừ đi tổng các lần đã gửi. Đổi trạng thái món
    /// thành một dòng hủy và một dòng thêm. Dòng thêm đứng trước dòng hủy.
    /// </summary>
    public static IReadOnlyList<DongBep> TinhThayDoi(IEnumerable<DongBep> daGui, IEnumerable<DongBep> hienTai) =>
        hienTai.Concat(daGui.Select(d => d with { SoLuong = -d.SoLuong }))
            .GroupBy(d => (d.MaMonAn, GhiChu: d.GhiChu?.ToLowerInvariant()))
            .Select(g => g.First() with { SoLuong = g.Sum(d => d.SoLuong) })
            .Where(d => d.SoLuong != 0)
            .OrderBy(d => d.SoLuong < 0)
            .ToList();

    /// <summary>Món lẻ và món trong combo gộp lại, vì bếp chỉ cần biết nấu gì và bao nhiêu.</summary>
    public static IEnumerable<DongBep> LayMon(DonHang don) =>
        don.Mon.Select(m => new DongBep(m.MaMonAn, m.TenMonAn, m.SoLuong, m.GhiChu))
            .Concat(don.Combo.SelectMany(c => c.Mon.Select(m =>
                new DongBep(m.MaMonAn, m.TenMonAn, m.SoLuong * c.SoLuong, Ghep(m.GhiChu, c.GhiChu)))));

    // Lời dặn của cả combo phải tới được bếp dù phiếu không in tên combo.
    private static string? Ghep(string? mon, string? combo) => mon is null ? combo : combo is null ? mon : $"{mon}, {combo}";
}
