using Ordlist.Core.BanHang;
using Ordlist.Core.Enums;

namespace Ordlist.Business.Services;

/// <summary>
/// Công thức tính tiền của đơn:
/// Tổng = (Tạm tính - Tiền giảm + Phụ phí) + VAT, VAT làm tròn đến đồng.
/// </summary>
public static class TinhTienService
{
    /// <summary>Tính lại toàn bộ tiền và ghi vào đơn.</summary>
    public static void Tinh(DonHang don)
    {
        don.TamTinh = don.Mon.Sum(m => m.ThanhTien) + don.Combo.Sum(c => c.ThanhTien);

        foreach (var phi in don.PhuPhi)
            phi.ThanhTien = phi.Cach == CachTinh.PhanTram ? LamTron(don.TamTinh * phi.GiaTri / 100m) : LamTron(phi.GiaTri);
        don.TongPhuPhi = don.PhuPhiApDung.Sum(p => p.ThanhTien);

        don.TienGiam = TinhTienGiam(don);
        var truocThue = don.TamTinh - don.TienGiam + don.TongPhuPhi;
        don.TienVat = LamTron(truocThue * don.TyLeVat / 100m);
        don.TongTien = truocThue + don.TienVat;
    }

    /// <summary>Tiền mặt làm tròn đến 1.000 đ (dưới 500 xuống, từ 500 lên). Chuyển khoản và thẻ giữ đúng số lẻ.</summary>
    public static decimal TinhCanThu(decimal tongTien, HinhThucThanhToan hinhThuc) =>
        hinhThuc == HinhThucThanhToan.TienMat ? LamTron(tongTien / 1000m) * 1000m : tongTien;

    private static decimal TinhTienGiam(DonHang don)
    {
        if (don.MaGiam is not { } ma || !ma.DuTien(don.TamTinh))
            return 0;

        var goc = ma.ChiGiaoHang
            ? don.PhuPhiApDung.Where(p => p.Nhom == NhomPhi.GiaoHang).Sum(p => p.ThanhTien)
            : don.TamTinh;
        var giam = ma.Cach == CachTinh.PhanTram ? LamTron(goc * ma.GiaTri / 100m) : LamTron(ma.GiaTri);
        return Math.Min(Math.Min(giam, ma.GiamToiDa ?? giam), goc);
    }

    private static decimal LamTron(decimal soTien) => Math.Round(soTien, 0, MidpointRounding.AwayFromZero);
}
