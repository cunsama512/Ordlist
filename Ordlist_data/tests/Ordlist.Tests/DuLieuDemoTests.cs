using Microsoft.Data.SqlClient;
using Ordlist.Business.Services;
using Ordlist.Core.BanHang;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.Data;
using Ordlist.Data.Repositories;
using Ordlist.UI.Demo;

namespace Ordlist.Tests;

/// <summary>Chạy trên CSDL ORDLIST_DEMO thật, vì phần demo chỉ chịu làm việc với đúng tên này. Xóa sau khi xong.</summary>
public sealed class DuLieuDemoTests : IDisposable
{
    private readonly string _chuoi = new SqlConnectionStringBuilder(
        Environment.GetEnvironmentVariable("ORDLIST_TEST_DB") ?? DbHelper.ChuoiKetNoiMacDinh)
    {
        InitialCatalog = DuLieuDemo.TenCsdl,
        Pooling = false
    }.ConnectionString;

    public void Dispose()
    {
        if (Environment.GetEnvironmentVariable("ORDLIST_TEST_DB") is not null)
            Lay<int>("DROP DATABASE IF EXISTS ORDLIST_DEMO; SELECT 1", "master");
    }

    private T Lay<T>(string sql, string? csdl = null)
    {
        var chuoi = new SqlConnectionStringBuilder(_chuoi);
        chuoi.InitialCatalog = csdl ?? chuoi.InitialCatalog;
        using var ketNoi = new SqlConnection(chuoi.ConnectionString);
        ketNoi.Open();
        using var lenh = new SqlCommand(sql, ketNoi);
        return (T)lenh.ExecuteScalar();
    }

    private void Tao(DateTime? bayGio = null)
    {
        new KhoiTaoCsdl(_chuoi).ChuanBi(BanCaiDat.Demo);
        DuLieuDemo.ThemDonMau(_chuoi, bayGio);
    }

    [CanSqlServerFact]
    public void DonMau_KhopTien_TraiDuNgay_CaKhopBaoCao()
    {
        var bayGio = Lay<DateTime>("SELECT GETDATE()", "master").Date.AddHours(20);
        Tao(bayGio);

        Assert.Equal(31, Lay<int>("SELECT COUNT(DISTINCT CAST(NgayThanhToan AS DATE)) FROM dbo.ThanhToan"));
        Assert.InRange(Lay<int>("SELECT COUNT(*) FROM dbo.DonHang"), 600, 1100);
        Assert.True(Lay<DateTime>("SELECT MAX(NgayThanhToan) FROM dbo.ThanhToan") < bayGio);
        Assert.Equal(2, Lay<int>("SELECT COUNT(*) FROM dbo.DonHang WHERE TrangThai = 1 AND TrangThaiGiao = 0"));
        // Một đơn đang đi giao để thử bước thu tiền; đơn giao hàng đã thu thì đã giao xong.
        Assert.Equal(1, Lay<int>("SELECT COUNT(*) FROM dbo.DonHang WHERE TrangThai = 1 AND TrangThaiGiao = 1 AND NgayDiGiao IS NOT NULL"));
        Assert.Equal(0, Lay<int>("SELECT COUNT(*) FROM dbo.DonHang WHERE LoaiDon = N'GiaoHang' AND TrangThai = 2 AND (TrangThaiGiao <> 2 OR NgayGiao IS NULL)"));
        Assert.True(Lay<int>("SELECT COUNT(*) FROM dbo.vw_DonHuy WHERE TienHoan > 0 AND LyDoHuy <> N''") > 3);
        Assert.True(Lay<int>("SELECT COUNT(*) FROM dbo.DonHangCombo") > 10);

        // Dòng món cộng lại đúng bằng tạm tính, tiền thu đúng bằng tổng cộng làm tròn.
        Assert.Equal(0, Lay<int>(
            """
            SELECT COUNT(*) FROM dbo.DonHang d
            WHERE d.TamTinh <> (SELECT SUM(ThanhTien) FROM dbo.ChiTietDonHang c WHERE c.MaDonHang = d.MaDonHang)
               OR d.TongPhuPhi <> ISNULL((SELECT SUM(ThanhTienPhuPhi) FROM dbo.ChiTietPhuPhi p WHERE p.MaDonHang = d.MaDonHang), 0)
               OR d.TongTien <> d.TamTinh - d.TienGiam + d.TongPhuPhi + d.TienVAT
            """));
        Assert.Equal(0, Lay<int>("SELECT COUNT(*) FROM dbo.ThanhToan t JOIN dbo.DonHang d ON d.MaDonHang = t.MaDonHang WHERE d.MaDonHang > 1 AND t.SoTienCanThu <> d.TongTien + t.TienLamTron"));
        Assert.Equal(1, Lay<int>("SELECT COUNT(DISTINCT TyLeVAT) FROM dbo.DonHang WHERE MaDonHang > 1"));
        Assert.Equal(10m, Lay<decimal>("SELECT MAX(TyLeVAT) FROM dbo.DonHang"));

        // Số dự kiến của ca phải đúng bằng số mà báo cáo tự tính; không có ca nào đang mở; mọi đơn nằm trong một ca.
        Assert.Equal(0, Lay<int>("SELECT COUNT(*) FROM dbo.vw_CaLam WHERE TienDuKien <> TienDauCa + TienMatThu - TienMatHoan OR DongLuc IS NULL"));
        Assert.True(Lay<int>("SELECT COUNT(*) FROM dbo.vw_CaLam WHERE ChenhLech <> 0") >= 3);
        Assert.Equal(0, Lay<int>(
            """
            SELECT COUNT(*) FROM dbo.ThanhToan t WHERE t.MaDonHang > 1 AND NOT EXISTS
                (SELECT 1 FROM dbo.CaLam c WHERE t.NgayThanhToan >= c.MoLuc AND t.NgayThanhToan < c.DongLuc)
            """));
    }

    [CanSqlServerFact]
    public void MoLai_KhongThemLan2_VaLapDonTiepDuoc()
    {
        Tao();
        var soDon = Lay<int>("SELECT COUNT(*) FROM dbo.DonHang");
        Tao();
        Assert.Equal(soDon, Lay<int>("SELECT COUNT(*) FROM dbo.DonHang"));

        var db = new DbHelper(_chuoi);
        var auth = new AuthService(new NguoiDungRepository(db));
        var phucVu = auth.DangNhap("phucvu", "123456").NguoiDung!;
        Assert.False(phucVu.PhaiDoiMatKhau);

        var service = new DonHangService(new DonHangRepository(db), new NguoiDungRepository(db));
        var thucDon = service.LayThucDon();
        var don = new DonHang { TyLeVat = thucDon.Quan.TyLeVat, BanHoacDiaChi = "Bàn 1" };
        DonHangService.ThemMon(don, thucDon.Mon.First(m => m.ConHang));
        TinhTienService.Tinh(don);
        var nhap = service.LuuNhap(don, phucVu.MaNguoiDung);
        var thuNgan = auth.DangNhap("thungan", "123456").NguoiDung!;
        Assert.Null(new CaLamService(new CaLamRepository(db), new NguoiDungRepository(db)).MoCa(thuNgan.MaNguoiDung, 500_000m));
        var daThu = service.ThanhToan(service.MoNhap(nhap.MaDonHang, thuNgan.MaNguoiDung).Don, HinhThucThanhToan.ChuyenKhoan, 0, thuNgan.MaNguoiDung);
        Assert.Equal(TrangThaiDon.DaThanhToan, daThu.TrangThai);
        // Đơn nháp có sẵn cũng thu tiền được, không bị báo đổi giá.
        var coSan = Lay<int>("SELECT MIN(MaDonHang) FROM dbo.DonHang WHERE TrangThai = 1 AND TrangThaiGiao = 0");
        var mo = service.MoNhap(coSan, thuNgan.MaNguoiDung);
        Assert.Empty(mo.ThayDoi);
        service.ThanhToan(mo.Don, HinhThucThanhToan.The, 0, thuNgan.MaNguoiDung);
    }

    private int DonDaThu(DateTime ngay) =>
        Lay<int>($"SELECT COUNT(*) FROM dbo.ThanhToan WHERE CAST(NgayThanhToan AS DATE) = '{ngay:yyyyMMdd}'");

    [CanSqlServerTheory]
    [InlineData(0.5)]
    [InlineData(5)]
    [InlineData(7.5)]
    [InlineData(9)]
    [InlineData(21)]
    public void MoVaoGioNao_HomNayCungCoDon_KhongCoDonTuongLai(double gio)
    {
        var bayGio = Lay<DateTime>("SELECT GETDATE()", "master").Date.AddHours(gio);
        Tao(bayGio);
        Assert.True(DonDaThu(bayGio) >= DuLieuDemo.SoDonHomNayItNhat);
        Assert.True(Lay<DateTime>("SELECT MAX(NgayThanhToan) FROM dbo.ThanhToan") < bayGio);
        Assert.Equal(0, Lay<int>(
            """
            SELECT COUNT(*) FROM dbo.ThanhToan t WHERE NOT EXISTS
                (SELECT 1 FROM dbo.CaLam c WHERE t.NgayThanhToan >= c.MoLuc AND t.NgayThanhToan < c.DongLuc)
            """));
        Assert.Equal(0, Lay<int>("SELECT COUNT(*) FROM dbo.vw_CaLam WHERE TienDuKien <> TienDauCa + TienMatThu - TienMatHoan"));
    }

    [CanSqlServerTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void MoLaiNgayKhac_BuDonMau_KhongDungDonVaCaCuaNguoiDung(bool coCaDangMo)
    {
        var hienTai = Lay<DateTime>("SELECT GETDATE()", "master");
        var ngayTao = hienTai.Date.AddDays(-4).AddHours(20);
        Tao(ngayTao);
        // Người dùng tự thử: một đơn nháp ngày hôm sau và có thể một ca quên chốt.
        Lay<int>($"UPDATE dbo.DonHang SET NgayDat = '{ngayTao.AddDays(1):yyyyMMdd HH:mm}' WHERE MaDonHang = (SELECT MAX(MaDonHang) FROM dbo.DonHang); SELECT 1");
        if (coCaDangMo)
            Lay<int>($"INSERT INTO dbo.CaLam (MaThuNgan, MoLuc, TienDauCa) VALUES (2, '{ngayTao.AddMinutes(5):yyyyMMdd HH:mm}', 500000); SELECT 1");
        var maCuoi = Lay<int>("SELECT MAX(MaDonHang) FROM dbo.DonHang");
        const string DauVet = "SELECT CHECKSUM_AGG(BINARY_CHECKSUM(MaDonHang, SoDon, NgayDat, TongTien, TrangThai)) FROM dbo.DonHang WHERE MaDonHang <= ";
        const string Ca = "SELECT CHECKSUM_AGG(BINARY_CHECKSUM(MaCa, MoLuc, DongLuc, TienDauCa, TienDuKien, TienMatThu, TienMatHoan)) FROM dbo.vw_CaLam WHERE MaCa <= ";
        var (donCu, maCa) = (Lay<int>(DauVet + maCuoi), Lay<int>("SELECT MAX(MaCa) FROM dbo.CaLam"));
        var caCu = Lay<int>(Ca + maCa);

        var moLai = hienTai.Date.AddHours(9);
        Tao(moLai);
        Assert.Equal(donCu, Lay<int>(DauVet + maCuoi));
        Assert.Equal(caCu, Lay<int>(Ca + maCa));
        Assert.Equal(0, DonDaThu(ngayTao.AddDays(1))); // Ngày người dùng đã có đơn thì để yên.
        Assert.True(DonDaThu(ngayTao.AddDays(2)) >= 10 && DonDaThu(ngayTao.AddDays(3)) >= 10);
        Assert.True(DonDaThu(moLai) >= DuLieuDemo.SoDonHomNayItNhat);
        Assert.Equal(coCaDangMo ? 1 : 0, Lay<int>("SELECT COUNT(*) FROM dbo.CaLam WHERE DongLuc IS NULL"));

        var tong = Lay<int>("SELECT COUNT(*) FROM dbo.DonHang");
        Tao(moLai.AddHours(3));
        Assert.Equal(tong, Lay<int>("SELECT COUNT(*) FROM dbo.DonHang")); // Mở lại trong ngày không thêm nữa.
    }

    [CanSqlServerFact]
    public void BanGuiThuTruoc_BoChuMau_GiuDonDaThu()
    {
        new KhoiTaoCsdl(_chuoi).ChuanBi(BanCaiDat.Demo);
        Lay<int>("UPDATE dbo.CauHinh SET TenQuan = N'[MẪU] Quán Ăn Nhà Mình', DiaChi = N'[MẪU] 12 Võ Văn Ngân'; UPDATE dbo.DonHang SET SoDon = '20261230-001'; SELECT 1");
        DuLieuDemo.ThemDonMau(_chuoi);
        Assert.Equal("Gọi món nhanh, tính tiền gọn", Lay<string>("SELECT Slogan FROM dbo.CauHinh"));
        Lay<int>("UPDATE dbo.CauHinh SET Slogan = NULL; SELECT 1");
        DuLieuDemo.ThemDonMau(_chuoi);
        Assert.Equal(1, Lay<int>("SELECT COUNT(*) FROM dbo.CauHinh WHERE Slogan IS NULL"));
        Assert.Equal("Ordlist|12 Võ Văn Ngân", Lay<string>("SELECT TenQuan + N'|' + DiaChi FROM dbo.CauHinh"));
        Assert.Equal(1, Lay<int>("SELECT COUNT(*) FROM dbo.DonHang WHERE MaDonHang = 1"));
    }

    [Fact]
    public void AnhMon_FileNaoCungGhiNguon()
    {
        var ungDung = typeof(DuLieuDemo).Assembly;
        using var reader = new StreamReader(ungDung.GetManifestResourceStream("anh-mon/NGUON_ANH.txt")!);
        var nguon = reader.ReadToEnd();
        var anh = ungDung.GetManifestResourceNames().Where(t => t.EndsWith(".jpg")).Select(Path.GetFileName).ToList();
        Assert.NotEmpty(anh);
        Assert.All(anh, ten => Assert.Contains($"{ten} - ", nguon));
    }

    [CanSqlServerFact]
    public void AnhMon_NapMotLan_ChoCaCsdlCu_GiuMonDaSua()
    {
        const string DemAnh = "SELECT COUNT(AnhMon) FROM dbo.MonAn";
        var soFile = typeof(DuLieuDemo).Assembly.GetManifestResourceNames().Count(t => t.EndsWith(".jpg"));
        Tao();
        Assert.Equal(soFile, Lay<int>(DemAnh)); // Mỗi file khớp ký hiệu một món.

        // CSDL demo tạo từ bản chưa có ảnh, và phở bò đã được người dùng sửa.
        Lay<int>("""
            DELETE FROM dbo.PhienBanCsdl WHERE TenCapNhat = N'demo_anh_mon_2';
            UPDATE dbo.MonAn SET AnhMon = NULL, PhienBan = CASE KyHieu WHEN 'BP01' THEN 2 ELSE 1 END; SELECT 1
            """);
        var soDon = Lay<int>("SELECT COUNT(*) FROM dbo.DonHang");
        Tao();
        Assert.Equal((soFile - 1, soDon), (Lay<int>(DemAnh), Lay<int>("SELECT COUNT(*) FROM dbo.DonHang")));
        Assert.Equal(0, Lay<int>("SELECT COUNT(AnhMon) FROM dbo.MonAn WHERE KyHieu = 'BP01'"));

        // Đã nạp rồi thì ảnh người dùng bỏ đi không tự hiện lại.
        Lay<int>("UPDATE dbo.MonAn SET AnhMon = NULL, PhienBan = 1; SELECT 1");
        Tao();
        Assert.Equal(0, Lay<int>(DemAnh));
    }

    [CanSqlServerFact]
    public void DatLai_KhiConKetNoiKhac_VeDungBanDau()
    {
        Tao();
        var soDon = Lay<int>("SELECT COUNT(*) FROM dbo.DonHang");
        Lay<int>("UPDATE dbo.CauHinh SET TenQuan = N'Đã sửa'; UPDATE dbo.MonAn SET DonGia = 1; SELECT 1");
        using var cuaSoKhac = new SqlConnection(_chuoi);
        cuaSoKhac.Open();

        DuLieuDemo.DatLai(_chuoi);
        Assert.Equal("Ordlist", Lay<string>("SELECT TenQuan FROM dbo.CauHinh"));
        Assert.True(Lay<decimal>("SELECT MIN(DonGia) FROM dbo.MonAn") > 1);
        Assert.InRange(Lay<int>("SELECT COUNT(*) FROM dbo.DonHang"), soDon - 5, soDon + 5);
        Assert.NotNull(DuLieuDemo.LucTao(_chuoi));
    }

    [Theory]
    [InlineData("ORDLIST")]
    [InlineData("ORDLIST_NHAHANG")]
    [InlineData("ORDLIST_DEMO_2")]
    public void CsdlKhac_BiTuChoi_KhongKetNoi(string ten)
    {
        // Server không tồn tại: nếu có thử kết nối thì lỗi sẽ khác.
        var chuoi = $"Server=khong-co-may-nay;Database={ten};Integrated Security=True;Connect Timeout=1";
        Assert.Contains("Chưa có gì thay đổi", Assert.Throws<LoiCsdlException>(() => DuLieuDemo.DatLai(chuoi)).Message);
        Assert.Contains("Chưa có gì thay đổi", Assert.Throws<LoiCsdlException>(() => DuLieuDemo.ThemDonMau(chuoi)).Message);
    }
}

public sealed class CanSqlServerTheoryAttribute : TheoryAttribute
{
    public CanSqlServerTheoryAttribute() => Skip = new CanSqlServerFactAttribute().Skip;
}
