using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.Data;
using Ordlist.Data.Repositories;

namespace Ordlist.Tests;

[Collection("SqlServer")]
public class ThayDoiTests : IClassFixture<CsdlTam>
{
    private const int ChuQuan = 1, PhucVu = 3;
    private readonly CsdlTam _csdl;
    private readonly ThayDoiRepository _thayDoi;
    private readonly ThucDonRepository _thucDon;

    public ThayDoiTests(CsdlTam csdl)
    {
        _csdl = csdl;
        _thayDoi = new ThayDoiRepository(csdl.Db);
        _thucDon = new ThucDonRepository(csdl.Db);
        if (csdl.Db.ConnectionString.Length > 0)
            new KhoiTaoCsdl(csdl.Db.ConnectionString).ChuanBi(BanCaiDat.NhaHang);
    }

    private int So() => _thayDoi.Hoi(ChuQuan, null).So;

    /// <returns>Số phiên bản tăng bao nhiêu, và các câu được báo.</returns>
    private (int Tang, string[] Cau) Sau(Action doi)
    {
        var truoc = So();
        doi();
        var tin = _thayDoi.Hoi(ChuQuan, truoc);
        return (tin.So - truoc, tin.Moi.Select(t => t.NoiDung).ToArray());
    }

    [CanSqlServerFact]
    public void ConHet_BaoMotLan_BamLaiCungGiaTriThiKhongBao()
    {
        var mon = _thucDon.LayMon().First(m => m.ConHang && m.TrangThai);
        var (tang, cau) = Sau(() => _thucDon.DatConHang(mon.MaMonAn, false, PhucVu));
        Assert.Equal((1, $"{mon.TenMonAn} đã hết"), (tang, Assert.Single(cau)));
        Assert.Equal(0, Sau(() => _thucDon.DatConHang(mon.MaMonAn, false, PhucVu)).Tang);
        Assert.Equal([$"{mon.TenMonAn} đã có lại"], Sau(() => _thucDon.DatConHang(mon.MaMonAn, true, PhucVu)).Cau);
    }

    [CanSqlServerFact]
    public void SuaMon_DoiGiaThiBao_DoiTenThiChiTaiLai_BiTuChoiThiKhongTang()
    {
        var mon = _thucDon.LayMon().First(m => m.TrangThai);
        var cu = _thucDon.LayMon().First(m => m.MaMonAn == mon.MaMonAn);
        mon.DonGia += 1_000;
        Assert.Contains("đổi giá thành", Assert.Single(Sau(() => _thucDon.LuuMon(mon, false, ChuQuan)).Cau));
        Assert.Equal(0, Sau(() => Assert.Throws<XungDotDuLieuException>(() => _thucDon.LuuMon(cu, false, ChuQuan))).Tang);

        mon = _thucDon.LayMon().First(m => m.MaMonAn == mon.MaMonAn);
        mon.DonViTinh = "Khay";
        var (tang, cau) = Sau(() => _thucDon.LuuMon(mon, false, ChuQuan));
        Assert.Equal((1, 0), (tang, cau.Length));
    }

    [CanSqlServerFact]
    public void MaGiam_ThemVaTat()
    {
        var kho = new KhuyenMaiRepository(_csdl.Db);
        var ma = new GiamGia { MaCode = "THU18", TenGiamGia = "Thử", GiaTri = 10, TrangThai = true };
        Assert.Equal(["Mã giảm giá mới: THU18, Thử"], Sau(() => Assert.Equal(KetQuaGhi.ThanhCong, kho.ThemGiamGia(ma, ChuQuan))).Cau);
        Assert.Equal(0, Sau(() => Assert.Equal(KetQuaGhi.BiTrung, kho.ThemGiamGia(ma, ChuQuan))).Tang);
        var daLuu = kho.LayGiamGia().Single(m => m.MaCode == "THU18");
        daLuu.TrangThai = false;
        Assert.Equal(["Mã THU18 đã tắt"], Sau(() => kho.SuaGiamGia(daLuu, ChuQuan)).Cau);
    }

    [CanSqlServerFact]
    public void KhoaTaiKhoan_ChiNguoiDoThayBiKhoa_KhongTangSo()
    {
        var nguoi = new NguoiDungRepository(_csdl.Db);
        Assert.Equal((0, 0), Sau(() => nguoi.DatTrangThai(PhucVu, false, ChuQuan)) is var (tang, cau) ? (tang, cau.Length) : default);
        Assert.False(_thayDoi.Hoi(PhucVu, null).TaiKhoanHoatDong);
        Assert.True(_thayDoi.Hoi(ChuQuan, null).TaiKhoanHoatDong);
        nguoi.DatTrangThai(PhucVu, true, ChuQuan);
        Assert.True(_thayDoi.Hoi(PhucVu, null).TaiKhoanHoatDong);
    }

    [CanSqlServerFact]
    public async Task NhieuMayGhiCungLuc_KhongTrungSo_KhongSot()
    {
        var mon = _thucDon.LayMon().Where(m => m.ConHang).Take(8).ToList();
        var truoc = So();
        await Task.WhenAll(mon.Select(m => Task.Run(() => _thucDon.DatConHang(m.MaMonAn, false, PhucVu))));
        var tin = _thayDoi.Hoi(ChuQuan, truoc);
        Assert.Equal((mon.Count, mon.Count), (tin.So - truoc, tin.Moi.Count));
        foreach (var m in mon)
            _thucDon.DatConHang(m.MaMonAn, true, PhucVu);
    }
}
