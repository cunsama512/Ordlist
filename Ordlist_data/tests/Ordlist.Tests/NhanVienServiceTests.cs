using Microsoft.Data.SqlClient;
using Ordlist.Business.Services;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.Data;
using Ordlist.Data.Repositories;

namespace Ordlist.Tests;

public class NhanVienServiceTests
{
    private const int MaChuQuan = 1;

    private readonly KhoNguoiDungGia _kho = new()
    {
        DanhSach =
        {
            new NguoiDung { MaNguoiDung = MaChuQuan, TenDangNhap = "admin", VaiTro = VaiTro.ChuQuan },
            new NguoiDung { MaNguoiDung = 2, TenDangNhap = "thungan", VaiTro = VaiTro.ThuNgan }
        }
    };

    private readonly AuthService _auth;
    private readonly NhanVienService _service;

    public NhanVienServiceTests()
    {
        _auth = new AuthService(_kho);
        _service = new NhanVienService(_kho, _auth, new CaLamRepository(new DbHelper("")));
    }

    internal static NguoiDung NhanVienHopLe(string ten = "phucvu2") => new()
    {
        HoTen = " Lê Văn Tám ", NgaySinh = new DateOnly(2004, 2, 29), DiaChi = "Thủ Đức", DienThoai = "0901 234.567",
        Email = "tam@example.com", Cccd = "079204000001", NgayVaoLam = new DateOnly(2026, 12, 1),
        TenDangNhap = ten, VaiTro = VaiTro.PhucVu
    };

    [Fact]
    public void Them_HopLe_LuuDuThongTin_VaPhaiDoiMatKhauTam()
    {
        Assert.Null(_service.Them(MaChuQuan, NhanVienHopLe(), "tam-thoi"));

        var nv = _auth.DangNhap("phucvu2", "tam-thoi").NguoiDung!;
        Assert.True(nv.PhaiDoiMatKhau);
        Assert.Equal("Lê Văn Tám", nv.HoTen);
        Assert.Equal("0901234567", nv.DienThoai);
    }

    public static TheoryData<string, Action<NguoiDung>> ThongTinSai => new()
    {
        { nameof(NguoiDung.HoTen), nv => nv.HoTen = "  " },
        { nameof(NguoiDung.NgaySinh), nv => nv.NgaySinh = null },
        { nameof(NguoiDung.NgaySinh), nv => nv.NgaySinh = new DateOnly(2015, 1, 1) },
        { nameof(NguoiDung.DienThoai), nv => nv.DienThoai = "12345" },
        { nameof(NguoiDung.Cccd), nv => nv.Cccd = "07920400000" },
        { nameof(NguoiDung.Cccd), nv => nv.Cccd = "07920400000a" },
        { nameof(NguoiDung.Email), nv => nv.Email = "khong-phai-email" },
        { nameof(NguoiDung.DiaChi), nv => nv.DiaChi = "" },
        { nameof(NguoiDung.NgayVaoLam), nv => nv.NgayVaoLam = null },
        { nameof(NguoiDung.TenDangNhap), nv => nv.TenDangNhap = "có dấu" },
        { nameof(NguoiDung.TenDangNhap), nv => nv.TenDangNhap = "thungan" }
    };

    [Theory]
    [MemberData(nameof(ThongTinSai))]
    public void Them_ThongTinSai_BaoDungO(string truong, Action<NguoiDung> lamSai)
    {
        var nv = NhanVienHopLe();
        lamSai(nv);
        Assert.Equal(truong, _service.Them(MaChuQuan, nv, "tam-thoi")?.Truong);
        Assert.Equal(2, _kho.DanhSach.Count);
    }

    [Fact]
    public void Them_MatKhauTamNgan_BiTuChoi() =>
        Assert.Equal(nameof(NguoiDung.MatKhauHash), _service.Them(MaChuQuan, NhanVienHopLe(), "12345")?.Truong);

    [Fact]
    public void KhongPhaiChuQuan_KhongLamDuocGi()
    {
        Assert.Throws<KhongDuQuyenException>(() => _service.LayDanhSach(2));
        Assert.Throws<KhongDuQuyenException>(() => _service.Them(2, NhanVienHopLe(), "tam-thoi"));
        Assert.Throws<KhongDuQuyenException>(() => _service.Sua(2, NhanVienHopLe(), NhanVienHopLe()));
        Assert.Throws<KhongDuQuyenException>(() => _service.DatTrangThai(2, 1, false));
        Assert.Throws<KhongDuQuyenException>(() => _service.LayCaDangMo(2, 1));
        Assert.Throws<KhongDuQuyenException>(() => _service.KhoaVaChotCaThay(2, CaMau(1), 0, "thử"));
        Assert.Throws<KhongDuQuyenException>(() => _service.DatLaiMatKhau(2, 1, "tam-thoi"));
    }

    private static CaLam CaMau(int maThuNgan) => new(1, maThuNgan, "Thử", DateTime.Now, null, 0, 0, 0, 0, 0, 0, 0, 0, null, null, "");

    [Fact]
    public void KhoaVaChotCaThay_ThieuTienDem_HoacLyDo_BiTuChoi()
    {
        Assert.Contains("két", _service.KhoaVaChotCaThay(MaChuQuan, CaMau(2), null, "bỏ về").ThongBao);
        Assert.True(_service.KhoaVaChotCaThay(MaChuQuan, CaMau(2), 0, "  ").CanLyDo);
        Assert.NotNull(_service.KhoaVaChotCaThay(MaChuQuan, CaMau(MaChuQuan), 0, "thử").ThongBao);
    }

    [Fact]
    public void ChuQuanVuaBiKhoa_KhongThaoTacTiepDuoc()
    {
        _kho.DanhSach[0].TrangThai = false;
        Assert.Throws<KhongDuQuyenException>(() => _service.LayDanhSach(MaChuQuan));
    }

    [Fact]
    public void ChuQuan_KhongTuKhoa_TuDoiVaiTro_TuDatLaiMatKhau()
    {
        var toi = NhanVienHopLe("admin");
        toi.MaNguoiDung = MaChuQuan;
        Assert.NotNull(_service.DatTrangThai(MaChuQuan, MaChuQuan, false));
        Assert.NotNull(_service.Sua(MaChuQuan, toi, _kho.DanhSach[0]));
        Assert.NotNull(_service.DatLaiMatKhau(MaChuQuan, MaChuQuan, "tam-thoi"));
        Assert.True(_kho.DanhSach[0] is { TrangThai: true, VaiTro: VaiTro.ChuQuan });
    }
}

/// <summary>Chạy với SQL Server thật khi đặt ORDLIST_TEST_DB. Mỗi test tự xóa tài khoản nó tạo ra.</summary>
[Collection("SqlServer")]
public class NhanVienSqlServerTests : IDisposable
{
    private const string TienTo = "test_nv_";

    private readonly DbHelper _db = new(Environment.GetEnvironmentVariable("ORDLIST_TEST_DB") ?? "");
    private readonly NguoiDungRepository _kho;
    private readonly AuthService _auth;
    private readonly NhanVienService _service;

    public NhanVienSqlServerTests()
    {
        _kho = new NguoiDungRepository(_db);
        _auth = new AuthService(_kho);
        _service = new NhanVienService(_kho, _auth, new CaLamRepository(_db));
    }

    public void Dispose()
    {
        if (_db.ConnectionString.Length == 0)
            return;
        _db.ThucThi(connection => new SqlCommand(
            $"DELETE FROM dbo.NguoiDung WHERE TenDangNhap LIKE '{TienTo}%'", connection).ExecuteNonQuery());
    }

    private int MaAdmin => _kho.LayTheoTenDangNhap("admin")!.MaNguoiDung;

    private NguoiDung Tao(string ten, VaiTro vaiTro = VaiTro.PhucVu)
    {
        var nv = NhanVienServiceTests.NhanVienHopLe(TienTo + ten);
        nv.VaiTro = vaiTro;
        Assert.Null(_service.Them(MaAdmin, nv, "tam-thoi"));
        return _kho.LayTheoTenDangNhap(TienTo + ten)!;
    }

    [CanSqlServerFact]
    public void Them_Sua_DocLaiDungThongTin()
    {
        var nv = Tao("a");
        Assert.Equal("Lê Văn Tám", nv.HoTen);
        Assert.Equal(new DateOnly(2004, 2, 29), nv.NgaySinh);
        Assert.Equal(new DateOnly(2026, 12, 1), nv.NgayVaoLam);
        Assert.Equal("079204000001", nv.Cccd);
        Assert.Equal("tam@example.com", nv.Email);

        nv.HoTen = "Nguyễn Thị Ánh";
        nv.VaiTro = VaiTro.ThuNgan;
        Assert.Null(_service.Sua(MaAdmin, nv, _kho.LayTheoMa(nv.MaNguoiDung)!));
        var sau = _kho.LayTheoMa(nv.MaNguoiDung)!;
        Assert.Equal(("Nguyễn Thị Ánh", VaiTro.ThuNgan, true), (sau.HoTen, sau.VaiTro, sau.PhaiDoiMatKhau));
        Assert.True(_auth.DangNhap(nv.TenDangNhap, "tam-thoi").ThanhCong);
    }

    [CanSqlServerFact]
    public void HaiMayCungSuaMotNhanVien_NguoiLuuSauBiBao_KhongGhiDe()
    {
        var ma = Tao("e").MaNguoiDung;
        var (may1, may2, luocMo) = (_kho.LayTheoMa(ma)!, _kho.LayTheoMa(ma)!, _kho.LayTheoMa(ma)!);
        (may1.VaiTro, may1.DiaChi) = (VaiTro.ThuNgan, "1 Lê Lợi");
        Assert.Null(_service.Sua(MaAdmin, may1, luocMo));
        may2.DienThoai = "0909999999";
        Assert.Contains("máy khác", _service.Sua(MaAdmin, may2, luocMo)?.ThongBao);
        Assert.Equal((VaiTro.ThuNgan, "1 Lê Lợi"), (_kho.LayTheoMa(ma)!.VaiTro, _kho.LayTheoMa(ma)!.DiaChi));

        // Mở lại rồi sửa tiếp thì được, kể cả khi có ô đang để trống (tài khoản tạo từ bản cũ).
        _db.ThucThi(c => new SqlCommand($"UPDATE dbo.NguoiDung SET DiaChi = '', CCCD = NULL, NgaySinh = NULL WHERE MaNguoiDung = {ma}", c).ExecuteNonQuery());
        var moLai = _kho.LayTheoMa(ma)!;
        moLai.DienThoai = "0909999999";
        Assert.Equal(KetQuaLuu.ThanhCong, _kho.CapNhatThongTin(moLai, _kho.LayTheoMa(ma)!, MaAdmin));
    }

    [CanSqlServerFact]
    public void TrungTenDangNhap_KeCaKhacHoaThuong_BiTuChoi()
    {
        Tao("b");
        var trung = NhanVienServiceTests.NhanVienHopLe(TienTo.ToUpperInvariant() + "B");
        Assert.Equal(nameof(NguoiDung.TenDangNhap), _service.Them(MaAdmin, trung, "tam-thoi")?.Truong);

        var c = Tao("c");
        c.TenDangNhap = TienTo + "b";
        Assert.Equal(nameof(NguoiDung.TenDangNhap), _service.Sua(MaAdmin, c, _kho.LayTheoMa(c.MaNguoiDung)!)?.Truong);
    }

    [CanSqlServerFact]
    public void Khoa_MoKhoa_DatLaiMatKhau()
    {
        var nv = Tao("d");
        Assert.Null(_auth.DoiMatKhau(nv.TenDangNhap, "tam-thoi", "mat-khau-rieng"));

        Assert.Null(_service.DatTrangThai(MaAdmin, nv.MaNguoiDung, false));
        Assert.Equal(AuthService.TaiKhoanBiKhoa, _auth.DangNhap(nv.TenDangNhap, "mat-khau-rieng").ThongBao);

        Assert.Null(_service.DatTrangThai(MaAdmin, nv.MaNguoiDung, true));
        Assert.False(_auth.DangNhap(nv.TenDangNhap, "mat-khau-rieng").NguoiDung!.PhaiDoiMatKhau);

        Assert.Null(_service.DatLaiMatKhau(MaAdmin, nv.MaNguoiDung, "tam-moi"));
        Assert.True(_auth.DangNhap(nv.TenDangNhap, "tam-moi").NguoiDung!.PhaiDoiMatKhau);
    }

    [CanSqlServerFact]
    public void ChuQuanCuoiCung_KhongKhoa_KhongHaVaiTroDuoc()
    {
        // Gọi thẳng kho dữ liệu để kiểm tra lớp chặn trong câu SQL.
        var admin = _kho.LayTheoTenDangNhap("admin")!;
        Assert.Equal(KetQuaLuu.KhongConChuQuan, _kho.DatTrangThai(admin.MaNguoiDung, false, 1));
        admin.VaiTro = VaiTro.ThuNgan;
        Assert.Equal(KetQuaLuu.KhongConChuQuan, _kho.CapNhatThongTin(admin, _kho.LayTheoMa(admin.MaNguoiDung)!, 1));
        Assert.Equal(VaiTro.ChuQuan, _kho.LayTheoMa(admin.MaNguoiDung)!.VaiTro);
    }

    [CanSqlServerFact]
    public async Task HaiChuQuanKhoaNhauCungLuc_VanConMotNguoi()
    {
        var a = MaAdmin;
        var b = Tao("e", VaiTro.ChuQuan).MaNguoiDung;
        try
        {
            for (var lan = 0; lan < 40; lan++)
            {
                using var vach = new Barrier(2);
                Task Khoa(int ma) => Task.Run(() =>
                {
                    vach.SignalAndWait();
                    try { _kho.DatTrangThai(ma, false, 1); }
                    catch (LoiCsdlException) { } // SQL Server hủy một bên khi hai bên chờ nhau.
                });
                await Task.WhenAll(Khoa(a), Khoa(b));
                Assert.Contains(_kho.LayTatCa(), n => n is { VaiTro: VaiTro.ChuQuan, TrangThai: true });
                _kho.DatTrangThai(a, true, 1);
                _kho.DatTrangThai(b, true, 1);
            }
        }
        finally
        {
            _kho.DatTrangThai(a, true, 1);
        }
    }
}
