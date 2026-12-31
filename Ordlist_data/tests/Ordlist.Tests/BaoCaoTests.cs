using ClosedXML.Excel;
using Microsoft.Data.SqlClient;
using Ordlist.Business.Reports;
using Ordlist.Business.Services;
using Ordlist.Core.BanHang;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.Data;
using Ordlist.Data.Repositories;

namespace Ordlist.Tests;

public class BaoCaoTests
{
    private static readonly DateOnly Ngay = new(2026, 12, 29);

    private readonly KhoNguoiDungGia _nguoiDung = new()
    {
        DanhSach =
        {
            new NguoiDung { MaNguoiDung = 1, VaiTro = VaiTro.ChuQuan },
            new NguoiDung { MaNguoiDung = 2, VaiTro = VaiTro.ThuNgan },
            new NguoiDung { MaNguoiDung = 3, VaiTro = VaiTro.PhucVu }
        }
    };

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(99)]
    public void KhongPhaiChuQuan_KhongXemDuocTrangChuVaBaoCao(int ma)
    {
        // Kho số liệu là null: bị chặn trước khi đọc bất cứ số nào.
        var service = new BaoCaoService(null!, null!, _nguoiDung);
        Assert.Throws<KhongDuQuyenException>(() => service.LayTrangChu(ma, 7));
        Assert.Throws<KhongDuQuyenException>(() => service.LayDoanhThuNgay(ma, Ngay, Ngay));
        Assert.Throws<KhongDuQuyenException>(() => service.LayMonBanChay(ma, Ngay, Ngay));
        Assert.Throws<KhongDuQuyenException>(() => service.LayDoanhThuNhanVien(ma, Ngay, Ngay));
        Assert.Throws<KhongDuQuyenException>(() => service.LayDonHuy(ma, Ngay, Ngay));
        Assert.Throws<KhongDuQuyenException>(() => service.LayCaLam(ma, Ngay, Ngay));
    }

    [Fact]
    public void KhongPhaiThuNgan_KhongDungDuocCaLam()
    {
        var service = new CaLamService(null!, _nguoiDung);
        foreach (var ma in new[] { 1, 3, 99 })
        {
            Assert.Throws<KhongDuQuyenException>(() => service.LayCaCuaToi(ma));
            Assert.Throws<KhongDuQuyenException>(() => service.MoCa(ma, 0));
            Assert.Throws<KhongDuQuyenException>(() => service.ChotCa(ma, 1, 0, ""));
        }
    }

    [Fact]
    public void MoCa_ChotCa_BatBuocNhapTien()
    {
        var service = new CaLamService(null!, _nguoiDung);
        Assert.NotNull(service.MoCa(2, null));
        Assert.NotNull(service.ChotCa(2, 1, null, "").ThongBao);
    }

    [Fact]
    public void KhoangNgay()
    {
        Assert.Null(BaoCaoService.KiemTraKhoangNgay(Ngay, Ngay));
        Assert.NotNull(BaoCaoService.KiemTraKhoangNgay(Ngay, Ngay.AddDays(-1)));
        Assert.NotNull(BaoCaoService.KiemTraKhoangNgay(Ngay.AddDays(-BaoCaoService.SoNgayToiDa), Ngay));
    }

    [Fact]
    public void XuatExcel_GiuKieuSo_Ngay_VaChuKhongThanhCongThuc()
    {
        var luc = new DateTime(2026, 12, 29, 9, 5, 0);
        var bang = BangBaoCao.DonHuy([
            new DonHuy("D1", "MangDi", luc, luc.AddHours(1), "An", "Bình", "=1+1", 108000, "TienMat", 108000, "ChuyenKhoan"),
            new DonHuy("D2", "TaiCho", luc, luc, "An", "", "khách đổi ý", 50000, "", 0, "")
        ]);
        var file = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.xlsx");
        try
        {
            XuatExcel.Ghi(bang, "Quán", Ngay, Ngay, luc, file);
            using var workbook = new XLWorkbook(file);
            var sheet = workbook.Worksheet("Đơn bị hủy");
            Assert.Equal("Mang đi", sheet.Cell("B6").GetString());
            Assert.Equal(luc.AddHours(1), sheet.Cell("D6").GetDateTime());
            Assert.Equal("=1+1", sheet.Cell("G6").GetString());
            Assert.False(sheet.Cell("G6").HasFormula);
            Assert.Equal(108000, sheet.Cell("H6").GetDouble());
            Assert.Equal("Chưa thanh toán", sheet.Cell("I7").GetString());
            Assert.Equal(158000, sheet.Cell("H8").GetDouble());
            Assert.Equal(108000, sheet.Cell("J8").GetDouble());
            Assert.Equal("Chuyển khoản", sheet.Cell("K6").GetString());
            Assert.Equal("", sheet.Cell("K7").GetString());
        }
        finally
        {
            File.Delete(file);
        }
    }
}

/// <summary>
/// Đối chiếu báo cáo với các đơn mẫu tính tay, trên SQL Server thật. Đơn mẫu đặt ở tháng 3/2031 để không lẫn dữ liệu khác.
/// Thứ hai 03/03: A (tiền mặt, giảm 10%, có combo, làm tròn +12), B (chuyển khoản, phụ phí), D (tiền mặt, hủy ngày 05/03).
/// Thứ ba 04/03: C (thẻ, 23:59:59), F (nháp bị hủy). Đơn E là nháp.
/// </summary>
[Collection("SqlServer")]
public class BaoCaoSqlServerTests : IDisposable
{
    private const string TienTo = "test_bc_";
    private static readonly DateOnly T2 = new(2031, 3, 3);
    private static readonly DateOnly T4 = new(2031, 3, 5);

    private readonly DbHelper _db = new(Environment.GetEnvironmentVariable("ORDLIST_TEST_DB") ?? "");
    private readonly BaoCaoRepository _baoCao;
    private readonly CaLamRepository _ca;
    private readonly CaLamService _caService;
    private readonly int _admin, _x, _y, _phucVu;

    public BaoCaoSqlServerTests()
    {
        _baoCao = new BaoCaoRepository(_db);
        _ca = new CaLamRepository(_db);
        var kho = new NguoiDungRepository(_db);
        _caService = new CaLamService(_ca, kho);
        if (_db.ConnectionString.Length == 0)
            return;

        Dispose();
        int Tao(string ten, VaiTro vaiTro)
        {
            var nv = NhanVienServiceTests.NhanVienHopLe(TienTo + ten);
            (nv.HoTen, nv.VaiTro, nv.MatKhauHash, nv.MatKhauSalt) = (ten, vaiTro, "x", "x");
            nv.DienThoai = "0901234567";
            Assert.Equal(KetQuaLuu.ThanhCong, kho.Them(nv, 1));
            return kho.LayTheoTenDangNhap(nv.TenDangNhap)!.MaNguoiDung;
        }
        _admin = kho.LayTheoTenDangNhap("admin")!.MaNguoiDung;
        _x = Tao("x", VaiTro.ThuNgan);
        _y = Tao("y", VaiTro.ThuNgan);
        _phucVu = Tao("pv", VaiTro.PhucVu);
    }

    public void Dispose()
    {
        if (_db.ConnectionString.Length == 0)
            return;
        Chay($"""
            DECLARE @d TABLE (Ma INT);
            INSERT @d SELECT MaDonHang FROM dbo.DonHang WHERE SoDon LIKE '{TienTo}%';
            DECLARE @n TABLE (Ma INT);
            INSERT @n SELECT MaNguoiDung FROM dbo.NguoiDung WHERE TenDangNhap LIKE '{TienTo}%';
            DELETE FROM dbo.ChiTietPhieuBep WHERE MaPhieuBep IN (SELECT MaPhieuBep FROM dbo.PhieuBep WHERE MaDonHang IN (SELECT Ma FROM @d));
            DELETE FROM dbo.PhieuBep WHERE MaDonHang IN (SELECT Ma FROM @d);
            DELETE FROM dbo.ThanhToan WHERE MaDonHang IN (SELECT Ma FROM @d);
            DELETE FROM dbo.ChiTietDonHang WHERE MaDonHang IN (SELECT Ma FROM @d);
            DELETE FROM dbo.DonHangCombo WHERE MaDonHang IN (SELECT Ma FROM @d);
            DELETE FROM dbo.DonHang WHERE MaDonHang IN (SELECT Ma FROM @d);
            DELETE FROM dbo.CaLam WHERE MaThuNgan IN (SELECT Ma FROM @n);
            DELETE FROM dbo.NguoiDung WHERE MaNguoiDung IN (SELECT Ma FROM @n);
            """);
    }

    private object? Chay(string sql) => _db.ThucThi(c => new SqlCommand(sql, c).ExecuteScalar());

    /// <summary>Thêm một đơn. <paramref name="luc"/> null là chưa thanh toán. Món là (ký hiệu, số lượng, đơn giá, thành tiền, trong combo).</summary>
    private void TaoDon(string ten, string loai, string? luc, string hinhThuc, int nguoiLap, int nguoiThu,
        decimal giam, decimal phuPhi, decimal vat, decimal canThu, (string, int, int, int, bool)[] mon,
        int trangThai = 2, int? nguoiHuy = null, string? lucHuy = null)
    {
        var tienMon = mon.Sum(m => m.Item4);
        var ma = Convert.ToInt32(Chay($"""
            INSERT dbo.DonHang (SoDon, MaNguoiDung, LoaiDon, NgayDat, TamTinh, TienGiam, TongPhuPhi, TienVAT, TongTien,
                                TrangThai, MaNguoiHuy, NgayHuy, LyDoHuy)
            VALUES ('{TienTo}{ten}', {nguoiLap}, '{loai}', '2031-03-03T07:00:00', {tienMon}, {giam}, {phuPhi}, {vat},
                    {tienMon - giam + phuPhi + vat}, {trangThai}, {nguoiHuy?.ToString() ?? "NULL"},
                    {(lucHuy is null ? "NULL" : $"'{lucHuy}'")}, {(lucHuy is null ? "NULL" : "N'khách đổi ý'")});
            SELECT SCOPE_IDENTITY();
            """));
        var combo = mon.Any(m => m.Item5) ? TaoCombo(ma) : 0;
        foreach (var (kyHieu, soLuong, donGia, thanhTien, trongCombo) in mon)
            Chay($"""
                INSERT dbo.ChiTietDonHang (MaDonHang, MaMonAn, TenMonAn, DonViTinh, SoLuong, DonGia, ThanhTien, MaDonHangCombo)
                SELECT {ma}, MaMonAn, TenMonAn, DonViTinh, {soLuong}, {donGia}, {thanhTien}, {(trongCombo ? combo : "NULL")}
                FROM dbo.MonAn WHERE KyHieu = '{kyHieu}';
                """);
        if (luc is not null)
            Chay($"""
                INSERT dbo.ThanhToan (MaDonHang, HinhThuc, SoTienCanThu, TienKhachDua, TienThua, NgayThanhToan, MaNguoiThu, TienLamTron)
                VALUES ({ma}, '{hinhThuc}', {canThu}, {canThu}, 0, '{luc}', {nguoiThu}, {canThu - (tienMon - giam + phuPhi + vat)});
                """);
    }

    private int TaoCombo(int maDon) => Convert.ToInt32(Chay(
        $"""
        INSERT dbo.DonHangCombo (MaDonHang, MaCombo, TenCombo, SoLuong, DonGia, ThanhTien)
        SELECT TOP (1) {maDon}, MaCombo, TenCombo, 1, 89000, 89000 FROM dbo.Combo ORDER BY MaCombo;
        SELECT SCOPE_IDENTITY();
        """));

    private void TaoDonMau()
    {
        TaoDon("A", "TaiCho", "2031-03-03T09:15:00", "TienMat", _phucVu, _x, 17900, 0, 12888, 174000,
            [("MC01", 2, 45000, 90000, false), ("MC01", 1, 45000, 40050, true), ("MC09", 1, 30000, 26700, true), ("DU02", 1, 25000, 22250, true)]);
        TaoDon("B", "MangDi", "2031-03-03T19:30:00", "ChuyenKhoan", _x, _x, 0, 5000, 18000, 243000, [("LN01", 1, 220000, 220000, false)]);
        TaoDon("C", "GiaoHang", "2031-03-04T23:59:59.997", "The", _admin, _admin, 0, 15000, 5200, 70200, [("BP01", 1, 50000, 50000, false)]);
        TaoDon("D", "TaiCho", "2031-03-03T10:00:00", "TienMat", _x, _x, 0, 0, 8000, 108000, [("BP01", 2, 50000, 100000, false)],
            0, _x, "2031-03-05T11:00:00");
        TaoDon("E", "TaiCho", null, "", _phucVu, 0, 0, 0, 800, 0, [("DU08", 1, 10000, 10000, false)], 1);
        TaoDon("F", "TaiCho", null, "", _phucVu, 0, 0, 0, 800, 0, [("DU08", 1, 10000, 10000, false)], 0, _admin, "2031-03-04T08:00:00");
    }

    private void TaoCa(int ma, string mo, decimal dauCa, string? dong = null, decimal duKien = 0) => Chay($"""
        INSERT dbo.CaLam (MaThuNgan, MoLuc, TienDauCa, DongLuc, TienDuKien, TienDem) VALUES ({ma}, '{mo}', {dauCa},
            {(dong is null ? "NULL, NULL, NULL" : $"'{dong}', {duKien}, {duKien}")})
        """);

    [CanSqlServerFact]
    public void DoanhThuNgay_KhopTinhTay_KeCaNgayTrong()
    {
        TaoDonMau();
        Assert.Equal(
        [
            new DoanhThuNgay(T2, 2, 179000 + 220000, 17900, 5000, 12888 + 18000, 12, 417000, 386112),
            new DoanhThuNgay(T2.AddDays(1), 1, 50000, 0, 15000, 5200, 0, 70200, 65000),
            new DoanhThuNgay(T4, 0, 0, 0, 0, 0, 0, 0, 0)
        ], _baoCao.LayDoanhThuNgay(T2, T4));
        Assert.Equal(1096, _baoCao.LayDoanhThuNgay(T2, T2.AddDays(1095)).Count);
    }

    [CanSqlServerFact]
    public void MonBanChay_CongThanhTien_TachPhanTrongCombo()
    {
        TaoDonMau();
        var mon = _baoCao.LayMonBanChay(T2, T4);
        Assert.Equal(("MC01", 3, 1, 130050m), (mon[0].KyHieu, mon[0].SoLuong, mon[0].SoLuongTrongCombo, mon[0].TienMon));
        // Phở chỉ tính đơn C, hai tô của đơn D đã bị hủy.
        Assert.Equal((1, 50000m), mon.Where(m => m.KyHieu == "BP01").Select(m => (m.SoLuong, m.TienMon)).Single());
        Assert.Equal(449000, mon.Sum(m => m.TienMon));
        Assert.Equal(2, _baoCao.LayMonBanChay(T2, T4, 2).Count);
    }

    [CanSqlServerFact]
    public void DoanhThuNhanVien_TongLapBangTongThu()
    {
        TaoDonMau();
        var ds = _baoCao.LayDoanhThuNhanVien(T2, T4);
        var x = ds.Single(d => d.HoTen == "x");
        Assert.Equal((1, 243000m, 2, 417000m, 174000m, 243000m, 0m, 1),
            (x.SoDonLap, x.DoanhThuLap, x.SoDonThu, x.DoanhThuThu, x.TienMat, x.ChuyenKhoan, x.The, x.SoDonHuy));
        Assert.Equal((1, 174000m, 0), ds.Where(d => d.HoTen == "pv").Select(d => (d.SoDonLap, d.DoanhThuLap, d.SoDonThu)).Single());
        Assert.Equal(487200, ds.Sum(d => d.DoanhThuLap));
        Assert.Equal(487200, ds.Sum(d => d.DoanhThuThu));
    }

    [CanSqlServerFact]
    public void DonHuy_LocTheoNgayHuy_PhanBietDaTraTien()
    {
        TaoDonMau();
        Assert.Empty(_baoCao.LayDonHuy(T2, T2));
        var ds = _baoCao.LayDonHuy(T2, T4);
        Assert.Equal([(TienTo + "F", 0m, "", 10800m), (TienTo + "D", 108000m, "TienMat", 108000m)],
            ds.Select(d => (d.SoDon, d.TienHoan, d.HinhThuc, d.GiaTriDon)));
        Assert.Equal(("khách đổi ý", "x"), (ds[1].LyDoHuy, ds[1].NguoiHuy));
    }

    [CanSqlServerFact]
    public void TongQuan_CacBieuDoCungCongRaMotTong()
    {
        TaoDonMau();
        var so = _baoCao.LayTongQuan(T2, T4, 8);
        Assert.Equal((24, 3, 7, 3), (so.TheoGio.Count, so.TheoNgay.Count, so.TheoThu.Count, so.TheoLoaiDon.Count));
        Assert.Equal((174000m, 243000m, 70200m), (so.TheoGio[9].Tien, so.TheoGio[19].Tien, so.TheoGio[23].Tien));
        Assert.Equal((417000m, 70200m), (so.TheoThu[0].Tien, so.TheoThu[1].Tien));
        Assert.Equal([("TaiCho", 1, 174000m), ("MangDi", 1, 243000m), ("GiaoHang", 1, 70200m)],
            so.TheoLoaiDon.Select(m => (m.Ten, m.SoLuong, m.Tien)));
        Assert.All(new[] { so.TheoGio.Sum(m => m.Tien), so.TheoThu.Sum(m => m.Tien), so.TheoLoaiDon.Sum(m => m.Tien), so.TheoNgay.Sum(m => m.DoanhThu) },
            tong => Assert.Equal(487200, tong));
        Assert.Equal(449000, so.TheoNhomMon.Sum(m => m.Tien));
    }

    [CanSqlServerFact]
    public void HomNay_HomQua_DungDonVuaTao()
    {
        var truoc = _baoCao.LayHomNay();
        var nay = truoc.Nay.Ngay.ToString("yyyy-MM-dd");
        var qua = truoc.HomQua.Ngay.ToString("yyyy-MM-dd");
        TaoDon("N1", "TaiCho", nay + "T00:00:00", "TienMat", _x, _x, 0, 0, 4000, 54000, [("BP01", 1, 50000, 50000, false)]);
        TaoDon("N2", "TaiCho", qua + "T23:59:59", "TienMat", _x, _x, 0, 0, 0, 50000, [("BP01", 1, 50000, 50000, false)], 0, _x, nay + "T00:00:01");
        TaoDon("N3", "TaiCho", qua + "T23:59:59", "The", _x, _x, 0, 0, 0, 30000, [("MC09", 1, 30000, 30000, false)]);
        var sau = _baoCao.LayHomNay();
        Assert.Equal((4000m, 50000m), (sau.Nay.TienVat - truoc.Nay.TienVat, sau.Nay.DoanhThuTruocVat - truoc.Nay.DoanhThuTruocVat));
        Assert.Equal((1, 54000m, 1, 50000m), (sau.Nay.SoDon - truoc.Nay.SoDon, sau.Nay.DoanhThu - truoc.Nay.DoanhThu,
            sau.Nay.SoDonHuy - truoc.Nay.SoDonHuy, sau.Nay.TienHoan - truoc.Nay.TienHoan));
        Assert.Equal((1, 30000m, 0), (sau.HomQua.SoDon - truoc.HomQua.SoDon, sau.HomQua.DoanhThu - truoc.HomQua.DoanhThu,
            sau.HomQua.SoDonHuy - truoc.HomQua.SoDonHuy));
    }

    [CanSqlServerFact]
    public void Ca_HuyDonCaTruoc_TruVaoCaDangMo_KhongDoiCaDaChot()
    {
        TaoCa(_x, "2031-03-03T08:00:00", 500000, "2031-03-03T14:00:00", 782000);
        TaoCa(_x, "2031-03-05T08:00:00", 500000);
        TaoCa(_y, "2031-03-05T08:00:00", 200000);
        TaoDonMau();
        // G: X thu, Chủ quán hủy, trừ vào ca của X. H: X thu, Y hủy, tiền ra từ két của Y.
        TaoDon("G", "TaiCho", "2031-03-05T09:00:00", "TienMat", _x, _x, 0, 0, 0, 54000, [("BP01", 1, 54000, 54000, false)], 0, _admin, "2031-03-05T09:30:00");
        TaoDon("H", "TaiCho", "2031-03-05T09:00:00", "TienMat", _x, _x, 0, 0, 0, 20000, [("DU01", 1, 20000, 20000, false)], 0, _y, "2031-03-05T09:40:00");

        var ca = _ca.LayCaCuaNguoi(_x, 30);
        var (moi, cu) = (ca[0], ca[1]);
        // 500.000 + 174.000 (A) + 108.000 (D, lúc đó chưa hủy) = 782.000, đúng số đã chốt.
        Assert.Equal((1, 174000m, 282000m, 0m, 782000m), (cu.SoDon, cu.DoanhThu, cu.TienMatThu, cu.TienMatHoan, cu.TienDuKien));
        Assert.Equal(cu.TienDuKien, cu.TienDauCa + cu.TienMatThu - cu.TienMatHoan);
        // 500.000 + 54.000 + 20.000 - 108.000 (D) - 54.000 (G) = 412.000
        Assert.Equal((0, 0m, 74000m, 162000m, 412000m), (moi.SoDon, moi.DoanhThu, moi.TienMatThu, moi.TienMatHoan, moi.TienDuKien));
        Assert.Equal((20000m, 180000m), (_ca.LayCaCuaNguoi(_y, 30)[0].TienMatHoan, _ca.LayCaCuaNguoi(_y, 30)[0].TienDuKien));

        // B thu lúc 19:30 sau khi đã chốt ca, C do Chủ quán thu.
        Assert.Equal(new ThuNgoaiCa(1, 243000, 0), _ca.LayThuNgoaiCa(T2, T4, _x));
        Assert.Equal(new ThuNgoaiCa(2, 313200, 0), _ca.LayThuNgoaiCa(T2, T4));
    }

    [CanSqlServerFact]
    public void Ca_MoVaChot_LechTienPhaiCoLyDo()
    {
        Assert.Null(_caService.MoCa(_x, 500000));
        Assert.NotNull(_caService.MoCa(_x, 100000));
        var ca = _caService.LayCaCuaToi(_x).DangMo!;
        Assert.Null(_caService.LayCaCuaToi(_y).DangMo);
        Assert.NotNull(_caService.ChotCa(_y, ca.MaCa, 500000, "").ThongBao); // không chốt được ca người khác

        var thieu = _caService.ChotCa(_x, ca.MaCa, 480000, "   ");
        Assert.Equal((true, 500000m), (thieu.CanLyDo, thieu.TienDuKien));
        Assert.NotNull(_caService.LayCaCuaToi(_x).DangMo);

        Assert.Null(_caService.ChotCa(_x, ca.MaCa, 480000, " thối nhầm ").ThongBao);
        var daChot = Assert.Single(_caService.LayCaCuaToi(_x).DaChot);
        Assert.Equal((-20000m, "thối nhầm"), (daChot.ChenhLech, daChot.LyDoLech));
        Assert.NotNull(_caService.ChotCa(_x, ca.MaCa, 500000, "").ThongBao); // đã chốt rồi

        Assert.Null(_caService.MoCa(_x, 0));
        Assert.Null(_caService.ChotCa(_x, _caService.LayCaCuaToi(_x).DangMo!.MaCa, 0, "").ThongBao); // khớp thì không cần lý do
    }

    [CanSqlServerFact]
    public void DangMoCa_ChuaKhoa_ChuaDoiVaiTro_ChotXongThiDuoc()
    {
        var (nhanVien, kho) = TaoNhanVienService();
        Assert.Null(_caService.MoCa(_x, 100000));
        Assert.Contains("đang mở ca", nhanVien.DatTrangThai(_admin, _x, false)?.ThongBao);
        var (moi, cu) = (kho.LayTheoMa(_x)!, kho.LayTheoMa(_x)!);
        moi.VaiTro = VaiTro.PhucVu;
        Assert.Equal(KetQuaLuu.DangMoCa, kho.CapNhatThongTin(moi, cu, _admin));
        Assert.True(kho.LayTheoMa(_x) is { TrangThai: true, VaiTro: VaiTro.ThuNgan });

        // Sửa thông tin khác, và khóa người không có ca, thì vẫn được.
        (moi.VaiTro, moi.DiaChi) = (VaiTro.ThuNgan, "Địa chỉ mới");
        Assert.Equal(KetQuaLuu.ThanhCong, kho.CapNhatThongTin(moi, cu, _admin));
        Assert.Null(nhanVien.DatTrangThai(_admin, _y, false));

        Assert.Null(_caService.ChotCa(_x, _caService.LayCaCuaToi(_x).DangMo!.MaCa, 100000, "").ThongBao);
        Assert.Null(nhanVien.DatTrangThai(_admin, _x, false));
    }

    [CanSqlServerFact]
    public void KhoaVaChotCaThay_LechTinhVaoCaCuaThuNgan_NhatKyGhiChuQuan()
    {
        var (nhanVien, kho) = TaoNhanVienService();
        Assert.Null(_caService.MoCa(_x, 500000));
        var ca = nhanVien.LayCaDangMo(_admin, _x)!;

        // Số phải có đã đổi so với lúc Chủ quán xem: chưa chốt, chưa khóa, trả số mới.
        var cuRoi = nhanVien.KhoaVaChotCaThay(_admin, ca with { TienDuKien = 400000 }, 480000, "bỏ về");
        Assert.Equal((true, 500000m), (cuRoi.ThongBao is not null, cuRoi.TienDuKien));
        Assert.NotNull(nhanVien.LayCaDangMo(_admin, _x));
        Assert.True(kho.LayTheoMa(_x)!.TrangThai);

        Assert.Null(nhanVien.KhoaVaChotCaThay(_admin, ca, 480000, " bỏ về giữa ca ").ThongBao);
        var daChot = Assert.Single(_ca.LayCaCuaNguoi(_x, 5));
        Assert.Equal((_x, false, -20000m, "bỏ về giữa ca"), (daChot.MaThuNgan, daChot.DangMo, daChot.ChenhLech, daChot.LyDoLech));
        Assert.False(kho.LayTheoMa(_x)!.TrangThai);
        Assert.NotNull(nhanVien.KhoaVaChotCaThay(_admin, ca, 480000, "lần hai").ThongBao);

        string? NhatKy(string cot, string loai) => (string?)Chay(
            $"SELECT TOP 1 {cot} FROM dbo.NhatKy WHERE Loai = '{loai}' AND MaNguoi = {_admin} ORDER BY MaNhatKy DESC");
        Assert.Contains("Két thiếu 20.000", NhatKy("DoiTuong", "ChotCaThay"));
        Assert.Equal("bỏ về giữa ca", NhatKy("LyDo", "ChotCaThay"));
        Assert.Contains(TienTo + "x", NhatKy("DoiTuong", "KhoaTaiKhoan"));

        // Mở khóa lại thì mở ca mới được bình thường.
        Assert.Null(nhanVien.DatTrangThai(_admin, _x, true));
        Assert.Null(_caService.MoCa(_x, 0));
    }

    /// <summary>Thu ngân mở ca đúng lúc Chủ quán khóa: không bao giờ có tài khoản đã khóa mà ca còn mở.</summary>
    [CanSqlServerFact]
    public async Task MoCaVaKhoaCungLuc_KhongDeLaiCaTreo()
    {
        var (nhanVien, kho) = TaoNhanVienService();
        for (var lan = 0; lan < 25; lan++)
        {
            using var vach = new Barrier(2);
            var mo = Task.Run(() =>
            {
                vach.SignalAndWait();
                try { return _caService.MoCa(_x, 0) is null; }
                catch (KhongDuQuyenException) { return false; }
            });
            var khoa = Task.Run(() => { vach.SignalAndWait(); return nhanVien.DatTrangThai(_admin, _x, false) is null; });
            Assert.True(await mo ^ await khoa);
            if (await mo)
                Assert.Null(_caService.ChotCa(_x, _caService.LayCaCuaToi(_x).DangMo!.MaCa, 0, "").ThongBao);
            else
                Assert.Null(nhanVien.DatTrangThai(_admin, _x, true));
        }
    }

    private (NhanVienService, NguoiDungRepository) TaoNhanVienService()
    {
        var kho = new NguoiDungRepository(_db);
        return (new NhanVienService(kho, new AuthService(kho), _ca), kho);
    }

    [CanSqlServerFact]
    public async Task Ca_MoCungLucTrenHaiMay_ChiMotCaDuocMo()
    {
        for (var lan = 0; lan < 20; lan++)
        {
            using var vach = new Barrier(2);
            Task<string?> Mo() => Task.Run(() => { vach.SignalAndWait(); return _caService.MoCa(_x, 0); });
            var ketQua = await Task.WhenAll(Mo(), Mo());
            Assert.Single(ketQua, k => k is null);
            Assert.Null(_caService.ChotCa(_x, _caService.LayCaCuaToi(_x).DangMo!.MaCa, 0, "").ThongBao);
        }
    }

    [CanSqlServerFact]
    public void Csdl_KhongNhanCaLechTienMaThieuLyDo() =>
        Assert.Throws<LoiCsdlException>(() => Chay($"""
            INSERT dbo.CaLam (MaThuNgan, MoLuc, TienDauCa, DongLuc, TienDuKien, TienDem)
            VALUES ({_x}, '2031-01-01', 0, '2031-01-02', 100, 90)
            """));

    [CanSqlServerFact]
    public void ThuNganChuaMoCa_KhongThuDuocTien_DonConNguyen_ChuQuanThiDuoc()
    {
        var banHang = new DonHangService(new DonHangRepository(_db), new NguoiDungRepository(_db));
        var thucDon = banHang.LayThucDon();
        var don = new DonHang { TyLeVat = thucDon.Quan.TyLeVat };
        DonHangService.ThemMon(don, thucDon.Mon.First(m => m.ConHang));
        TinhTienService.Tinh(don);
        int SoDon() => (int)Chay("SELECT COUNT(*) FROM dbo.DonHang")!;
        var truoc = SoDon();

        Assert.Throws<ChuaMoCaException>(() => banHang.KiemTraTruocKhiThanhToan(don, _x));
        Assert.Throws<ChuaMoCaException>(() => banHang.ThanhToan(don, HinhThucThanhToan.The, 0, _x));
        Assert.Equal(truoc, SoDon()); // Không ghi dở dang.
        Assert.Null(_caService.MoCa(_y, 0)); // Ca của người khác không tính.
        Assert.Throws<ChuaMoCaException>(() => banHang.ThanhToan(don, HinhThucThanhToan.The, 0, _x));
        banHang.KiemTraTruocKhiThanhToan(don, _admin);

        // Mở ca xong, chính đơn đó thu được ngay.
        Assert.Null(_caService.MoCa(_x, 100000));
        var ma = banHang.ThanhToan(don, HinhThucThanhToan.The, 0, _x).MaDonHang;
        try
        {
            var ca = _caService.LayCaCuaToi(_x).DangMo!;
            Assert.Equal(1, ca.SoDon);
            Assert.Null(_caService.ChotCa(_x, ca.MaCa, 100000, "").ThongBao);
            Assert.Throws<ChuaMoCaException>(() => banHang.KiemTraTruocKhiThanhToan(don, _x));
        }
        finally
        {
            Chay($"UPDATE dbo.DonHang SET SoDon = '{TienTo}that{ma}' WHERE MaDonHang = {ma}");
        }
    }

    /// <summary>Hai máy cùng tài khoản: một máy thu tiền, một máy chốt ca. Tiền đã thu phải nằm trong số của ca, không có khóa chéo.</summary>
    [CanSqlServerFact]
    public async Task ThuTienVaChotCaCungLuc_KhongDonNaoLotNgoaiCa()
    {
        var banHang = new DonHangService(new DonHangRepository(_db), new NguoiDungRepository(_db));
        var thucDon = banHang.LayThucDon();
        var dsDon = new List<int>();
        try
        {
            for (var lan = 0; lan < 25; lan++)
            {
                var don = new DonHang { TyLeVat = thucDon.Quan.TyLeVat };
                DonHangService.ThemMon(don, thucDon.Mon.First(m => m.ConHang));
                TinhTienService.Tinh(don);
                Assert.Null(_caService.MoCa(_x, 0));
                var maCa = _caService.LayCaCuaToi(_x).DangMo!.MaCa;
                using var vach = new Barrier(2);
                var thu = Task.Run(() =>
                {
                    vach.SignalAndWait();
                    try { return banHang.ThanhToan(don, HinhThucThanhToan.TienMat, 9_000_000, _x); }
                    catch (ChuaMoCaException) { return null; }
                });
                var chot = Task.Run(() => { vach.SignalAndWait(); return _caService.ChotCa(_x, maCa, 1, "thử"); });
                await Task.WhenAll(thu, chot);
                if (thu.Result is { } daThu)
                    dsDon.Add(daThu.MaDonHang);
                Assert.Null(chot.Result.ThongBao);

                var ca = _caService.LayCaCuaToi(_x).DaChot[0];
                Assert.Equal(thu.Result?.ThanhToan!.Thu.CanThu ?? 0, ca.TienDuKien);
                Assert.Equal(ca.TienDuKien, ca.TienMatThu);
            }
            Assert.Equal(0, _caService.LayCaCuaToi(_x).NgoaiCaHomNay.SoDon);
        }
        finally
        {
            foreach (var ma in dsDon)
                Chay($"UPDATE dbo.DonHang SET SoDon = '{TienTo}that{ma}' WHERE MaDonHang = {ma}");
        }
    }

    /// <summary>Két chỉ đổi khi trả lại tiền mặt, bất kể khách đã trả bằng gì; tiền trừ vào ca đang mở lúc hủy.</summary>
    [CanSqlServerFact]
    public void HuyDon_CachTraLai_QuyetDinhTienTrongKet()
    {
        var kho = new DonHangRepository(_db);
        TaoCa(_x, "2031-03-05T08:00:00", 500000);
        TaoCa(_y, "2031-03-06T08:00:00", 200000);
        foreach (var (ten, cach) in new[] { ("M1", "TienMat"), ("M2", "TienMat"), ("K1", "ChuyenKhoan"), ("K2", "ChuyenKhoan"), ("M3", "TienMat") })
            TaoDon(ten, "TaiCho", "2031-03-05T09:00:00", cach, _x, _x, 0, 0, 0, 50000, [("BP01", 1, 50000, 50000, false)]);
        void Huy(string ten, HinhThucThanhToan cach, int nguoi)
        {
            var don = kho.LayTheoMa(Convert.ToInt32(Chay($"SELECT MaDonHang FROM dbo.DonHang WHERE SoDon = '{TienTo}{ten}'")))!;
            Assert.True(kho.Huy(don, "thử", nguoi, new KhoanHoan(cach, 50000)));
        }
        decimal Hoan(int nguoi) => _ca.LayCaCuaNguoi(nguoi, 1)[0].TienMatHoan;

        Huy("M1", HinhThucThanhToan.ChuyenKhoan, _x);
        Assert.Equal((0m, 0m), (Hoan(_x), Hoan(_y)));
        Huy("K1", HinhThucThanhToan.TienMat, _x);
        Assert.Equal((50000m, 0m), (Hoan(_x), Hoan(_y)));
        Huy("M2", HinhThucThanhToan.TienMat, _y); // Người hủy đang mở ca thì tiền ra từ két của họ.
        Assert.Equal((50000m, 50000m), (Hoan(_x), Hoan(_y)));
        Huy("K2", HinhThucThanhToan.TienMat, _admin); // Chủ quán không có ca: két của người đã thu.
        Assert.Equal((100000m, 50000m), (Hoan(_x), Hoan(_y)));
        Assert.Equal(500000m + 150000 - 100000, _ca.LayCaCuaNguoi(_x, 1)[0].TienDuKien);

        // Ca của người thu đã chốt: trừ vào ca đang mở, ca đã chốt giữ nguyên.
        Chay($"UPDATE dbo.CaLam SET DongLuc = '2031-03-07', TienDuKien = 550000, TienDem = 550000 WHERE MaThuNgan = {_x}");
        Assert.Throws<ChuaMoCaException>(() => Huy("M3", HinhThucThanhToan.TienMat, _x));
        Huy("M3", HinhThucThanhToan.TienMat, _admin);
        Assert.Equal((100000m, 100000m), (Hoan(_x), Hoan(_y)));
        Assert.Equal(550000, _ca.LayCaCuaNguoi(_x, 1)[0].TienDuKien);
    }

    [CanSqlServerFact]
    public void DonChuaThu_DemMoiDonNhap_ChiLietKeVaiDon()
    {
        var truoc = _ca.LayDonChuaThu(2);
        TaoDonMau(); // Chỉ đơn E là đơn nháp.
        var sau = _ca.LayDonChuaThu(2);
        Assert.Equal((truoc.SoDon + 1, truoc.TongTien + 10800), (sau.SoDon, sau.TongTien));
        Assert.Contains(_ca.LayDonChuaThu(1000).DanhSach, d => d.SoDon == TienTo + "E" && d.TongTien == 10800);
        Assert.True(sau.DanhSach.Count <= 2);
        Assert.Throws<KhongDuQuyenException>(() => _caService.LayDonChuaThu(_phucVu));
    }

    /// <summary>Bán hàng bằng đúng dịch vụ của màn hình lên đơn, rồi so báo cáo và tiền trong ca với số trên đơn.</summary>
    [CanSqlServerFact]
    public void DonThat_LenDon_ThanhToan_Huy_KhopBaoCaoVaCa()
    {
        var banHang = new DonHangService(new DonHangRepository(_db), new NguoiDungRepository(_db));
        var thucDon = banHang.LayThucDon();
        DonHang Don(int soCombo)
        {
            var don = new DonHang { TyLeVat = thucDon.Quan.TyLeVat };
            DonHangService.ThemMon(don, thucDon.Mon.First(m => m.ConHang), null, 3);
            for (var i = 0; i < soCombo; i++)
                DonHangService.ThemCombo(don, thucDon.Combo.First(c => c.ConHang));
            TinhTienService.Tinh(don);
            return don;
        }

        var truoc = _baoCao.LayHomNay().Nay;
        var phanTruoc = _baoCao.LayMonBanChay(truoc.Ngay, truoc.Ngay).Sum(m => m.SoLuong);
        var dsDon = new List<int>();
        Assert.Null(_caService.MoCa(_x, 300000));
        try
        {
            // Phục vụ lưu nháp, Thu ngân mở ra thu tiền mặt.
            var nhap = banHang.LuuNhap(Don(2), _phucVu);
            dsDon.Add(nhap.MaDonHang);
            var a = banHang.ThanhToan(banHang.MoNhap(nhap.MaDonHang, _x).Don, HinhThucThanhToan.TienMat, 9_000_000, _x);
            var b = banHang.ThanhToan(Don(0), HinhThucThanhToan.ChuyenKhoan, 0, _x);
            var c = banHang.ThanhToan(Don(1), HinhThucThanhToan.TienMat, 9_000_000, _x);
            dsDon.AddRange([b.MaDonHang, c.MaDonHang]);
            decimal Thu(DonHang d) => d.ThanhToan!.Thu.CanThu;

            var ca = _caService.LayCaCuaToi(_x).DangMo!;
            Assert.Equal((3, Thu(a) + Thu(b) + Thu(c), 300000 + Thu(a) + Thu(c)), (ca.SoDon, ca.DoanhThu, ca.TienDuKien));

            banHang.Huy(c, "Khách trả món", _x, HinhThucThanhToan.TienMat);
            ca = _caService.LayCaCuaToi(_x).DangMo!;
            Assert.Equal((2, Thu(a) + Thu(b), Thu(c), 300000 + Thu(a)), (ca.SoDon, ca.DoanhThu, ca.TienMatHoan, ca.TienDuKien));

            var sau = _baoCao.LayHomNay().Nay;
            Assert.Equal((2, Thu(a) + Thu(b), 1, Thu(c)), (sau.SoDon - truoc.SoDon, sau.DoanhThu - truoc.DoanhThu,
                sau.SoDonHuy - truoc.SoDonHuy, sau.TienHoan - truoc.TienHoan));
            var phanTrongCombo = 2 * a.Combo[0].Mon.Sum(m => m.SoLuong);
            Assert.Equal(6 + phanTrongCombo, _baoCao.LayMonBanChay(truoc.Ngay, truoc.Ngay).Sum(m => m.SoLuong) - phanTruoc);
            var nv = _baoCao.LayDoanhThuNhanVien(truoc.Ngay, truoc.Ngay);
            Assert.Equal((1, Thu(a), 0), nv.Where(n => n.HoTen == "pv").Select(n => (n.SoDonLap, n.DoanhThuLap, n.SoDonThu)).Single());
            Assert.Equal((2, Thu(a) + Thu(b), Thu(a), 1), nv.Where(n => n.HoTen == "x").Select(n => (n.SoDonThu, n.DoanhThuThu, n.TienMat, n.SoDonHuy)).Single());
            var huy = _baoCao.LayDonHuy(truoc.Ngay, truoc.Ngay).Single(d => d.SoDon == c.SoDon);
            Assert.Equal(("Khách trả món", "x", Thu(c)), (huy.LyDoHuy, huy.NguoiHuy, huy.TienHoan));

            Assert.Null(_caService.ChotCa(_x, ca.MaCa, 300000 + Thu(a), "").ThongBao);
        }
        finally
        {
            // Đổi tiền tố để Dispose xóa các đơn này cùng tài khoản thử.
            foreach (var ma in dsDon)
                Chay($"UPDATE dbo.DonHang SET SoDon = '{TienTo}that{ma}' WHERE MaDonHang = {ma}");
        }
    }

    [CanSqlServerFact]
    public void TaiKhoanMang_ChiDocGhiBang_VanGoiDuocBaoCaoVaChotCa()
    {
        // Người dùng không login có đúng các quyền mà QuanLyCsdl.DatTaiKhoanMang cấp.
        const string ten = "test_bc_mang";
        Chay($"DROP USER IF EXISTS {ten}; CREATE USER {ten} WITHOUT LOGIN; ALTER ROLE db_datareader ADD MEMBER {ten}; ALTER ROLE db_datawriter ADD MEMBER {ten}");
        try
        {
            Assert.Null(_caService.MoCa(_x, 0));
            var ma = _caService.LayCaCuaToi(_x).DangMo!.MaCa;
            Chay($"""
                EXECUTE AS USER = '{ten}';
                EXEC dbo.ChotCa {ma}, {_x}, 0, N'';
                EXEC dbo.TongQuanBieuDo '2031-01-01', '2031-01-02';
                REVERT;
                """);
            Assert.Single(_caService.LayCaCuaToi(_x).DaChot);
        }
        finally
        {
            Chay($"DROP USER IF EXISTS {ten}");
        }
    }
}
