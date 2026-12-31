using System.Globalization;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;

namespace Ordlist.Data;

/// <summary>Viết giá trị cũ và mới thành chữ để lưu vào nhật ký.</summary>
internal static class MoTaNhatKy
{
    private static readonly CultureInfo Viet = CultureInfo.GetCultureInfo("vi-VN");

    internal static string Tien(decimal soTien) => soTien.ToString("#,##0", Viet) + " đ";

    internal static string PhanTram(decimal tyLe) => tyLe.ToString("0.##", Viet) + "%";

    internal static string MaGiam(GiamGia g)
    {
        var y = new List<string>
        {
            g.TenGiamGia,
            $"giảm {GiaTri(g.Loai, g.GiaTri)} {(g.PhamVi == PhamViGiam.GiaoHang ? "phí giao hàng" : "tiền món")}"
        };
        if (g.GiamToiDa is { } toiDa)
            y.Add($"tối đa {Tien(toiDa)}");
        if (g.DonToiThieu > 0)
            y.Add($"đơn từ {Tien(g.DonToiThieu)}");
        if (g.NgayHetHan is { } han)
            y.Add($"hết hạn {han.ToString("dd'/'MM'/'yyyy", CultureInfo.InvariantCulture)}");
        y.Add(BatTat(g.TrangThai));
        return string.Join(", ", y);
    }

    internal static string PhuPhi(PhuPhi p) =>
        $"{p.TenPhuPhi}, {GiaTri(p.Loai, p.GiaTri)}, {(p.Nhom == NhomPhuPhi.GiaoHang ? "phí giao hàng" : "phí khác")}, thu ở: {p.ApDung.TenHienThi()}, {BatTat(p.TrangThai)}";

    /// <summary>Từng mục đã đổi, trừ VAT. Ảnh và tệp thì chỉ ghi là có đổi.</summary>
    internal static IEnumerable<(string Ten, string Cu, string Moi)> CaiDat(CauHinhQuan cu, CauHinhQuan moi)
    {
        (string Ten, string Cu, string Moi)[] chu =
        [
            ("Tên quán", cu.TenQuan, moi.TenQuan), ("Địa chỉ", cu.DiaChi, moi.DiaChi), ("Điện thoại", cu.DienThoai, moi.DienThoai),
            ("Slogan", cu.Slogan, moi.Slogan),
            ("Lời nhắn cuối hóa đơn", cu.GhiChuCuoi, moi.GhiChuCuoi),
            ("Âm báo đơn mới", BatTat(cu.AmBaoDonMoi), BatTat(moi.AmBaoDonMoi))
        ];
        (string Ten, byte[]? Cu, byte[]? Moi)[] tep =
        [
            ("Logo quán", cu.LogoAnh, moi.LogoAnh), ("Ảnh QR chuyển khoản", cu.AnhQR, moi.AnhQR), ("Mẫu hóa đơn Word", cu.MauHoaDon, moi.MauHoaDon)
        ];
        return chu.Where(c => c.Cu != c.Moi).Select(c => (c.Ten, HoacTrong(c.Cu), HoacTrong(c.Moi)))
            .Concat(tep.Where(t => !(t.Cu ?? []).AsSpan().SequenceEqual(t.Moi ?? []))
                .Select(t => (t.Ten, t.Cu is null ? "Chưa có" : "Tệp cũ", t.Moi is null ? "Đã bỏ" : "Tệp mới")));
    }

    private static string GiaTri(LoaiGiaTri loai, decimal giaTri) => loai == LoaiGiaTri.PhanTram ? PhanTram(giaTri) : Tien(giaTri);

    private static string BatTat(bool dangBat) => dangBat ? "đang bật" : "đang tắt";

    private static string HoacTrong(string chu) => chu.Length == 0 ? "(trống)" : chu;
}
