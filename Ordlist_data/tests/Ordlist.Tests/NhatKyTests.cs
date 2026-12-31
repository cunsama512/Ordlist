using Microsoft.Data.SqlClient;
using Ordlist.Business;
using Ordlist.Business.Reports;
using Ordlist.Business.Services;
using Ordlist.Core.BanHang;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.Data;
using Ordlist.Data.Repositories;

namespace Ordlist.Tests;

public class NhatKyTests
{
    [Fact]
    public void ChiChuQuanDangHoatDongXemDuoc()
    {
        var nguoi = new KhoNguoiDungGia
        {
            DanhSach =
            {
                new NguoiDung { MaNguoiDung = 1, VaiTro = VaiTro.ChuQuan, TrangThai = false },
                new NguoiDung { MaNguoiDung = 2, VaiTro = VaiTro.ThuNgan },
                new NguoiDung { MaNguoiDung = 3, VaiTro = VaiTro.PhucVu }
            }
        };
        // Kho nhật ký là null: bị chặn trước khi đọc bất cứ dòng nào.
        var service = new NhatKyService(null!, nguoi, new KiemTraQuyen(nguoi));
        var ngay = new DateOnly(2026, 12, 29);
        foreach (var ma in new[] { 1, 2, 3, 99 })
        {
            Assert.Throws<KhongDuQuyenException>(() => service.Tim(ma, ngay, ngay, null, null));
            Assert.Throws<KhongDuQuyenException>(() => service.LayNguoi(ma));
        }
    }

    [Fact]
    public void Bang_BaoKhiDanhSachBiCat()
    {
        var dong = new DongNhatKy(DateTime.Now, "An", LoaiNhatKy.SuaGia, "Món A", "1 đ", "2 đ", null);
        Assert.StartsWith("1 dòng", BangBaoCao.NhatKy([dong], 2).GhiChu);
        Assert.StartsWith("Chỉ hiện 1 dòng", BangBaoCao.NhatKy([dong], 1).GhiChu);
        Assert.All(Enum.GetValues<LoaiNhatKy>(), l => Assert.NotEqual(l.ToString(), l.TenHienThi()));
    }

    [Fact]
    public void AmBao_LaTepWavHopLe()
    {
        var wav = AmBaoDonMoi.TaoWav();
        Assert.Equal("RIFF"u8.ToArray(), wav[..4]);
        Assert.Equal(wav.Length - 8, BitConverter.ToInt32(wav, 4));
        Assert.Equal(wav.Length - 44, BitConverter.ToInt32(wav, 40));
        Assert.InRange((wav.Length - 44) / 2 / 22050.0, 0.3, 1.0);
    }
}

[Collection("SqlServer")]
public class NhatKySqlServerTests : IClassFixture<CsdlTam>
{
    private const int ChuQuan = 1, ThuNgan = 2, PhucVu = 3;
    private readonly CsdlTam _csdl;
    private readonly NhatKyRepository _nhatKy;
    private readonly DonHangService _donHang;

    public NhatKySqlServerTests(CsdlTam csdl)
    {
        _csdl = csdl;
        _nhatKy = new NhatKyRepository(csdl.Db);
        _donHang = new DonHangService(new DonHangRepository(csdl.Db), new NguoiDungRepository(csdl.Db));
        if (csdl.Db.ConnectionString.Length > 0)
            new KhoiTaoCsdl(csdl.Db.ConnectionString).ChuanBi(BanCaiDat.NhaHang);
    }

    private IReadOnlyList<DongNhatKy> Lay(LoaiNhatKy? loai = null, int? nguoi = null)
    {
        var homNay = DateOnly.FromDateTime((DateTime)_csdl.Doc("SELECT GETDATE()")!);
        return _nhatKy.Tim(homNay, homNay, nguoi, loai, 1000);
    }

    private int SoDong() => (int)_csdl.Doc("SELECT COUNT(*) FROM dbo.NhatKy")!;

    private DonHang DonMoi()
    {
        var thucDon = _donHang.LayThucDon();
        var don = new DonHang { TyLeVat = thucDon.Quan.TyLeVat };
        DonHangService.ThemMon(don, thucDon.Mon.First(m => m.ConHang));
        TinhTienService.Tinh(don);
        return don;
    }

    [CanSqlServerFact]
    public void ThemTaiKhoan_DoiVaiTro_CoGhi_SuaDienThoaiThiKhong()
    {
        var kho = new NguoiDungRepository(_csdl.Db);
        var nv = NhanVienServiceTests.NhanVienHopLe("nhat_ky_nv");
        (nv.VaiTro, nv.MatKhauHash, nv.MatKhauSalt) = (VaiTro.PhucVu, "x", "x");
        Assert.Equal(KetQuaLuu.ThanhCong, kho.Them(nv, ChuQuan));
        Assert.Equal("Phục vụ", Assert.Single(Lay(LoaiNhatKy.ThemTaiKhoan), d => d.DoiTuong.Contains("nhat_ky_nv")).GiaTriMoi);

        NguoiDung Doc() => kho.LayTheoTenDangNhap("nhat_ky_nv")!;
        var sua = Doc();
        sua.DienThoai = "0909123123";
        Assert.Equal(KetQuaLuu.ThanhCong, kho.CapNhatThongTin(sua, Doc(), ChuQuan));
        Assert.DoesNotContain(Lay(LoaiNhatKy.DoiTaiKhoan), d => d.DoiTuong.Contains("nhat_ky_nv"));

        sua.VaiTro = VaiTro.ChuQuan;
        Assert.Equal(KetQuaLuu.ThanhCong, kho.CapNhatThongTin(sua, Doc(), ChuQuan));
        var dong = Assert.Single(Lay(LoaiNhatKy.DoiTaiKhoan), d => d.DoiTuong.Contains("nhat_ky_nv"));
        Assert.Equal(("nhat_ky_nv, Phục vụ", "nhat_ky_nv, Chủ quán"), (dong.GiaTriCu, dong.GiaTriMoi));
        _csdl.Doc("UPDATE dbo.NguoiDung SET TrangThai = 0 WHERE TenDangNhap = 'nhat_ky_nv'"); // Test khác đếm Chủ quán.
    }

    [CanSqlServerFact]
    public void SuaGia_GhiGiaCuVaMoi_KhongGhiKhiGiaGiuNguyen()
    {
        var kho = new ThucDonRepository(_csdl.Db);
        var mon = kho.LayMon()[0];
        var giaCu = mon.DonGia;
        mon.TenMonAn += " x";
        kho.LuuMon(mon, false, ChuQuan);
        Assert.DoesNotContain(Lay(LoaiNhatKy.SuaGia), d => d.DoiTuong.Contains(mon.KyHieu));

        mon = kho.LayMon().Single(m => m.MaMonAn == mon.MaMonAn);
        mon.DonGia = 1_234_000;
        kho.LuuMon(mon, false, ChuQuan);
        var dong = Assert.Single(Lay(LoaiNhatKy.SuaGia), d => d.DoiTuong.Contains(mon.KyHieu));
        Assert.Equal((MoTaTien(giaCu), "1.234.000 đ"), (dong.GiaTriCu, dong.GiaTriMoi));
        Assert.Equal(_csdl.Doc("SELECT HoTen FROM dbo.NguoiDung WHERE MaNguoiDung = 1"), dong.TenNguoi);

        // Lần lưu bị từ chối vì phiên bản cũ thì không để lại dòng nào.
        var truoc = SoDong();
        mon.DonGia = 5;
        Assert.Throws<XungDotDuLieuException>(() => kho.LuuMon(mon, false, ChuQuan));
        Assert.Equal(truoc, SoDong());

        var combo = kho.LayCombo()[0];
        combo.GiaCombo = 77_000;
        kho.LuuCombo(combo, ChuQuan);
        Assert.Equal("77.000 đ", Assert.Single(Lay(LoaiNhatKy.SuaGia), d => d.DoiTuong.StartsWith("Combo")).GiaTriMoi);
    }

    private static string MoTaTien(decimal so) => TienTe.Tien(so);

    [CanSqlServerFact]
    public void KhongGhiDuocNhatKy_ThiGiaCungKhongDoi()
    {
        var kho = new ThucDonRepository(_csdl.Db);
        var mon = kho.LayMon()[1];
        var giaCu = mon.DonGia;
        mon.DonGia += 1000;
        Assert.Throws<InvalidOperationException>(() => kho.LuuMon(mon, false, maNguoi: 9999));
        Assert.Equal(giaCu, kho.LayMon().Single(m => m.MaMonAn == mon.MaMonAn).DonGia);
    }

    [CanSqlServerFact]
    public void HuyDon_GhiLyDoVaSoTien_LocTheoNguoi()
    {
        var don = _donHang.ThanhToan(DonMoi(), HinhThucThanhToan.The, 0, ChuQuan);
        _donHang.Huy(don, "Khách đổi ý", ThuNgan, HinhThucThanhToan.ChuyenKhoan);
        var dong = Assert.Single(Lay(LoaiNhatKy.HuyDon, ThuNgan), d => d.DoiTuong == $"Đơn {don.SoDon}");
        Assert.Equal(("Khách đổi ý", $"Đã thanh toán, {TienTe.Tien(don.TongTien)}"), (dong.LyDo, dong.GiaTriCu));
        Assert.Equal($"Đã hủy, trả lại {TienTe.Tien(don.TongTien)} bằng chuyển khoản", dong.GiaTriMoi);
        Assert.DoesNotContain(Lay(LoaiNhatKy.HuyDon, ChuQuan), d => d.DoiTuong == $"Đơn {don.SoDon}");
    }

    [CanSqlServerFact]
    public void TaiKhoan_DatLaiMatKhau_Khoa_MoKhoa_KhongLuuMatKhau()
    {
        var kho = new NguoiDungRepository(_csdl.Db);
        var auth = new AuthService(kho);
        var nhanVien = new NhanVienService(kho, auth, new CaLamRepository(_csdl.Db));
        Assert.Null(nhanVien.DatLaiMatKhau(ChuQuan, PhucVu, "Bi-mat-9x"));
        Assert.Null(nhanVien.DatTrangThai(ChuQuan, PhucVu, false));
        Assert.Null(nhanVien.DatTrangThai(ChuQuan, PhucVu, false)); // Đã khóa rồi: không ghi thêm.
        Assert.Null(nhanVien.DatTrangThai(ChuQuan, PhucVu, true));
        // Tự đổi mật khẩu của mình không phải đặt lại.
        Assert.Null(auth.DoiMatKhau("phucvu", "Bi-mat-9x", "Bi-mat-10x"));

        Assert.Single(Lay(LoaiNhatKy.DatLaiMatKhau));
        Assert.Contains("(phucvu)", Assert.Single(Lay(LoaiNhatKy.KhoaTaiKhoan)).DoiTuong);
        Assert.Single(Lay(LoaiNhatKy.MoKhoaTaiKhoan));
        var nguoi = kho.LayTheoMa(PhucVu)!;
        foreach (var dong in Lay())
        {
            Assert.DoesNotContain("Bi-mat", dong.ToString());
            Assert.DoesNotContain(nguoi.MatKhauHash, dong.ToString());
        }
    }

    [CanSqlServerFact]
    public void CaiDat_GhiRiengVatVaTungMucDaDoi()
    {
        var kho = new CauHinhRepository(_csdl.Db);
        var c = kho.Lay();
        var vatCu = c.VatMacDinh;
        (c.VatMacDinh, c.DiaChi, c.AnhQR, c.AmBaoDonMoi) = (8.5m, "Địa chỉ mới", [1, 2, 3], false);
        kho.Luu(c, ChuQuan);
        var vat = Assert.Single(Lay(LoaiNhatKy.DoiVat));
        Assert.Equal((TienTe.PhanTram(vatCu) + "%", "8,5%"), (vat.GiaTriCu, vat.GiaTriMoi));
        Assert.Equal(["Địa chỉ", "Âm báo đơn mới", "Ảnh QR chuyển khoản"], Lay(LoaiNhatKy.DoiCaiDat).Select(d => d.DoiTuong).Reverse());

        // Lưu lại mà không đổi gì thì không có dòng mới.
        var truoc = SoDong();
        kho.Luu(kho.Lay(), ChuQuan);
        Assert.Equal(truoc, SoDong());
        var bat = kho.Lay();
        bat.AmBaoDonMoi = true;
        kho.Luu(bat, ChuQuan);
    }

    [CanSqlServerFact]
    public void KhuyenMai_ThemVaTatMa_TrungMaKhongGhi()
    {
        var kho = new KhuyenMaiRepository(_csdl.Db);
        var ma = new GiamGia { MaCode = "NHATKY", TenGiamGia = "Thử", Loai = LoaiGiaTri.PhanTram, GiaTri = 10, GiamToiDa = 50_000 };
        kho.ThemGiamGia(ma, ChuQuan);
        Assert.Equal(KetQuaGhi.BiTrung, kho.ThemGiamGia(ma, ChuQuan));
        var sua = kho.LayGiamGia().Single(g => g.MaCode == "NHATKY");
        sua.TrangThai = false;
        kho.SuaGiamGia(sua, ChuQuan);
        var dong = Lay(LoaiNhatKy.KhuyenMai).Where(d => d.DoiTuong.Contains("NHATKY")).ToList();
        Assert.Equal(2, dong.Count);
        Assert.Equal("Thử, giảm 10% tiền món, tối đa 50.000 đ, đang tắt", dong[0].GiaTriMoi);
        Assert.EndsWith("đang bật", dong[0].GiaTriCu);
    }

    [CanSqlServerFact]
    public void ChotCa_ChiGhiKhiLech()
    {
        var ca = new CaLamService(new CaLamRepository(_csdl.Db), new NguoiDungRepository(_csdl.Db));
        Assert.Null(ca.MoCa(ThuNgan, 500_000));
        var ma = ca.LayCaCuaToi(ThuNgan).DangMo!.MaCa;
        Assert.True(ca.ChotCa(ThuNgan, ma, 480_000, "").CanLyDo);
        Assert.Empty(Lay(LoaiNhatKy.LechTienCa));
        Assert.Null(ca.ChotCa(ThuNgan, ma, 480_000, "Thối nhầm").ThongBao);
        var dong = Assert.Single(Lay(LoaiNhatKy.LechTienCa));
        Assert.Equal(("Két thiếu 20.000 đ", "Thối nhầm"), (dong.DoiTuong, dong.LyDo));

        Assert.Null(ca.MoCa(ThuNgan, 100_000));
        Assert.Null(ca.ChotCa(ThuNgan, ca.LayCaCuaToi(ThuNgan).DangMo!.MaCa, 100_000, "").ThongBao);
        Assert.Single(Lay(LoaiNhatKy.LechTienCa));
    }

    [CanSqlServerFact]
    public void DongDaGhi_KhongSuaKhongXoaDuoc()
    {
        var kho = new ThucDonRepository(_csdl.Db);
        var mon = kho.LayMon()[2];
        mon.DonGia += 1000;
        kho.LuuMon(mon, false, ChuQuan);
        var truoc = SoDong();
        Assert.Equal(50007, Loi("UPDATE dbo.NhatKy SET TenNguoi = N'Người khác'"));
        Assert.Equal(50007, Loi("DELETE FROM dbo.NhatKy"));
        Assert.Equal(truoc, SoDong());

        int Loi(string sql)
        {
            using var connection = new SqlConnection(_csdl.Db.ConnectionString);
            connection.Open();
            return Assert.Throws<SqlException>(() => new SqlCommand(sql, connection).ExecuteNonQuery()).Number;
        }
    }

    [CanSqlServerFact]
    public void PhucHoi_GhiVaoDuLieuVuaPhucHoi()
    {
        var kho = new SaoLuuRepository(_csdl.Db);
        var ban = kho.SaoLuu();
        var truocDo = kho.PhucHoi(ban, ChuQuan);
        var dong = Lay(LoaiNhatKy.PhucHoi, ChuQuan)[0];
        Assert.Contains(ban, dong.DoiTuong);
        Assert.Contains(truocDo, dong.LyDo);
    }

    [CanSqlServerFact]
    public void DonMoi_ChiBaoDonCuaPhucVu_MotLan_TatDuoc()
    {
        _donHang.LuuNhap(DonMoi(), PhucVu);
        var tin = _donHang.HoiDonMoi(null);
        Assert.False(tin.CanBao); // Vừa đăng nhập: không kêu cho các đơn đã có.

        _donHang.LuuNhap(DonMoi(), ThuNgan);
        tin = _donHang.HoiDonMoi(tin.MaMoiNhat);
        Assert.False(tin.CanBao);

        var don = _donHang.LuuNhap(DonMoi(), PhucVu);
        var moc = tin.MaMoiNhat;
        tin = _donHang.HoiDonMoi(moc);
        Assert.Equal((don.MaDonHang, true), (tin.MaMoiNhat, tin.CanBao));
        // Gửi bếp chính đơn đó không kêu lần nữa.
        _donHang.GuiBep(_donHang.MoNhap(don.MaDonHang, PhucVu).Don, PhucVu);
        Assert.False(_donHang.HoiDonMoi(tin.MaMoiNhat).CanBao);

        _csdl.Doc("UPDATE dbo.CauHinh SET AmBaoDonMoi = 0");
        Assert.False(_donHang.HoiDonMoi(moc).CanBao);
        _csdl.Doc("UPDATE dbo.CauHinh SET AmBaoDonMoi = 1");
    }
}
