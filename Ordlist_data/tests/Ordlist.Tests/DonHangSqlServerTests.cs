using Microsoft.Data.SqlClient;
using Ordlist.Business.Services;
using Ordlist.Core.BanHang;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.Data;
using Ordlist.Data.Repositories;

namespace Ordlist.Tests;

[Collection("SqlServer")]
public class DonHangSqlServerTests
{
    private const int ChuQuan = 1, ThuNgan = 2, PhucVu = 3;
    private static readonly string ChuoiKetNoi = Environment.GetEnvironmentVariable("ORDLIST_TEST_DB") ?? "";

    private readonly DonHangRepository _kho = new(new DbHelper(ChuoiKetNoi));
    private readonly DonHangService _service;

    public DonHangSqlServerTests()
    {
        _service = new DonHangService(_kho, new NguoiDungRepository(new DbHelper(ChuoiKetNoi)));
        // Thu ngân phải có ca đang mở mới thu được tiền. Đã có ca thì lệnh này không làm gì.
        if (ChuoiKetNoi.Length > 0)
            new CaLamRepository(new DbHelper(ChuoiKetNoi)).MoCa(ThuNgan, 0);
    }

    private DonHang DonMoi()
    {
        var thucDon = _service.LayThucDon();
        var don = new DonHang { TyLeVat = thucDon.Quan.TyLeVat };
        DonHangService.ThemMon(don, thucDon.Mon.First(m => m.ConHang), "Ít cay", 2);
        DonHangService.ThemCombo(don, thucDon.Combo.First(c => c.ConHang));
        TinhTienService.Tinh(don);
        return don;
    }

    private static T Hoi<T>(string sql)
    {
        using var connection = new SqlConnection(ChuoiKetNoi);
        connection.Open();
        return (T)new SqlCommand(sql, connection).ExecuteScalar();
    }

    [CanSqlServerFact]
    public void DonGiaoHang_LuuVaDocLaiDayDu()
    {
        var thucDon = _service.LayThucDon();
        var don = DonMoi();
        (don.LoaiDon, don.SoDienThoai, don.TenKhach, don.BanHoacDiaChi) = (LoaiDon.GiaoHang, "0987 000 111", "Khách Mới", "1 Lê Lợi");
        don.PhuPhi.Add(DonHangService.TaoPhuPhi(thucDon.PhuPhi.First(p => p.Nhom == NhomPhi.GiaoHang)));
        don.PhuPhi.Add(new DongPhuPhi { Ten = "Gửi xe", GiaTri = 3_000 });
        don.MaGiam = thucDon.MaGiam.First(m => m.MaCode == "GIAM10");
        TinhTienService.Tinh(don);

        var luu = _service.ThanhToan(don, HinhThucThanhToan.TienMat, don.TongTien + 1_000, ThuNgan);
        Assert.Matches(@"^\d{8}-\d{3}$", luu.SoDon);
        Assert.Equal(TrangThaiDon.DaThanhToan, luu.TrangThai);
        Assert.Equal((don.TongTien, don.TienGiam, don.TongPhuPhi), (luu.TongTien, luu.TienGiam, luu.TongPhuPhi));
        var thu = luu.ThanhToan!.Thu;
        Assert.Equal(TinhTienService.TinhCanThu(don.TongTien, HinhThucThanhToan.TienMat), thu.CanThu);
        Assert.Equal((luu.TongTien, don.TongTien + 1_000), (thu.CanThu - thu.TienLamTron, thu.CanThu + thu.TienThua));
        Assert.NotNull(luu.ThanhToan.TenNguoiThu);
        Assert.Equal(["Gửi xe"], luu.PhuPhi.Where(p => p.MaPhuPhi is null).Select(p => p.Ten));
        Assert.Equal("Ít cay", Assert.Single(luu.Mon).GhiChu);
        Assert.Equal(don.Combo[0].Mon.Count, Assert.Single(luu.Combo).Mon.Count);
        Assert.Equal(luu.TamTinh, Hoi<decimal>($"SELECT SUM(ThanhTien) FROM dbo.ChiTietDonHang WHERE MaDonHang = {luu.MaDonHang}"));
        Assert.Equal("Khách Mới", _service.TimKhach("0987000111")?.HoTen);
        Assert.Contains(_service.Tim(new BoLocDon(DateTime.Today.AddDays(-1), DateTime.Today.AddDays(1), TuKhoa: "khach moi"), ThuNgan),
            d => d.MaDonHang == luu.MaDonHang);
    }

    private DonHang DonGiaoHang()
    {
        var don = DonMoi();
        (don.LoaiDon, don.SoDienThoai, don.TenKhach, don.BanHoacDiaChi) = (LoaiDon.GiaoHang, "0987000222", "Khách Giao", "2 Lê Lợi");
        return don;
    }

    private IReadOnlyList<int> LocGiao(TrangThaiGiao giao) =>
        _service.Tim(new BoLocDon(DateTime.Today.AddDays(-1), DateTime.Today.AddDays(1), Giao: giao), ThuNgan).Select(d => d.MaDonHang).ToList();

    [CanSqlServerFact]
    public void DonDangGiao_ThuTienKhiGiaoXong_TienVaoCaDangMoCuaNguoiThu()
    {
        var caLam = new CaLamRepository(new DbHelper(ChuoiKetNoi));
        var don = _service.GiaoDi(_service.GuiBep(DonGiaoHang(), PhucVu), ChuQuan);
        Assert.NotNull(don.NgayDiGiao);
        Assert.Contains(don.MaDonHang, LocGiao(TrangThaiGiao.DangGiao));
        var nhac = caLam.LayDonChuaThu(1000);
        Assert.True(nhac.SoDangGiao >= 1);
        Assert.True(nhac.DanhSach.Single(d => d.SoDon == don.SoDon).DangGiao);

        var truoc = caLam.LayCaCuaNguoi(ThuNgan, 1)[0].TienDuKien;
        var daThu = _service.ThanhToan(don, HinhThucThanhToan.TienMat, don.TongTien + 1_000, ThuNgan);
        Assert.Equal((TrangThaiDon.DaThanhToan, TrangThaiGiao.DaGiao, don.TongTien), (daThu.TrangThai, daThu.TrangThaiGiao, daThu.TongTien));
        Assert.NotNull(daThu.NgayGiao);
        Assert.Equal(truoc + daThu.ThanhToan!.Thu.CanThu, caLam.LayCaCuaNguoi(ThuNgan, 1)[0].TienDuKien);
        // Máy khác còn giữ bản cũ thì không thu được lần hai.
        Assert.Throws<DonDaDoiException>(() => _service.ThanhToan(don, HinhThucThanhToan.The, 0, ChuQuan));
        Assert.Equal(1, Hoi<int>($"SELECT COUNT(*) FROM dbo.ThanhToan WHERE MaDonHang = {don.MaDonHang}"));
        Assert.Contains(don.MaDonHang, LocGiao(TrangThaiGiao.DaGiao));
    }

    [CanSqlServerFact]
    public void DonDaThuTruoc_DiGiaoRoiDaGiao_KhongThuThem()
    {
        var don = _service.ThanhToan(DonGiaoHang(), HinhThucThanhToan.ChuyenKhoan, 0, ThuNgan);
        Assert.Contains(don.MaDonHang, LocGiao(TrangThaiGiao.ChoGiao));
        don = _service.GiaoDi(don, ThuNgan);
        Assert.Throws<LoiNghiepVuException>(() => _service.ThanhToan(don, HinhThucThanhToan.The, 0, ThuNgan));
        don = _service.DaGiao(don, ThuNgan);
        Assert.Equal((TrangThaiGiao.DaGiao, TrangThaiDon.DaThanhToan), (don.TrangThaiGiao, don.TrangThai));
        Assert.Equal(1, Hoi<int>($"SELECT COUNT(*) FROM dbo.ThanhToan WHERE MaDonHang = {don.MaDonHang}"));
    }

    [CanSqlServerFact]
    public void DonDangGiao_KhongSuaDuoc_GiaoKhongDuocThiSuaLaiDuoc_CoNhatKy()
    {
        var nhap = _service.GuiBep(DonGiaoHang(), PhucVu);
        var mayKhac = _service.MoNhap(nhap.MaDonHang, PhucVu).Don;
        var don = _service.GiaoDi(nhap, ThuNgan);
        Assert.Throws<DonDaDoiException>(() => _service.GuiBep(mayKhac, PhucVu));
        Assert.Throws<DonDaDoiException>(() => _service.GiaoDi(nhap, ThuNgan));
        Assert.Null(_kho.Luu(don, ThuNgan, null, false)); // Đúng phiên bản cũng không ghi đè lên đơn đang giao.

        don = _service.GiaoKhongDuoc(don, "Khách không nghe máy", ThuNgan);
        Assert.Null(don.NgayDiGiao);
        Assert.Equal(1, Hoi<int>($"SELECT COUNT(*) FROM dbo.NhatKy WHERE Loai = 'GiaoKhongDuoc' AND DoiTuong = N'Đơn {don.SoDon}' AND LyDo = N'Khách không nghe máy'"));
        _service.GuiBep(_service.MoNhap(don.MaDonHang, ThuNgan).Don, ThuNgan);
    }

    [CanSqlServerFact]
    public void HuyDonDangGiao_KhongBaoBep_VaRaKhoiDanhSachDangGiao()
    {
        string DemPhieu(int ma) => $"SELECT COUNT(*) FROM dbo.PhieuBep WHERE MaDonHang = {ma} AND LaHuyDon = 1";
        var don = _service.GiaoDi(_service.GuiBep(DonGiaoHang(), PhucVu), ThuNgan);
        _service.Huy(don, "Khách không nhận", ThuNgan);
        Assert.Equal(0, Hoi<int>(DemPhieu(don.MaDonHang)));
        Assert.DoesNotContain(don.MaDonHang, LocGiao(TrangThaiGiao.DangGiao));

        var chuaDi = _service.GuiBep(DonGiaoHang(), PhucVu);
        _service.Huy(chuaDi, "Khách đổi ý", ThuNgan);
        Assert.Equal(1, Hoi<int>(DemPhieu(chuaDi.MaDonHang)));
    }

    [CanSqlServerFact]
    public void DonTaiQuan_CoPhuPhi_DoiLoaiDonApDungThiDonDaLuuGiuNguyen()
    {
        var phi = _service.LayThucDon().PhuPhi.First(p => p.ApDung == LoaiDonApDung.TaiCho);
        var don = DonMoi();
        don.LoaiDon = LoaiDon.TaiCho;
        don.PhuPhi.Add(DonHangService.TaoPhuPhi(phi));
        TinhTienService.Tinh(don);
        Assert.True(don.TongPhuPhi > 0);
        var luu = _service.LuuNhap(don, ThuNgan);
        try
        {
            Hoi<int>($"UPDATE dbo.PhuPhi SET ApDungTaiCho = 0, ApDungMangDi = 1 WHERE MaPhuPhi = {phi.MaPhuPhi}; SELECT 1");
            var (moLai, thayDoi) = _service.MoNhap(luu.MaDonHang, ThuNgan);
            Assert.Empty(thayDoi);
            Assert.Equal((don.TongPhuPhi, don.TongTien), (moLai.TongPhuPhi, moLai.TongTien));
        }
        finally
        {
            Hoi<int>($"UPDATE dbo.PhuPhi SET ApDungTaiCho = 1, ApDungMangDi = 0 WHERE MaPhuPhi = {phi.MaPhuPhi}; SELECT 1");
        }
    }

    [CanSqlServerFact]
    public void HaiThuNgan_CungThanhToanMotDonNhap_ChiMotNguoiDuoc()
    {
        var ma = _service.LuuNhap(DonMoi(), PhucVu).MaDonHang;
        var haiMay = new[] { _service.MoNhap(ma, ThuNgan).Don, _service.MoNhap(ma, ChuQuan).Don };
        var ketQua = haiMay.AsParallel().WithDegreeOfParallelism(2).Select(don =>
        {
            try { _service.ThanhToan(don, HinhThucThanhToan.The, 0, ThuNgan); return true; }
            catch (LoiNghiepVuException) { return false; }
        }).ToList();
        Assert.Single(ketQua, thanhCong => thanhCong);
        Assert.Equal(1, Hoi<int>($"SELECT COUNT(*) FROM dbo.ThanhToan WHERE MaDonHang = {ma}"));
    }

    [CanSqlServerFact]
    public void NhieuMayLuuCungLuc_SoDonKhongTrung()
    {
        var don = Enumerable.Range(0, 24).Select(_ => DonMoi()).ToList();
        var so = don.AsParallel().WithDegreeOfParallelism(8).Select(d => _service.LuuNhap(d, PhucVu).SoDon).ToList();
        Assert.Equal(24, so.Distinct().Count());
    }

    [CanSqlServerFact]
    public void LuuLaiDonMoi_SauKhiMatMang_KhongTaoDonThuHai()
    {
        var don = DonMoi();
        Assert.NotNull(_kho.Luu(don, ThuNgan, null, false));
        var truoc = Hoi<int>("SELECT COUNT(*) FROM dbo.DonHang");
        Assert.Throws<LoiNghiepVuException>(() => _service.ThanhToan(don, HinhThucThanhToan.The, 0, ThuNgan));
        Assert.Equal(truoc, Hoi<int>("SELECT COUNT(*) FROM dbo.DonHang"));
    }

    [CanSqlServerFact]
    public void SuaDonNhap_MayMoTruocDoKhongGhiDeDuoc()
    {
        var ma = _service.LuuNhap(DonMoi(), PhucVu).MaDonHang;
        var mayA = _service.MoNhap(ma, PhucVu).Don;
        var mayB = _service.MoNhap(ma, ThuNgan).Don;
        mayA.Mon[0].SoLuong = 5;
        TinhTienService.Tinh(mayA);
        _service.LuuNhap(mayA, PhucVu);
        Assert.Throws<DonDaDoiException>(() => _service.LuuNhap(mayB, ThuNgan));
        var doc = _service.Xem(ma, ThuNgan);
        Assert.Equal(5, doc.Mon[0].SoLuong);
        Assert.Single(doc.Combo);
    }

    [CanSqlServerFact]
    public void LoiGiuaChung_KhongDeLaiDonDoDang()
    {
        var don = DonMoi();
        don.Mon.Add(new DongMon { MaMonAn = -1, TenMonAn = "Không có", DonViTinh = "x" });
        var truoc = Hoi<int>("SELECT COUNT(*) FROM dbo.DonHang");
        Assert.Throws<LoiCsdlException>(() => _kho.Luu(don, ThuNgan, null, false));
        Assert.Equal(truoc, Hoi<int>("SELECT COUNT(*) FROM dbo.DonHang"));
    }

    [CanSqlServerFact]
    public void HaiNguoiCungSuaDonNhap_NguoiLuuSauBiBao_KhongGhiDe()
    {
        var ma = _service.LuuNhap(DonMoi(), PhucVu).MaDonHang;
        var (a, b) = (_service.MoNhap(ma, PhucVu).Don, _service.MoNhap(ma, ThuNgan).Don);
        DonHangService.ThemMon(a, _service.LayThucDon().Mon.Last(m => m.ConHang));
        TinhTienService.Tinh(a);
        a = _service.LuuNhap(a, PhucVu);
        b.Mon[0].SoLuong++;
        TinhTienService.Tinh(b);
        Assert.Throws<DonDaDoiException>(() => _service.LuuNhap(b, ThuNgan));
        Assert.Throws<DonDaDoiException>(() => _service.KiemTraTruocKhiThanhToan(b, ThuNgan));
        Assert.Throws<DonDaDoiException>(() => _service.ThanhToan(b, HinhThucThanhToan.The, 0, ThuNgan));
        var sau = _service.MoNhap(ma, ThuNgan).Don;
        Assert.Equal((a.TongTien, TrangThaiDon.Nhap), (sau.TongTien, sau.TrangThai));
        _service.KiemTraTruocKhiThanhToan(sau, ThuNgan);
    }

    [CanSqlServerFact]
    public void TimDon_GoKhongDau_RaTenCoChuD()
    {
        var don = DonMoi();
        don.TenKhach = "Đặng Thị Đào";
        var luu = _service.ThanhToan(don, HinhThucThanhToan.ChuyenKhoan, don.TongTien, ThuNgan);
        foreach (var tu in new[] { "dang thi dao", "ĐẶNG", "đào", "Dao" })
            Assert.Contains(_kho.Tim(new BoLocDon(DateTime.Today.AddDays(-1), DateTime.Today.AddDays(1), TuKhoa: tu), 1000), d => d.MaDonHang == luu.MaDonHang);
    }

    [CanSqlServerFact]
    public void DonNhapQuaNgay_VanHienODanhSachHomNay_DanhDauDonCu()
    {
        var (nhap, daThu) = (_service.LuuNhap(DonMoi(), PhucVu), _service.ThanhToan(DonMoi(), HinhThucThanhToan.The, 0, ThuNgan));
        Hoi<int>($"UPDATE dbo.DonHang SET NgayDat = DATEADD(DAY, -40, NgayDat) WHERE MaDonHang IN ({nhap.MaDonHang}, {daThu.MaDonHang}); SELECT 1");
        try
        {
            var homNay = _service.Tim(new BoLocDon(DateTime.Today, DateTime.Today), ThuNgan);
            Assert.True(homNay.Single(d => d.MaDonHang == nhap.MaDonHang).LaDonCu);
            Assert.True(homNay[0].LaDonCu);
            Assert.DoesNotContain(homNay, d => d.MaDonHang == daThu.MaDonHang);
            var homQua = DateTime.Today.AddDays(-1);
            Assert.DoesNotContain(_service.Tim(new BoLocDon(homQua, homQua), ThuNgan), d => d.MaDonHang == nhap.MaDonHang);
        }
        finally
        {
            Hoi<int>($"UPDATE dbo.DonHang SET NgayDat = DATEADD(DAY, 40, NgayDat) WHERE MaDonHang IN ({nhap.MaDonHang}, {daThu.MaDonHang}); SELECT 1");
        }
    }

    [CanSqlServerFact]
    public void HuyDon_GhiLyDoNguoiHuy_VaKhongHuyDuocLanHai()
    {
        var don = _service.ThanhToan(DonMoi(), HinhThucThanhToan.ChuyenKhoan, 0, ThuNgan);
        _service.Huy(don, "Khách trả món", ThuNgan, HinhThucThanhToan.TienMat);
        var sau = _service.Xem(don.MaDonHang, ThuNgan);
        Assert.Equal((TrangThaiDon.DaHuy, "Khách trả món"), (sau.TrangThai, sau.LyDoHuy));
        Assert.NotNull(sau.TenNguoiHuy);
        Assert.Equal(new KhoanHoan(HinhThucThanhToan.TienMat, TinhTienService.TinhCanThu(don.TongTien, HinhThucThanhToan.TienMat)), sau.Hoan);
        Assert.NotNull(sau.NgayHuy);
        Assert.Throws<LoiNghiepVuException>(() => _service.Huy(don, "Lần nữa", ChuQuan));
    }
}
