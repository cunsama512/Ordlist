using Ordlist.Business.Security;
using Ordlist.Business.Services;
using Ordlist.Core.Entities;

namespace Ordlist.Tests;

public class KhoaManHinhTests
{
    private readonly KhoNguoiDungGia _kho = new();
    private readonly NguoiDung _dangDung;
    private readonly AuthService _service;

    public KhoaManHinhTests()
    {
        _dangDung = Them("thungan", "matkhau1");
        Them("admin", "matkhau2");
        _service = new AuthService(_kho);
    }

    private NguoiDung Them(string ten, string matKhau)
    {
        var (hash, salt) = MatKhauHasher.TaoHash(matKhau);
        var nguoiDung = new NguoiDung { TenDangNhap = ten, MatKhauHash = hash, MatKhauSalt = salt };
        _kho.Them(nguoiDung, 1);
        return nguoiDung;
    }

    [Fact]
    public void MoKhoa_ChiNhanMatKhauCuaNguoiDangDung()
    {
        Assert.True(_service.MoKhoa(_dangDung, "matkhau1").ThanhCong);
        Assert.Equal("Mật khẩu không đúng.", _service.MoKhoa(_dangDung, "matkhau2").ThongBao);
    }

    [Fact]
    public void MoKhoa_TaiKhoanVuaBiKhoa_KhongMoDuoc()
    {
        _kho.DatTrangThai(_dangDung.MaNguoiDung, false, 1);
        Assert.Equal(AuthService.TaiKhoanBiKhoa, _service.MoKhoa(_dangDung, "matkhau1").ThongBao);
    }

    [Fact]
    public void MoKhoa_TenDangNhapDaThuocNguoiKhac_KhongMoDuoc()
    {
        var nguoiCu = new NguoiDung { MaNguoiDung = 99, TenDangNhap = "thungan" };
        Assert.False(_service.MoKhoa(nguoiCu, "matkhau1").ThanhCong);
    }

    [Fact]
    public void DongHo_ThaoTacTruocHan_TinhLaiTuDau()
    {
        long bayGio = 0;
        var dongHo = new DongHoKhongDung(TimeSpan.FromMinutes(15), () => bayGio);
        bayGio = 14 * 60_000;
        dongHo.GhiNhanThaoTac();
        bayGio = 28 * 60_000;
        Assert.False(dongHo.DaQuaHan);
        bayGio = 29 * 60_000;
        Assert.True(dongHo.DaQuaHan);
    }

    [Fact]
    public void DongHo_ThaoTacSauHan_VanPhaiKhoa()
    {
        long bayGio = 0;
        var dongHo = new DongHoKhongDung(TimeSpan.FromMinutes(15), () => bayGio);
        bayGio = 60 * 60_000; // Máy ngủ một tiếng rồi có người nhích chuột.
        dongHo.GhiNhanThaoTac();
        Assert.True(dongHo.DaQuaHan);
        dongHo.BatDauLai();
        Assert.False(dongHo.DaQuaHan);
    }
}
