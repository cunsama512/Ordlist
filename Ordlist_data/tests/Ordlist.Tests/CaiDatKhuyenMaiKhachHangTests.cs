using System.IO.Compression;
using Ordlist.Business;
using Ordlist.Business.Services;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.Core.Interfaces;

namespace Ordlist.Tests;

public class CaiDatKhuyenMaiKhachHangTests
{
    private const int ChuQuan = 1, ThuNgan = 2, PhucVu = 3;

    private sealed class KhoGia : IKhuyenMaiRepository, IKhachHangRepository, ICauHinhRepository, ISaoLuuRepository
    {
        public List<GiamGia> Ma { get; } = [];
        public List<PhuPhi> Phi { get; } = [];
        public List<KhachHang> Khach { get; } = [];
        public CauHinhQuan? DaLuu { get; private set; }

        public IReadOnlyList<GiamGia> LayGiamGia() => Ma;
        public KetQuaGhi ThemGiamGia(GiamGia g, int maNguoi)
        {
            if (Ma.Any(x => x.MaCode == g.MaCode))
                return KetQuaGhi.BiTrung;
            Ma.Add(g);
            return KetQuaGhi.ThanhCong;
        }
        public KetQuaGhi SuaGiamGia(GiamGia g, int maNguoi) => KetQuaGhi.NguoiKhacDaSua;
        public IReadOnlyList<PhuPhi> LayPhuPhi() => Phi;
        public void ThemPhuPhi(PhuPhi p, int maNguoi) => Phi.Add(p);
        public KetQuaGhi SuaPhuPhi(PhuPhi p, int maNguoi) => KetQuaGhi.NguoiKhacDaSua;

        public IReadOnlyList<KhachHang> LayTatCa() => Khach;
        public KhachHang? LayTheoDienThoai(string so) => Khach.FirstOrDefault(k => k.DienThoai == so);
        public KetQuaGhi Them(KhachHang k)
        {
            if (LayTheoDienThoai(k.DienThoai) is not null)
                return KetQuaGhi.BiTrung;
            Khach.Add(k);
            return KetQuaGhi.ThanhCong;
        }
        public KetQuaGhi Sua(KhachHang k) => KetQuaGhi.NguoiKhacDaSua;
        public LichSuMua LayLichSuMua(KhachHang k, int toiDa) => new(0, 0, []);
        public void DatTrangThai(int ma, bool dangHien) => Khach.Single(k => k.MaKhachHang == ma).TrangThai = dangHien;

        public CauHinhQuan Lay() => DaLuu ?? new CauHinhQuan();
        public KetQuaGhi Luu(CauHinhQuan c, int maNguoi)
        {
            DaLuu = c;
            return KetQuaGhi.ThanhCong;
        }

        public (string May, string ThuMuc) LayNoiLuu() => ("may-chu", "thu-muc");
        public IReadOnlyList<string> LayMayDangNoi() => [];
        public bool CoQuyenPhucHoi() => true;
        public IReadOnlyList<BanSaoLuu> LayDanhSach() => [];
        public string SaoLuu(string hauTo = "") => "tep.bak";
        public bool SaoLuuLoi { get; set; }
        public int SoBanDaGiu { get; private set; }
        public DateTime? LayLanTuDongGanNhat() => null;
        public string SaoLuuTuDong(int soBan)
        {
            SoBanDaGiu = soBan;
            return SaoLuuLoi ? throw new LoiCsdlException("Ổ đĩa đầy.") : "tu-dong.bak";
        }
        public string PhucHoi(string tenTep, int maNguoi) => "truoc.bak";
    }

    private readonly KhoGia _kho = new();
    private readonly KhuyenMaiService _khuyenMai;
    private readonly KhachHangService _khachHang;
    private readonly CauHinhService _cauHinh;

    public CaiDatKhuyenMaiKhachHangTests()
    {
        var nguoiDung = new KhoNguoiDungGia();
        nguoiDung.DanhSach.AddRange(
        [
            new NguoiDung { MaNguoiDung = ChuQuan, VaiTro = VaiTro.ChuQuan },
            new NguoiDung { MaNguoiDung = ThuNgan, VaiTro = VaiTro.ThuNgan },
            new NguoiDung { MaNguoiDung = PhucVu, VaiTro = VaiTro.PhucVu }
        ]);
        var quyen = new KiemTraQuyen(nguoiDung);
        _khuyenMai = new KhuyenMaiService(_kho, quyen);
        _khachHang = new KhachHangService(_kho, quyen);
        _cauHinh = new CauHinhService(_kho, _kho, quyen);
    }

    private static GiamGia MaHopLe() => new()
    {
        MaCode = " tet_2027 ", TenGiamGia = " Tết ", Loai = LoaiGiaTri.PhanTram, GiaTri = 7.5m, GiamToiDa = 50000
    };

    private static KhachHang KhachHopLe() => new() { HoTen = " Lê Hân ", DienThoai = "0911 222.333", DiaChi = "Thủ Đức" };

    private static CauHinhQuan CauHinhHopLe() => new()
    {
        TenQuan = "Quán", DiaChi = "Thủ Đức", DienThoai = "(028) 1234 567", VatMacDinh = 8
    };

    [Theory]
    [InlineData("50000", 50000)]
    [InlineData(" 50.000 ", 50000)]
    [InlineData("1,250,000", 1250000)]
    [InlineData("15.5", null)]
    [InlineData("1.250,000", null)]
    [InlineData("-5", null)]
    [InlineData("", null)]
    public void DocTien(string chu, int? ketQua) => Assert.Equal((decimal?)ketQua, DinhDangSo.DocTien(chu));

    [Theory]
    [InlineData("8", 8.0)]
    [InlineData("8,5", 8.5)]
    [InlineData("8.25", 8.25)]
    [InlineData("8.125", null)]
    [InlineData("tám", null)]
    public void DocPhanTram(string chu, double? ketQua) => Assert.Equal((decimal?)ketQua, DinhDangSo.DocPhanTram(chu));

    [Fact]
    public void GhiSo_KieuVietNam()
    {
        Assert.Equal("1.250.000", DinhDangSo.Tien(1250000));
        Assert.Equal("7,5", DinhDangSo.PhanTram(7.50m));
    }

    [Fact]
    public void TimKiem_KhongPhanBietDau() => Assert.True(TimKiem.Chua("Võ Ngọc Hân, Đặng Văn Bi", " dang van "));

    [Fact]
    public void ThemMa_ChuanHoaVaChanTrung()
    {
        Assert.Null(_khuyenMai.LuuGiamGia(ChuQuan, MaHopLe()));
        Assert.Equal(("TET_2027", "Tết"), (_kho.Ma[0].MaCode, _kho.Ma[0].TenGiamGia));
        Assert.Equal(nameof(GiamGia.MaCode), _khuyenMai.LuuGiamGia(ChuQuan, MaHopLe())?.Truong);
    }

    public static TheoryData<string, Action<GiamGia>> MaSai => new()
    {
        { nameof(GiamGia.MaCode), g => g.MaCode = "TẾT" },
        { nameof(GiamGia.TenGiamGia), g => g.TenGiamGia = " " },
        { nameof(GiamGia.GiaTri), g => g.GiaTri = 0 },
        { nameof(GiamGia.GiaTri), g => g.GiaTri = 100.5m },
        { nameof(GiamGia.GiaTri), g => (g.Loai, g.GiaTri) = (LoaiGiaTri.SoTien, 1000.5m) },
        { nameof(GiamGia.GiamToiDa), g => g.GiamToiDa = -1 },
        { nameof(GiamGia.DonToiThieu), g => g.DonToiThieu = -1 },
        { nameof(GiamGia.NgayHetHan), g => g.NgayHetHan = DateOnly.FromDateTime(DateTime.Today).AddDays(-1) }
    };

    [Theory]
    [MemberData(nameof(MaSai))]
    public void ThemMa_Sai_BaoDungO(string truong, Action<GiamGia> lamSai)
    {
        var g = MaHopLe();
        lamSai(g);
        Assert.Equal(truong, _khuyenMai.LuuGiamGia(ChuQuan, g)?.Truong);
        Assert.Empty(_kho.Ma);
    }

    [Fact]
    public void GiamSoTien_BoMucToiDa()
    {
        var g = MaHopLe();
        (g.Loai, g.GiaTri) = (LoaiGiaTri.SoTien, 20000);
        Assert.Null(_khuyenMai.LuuGiamGia(ChuQuan, g));
        Assert.Null(_kho.Ma[0].GiamToiDa);
    }

    [Fact]
    public void MaDaHetHan_VanTatDuoc_NhungKhongBatLaiDuoc()
    {
        var g = MaHopLe();
        (g.NgayHetHan, g.TrangThai) = (new DateOnly(2020, 1, 1), false);
        Assert.Null(_khuyenMai.LuuGiamGia(ChuQuan, g));
        g.TrangThai = true;
        Assert.Equal(nameof(GiamGia.NgayHetHan), _khuyenMai.LuuGiamGia(ChuQuan, g)?.Truong);
    }

    [Fact]
    public void KiemTraMa_TheoTrangThai_HanDung_DonToiThieu()
    {
        _kho.Ma.AddRange(
        [
            new GiamGia { MaGiamGia = 1, MaCode = "TU200", DonToiThieu = 200000 },
            new GiamGia { MaGiamGia = 2, MaCode = "HETHAN", DaHetHan = true },
            new GiamGia { MaGiamGia = 3, MaCode = "TAT", TrangThai = false }
        ]);
        Assert.Null(_khuyenMai.KiemTraMa(1, 200000));
        Assert.Contains("200.000 đ", _khuyenMai.KiemTraMa(1, 199999));
        Assert.Contains("hết hạn", _khuyenMai.KiemTraMa(2, 1000000));
        Assert.Contains("đã tắt", _khuyenMai.KiemTraMa(3, 1000000));
        Assert.NotNull(_khuyenMai.KiemTraMa(99, 1000000));
        Assert.Equal("TU200", Assert.Single(_khuyenMai.LayMaDangDung()).MaCode);
    }

    [Fact]
    public void ManHinhLenDon_ChiThayKhoanDangDung()
    {
        _kho.Ma.AddRange([new GiamGia { MaCode = "BAT" }, new GiamGia { MaCode = "TAT", TrangThai = false }]);
        _kho.Phi.AddRange([new PhuPhi { TenPhuPhi = "Bật" }, new PhuPhi { TenPhuPhi = "Tắt", TrangThai = false }]);
        Assert.Equal("BAT", Assert.Single(_khuyenMai.LayMaDangDung()).MaCode);
        Assert.Equal("Bật", Assert.Single(_khuyenMai.LayPhuPhiDangDung()).TenPhuPhi);
    }

    [Fact]
    public void PhuPhi_PhaiChonLoaiDon_PhiGiaoChiThuODonGiaoHang()
    {
        var phi = new PhuPhi { TenPhuPhi = "Phòng lạnh", Nhom = NhomPhuPhi.Khac, Loai = LoaiGiaTri.PhanTram, GiaTri = 5 };
        Assert.Equal(nameof(PhuPhi.ApDung), _khuyenMai.LuuPhuPhi(ChuQuan, phi)?.Truong);
        phi.ApDung = LoaiDonApDung.TaiCho;
        Assert.Null(_khuyenMai.LuuPhuPhi(ChuQuan, phi));

        var giao = new PhuPhi { TenPhuPhi = "Giao", Nhom = NhomPhuPhi.GiaoHang, Loai = LoaiGiaTri.SoTien, GiaTri = 1000, ApDung = LoaiDonApDung.TatCa };
        Assert.Null(_khuyenMai.LuuPhuPhi(ChuQuan, giao));
        Assert.Equal(LoaiDonApDung.GiaoHang, giao.ApDung);
    }

    [Theory]
    [InlineData("0911222333")]
    [InlineData("0911 222 333")]
    [InlineData("+84 911 222 333")]
    public void TraKhach_TheoSo_KeCaPhucVu(string so)
    {
        Assert.Null(_khachHang.Them(ThuNgan, KhachHopLe()));
        Assert.Equal("Lê Hân", _khachHang.TimTheoDienThoai(PhucVu, so)?.HoTen);
        Assert.Null(_khachHang.TimTheoDienThoai(ThuNgan, "091122"));
    }

    [Fact]
    public void KhachDaAn_KhongDuocGoiY_VaBaoRoKhiThemTrungSo()
    {
        Assert.Null(_khachHang.Them(ThuNgan, KhachHopLe()));
        _kho.Khach[0].TrangThai = false;
        Assert.Null(_khachHang.TimTheoDienThoai(ThuNgan, "0911222333"));
        Assert.Contains("đang ẩn: Lê Hân", _khachHang.Them(ThuNgan, KhachHopLe())?.ThongBao);
    }

    [Theory]
    [InlineData("", "0911222333", nameof(KhachHang.HoTen))]
    [InlineData("Hân", "12345", nameof(KhachHang.DienThoai))]
    public void ThemKhach_Sai_BaoDungO(string ten, string so, string truong) =>
        Assert.Equal(truong, _khachHang.Them(ChuQuan, new KhachHang { HoTen = ten, DienThoai = so })?.Truong);

    [Fact]
    public void MayKhacVuaSua_BaoKhongLuu()
    {
        var ma = MaHopLe();
        ma.MaGiamGia = 5;
        Assert.Equal(LoiNhapLieu.NguoiKhacDaSua, _khuyenMai.LuuGiamGia(ChuQuan, ma));
        Assert.Equal(LoiNhapLieu.NguoiKhacDaSua, _khachHang.Sua(ThuNgan, KhachHopLe()));
    }

    [Fact]
    public void SaoLuuKhiChotCa_KhongBaoGioNemLoi()
    {
        Assert.True(_cauHinh.SaoLuuKhiChotCa(ThuNgan).ThanhCong);
        Assert.Equal(30, _kho.SoBanDaGiu);
        Assert.False(_cauHinh.SaoLuuKhiChotCa(PhucVu).ThanhCong);

        _kho.SaoLuuLoi = true;
        var ketQua = _cauHinh.SaoLuuKhiChotCa(ThuNgan);
        Assert.False(ketQua.ThanhCong);
        Assert.Contains("Ổ đĩa đầy.", ketQua.ThongBao);
    }

    [Fact]
    public void VaiTroKhongDuocPhep_BiChan()
    {
        foreach (var ma in new[] { ThuNgan, PhucVu, 99 })
        {
            Assert.Throws<KhongDuQuyenException>(() => _khuyenMai.LayTatCaMa(ma));
            Assert.Throws<KhongDuQuyenException>(() => _khuyenMai.LayTatCaPhuPhi(ma));
            Assert.Throws<KhongDuQuyenException>(() => _khuyenMai.LuuGiamGia(ma, MaHopLe()));
            Assert.Throws<KhongDuQuyenException>(() => _khuyenMai.LuuPhuPhi(ma, new PhuPhi()));
            Assert.Throws<KhongDuQuyenException>(() => _cauHinh.Luu(ma, CauHinhHopLe()));
            Assert.Throws<KhongDuQuyenException>(() => _cauHinh.LayBanSaoLuu(ma));
            Assert.Throws<KhongDuQuyenException>(() => _cauHinh.LayMayDangNoi(ma));
            Assert.Throws<KhongDuQuyenException>(() => _cauHinh.SaoLuu(ma));
            Assert.Throws<KhongDuQuyenException>(() => _cauHinh.PhucHoi(ma, "tep.bak"));
        }
        Assert.Throws<KhongDuQuyenException>(() => _khachHang.LayDanhSach(PhucVu));
        Assert.Throws<KhongDuQuyenException>(() => _khachHang.LayLichSuMua(PhucVu, KhachHopLe()));
        Assert.Throws<KhongDuQuyenException>(() => _khachHang.Them(PhucVu, KhachHopLe()));
        Assert.Throws<KhongDuQuyenException>(() => _khachHang.DatTrangThai(PhucVu, 1, false));
        Assert.Throws<KhongDuQuyenException>(() => _khachHang.TimTheoDienThoai(99, "0911222333"));
    }

    [Fact]
    public void CaiDat_HopLe_LuuDuoc()
    {
        var c = CauHinhHopLe();
        c.LogoAnh = [0xFF, 0xD8, 0xFF, 0xE0];
        c.MauHoaDon = TaoDocx("word/document.xml");
        Assert.Null(_cauHinh.Luu(ChuQuan, c));
        Assert.Equal("0281234567", _kho.DaLuu!.DienThoai);
    }

    public static TheoryData<string, Action<CauHinhQuan>> CauHinhSai => new()
    {
        { nameof(CauHinhQuan.TenQuan), c => c.TenQuan = "" },
        { nameof(CauHinhQuan.DiaChi), c => c.DiaChi = " " },
        { nameof(CauHinhQuan.DienThoai), c => c.DienThoai = "abc" },
        { nameof(CauHinhQuan.Slogan), c => c.Slogan = new string('a', 101) },
        { nameof(CauHinhQuan.VatMacDinh), c => c.VatMacDinh = -1 },
        { nameof(CauHinhQuan.VatMacDinh), c => c.VatMacDinh = 101 },
        { nameof(CauHinhQuan.LogoAnh), c => c.LogoAnh = "GIF89a"u8.ToArray() },
        { nameof(CauHinhQuan.AnhQR), c => c.AnhQR = [] },
        { nameof(CauHinhQuan.MauHoaDon), c => c.MauHoaDon = [1, 2, 3] },
        { nameof(CauHinhQuan.MauHoaDon), c => c.MauHoaDon = TaoDocx("xl/workbook.xml") }
    };

    [Theory]
    [MemberData(nameof(CauHinhSai))]
    public void CaiDat_Sai_BaoDungO(string truong, Action<CauHinhQuan> lamSai)
    {
        var c = CauHinhHopLe();
        lamSai(c);
        Assert.Equal(truong, _cauHinh.Luu(ChuQuan, c)?.Truong);
        Assert.Null(_kho.DaLuu);
    }

    internal static byte[] TaoDocx(string tenTrongTep)
    {
        using var luong = new MemoryStream();
        using (var zip = new ZipArchive(luong, ZipArchiveMode.Create))
            zip.CreateEntry(tenTrongTep);
        return luong.ToArray();
    }
}
