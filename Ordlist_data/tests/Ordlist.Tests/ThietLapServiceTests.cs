using Ordlist.Business.Services;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.Core.Interfaces;

namespace Ordlist.Tests;

public class ThietLapServiceTests
{
    private sealed class KhoGia : IThietLapRepository
    {
        public NguoiDung? ChuQuan { get; private set; }
        public bool CanThietLap() => ChuQuan is null;

        public bool Luu(ThongTinQuan quan, NguoiDung chuQuan)
        {
            if (ChuQuan is not null)
                return false;
            ChuQuan = chuQuan;
            return true;
        }
    }

    internal static ThongTinQuan Quan() => new() { TenQuan = " Quán Bếp Nhà ", DiaChi = "1 Lê Lợi, Huế", DienThoai = "1900 6750", VatMacDinh = 10 };
    internal static NguoiDung ChuQuan() => new() { HoTen = "Lê Thị Chủ", TenDangNhap = "chuquan" };

    [Fact]
    public void Luu_TaoChuQuan_KhongPhaiDoiMatKhau_LanHaiBiTuChoi()
    {
        var kho = new KhoGia();
        var service = new ThietLapService(kho);
        var quan = Quan();
        Assert.Null(service.Luu(quan, ChuQuan(), "mat-khau"));
        Assert.Equal("Quán Bếp Nhà", quan.TenQuan);
        Assert.Equal((VaiTro.ChuQuan, false), (kho.ChuQuan!.VaiTro, kho.ChuQuan.PhaiDoiMatKhau));
        Assert.NotNull(service.Luu(Quan(), ChuQuan(), "mat-khau"));
    }

    [Theory]
    [InlineData("", "0281234567", "chuquan", "mat-khau", nameof(ThongTinQuan.TenQuan))]
    [InlineData("Quán", "12ab", "chuquan", "mat-khau", nameof(ThongTinQuan.DienThoai))]
    [InlineData("Quán", "0281234567", "chủ quán", "mat-khau", nameof(NguoiDung.TenDangNhap))]
    [InlineData("Quán", "0281234567", "chuquan", "12345", nameof(NguoiDung.MatKhauHash))]
    public void Luu_BaoDungOSai(string ten, string dienThoai, string dangNhap, string matKhau, string truong)
    {
        var quan = Quan();
        (quan.TenQuan, quan.DienThoai) = (ten, dienThoai);
        var chu = ChuQuan();
        chu.TenDangNhap = dangNhap;
        Assert.Equal(truong, new ThietLapService(new KhoGia()).Luu(quan, chu, matKhau)?.Truong);
    }
}

public class GoCaiDatServiceTests
{
    private sealed class QuanLyGia : IQuanLyCsdl, ISaoLuuRepository
    {
        public List<string> DaLam { get; } = [];
        public bool SaoLuuLoi { get; init; }

        public string SaoLuu(string hauTo = "")
        {
            DaLam.Add("sao lưu");
            return SaoLuuLoi ? throw new LoiCsdlException("đầy ổ đĩa") : "a.bak";
        }

        public (string May, string ThuMuc) LayNoiLuu() => ("may", "D:");
        public IReadOnlyList<string> LayMayDangNoi() => [];
        public bool CoQuyenPhucHoi() => true;
        public IReadOnlyList<BanSaoLuu> LayDanhSach() => [];
        public string SaoLuuTuDong(int soBan) => throw new NotSupportedException();
        public DateTime? LayLanTuDongGanNhat() => null;
        public string PhucHoi(string tenTep, int maNguoi) => throw new NotSupportedException();
        public string KiemTraBanSao(string thuMuc, string tenTep) => thuMuc + tenTep;
        public void XoaCsdl() => DaLam.Add("xóa");
        public void DatTaiKhoanMang(string matKhau) => DaLam.Add(matKhau);
        public string? KiemTraKetNoiMang(string matKhau) => null;
    }

    private static (KhoNguoiDungGia Kho, AuthService Auth) TaoKho()
    {
        var kho = new KhoNguoiDungGia();
        foreach (var (ten, vaiTro) in new[] { ("chu", VaiTro.ChuQuan), ("thu", VaiTro.ThuNgan) })
        {
            var (hash, salt) = Business.Security.MatKhauHasher.TaoHash("mat-khau");
            kho.Them(new NguoiDung { TenDangNhap = ten, VaiTro = vaiTro, MatKhauHash = hash, MatKhauSalt = salt }, 1);
        }
        return (kho, new AuthService(kho));
    }

    [Theory]
    [InlineData("chu", "sai-roi")]
    [InlineData("thu", "mat-khau")]
    public void SaiMatKhauHoacKhongPhaiChuQuan_KhongXoa(string ten, string matKhau)
    {
        var quanLy = new QuanLyGia();
        Assert.NotNull(new GoCaiDatService(TaoKho().Auth, quanLy, quanLy).XoaDuLieu(ten, matKhau, true).Loi);
        Assert.Empty(quanLy.DaLam);
    }

    [Fact]
    public void SaoLuuTruocRoiMoiXoa_SaoLuuLoiThiKhongXoa()
    {
        var quanLy = new QuanLyGia();
        Assert.Equal(new KetQuaXoaDuLieu(null, "D:a.bak"), new GoCaiDatService(TaoKho().Auth, quanLy, quanLy).XoaDuLieu("chu", "mat-khau", true));
        Assert.Equal(["sao lưu", "xóa"], quanLy.DaLam);

        var loi = new QuanLyGia { SaoLuuLoi = true };
        Assert.Throws<LoiCsdlException>(() => new GoCaiDatService(TaoKho().Auth, loi, loi).XoaDuLieu("chu", "mat-khau", true));
        Assert.Equal(["sao lưu"], loi.DaLam);
    }

    [Fact]
    public void TaoMatKhauKetNoi_ChiChuQuan()
    {
        var (kho, _) = TaoKho();
        var quanLy = new QuanLyGia();
        var service = new KetNoiMangService(new KiemTraQuyen(kho), quanLy);
        Assert.Throws<KhongDuQuyenException>(() => service.TaoMatKhau(kho.LayTheoTenDangNhap("thu")!.MaNguoiDung));
        Assert.Matches(@"\A([A-Z2-9]{4}-){3}[A-Z2-9]{4}\z", service.TaoMatKhau(kho.LayTheoTenDangNhap("chu")!.MaNguoiDung));
    }
}
