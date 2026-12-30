using Ordlist.Core.BanHang;
using Ordlist.Core.Enums;

namespace Ordlist.Business.Printing;

/// <summary>
/// Chữ và số trên hóa đơn, đã định dạng. Dùng chung cho file Word và in thẳng để hai bản luôn giống nhau.
/// Khóa là tên ô điền trong mau-phieu/danh-sach-o-dien.md; giá trị null nghĩa là bỏ dòng đó.
/// </summary>
public sealed record NoiDungPhieu(
    IReadOnlyDictionary<string, string?> Chung,
    IReadOnlyList<IReadOnlyDictionary<string, string?>> Mon,
    IReadOnlyList<IReadOnlyDictionary<string, string?>> PhuPhi)
{
    public static NoiDungPhieu Tao(DonHang don, QuanTrenPhieu quan, DateTime lucIn)
    {
        var mon = TaoDongMon(don);
        var phuPhi = don.PhuPhiApDung.Select(p => new Dictionary<string, string?>
        {
            ["TenPhuPhi"] = p.Ten,
            ["TienPhuPhi"] = TienTe.So(p.ThanhTien)
        }).ToList();
        return new NoiDungPhieu(TaoChung(don, quan, lucIn), mon, phuPhi);
    }

    private static List<Dictionary<string, string?>> TaoDongMon(DonHang don)
    {
        var dong = new List<Dictionary<string, string?>>();
        foreach (var combo in don.Combo)
        {
            // Dòng combo chỉ ghi các món bên trong. Ghi chú nằm ở mục riêng, xem TaoGhiChu.
            Them(combo.TenCombo, string.Join(", ", combo.Mon.Select(m => $"{m.SoLuong} {m.TenMonAn}")), combo.SoLuong, combo.DonGia, combo.ThanhTien);
        }
        foreach (var mon in don.Mon)
            Them(mon.TenMonAn, mon.GhiChu, mon.SoLuong, mon.DonGia, mon.ThanhTien);
        return dong;

        void Them(string ten, string? ghiChu, int soLuong, decimal donGia, decimal thanhTien) => dong.Add(new()
        {
            ["STT"] = (dong.Count + 1).ToString(),
            ["TenMon"] = ten,
            ["GhiChuMon"] = ghiChu,
            ["SL"] = soLuong.ToString(),
            ["DonGia"] = TienTe.So(donGia),
            ["ThanhTien"] = TienTe.So(thanhTien)
        });
    }

    /// <summary>Mỗi dòng một ghi chú: ghi chú cả đơn, rồi ghi chú của từng combo. Món lẻ có ghi chú ngay dưới tên món.</summary>
    private static string? TaoGhiChu(DonHang don)
    {
        var dong = new List<string>();
        void Them(string dau, string? ghiChu)
        {
            if (!string.IsNullOrWhiteSpace(ghiChu))
                dong.Add(dau + ghiChu.ReplaceLineEndings(" ").Trim());
        }

        Them("", don.GhiChu);
        for (var i = 0; i < don.Combo.Count; i++)
        {
            var combo = don.Combo[i];
            // Nhiều combo có thể trùng món, nên thêm số thứ tự của dòng combo trên hóa đơn.
            var so = don.Combo.Count > 1 ? $"{i + 1}) " : "";
            Them($"{so}{combo.TenCombo}: ", combo.GhiChu);
            foreach (var mon in combo.Mon)
                Them($"{so}{mon.TenMonAn}: ", mon.GhiChu);
        }
        return dong.Count == 0 ? null : string.Join('\n', dong);
    }

    private static Dictionary<string, string?> TaoChung(DonHang don, QuanTrenPhieu quan, DateTime lucIn)
    {
        var giaoHang = don.LoaiDon == LoaiDon.GiaoHang;
        var thu = don.ThanhToan?.Thu;
        var tienMat = thu is { HinhThuc: HinhThucThanhToan.TienMat } ? thu : null;
        var canThu = thu?.CanThu ?? don.TongTien;
        var coLamTron = thu is not null && thu.TienLamTron != 0;
        var coGiam = don.MaGiam is not null && don.TienGiam > 0;
        return new()
        {
            ["TenQuan"] = quan.TenQuan,
            ["DiaChiQuan"] = quan.DiaChi,
            ["SdtQuan"] = quan.DienThoai,
            // Đơn chưa thu tiền không được mang tên hóa đơn thanh toán.
            ["TieuDe"] = thu is null ? "PHIẾU TẠM TÍNH" : "HÓA ĐƠN THANH TOÁN",
            ["MaDon"] = don.SoDon,
            ["SoThuTu"] = don.SoThuTu,
            // Trong chuỗi định dạng, "/" và ":" đổi theo ngôn ngữ của Windows nếu không có dấu nháy.
            ["NgayIn"] = lucIn.ToString("dd'/'MM'/'yyyy"),
            ["GioIn"] = lucIn.ToString("HH':'mm':'ss"),
            ["LoaiDon"] = don.LoaiDon.TenHienThi(),
            ["ThuNgan"] = don.ThanhToan?.TenNguoiThu ?? don.TenNguoiLap,
            ["Ban"] = giaoHang ? null : don.BanHoacDiaChi,
            ["TenKhach"] = don.TenKhach,
            ["SdtKhach"] = don.SoDienThoai,
            ["DiaChiGiao"] = giaoHang ? don.BanHoacDiaChi : null,
            ["GhiChu"] = TaoGhiChu(don),
            ["TongSL"] = (don.Combo.Sum(c => c.SoLuong) + don.Mon.Sum(m => m.SoLuong)).ToString(),
            ["TamTinh"] = TienTe.So(don.TamTinh),
            ["MaGiamGia"] = coGiam ? don.MaGiam!.MaCode : null,
            ["TienGiam"] = coGiam ? TienTe.So(don.TienGiam) : null,
            ["TienTruocThue"] = TienTe.So(don.TongTien - don.TienVat),
            ["TyLeVAT"] = TienTe.PhanTram(don.TyLeVat),
            ["TienVAT"] = TienTe.So(don.TienVat),
            ["HinhThuc"] = thu?.HinhThuc.TenHienThi().ToUpperInvariant() ?? "TỔNG TIỀN",
            ["CanThu"] = TienTe.So(canThu),
            ["TienBangChu"] = TienTe.BangChu(canThu),
            ["TongTien"] = coLamTron ? TienTe.So(don.TongTien) : null,
            ["TienLamTron"] = coLamTron ? (thu!.TienLamTron > 0 ? "+" : "-") + TienTe.So(Math.Abs(thu.TienLamTron)) : null,
            ["TienKhachDua"] = tienMat is null ? null : TienTe.So(tienMat.TienKhachDua),
            ["TienThua"] = tienMat is null ? null : TienTe.So(tienMat.TienThua),
            ["GhiChuCuoi"] = quan.GhiChuCuoi?.Trim()
        };
    }
}
