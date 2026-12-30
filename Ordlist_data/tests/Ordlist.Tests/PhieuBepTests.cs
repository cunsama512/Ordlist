using Microsoft.Data.SqlClient;
using Ordlist.Business.Services;
using Ordlist.Core.BanHang;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.Data;
using Ordlist.Data.Repositories;

namespace Ordlist.Tests;

public class SoSanhBepTests
{
    private static DongBep D(int ma, int so, string? ghiChu = null) => new(ma, "Món " + ma, so, ghiChu);

    [Fact]
    public void LanDau_GuiHet() => Assert.Equal([D(1, 2), D(2, 1, "Ít cay")], SoSanhBep.TinhThayDoi([], [D(1, 2), D(2, 1, "Ít cay")]));

    [Fact]
    public void SuaDon_ChiConPhanThayDoi() =>
        Assert.Equal([D(1, 1), D(4, 1), D(2, -2)], SoSanhBep.TinhThayDoi([D(1, 1), D(2, 3), D(3, 1)], [D(1, 2), D(2, 1), D(3, 1), D(4, 1)]));

    [Fact]
    public void DoiTrangThaiMon_LaHuyMonCu_ThemMonMoi() =>
        Assert.Equal([D(1, 1, "Không đá"), D(1, -1, "Ướp đá")], SoSanhBep.TinhThayDoi([D(1, 1, "Ướp đá")], [D(1, 1, "Không đá")]));

    [Fact]
    public void KhongDoiGi_ThiTrong() => Assert.Empty(SoSanhBep.TinhThayDoi([D(1, 3, "Ít cay"), D(1, -1, "Ít cay")], [D(1, 2, "ít cay")]));

    [Fact]
    public void Combo_TinhTongPhan_VaKemLoiDanCuaCombo()
    {
        var don = new DonHang
        {
            Combo =
            [
                new DongCombo
                {
                    TenCombo = "Lẩu", SoLuong = 2, GhiChu = "Ít cay",
                    Mon = [new DongMon { MaMonAn = 1, TenMonAn = "Pepsi", DonViTinh = "Lon", SoLuong = 4, GhiChu = "Ướp đá" }]
                }
            ]
        };
        Assert.Equal([new DongBep(1, "Pepsi", 8, "Ướp đá, Ít cay")], SoSanhBep.LayMon(don));
    }
}

[Collection("SqlServer")]
public class PhieuBepSqlServerTests
{
    private const int ThuNgan = 2, PhucVu = 3;
    private static readonly string ChuoiKetNoi = Environment.GetEnvironmentVariable("ORDLIST_TEST_DB") ?? "";

    private readonly DonHangService _donHang;
    private readonly PhieuBepService _bep;

    public PhieuBepSqlServerTests()
    {
        var db = new DbHelper(ChuoiKetNoi);
        var nguoiDung = new NguoiDungRepository(db);
        _donHang = new DonHangService(new DonHangRepository(db), nguoiDung);
        _bep = new PhieuBepService(new PhieuBepRepository(db), nguoiDung);
        if (ChuoiKetNoi.Length > 0)
            Chay("UPDATE dbo.PhieuBep SET TrangThai = 2"); // Phiếu của test khác không được lẫn vào hàng chờ.
    }

    private static void Chay(string sql)
    {
        using var ketNoi = new SqlConnection(ChuoiKetNoi);
        ketNoi.Open();
        new SqlCommand(sql, ketNoi).ExecuteNonQuery();
    }

    private DonHang DonMoi()
    {
        var thucDon = _donHang.LayThucDon();
        var don = new DonHang { TyLeVat = thucDon.Quan.TyLeVat, BanHoacDiaChi = "5" };
        var mon = thucDon.Mon.Where(m => m.ConHang).Take(2).ToList();
        DonHangService.ThemMon(don, mon[0], "Ít cay");
        DonHangService.ThemMon(don, mon[1], soLuong: 3);
        TinhTienService.Tinh(don);
        return don;
    }

    private TrangThaiInBep TinhTrang(DonHang don) =>
        _donHang.Tim(new BoLocDon(DateTime.Today.AddDays(-1), DateTime.Today.AddDays(1), TuKhoa: don.SoDon), ThuNgan).Single().PhieuBep;

    [CanSqlServerFact]
    public void GuiBep_SuaDon_ThanhToan_HuyDon_BepNhanDungPhanThayDoi()
    {
        var don = _donHang.LuuNhap(DonMoi(), PhucVu);
        Assert.False(don.DaGuiBep);
        Assert.Null(_bep.NhanPhieuCho("QUAY"));

        don = _donHang.GuiBep(don, PhucVu);
        Assert.True(don.DaGuiBep);
        Assert.Equal(TrangThaiInBep.ChoIn, TinhTrang(don));
        var phieu = _bep.NhanPhieuCho("QUAY")!;
        Assert.Equal((don.SoDon, 1, "5", false), (phieu.SoDon, phieu.LanGui, phieu.Ban, phieu.LaHuyDon));
        Assert.Equal([1, 3], phieu.Dong.Select(d => d.SoLuong));
        _bep.BaoDaIn(phieu.MaPhieuBep);
        Assert.Equal(TrangThaiInBep.DaIn, TinhTrang(don));

        (don.Mon[0].SoLuong, don.Mon[1].SoLuong) = (2, 1);
        TinhTienService.Tinh(don);
        don = _donHang.LuuNhap(don, PhucVu); // Lưu thường nhưng bếp vẫn phải biết.
        phieu = _bep.NhanPhieuCho("QUAY")!;
        Assert.Equal([1, -2], phieu.Dong.Select(d => d.SoLuong));
        _bep.BaoDaIn(phieu.MaPhieuBep);

        don = _donHang.ThanhToan(don, HinhThucThanhToan.The, 0, ThuNgan);
        Assert.Null(_bep.NhanPhieuCho("QUAY")); // Không đổi món thì không in thêm.

        _donHang.Huy(don, "Khách về", ThuNgan, HinhThucThanhToan.TienMat);
        phieu = _bep.NhanPhieuCho("QUAY")!;
        Assert.True(phieu.LaHuyDon);
        Assert.Equal([-2, -1], phieu.Dong.Select(d => d.SoLuong));
    }

    [CanSqlServerFact]
    public void DonLapVaThuTienNgayOQuay_CungGuiBep()
    {
        var don = _donHang.ThanhToan(DonMoi(), HinhThucThanhToan.The, 0, ThuNgan);
        Assert.Equal(don.SoDon, _bep.NhanPhieuCho("QUAY")!.SoDon);
    }

    [CanSqlServerFact]
    public void NhieuMayQuay_MoiPhieuChiMotMayNhan()
    {
        for (var i = 0; i < 12; i++)
            _donHang.GuiBep(DonMoi(), PhucVu);
        var daNhan = Enumerable.Range(0, 24).AsParallel().WithDegreeOfParallelism(6).Select(i => _bep.NhanPhieuCho("MAY" + i))
            .Where(p => p is not null).Select(p => p!.MaPhieuBep).ToList();
        while (_bep.NhanPhieuCho("CUOI") is { } sot)
            daNhan.Add(sot.MaPhieuBep);
        Assert.Equal(12, daNhan.Count);
        Assert.Equal(12, daNhan.Distinct().Count());
    }

    [CanSqlServerFact]
    public void LoiIn_VeLaiHangCho_MayTatGiuaChung_KhongTuInLai()
    {
        var don = _donHang.GuiBep(DonMoi(), PhucVu);
        var phieu = _bep.NhanPhieuCho("QUAY")!;
        Assert.Throws<LoiNghiepVuException>(() => _bep.NhanDeInLai(phieu.MaPhieuBep, "MAY2", ThuNgan));
        _bep.BaoLoi(phieu.MaPhieuBep, "Hết giấy");
        Assert.Equal(TrangThaiInBep.LoiIn, TinhTrang(don));
        Assert.Equal("Hết giấy", _bep.DanhSach().First(p => p.MaPhieuBep == phieu.MaPhieuBep).LoiIn);

        Assert.Equal(phieu.MaPhieuBep, _bep.NhanPhieuCho("QUAY")!.MaPhieuBep);
        Chay($"UPDATE dbo.PhieuBep SET NgayNhan = DATEADD(MINUTE, -5, GETDATE()) WHERE MaPhieuBep = {phieu.MaPhieuBep}");
        Assert.Null(_bep.NhanPhieuCho("QUAY"));
        Assert.Equal(TrangThaiInBep.KhongRo, TinhTrang(don));
        Assert.Throws<KhongDuQuyenException>(() => _bep.NhanDeInLai(phieu.MaPhieuBep, "QUAY", PhucVu));
        _bep.NhanDeInLai(phieu.MaPhieuBep, "QUAY", ThuNgan);
        _bep.BaoDaIn(phieu.MaPhieuBep);
        Assert.Equal(TrangThaiInBep.DaIn, TinhTrang(don));
    }

    [CanSqlServerFact]
    public void HuyBanXemCu_SauKhiDonVuaGuiBep_BiTuChoi()
    {
        var cu = _donHang.LuuNhap(DonMoi(), PhucVu);
        _donHang.GuiBep(_donHang.MoNhap(cu.MaDonHang, ThuNgan).Don, ThuNgan);
        Assert.Throws<LoiNghiepVuException>(() => _donHang.Huy(cu, "", PhucVu));
    }
}
