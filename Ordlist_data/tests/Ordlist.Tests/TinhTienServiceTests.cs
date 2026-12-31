using Ordlist.Business;
using Ordlist.Business.Services;
using Ordlist.Core.BanHang;
using Ordlist.Core.Enums;

namespace Ordlist.Tests;

public class TinhTienServiceTests
{
    private static DonHang TaoDon(LoaiDon loai, decimal tamTinh, MaGiam? ma = null, decimal vat = 8, params DongPhuPhi[] phi)
    {
        var don = new DonHang
        {
            LoaiDon = loai, TyLeVat = vat, MaGiam = ma, PhuPhi = [.. phi],
            Mon = [new DongMon { TenMonAn = "Món", DonViTinh = "Phần", DonGia = tamTinh }]
        };
        TinhTienService.Tinh(don);
        return don;
    }

    private static MaGiam Ma(CachTinh cach, decimal giaTri, decimal? toiDa = null, bool ship = false) => new(1, "MA", "Mã", ship, cach, giaTri, toiDa);
    private static DongPhuPhi Phi(decimal giaTri, NhomPhi nhom = NhomPhi.Khac, CachTinh cach = CachTinh.SoTien) =>
        new() { Ten = "Phí", Nhom = nhom, Cach = cach, GiaTri = giaTri };

    [Fact]
    public void DonMauTrongScript_RaDungSoTien()
    {
        // Đơn 20261216-001: 280.000 món, FREESHIP 15.000, phí 15.000 + 5.000, VAT 8%.
        var don = TaoDon(LoaiDon.GiaoHang, 280_000, Ma(CachTinh.SoTien, 15_000, ship: true), 8, Phi(15_000, NhomPhi.GiaoHang), Phi(5_000));
        Assert.Equal((15_000m, 20_000m, 22_800m, 307_800m), (don.TienGiam, don.TongPhuPhi, don.TienVat, don.TongTien));
    }

    [Theory]
    [InlineData(200_000, 10, 50_000, 20_000)]   // chưa chạm trần
    [InlineData(900_000, 10, 50_000, 50_000)]   // chạm trần
    [InlineData(100_005, 10, null, 10_001)]     // 10.000,5 làm tròn lên
    public void GiamPhanTram_CoTran(int tamTinh, int phanTram, int? toiDa, int mongDoi) =>
        Assert.Equal(mongDoi, TaoDon(LoaiDon.TaiCho, tamTinh, Ma(CachTinh.PhanTram, phanTram, toiDa)).TienGiam);

    [Fact]
    public void GiamSoTien_KhongVuotTienMon()
    {
        var don = TaoDon(LoaiDon.TaiCho, 15_000, Ma(CachTinh.SoTien, 20_000));
        Assert.Equal((15_000m, 0m), (don.TienGiam, don.TongTien));
    }

    [Fact]
    public void GiamGiaoHang_ChiTruVaoPhiGiaoHang()
    {
        var ma = Ma(CachTinh.PhanTram, 50, 15_000, ship: true);
        Assert.Equal(12_500, TaoDon(LoaiDon.GiaoHang, 100_000, ma, 8, Phi(25_000, NhomPhi.GiaoHang), Phi(5_000)).TienGiam);
        Assert.Equal(0, TaoDon(LoaiDon.GiaoHang, 100_000, ma, 8, Phi(5_000)).TienGiam);
    }

    [Fact]
    public void PhuPhi_TheoLoaiDon()
    {
        DongPhuPhi[] phi =
        [
            new() { Ten = "Giao hàng", GiaTri = 15_000, Nhom = NhomPhi.GiaoHang, ApDung = LoaiDonApDung.GiaoHang },
            new() { Ten = "Hộp", GiaTri = 5_000, ApDung = LoaiDonApDung.MangDi | LoaiDonApDung.GiaoHang },
            new() { Ten = "Phòng lạnh", GiaTri = 5, Cach = CachTinh.PhanTram, ApDung = LoaiDonApDung.TaiCho },
            new() { Ten = "Tự nhập", GiaTri = 1_000 }
        ];
        Assert.Equal(6_000, TaoDon(LoaiDon.TaiCho, 100_000, null, 8, phi).TongPhuPhi);
        Assert.Equal(6_000, TaoDon(LoaiDon.MangDi, 100_000, null, 8, phi).TongPhuPhi);
        Assert.Equal(21_000, TaoDon(LoaiDon.GiaoHang, 100_000, null, 8, phi).TongPhuPhi);
    }

    [Theory]
    [InlineData(10_006, 8, 800)]      // 800,48
    [InlineData(10_007, 8, 801)]      // 800,56
    [InlineData(10_050, 5, 503)]      // 502,5 làm tròn lên
    [InlineData(10_000, 0, 0)]
    public void Vat_LamTronDenDong(int tamTinh, int vat, int mongDoi) =>
        Assert.Equal(mongDoi, TaoDon(LoaiDon.TaiCho, tamTinh, null, vat).TienVat);

    [Theory]
    [InlineData(275_400, HinhThucThanhToan.TienMat, 275_000)]
    [InlineData(5_940, HinhThucThanhToan.TienMat, 6_000)]
    [InlineData(5_500, HinhThucThanhToan.TienMat, 6_000)]
    [InlineData(4_500, HinhThucThanhToan.TienMat, 5_000)]
    [InlineData(5_499, HinhThucThanhToan.TienMat, 5_000)]
    [InlineData(275_000, HinhThucThanhToan.TienMat, 275_000)]
    [InlineData(307_800, HinhThucThanhToan.ChuyenKhoan, 307_800)]
    [InlineData(275_400, HinhThucThanhToan.The, 275_400)]
    public void ChiTienMatMoiLamTron(int tong, HinhThucThanhToan hinhThuc, int canThu) =>
        Assert.Equal(canThu, TinhTienService.TinhCanThu(tong, hinhThuc));

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    public void ChiaTienCombo_CongLaiDungBangGiaCombo(int soLuong)
    {
        var combo = new DongCombo { TenCombo = "C", DonGia = 100_000, SoLuong = soLuong, Mon = [Mon(45_000), Mon(30_000), Mon(25_001)] };
        var phan = combo.ChiaTien();
        Assert.Equal(combo.ThanhTien, phan.Sum());
        Assert.All(phan, p => Assert.True(p >= 0 && p == Math.Floor(p)));

        static DongMon Mon(decimal gia) => new() { TenMonAn = "M", DonViTinh = "P", DonGia = gia };
    }

    [Theory]
    [InlineData(0, "Không đồng./.")]
    [InlineData(5_400, "Năm ngàn bốn trăm đồng./.")]
    [InlineData(21_000, "Hai mươi mốt ngàn đồng./.")]
    [InlineData(225_000, "Hai trăm hai mươi lăm ngàn đồng./.")]
    [InlineData(307_800, "Ba trăm lẻ bảy ngàn tám trăm đồng./.")]
    [InlineData(1_005_000, "Một triệu không trăm lẻ năm ngàn đồng./.")]
    [InlineData(1_015_115, "Một triệu không trăm mười lăm ngàn một trăm mười lăm đồng./.")]
    [InlineData(2_000_000_000, "Hai tỷ đồng./.")]
    public void BangChu_DungNhuMauPhieu(long so, string chu) => Assert.Equal(chu, TienTe.BangChu(so));
}
