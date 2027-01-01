using Ordlist.Business.Services;
using Ordlist.Core.BanHang;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.Core.Interfaces;

namespace Ordlist.Tests;

public class DonHangServiceTests
{
    private const int ChuQuan = 1, ThuNgan = 2, PhucVu = 3;

    private sealed class KhoGia : IDonHangRepository
    {
        public TinDonMoi HoiDonMoi(int? sauMa) => throw new NotSupportedException();
        public List<MonBan> Mon = [new(1, "Pepsi", 1, "Lon", 15_000, true), new(2, "Phở", 1, "Tô", 50_000, true), new(3, "Salad", 1, "Đĩa", 40_000, false)];
        public decimal Vat = 8;
        public List<MaGiam> MaGiam = [];
        public List<KhoanPhi> PhuPhi = [];
        public decimal GiaCombo = 60_000;
        public Dictionary<int, DonHang> Don = [];
        public BoLocDon? BoLocCuoi;

        public ComboBan Combo => new(1, "Combo sáng", null, GiaCombo,
            Mon.Take(2).Select(m => new MonTrongCombo(m.MaMonAn, m.TenMonAn, m.DonViTinh, m.DonGia, 1, null, m.ConHang)).ToList());

        public ThucDonBanHang LayThucDon() => new([new NhomMon(1, "Nhóm")], [.. Mon], [Combo], [.. MaGiam], [.. PhuPhi], new QuanTrenPhieu("Quán", "", "", Vat));
        public IReadOnlyDictionary<int, byte[]> LayAnhMon() => new Dictionary<int, byte[]>();
        public byte[]? LayAnhQr() => null;
        public MauPhieu LayMauPhieu() => new(LayThucDon().Quan, null, null);
        public KhachQuen? TimKhach(string dienThoai) => dienThoai == "0911223344" ? new(1, "Minh Anh", "Thủ Đức") : null;
        public DonHang? LayTheoMa(int ma) => Don.GetValueOrDefault(ma);
        public List<DonTomTat> KetQuaTim = [];
        public IReadOnlyList<DonTomTat> Tim(BoLocDon boLoc, int toiDa) { BoLocCuoi = boLoc; return KetQuaTim; }

        public bool CanMoCa(int maNguoi) => false;

        public int? Luu(DonHang don, int maNguoi, KhoanThu? thu, bool guiBep)
        {
            if (don.MaDonHang == 0) don.MaDonHang = Don.Count + 1;
            if (thu is not null)
            {
                don.TrangThai = TrangThaiDon.DaThanhToan;
                don.ThanhToan = new(thu, DateTime.Now, null);
            }
            if (don.MaNguoiLap == 0) don.MaNguoiLap = maNguoi;
            don.DaGuiBep |= guiBep;
            Don[don.MaDonHang] = don;
            return don.MaDonHang;
        }

        public bool DoiTrangThaiGiao(DonHang don, TrangThaiGiao moi, int maNguoi, string? lyDo = null)
        {
            Don[don.MaDonHang].TrangThaiGiao = moi;
            return true;
        }

        public bool ThuTienGiao(DonHang don, int maNguoi, KhoanThu thu)
        {
            don = Don[don.MaDonHang];
            (don.TrangThai, don.TrangThaiGiao, don.ThanhToan) = (TrangThaiDon.DaThanhToan, TrangThaiGiao.DaGiao, new(thu, DateTime.Now, null));
            return true;
        }

        public KhoanHoan? HoanCuoi;

        public bool Huy(DonHang don, string lyDo, int maNguoi, KhoanHoan? hoan)
        {
            HoanCuoi = hoan;
            (Don[don.MaDonHang].TrangThai, Don[don.MaDonHang].LyDoHuy) = (TrangThaiDon.DaHuy, lyDo);
            return true;
        }
    }

    [Fact]
    public void ThucDon_DoiConHang_DoiCaMonTrongCombo()
    {
        var goc = new KhoGia().LayThucDon();
        var het = goc.DoiConHang(2, false);

        Assert.Equal([true, false, false], het.Mon.Select(m => m.ConHang));
        Assert.False(het.Combo[0].ConHang);
        Assert.True(goc.Combo[0].ConHang);
        var con = het.DoiConHang(2, true);
        Assert.True(con.Mon[1].ConHang && con.Combo[0].ConHang);
    }

    private readonly KhoGia _kho = new();
    private readonly DonHangService _service;

    public DonHangServiceTests()
    {
        _service = new DonHangService(_kho, new KhoNguoiDungGia
        {
            DanhSach =
            {
                new NguoiDung { MaNguoiDung = ChuQuan, VaiTro = VaiTro.ChuQuan },
                new NguoiDung { MaNguoiDung = ThuNgan, VaiTro = VaiTro.ThuNgan },
                new NguoiDung { MaNguoiDung = PhucVu, VaiTro = VaiTro.PhucVu }
            }
        });
    }

    [Theory]
    [InlineData("Bàn 5", "5")]
    [InlineData("ban 05", "5")]
    [InlineData("BÀN SỐ 5", "5")]
    [InlineData(" bàn-5. ", "5")]
    [InlineData("Ban5", "5")]
    [InlineData("B 05", "b5")]
    [InlineData("50", "50")]
    [InlineData("Ban công 2", "cong2")] // Khác với bàn 2.
    [InlineData("Bàn sofa 2", "sofa2")]
    [InlineData("  ", null)]
    [InlineData(null, null)]
    public void SoBan_GoKhacNhauVanLaMotBan(string? go, string? mongDoi) => Assert.Equal(mongDoi, Ordlist.Business.SoBan.ChuanHoa(go));

    private static DonTomTat Nhap(int ma, LoaiDon loai, string? ban, string? so = null, TrangThaiGiao giao = TrangThaiGiao.ChoGiao, int ngayTruoc = 0) =>
        new(ma, $"20270101-{ma:000}", DateTime.Now.AddDays(-ngayTruoc), loai, null, so, ban, 50_000, TrangThaiDon.Nhap, null, "Lan", TrangThaiInBep.ChuaGui, giao);

    [Fact]
    public void TimDonTrung_CungBanHoacCungDienThoai()
    {
        _kho.KetQuaTim = [Nhap(15, LoaiDon.TaiCho, "Bàn 5"), Nhap(16, LoaiDon.GiaoHang, "5", "0911223344")];
        var don = DonMoi();
        Assert.Null(_service.TimDonTrung(don, ThuNgan)); // Không ghi bàn.
        don.BanHoacDiaChi = "ban 5";
        Assert.Equal((15, true), (_service.TimDonTrung(don, ThuNgan)!.Don.MaDonHang, _service.TimDonTrung(don, ThuNgan)!.TheoBan));
        don.BanHoacDiaChi = "6";
        Assert.Null(_service.TimDonTrung(don, ThuNgan));

        var giao = DonGiaoHang();
        giao.SoDienThoai = "0911 223 344";
        Assert.Equal((16, false), (_service.TimDonTrung(giao, ThuNgan)!.Don.MaDonHang, _service.TimDonTrung(giao, ThuNgan)!.TheoBan));
    }

    [Fact]
    public void TimDonTrung_BoQuaChinhNo_DonCu_DonDangGiao_DonBepDaNhan()
    {
        var don = DonMoi();
        (don.MaDonHang, don.BanHoacDiaChi) = (15, "5");
        _kho.KetQuaTim = [Nhap(15, LoaiDon.TaiCho, "5"), Nhap(9, LoaiDon.TaiCho, "5", ngayTruoc: 1)];
        Assert.Null(_service.TimDonTrung(don, ThuNgan));

        var giao = DonGiaoHang();
        _kho.KetQuaTim = [Nhap(16, LoaiDon.GiaoHang, "x", giao.SoDienThoai, TrangThaiGiao.DangGiao)];
        Assert.Null(_service.TimDonTrung(giao, ThuNgan));

        _kho.KetQuaTim = [Nhap(17, LoaiDon.TaiCho, "5")];
        Assert.NotNull(_service.TimDonTrung(don, ThuNgan));
        don.DaGuiBep = true;
        Assert.Null(_service.TimDonTrung(don, ThuNgan));
    }

    [Fact]
    public void BiKhoa_ChiGiuDuocDonNhap_KhongBaoBep()
    {
        var khoa = new DonHangService(_kho, new KhoNguoiDungGia
        {
            DanhSach = { new NguoiDung { MaNguoiDung = PhucVu, VaiTro = VaiTro.PhucVu, TrangThai = false } }
        });
        Assert.Throws<KhongDuQuyenException>(() => khoa.LuuNhap(DonMoi(), PhucVu));

        var don = DonMoi();
        _kho.Vat = 10; // Chủ quán vừa đổi VAT: vẫn giữ được đơn, theo mức mới.
        var daLuu = khoa.LuuNhapTruocKhiRoi(don, PhucVu);
        Assert.Equal((TrangThaiDon.Nhap, false, 10m), (daLuu.TrangThai, daLuu.DaGuiBep, daLuu.TyLeVat));
        Assert.False(khoa.LuuNhapTruocKhiRoi(DonGiaoHang(), PhucVu).DaGuiBep);

        daLuu.DaGuiBep = true;
        Assert.Throws<LoiNghiepVuException>(() => khoa.LuuNhapTruocKhiRoi(daLuu, PhucVu));
        Assert.Throws<KhongDuQuyenException>(() => khoa.LuuNhapTruocKhiRoi(DonMoi(), 99));
    }

    [Fact]
    public void LuuDonOQuay_ChiBaoBepVoiDonGiaoHangVaDonBepDaNhan()
    {
        Assert.False(_service.LuuDon(DonMoi(), ThuNgan).DaGuiBep);
        Assert.True(_service.LuuDon(DonGiaoHang(), ThuNgan).DaGuiBep);
        var daGui = _service.GuiBep(DonMoi(), PhucVu);
        Assert.True(_service.LuuDon(daGui, ChuQuan).DaGuiBep);
        Assert.Throws<KhongDuQuyenException>(() => _service.LuuDon(DonMoi(), PhucVu));
    }

    private DonHang DonMoi(int soPho = 1)
    {
        var don = new DonHang { TyLeVat = 8 };
        DonHangService.ThemMon(don, _kho.Mon[1], soLuong: soPho);
        TinhTienService.Tinh(don);
        return don;
    }

    [Fact]
    public void CungMon_KhacTrangThai_TachDong_GiongNhauThiCongDon()
    {
        var don = new DonHang();
        DonHangService.ThemMon(don, _kho.Mon[0], "Ướp đá");
        DonHangService.ThemMon(don, _kho.Mon[0], "Không đá");
        DonHangService.ThemMon(don, _kho.Mon[0], " ướp đá ");
        Assert.Equal([2, 1], don.Mon.Select(m => m.SoLuong));

        DonHangService.DoiGhiChu(don, don.Mon[1], "Ướp đá");
        Assert.Equal(3, Assert.Single(don.Mon).SoLuong);
    }

    [Fact]
    public void BamNhanhTrangThai_ChiDoiPhanVuaThem()
    {
        IReadOnlyList<string> goiY = ["Ướp đá", "Ít ngọt"];
        var don = new DonHang();
        DonHangService.ThemMon(don, _kho.Mon[0]);
        var dong = DonHangService.ThemMon(don, _kho.Mon[0]);

        // Bấm khác thứ tự nút vẫn ra cùng một trạng thái.
        dong = DonHangService.DoiMotPhan(don, dong, TrangThaiMon.BatTat(dong.GhiChu, "Ít ngọt", goiY));
        dong = DonHangService.DoiMotPhan(don, dong, TrangThaiMon.BatTat(dong.GhiChu, "Ướp đá", goiY));
        Assert.Equal([(1, null), (1, "Ướp đá, Ít ngọt")], don.Mon.Select(m => (m.SoLuong, m.GhiChu)));

        // Bấm lại để bỏ hết thì gộp về dòng cũ.
        dong = DonHangService.DoiMotPhan(don, dong, TrangThaiMon.BatTat(dong.GhiChu, "ướp đá", goiY));
        dong = DonHangService.DoiMotPhan(don, dong, TrangThaiMon.BatTat(dong.GhiChu, "Ít ngọt", goiY));
        Assert.Equal((2, null), (dong.SoLuong, dong.GhiChu));
        Assert.Same(dong, Assert.Single(don.Mon));
    }

    [Fact]
    public void BamNhanhTrangThai_GiuChuGoTay() =>
        Assert.Equal("Ướp đá, nhiều chanh", TrangThaiMon.BatTat("nhiều chanh", "Ướp đá", ["Ướp đá"]));

    [Fact]
    public void MonHet_KhongThemDuoc() =>
        Assert.Throws<LoiNghiepVuException>(() => DonHangService.ThemMon(new DonHang(), _kho.Mon[2]));

    [Fact]
    public void BotMonTrongCombo_MonConLaiTinhGiaLe()
    {
        var don = new DonHang();
        DonHangService.ThemCombo(don, _kho.Combo);
        DonHangService.ThemCombo(don, _kho.Combo);
        TinhTienService.Tinh(don);
        Assert.Equal(120_000, don.TamTinh);

        DonHangService.BotMonTrongCombo(don, don.Combo[0], [don.Combo[0].Mon[1]]);
        TinhTienService.Tinh(don);
        Assert.Empty(don.Combo);
        Assert.Equal(100_000, don.TamTinh); // 2 phở giá lẻ
    }

    [Fact]
    public void BotMonTrongCombo_VuotSoLuongToiDa_ComboConNguyen()
    {
        var don = new DonHang();
        DonHangService.ThemCombo(don, _kho.Combo);
        DonHangService.ThemMon(don, _kho.Mon[1], null, 999);
        Assert.Throws<LoiNghiepVuException>(() => DonHangService.BotMonTrongCombo(don, don.Combo[0], [don.Combo[0].Mon[1]]));
        Assert.Single(don.Combo);
    }

    [Fact]
    public void ThemCombo_LanTruocDaDoiTrangThaiMon_ThanhDongRieng()
    {
        var don = new DonHang();
        DonHangService.ThemCombo(don, _kho.Combo);
        don.Combo[0].Mon[0].GhiChu = "Không cay";
        DonHangService.ThemCombo(don, _kho.Combo);
        DonHangService.ThemCombo(don, _kho.Combo);
        Assert.Equal([1, 2], don.Combo.Select(c => c.SoLuong));
        Assert.Null(don.Combo[1].Mon[0].GhiChu);
    }

    [Fact]
    public void ThanhToanTienMat_TinhTienThua_ThieuThiTuChoi()
    {
        var don = DonMoi();
        Assert.Throws<LoiNghiepVuException>(() => _service.ThanhToan(don, HinhThucThanhToan.TienMat, 53_999, ThuNgan));
        Assert.Empty(_kho.Don);
        Assert.Equal(6_000, _service.ThanhToan(don, HinhThucThanhToan.TienMat, 60_000, ThuNgan).ThanhToan!.Thu.TienThua);
    }

    [Theory]
    [InlineData(HinhThucThanhToan.ChuyenKhoan)]
    [InlineData(HinhThucThanhToan.The)]
    public void ChuyenKhoanVaThe_ThuDungTongTien(HinhThucThanhToan hinhThuc)
    {
        var tt = _service.ThanhToan(DonMoi(), hinhThuc, 0, ThuNgan).ThanhToan!.Thu;
        Assert.Equal((54_000m, 0m), (tt.TienKhachDua, tt.TienThua));
    }

    private DonHang DonGiaoHang()
    {
        var don = DonMoi();
        (don.LoaiDon, don.SoDienThoai, don.TenKhach, don.BanHoacDiaChi) = (LoaiDon.GiaoHang, "0911223344", "Minh Anh", "Thủ Đức");
        return don;
    }

    [Fact]
    public void DonDangGiao_DoiGiaVaVat_VanThuDungSoTienLucHangDi()
    {
        var don = _service.GiaoDi(_service.GuiBep(DonGiaoHang(), PhucVu), ThuNgan);
        Assert.Equal((TrangThaiDon.Nhap, TrangThaiGiao.DangGiao, 54_000m), (don.TrangThai, don.TrangThaiGiao, don.TongTien));
        _kho.Vat = 10;
        _kho.Mon.Clear();
        _service.KiemTraTruocKhiThanhToan(don, ThuNgan);
        don = _service.ThanhToan(don, HinhThucThanhToan.TienMat, 100_000, ThuNgan);
        Assert.Equal((TrangThaiDon.DaThanhToan, TrangThaiGiao.DaGiao), (don.TrangThai, don.TrangThaiGiao));
        Assert.Equal((54_000m, 46_000m), (don.ThanhToan!.Thu.CanThu, don.ThanhToan.Thu.TienThua));
    }

    [Fact]
    public void GiaoHang_SaiBuocHoacSaiVaiTro_BiTuChoi()
    {
        Assert.Contains("Lưu đơn", Assert.Throws<LoiNghiepVuException>(() => _service.GiaoDi(_service.LuuNhap(DonGiaoHang(), ThuNgan), ThuNgan)).Message);
        Assert.Throws<LoiNghiepVuException>(() => _service.GiaoDi(_service.GuiBep(DonMoi(), ThuNgan), ThuNgan)); // Đơn tại quán.

        var don = _service.GuiBep(DonGiaoHang(), PhucVu);
        Assert.Throws<KhongDuQuyenException>(() => _service.GiaoDi(don, PhucVu));
        Assert.Throws<LoiNghiepVuException>(() => _service.DaGiao(don, ThuNgan));
        don = _service.GiaoDi(don, ThuNgan);
        Assert.Throws<LoiNghiepVuException>(() => _service.GiaoDi(don, ThuNgan));
        Assert.Throws<LoiNghiepVuException>(() => _service.MoNhap(don.MaDonHang, ThuNgan));
        Assert.Contains("chưa thu tiền", Assert.Throws<LoiNghiepVuException>(() => _service.DaGiao(don, ThuNgan)).Message);
        Assert.Throws<LoiNghiepVuException>(() => _service.GiaoKhongDuoc(don, " ", ThuNgan));
        Assert.Throws<KhongDuQuyenException>(() => _service.GiaoKhongDuoc(don, "Sai địa chỉ", PhucVu));

        don = _service.GiaoKhongDuoc(don, "Sai địa chỉ", ThuNgan);
        Assert.Equal(TrangThaiGiao.ChoGiao, _service.MoNhap(don.MaDonHang, ThuNgan).Don.TrangThaiGiao);
    }

    [Theory]
    [InlineData(LoaiDon.GiaoHang, TrangThaiDon.Nhap, TrangThaiGiao.ChoGiao, "Nháp")]
    [InlineData(LoaiDon.GiaoHang, TrangThaiDon.Nhap, TrangThaiGiao.DangGiao, "Đang giao, chưa thu")]
    [InlineData(LoaiDon.GiaoHang, TrangThaiDon.DaThanhToan, TrangThaiGiao.ChoGiao, "Đã thu, chờ giao")]
    [InlineData(LoaiDon.GiaoHang, TrangThaiDon.DaThanhToan, TrangThaiGiao.DangGiao, "Đang giao, đã thu")]
    [InlineData(LoaiDon.GiaoHang, TrangThaiDon.DaThanhToan, TrangThaiGiao.DaGiao, "Đã giao")]
    [InlineData(LoaiDon.GiaoHang, TrangThaiDon.DaHuy, TrangThaiGiao.DangGiao, "Đã hủy")]
    [InlineData(LoaiDon.MangDi, TrangThaiDon.DaThanhToan, TrangThaiGiao.ChoGiao, "Đã thanh toán")]
    public void TinhTrang_GopTienVaGiaoHang(LoaiDon loai, TrangThaiDon trangThai, TrangThaiGiao giao, string chu) =>
        Assert.Equal(chu, DonHang.TenTinhTrang(trangThai, loai, giao));

    [Fact]
    public void PhucVu_ChiLuuNhap()
    {
        var don = _service.LuuNhap(DonMoi(), PhucVu);
        Assert.Equal(TrangThaiDon.Nhap, don.TrangThai);
        Assert.Throws<KhongDuQuyenException>(() => _service.ThanhToan(don, HinhThucThanhToan.The, 0, PhucVu));
        Assert.Throws<KhongDuQuyenException>(() => _service.NhanBan(don.MaDonHang, PhucVu));
        _service.Tim(new BoLocDon(DateTime.Today, DateTime.Today), PhucVu);
        Assert.Equal(TrangThaiDon.Nhap, _kho.BoLocCuoi!.TrangThai);
    }

    [Fact]
    public void MaGiam_ChuaDuMucToiThieu_HoacVuaHetHan_KhongThuTienDuoc()
    {
        _kho.MaGiam = [new MaGiam(1, "GIAM10", "", false, CachTinh.PhanTram, 10, null, DonToiThieu: 100_000)];
        var don = DonMoi();
        don.MaGiam = _kho.MaGiam[0];
        TinhTienService.Tinh(don);
        Assert.Equal(0, don.TienGiam);
        Assert.Throws<LoiNghiepVuException>(() => _service.ThanhToan(don, HinhThucThanhToan.The, 0, ThuNgan));

        don.Mon[0].SoLuong = 2; // đúng 100.000 đ
        TinhTienService.Tinh(don);
        Assert.Equal(10_000, don.TienGiam);
        _kho.MaGiam = [];
        Assert.Throws<LoiNghiepVuException>(() => _service.ThanhToan(don, HinhThucThanhToan.The, 0, ThuNgan));
        Assert.Null(don.MaGiam);
        Assert.Equal(108_000, _service.ThanhToan(don, HinhThucThanhToan.The, 0, ThuNgan).TongTien);
    }

    [Fact]
    public void PhuPhi_ChuQuanVuaDoi_ThiBaoTruocKhiThu_KhoanDaLuuGiuNguyen()
    {
        var phongLanh = new KhoanPhi(1, "Phòng lạnh", NhomPhi.Khac, CachTinh.SoTien, 10_000, LoaiDonApDung.TatCa);
        _kho.PhuPhi = [phongLanh];
        var don = DonMoi();
        don.LoaiDon = LoaiDon.MangDi;
        don.PhuPhi.Add(DonHangService.TaoPhuPhi(phongLanh));
        TinhTienService.Tinh(don);
        Assert.Equal(10_000, don.TongPhuPhi);

        _kho.PhuPhi = [phongLanh with { ApDung = LoaiDonApDung.TaiCho }];
        var loi = Assert.Throws<LoiNghiepVuException>(() => _service.ThanhToan(don, HinhThucThanhToan.The, 0, ThuNgan));
        Assert.Contains("không còn thu ở đơn mang đi", loi.Message);
        Assert.Equal(0, don.TongPhuPhi);

        don.PhuPhi = [new DongPhuPhi { MaPhuPhi = 1, Ten = "Phòng lạnh", GiaTri = 10_000, DaLuu = true }];
        TinhTienService.Tinh(don);
        Assert.Equal(10_000, _service.ThanhToan(don, HinhThucThanhToan.The, 0, ThuNgan).TongPhuPhi);

        // Nhân bản là đơn mới nên theo quy định hiện tại.
        var (moi, thayDoi) = _service.NhanBan(don.MaDonHang, ThuNgan);
        Assert.Empty(moi.PhuPhi);
        Assert.Contains("Phòng lạnh", Assert.Single(thayDoi));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)] // Đơn lưu từ trước, có thể đang giao, vẫn phải thu được tiền.
    public void PhuPhi_MoiDonMotPhiGiao_TruDonDaLuuTuTruoc(bool daLuu)
    {
        var don = DonMoi();
        (don.LoaiDon, don.SoDienThoai, don.TenKhach, don.BanHoacDiaChi) = (LoaiDon.GiaoHang, "0911223344", "An", "Thủ Đức");
        _kho.PhuPhi = [.. new[] { 1, 2 }.Select(ma => new KhoanPhi(ma, $"Giao {ma}", NhomPhi.GiaoHang, CachTinh.SoTien, 15_000, LoaiDonApDung.GiaoHang))];
        don.PhuPhi = [.. _kho.PhuPhi.Select(p => new DongPhuPhi
        {
            MaPhuPhi = p.MaPhuPhi, Ten = p.Ten, Nhom = p.Nhom, GiaTri = p.GiaTri, ApDung = p.ApDung, DaLuu = daLuu
        })];
        TinhTienService.Tinh(don);
        if (daLuu)
        {
            Assert.Equal(30_000, _service.ThanhToan(don, HinhThucThanhToan.The, 0, ThuNgan).TongPhuPhi);
            return;
        }
        Assert.Contains("một phí giao hàng", Assert.Throws<LoiNghiepVuException>(() => _service.LuuNhap(don, ThuNgan)).Message);
        don.PhuPhi.RemoveAt(1);
        TinhTienService.Tinh(don);
        Assert.Equal(15_000, _service.LuuNhap(don, ThuNgan).TongPhuPhi);
    }

    [Fact]
    public void PhucVu_ChiTuHuyDonNhapCuaMinh_KhiChuaGuiBep()
    {
        var don = _service.LuuNhap(DonMoi(), PhucVu);
        _service.Huy(don, "", PhucVu);
        Assert.Equal((TrangThaiDon.DaHuy, "Phục vụ hủy khi chưa gửi bếp"), (don.TrangThai, don.LyDoHuy));

        Assert.Throws<KhongDuQuyenException>(() => _service.Huy(_service.LuuNhap(DonMoi(), ThuNgan), "x", PhucVu));
        var daGui = _service.GuiBep(DonMoi(), PhucVu);
        Assert.Throws<KhongDuQuyenException>(() => _service.Huy(daGui, "Khách đổi ý", PhucVu));
        Assert.Throws<LoiNghiepVuException>(() => _service.Huy(daGui, "", ThuNgan));
        _service.Huy(daGui, "Khách đổi ý", ThuNgan);
    }

    [Theory]
    [InlineData(null, "Anh", "Thủ Đức")]
    [InlineData("0911223344", " ", "Thủ Đức")]
    [InlineData("0911223344", "Anh", null)]
    [InlineData("12345", "Anh", "Thủ Đức")]
    public void GiaoHang_ThieuThongTin_TuChoi(string? so, string? ten, string? diaChi)
    {
        var don = DonMoi();
        (don.LoaiDon, don.SoDienThoai, don.TenKhach, don.BanHoacDiaChi) = (LoaiDon.GiaoHang, so, ten, diaChi);
        Assert.Throws<LoiNghiepVuException>(() => _service.LuuNhap(don, ThuNgan));
    }

    [Fact]
    public void TimKhach_SoCoDauCach_VanRa() => Assert.Equal("Minh Anh", _service.TimKhach("0911 223.344")?.HoTen);

    [Fact]
    public void DonRong_KhongLuuDuoc() => Assert.Throws<LoiNghiepVuException>(() => _service.LuuNhap(new DonHang { TyLeVat = 8 }, ThuNgan));

    [Fact]
    public void Huy_BatBuocLyDo_VaKhongHuyHaiLan()
    {
        var don = _service.ThanhToan(DonMoi(), HinhThucThanhToan.The, 0, ThuNgan);
        Assert.Throws<LoiNghiepVuException>(() => _service.Huy(don, "  ", ThuNgan));
        _service.Huy(don, " Khách trả món ", ChuQuan, HinhThucThanhToan.TienMat);
        Assert.Equal((TrangThaiDon.DaHuy, "Khách trả món"), (don.TrangThai, don.LyDoHuy));
        Assert.Throws<LoiNghiepVuException>(() => _service.Huy(don, "Lần nữa", ChuQuan));
    }

    [Fact]
    public void Huy_DonDaThanhToan_BatBuocChonCachTraLai()
    {
        var don = _service.ThanhToan(DonMoi(), HinhThucThanhToan.The, 0, ThuNgan);
        don.ThanhToan = don.ThanhToan! with { Thu = don.ThanhToan.Thu with { CanThu = 54_450 } };
        Assert.Throws<LoiNghiepVuException>(() => _service.Huy(don, "x", ThuNgan));
        Assert.Throws<LoiNghiepVuException>(() => _service.Huy(don, "x", ThuNgan, HinhThucThanhToan.The));
        Assert.Equal(54_450, DonHangService.TinhTienHoan(don, HinhThucThanhToan.ChuyenKhoan));
        _service.Huy(don, "x", ThuNgan, HinhThucThanhToan.TienMat);
        Assert.Equal(new KhoanHoan(HinhThucThanhToan.TienMat, 54_000), _kho.HoanCuoi);

        _service.Huy(_service.LuuNhap(DonMoi(), ThuNgan), "x", ThuNgan, HinhThucThanhToan.TienMat);
        Assert.Null(_kho.HoanCuoi);
    }

    [Fact]
    public void MonVuaHet_LuuNhapDuoc_GuiBepVaThanhToanThiHoi_DongYThiBanTiep()
    {
        var don = DonMoi();
        _kho.Mon[1] = _kho.Mon[1] with { ConHang = false };
        don = _service.LuuNhap(don, ThuNgan);
        don.Mon[0].SoLuongDaLuu = 1; // như vừa đọc từ CSDL
        var hoi = Assert.Throws<MonHetException>(() => _service.GuiBep(don, ThuNgan));
        Assert.Equal(["Phở"], hoi.Ten);
        Assert.Throws<MonHetException>(() => _service.KiemTraTruocKhiThanhToan(don, ThuNgan));
        Assert.Throws<MonHetException>(() => _service.ThanhToan(don, HinhThucThanhToan.The, 0, ThuNgan));
        don.VanBanDuHet.UnionWith(hoi.Ten);
        Assert.True(_service.GuiBep(don, ThuNgan).DaGuiBep);
        // Bếp đã nhận thì lúc thu tiền không hỏi nữa; thêm phần mới thì hỏi lại.
        don.VanBanDuHet.Clear();
        _service.KiemTraTruocKhiThanhToan(don, ThuNgan);
        don.Mon[0].SoLuong = 2;
        TinhTienService.Tinh(don);
        Assert.Throws<MonHetException>(() => _service.GuiBep(don, ThuNgan));
    }

    [Fact]
    public void ComboCoMonHet_CungHoi_MonNgungBanThiChan()
    {
        var don = new DonHang { TyLeVat = 8 };
        DonHangService.ThemCombo(don, _kho.Combo);
        TinhTienService.Tinh(don);
        _kho.Mon[0] = _kho.Mon[0] with { ConHang = false };
        Assert.Equal(["Combo sáng"], Assert.Throws<MonHetException>(() => _service.GuiBep(don, PhucVu)).Ten);

        var le = DonMoi();
        _kho.Mon.RemoveAt(1);
        Assert.IsNotType<MonHetException>(Assert.ThrowsAny<LoiNghiepVuException>(() => _service.GuiBep(le, PhucVu)));
    }

    [Fact]
    public void GiaVuaDoi_MonDaVaoDonGiuGia_MonThemSauTheoGiaMoi()
    {
        var don = DonMoi();
        _kho.Mon[1] = _kho.Mon[1] with { DonGia = 55_000 };
        DonHangService.ThemMon(don, _kho.Mon[1]);
        TinhTienService.Tinh(don);
        Assert.Equal([50_000m, 55_000m], don.Mon.Select(m => m.DonGia));
        Assert.Equal(113_400, _service.ThanhToan(don, HinhThucThanhToan.The, 0, ThuNgan).TongTien);
    }

    [Fact]
    public void DonNhap_GiuGiaCu_KeCaKhiMonDaHet()
    {
        var don = DonMoi();
        don.Mon[0].SoLuongDaLuu = 1; // như vừa đọc từ CSDL
        don.MaDonHang = 9;
        _kho.Don[9] = don;
        _kho.Mon[1] = _kho.Mon[1] with { DonGia = 55_000, ConHang = false };
        var mo = _service.MoNhap(9, ThuNgan);
        Assert.Empty(mo.ThayDoi);
        mo.Don.VanBanDuHet.Add("Phở");
        Assert.Equal(54_000, _service.ThanhToan(mo.Don, HinhThucThanhToan.The, 0, ThuNgan).TongTien);
        Assert.Throws<LoiNghiepVuException>(() => _service.MoNhap(9, ThuNgan));
    }

    [Fact]
    public void NhanBan_LayGiaMoi_BoMonHet_KhongDoiDonCu()
    {
        var cu = DonMoi();
        DonHangService.ThemMon(cu, _kho.Mon[0], "Ướp đá", 2);
        TinhTienService.Tinh(cu);
        _service.ThanhToan(cu, HinhThucThanhToan.The, 0, ThuNgan);
        _kho.Mon[0] = _kho.Mon[0] with { DonGia = 16_000 };
        _kho.Mon[1] = _kho.Mon[1] with { ConHang = false };

        var (moi, thayDoi) = _service.NhanBan(cu.MaDonHang, ThuNgan);
        Assert.Equal(2, thayDoi.Count);
        var dong = Assert.Single(moi.Mon);
        Assert.Equal((16_000m, 2, "Ướp đá"), (dong.DonGia, dong.SoLuong, dong.GhiChu));
        Assert.Equal((0, TrangThaiDon.Nhap), (moi.MaDonHang, moi.TrangThai));
        Assert.Equal(80_000, cu.TamTinh);
    }
}
