using System.Text.RegularExpressions;
using Ordlist.Business.Services;
using Ordlist.Core.Enums;
using Ordlist.Core.Interfaces;
using Ordlist.Data;
using Ordlist.Data.Repositories;

namespace Ordlist.Tests;

public class MaKhoiPhucTests
{
    [Theory]
    [InlineData("", "2345-6789-BCFG-HJKM", "mat-khau-moi")]
    [InlineData("admin", " - ", "mat-khau-moi")]
    [InlineData("admin", "2345-6789", "mat-khau-moi")]
    [InlineData("admin", "2345-6789-BCFG-HJKM", "12345")]
    public void NhapThieu_BaoLoiMaKhongTinhLanThu(string ten, string ma, string matKhau)
    {
        // Kho là null: chạm tới CSDL là lỗi ngay.
        var ketQua = new MaKhoiPhucService(null!, null!).DatLaiMatKhau(ten, ma, matKhau);
        Assert.Null(ketQua.MaMoi);
        Assert.NotEmpty(ketQua.Loi);
        Assert.NotEqual(MaKhoiPhucService.SaiMa, ketQua.Loi);
    }
}

[Collection("SqlServer")]
public class MaKhoiPhucSqlServerTests : IClassFixture<CsdlTam>
{
    private const string MatKhauDau = "mat-khau-dau";
    private const string MatKhauMoi = "mat-khau-moi";
    private const string MaSai = "2222-2222-2222-2222";

    private readonly CsdlTam _csdl;
    private readonly AuthService _auth;
    private readonly MaKhoiPhucRepository _kho;
    private readonly MaKhoiPhucService _service;
    private readonly string _ten = "chu" + Guid.NewGuid().ToString("N")[..12];

    public MaKhoiPhucSqlServerTests(CsdlTam csdl)
    {
        _csdl = csdl;
        _auth = new AuthService(new NguoiDungRepository(csdl.Db));
        _kho = new MaKhoiPhucRepository(csdl.Db);
        _service = new MaKhoiPhucService(_kho, _auth);
        if (csdl.Db.ConnectionString.Length > 0)
            ThemTaiKhoan(_ten, VaiTro.ChuQuan);
    }

    private void ThemTaiKhoan(string ten, VaiTro vaiTro)
    {
        var (hash, salt) = Business.Security.MatKhauHasher.TaoHash(MatKhauDau);
        Assert.Equal(KetQuaLuu.ThanhCong, new NguoiDungRepository(_csdl.Db).Them(new()
        {
            HoTen = "Thử mã", TenDangNhap = ten, VaiTro = vaiTro, TrangThai = true, MatKhauHash = hash, MatKhauSalt = salt
        }, 1));
    }

    private string TaoMa()
    {
        var ma = _service.TaoMa(_ten, MatKhauDau).MaMoi;
        Assert.Matches(new Regex(@"\A[2-9B-Z]{4}(-[2-9B-Z]{4}){3}\z"), ma);
        return ma!;
    }

    private object? Cot(string cot) => _csdl.Doc($"SELECT {cot} FROM dbo.NguoiDung WHERE TenDangNhap = '{_ten}'");
    private void Chay(string cau) => _csdl.Doc(cau + $" WHERE TenDangNhap = '{_ten}'");

    [CanSqlServerFact]
    public void DungMa_DoiMatKhau_MaCuHetTacDung_MaMoiDungDuoc()
    {
        var ma = TaoMa();
        Assert.DoesNotContain(ma.Replace("-", ""), (string)Cot("MaKhoiPhucHash + MaKhoiPhucSalt")!);

        // Gõ chữ thường, cách nhóm bằng dấu cách vẫn nhận.
        var ketQua = _service.DatLaiMatKhau($" {_ten} ", ma.ToLowerInvariant().Replace('-', ' '), MatKhauMoi);
        Assert.NotNull(ketQua.MaMoi);
        Assert.NotEqual(ma, ketQua.MaMoi);
        Assert.False(_auth.DangNhap(_ten, MatKhauDau).ThanhCong);
        Assert.False(_auth.DangNhap(_ten, MatKhauMoi).NguoiDung!.PhaiDoiMatKhau);

        Assert.Equal(MaKhoiPhucService.SaiMa, _service.DatLaiMatKhau(_ten, ma, "mat-khau-khac").Loi);
        Assert.NotNull(_service.DatLaiMatKhau(_ten, ketQua.MaMoi!, "mat-khau-khac").MaMoi);
        Assert.True(_auth.DangNhap(_ten, "mat-khau-khac").ThanhCong);

        var nhatKy = $"FROM dbo.NhatKy WHERE DoiTuong = N'Thử mã ({_ten})'";
        Assert.Equal(2, _csdl.Doc($"SELECT COUNT(*) {nhatKy} AND Loai = 'KhoiPhucMatKhau'"));
        Assert.Equal(1, _csdl.Doc($"SELECT COUNT(*) {nhatKy} AND Loai = 'TaoMaKhoiPhuc'"));
        Assert.Equal(0, _csdl.Doc($"SELECT COUNT(*) {nhatKy} AND Loai <> 'ThemTaiKhoan' AND (GiaTriCu IS NOT NULL OR GiaTriMoi IS NOT NULL OR LyDo IS NOT NULL)"));
    }

    [CanSqlServerFact]
    public void Sai5Lan_PhaiCho_MaDungCungBiTuChoi_HetHanThiDungDuoc()
    {
        var ma = TaoMa();
        for (var lan = 1; lan < MaKhoiPhucService.SoLanThuToiDa; lan++)
            Assert.Equal(MaKhoiPhucService.SaiMa, _service.DatLaiMatKhau(_ten, MaSai, MatKhauMoi).Loi);
        Assert.Contains("15 phút", _service.DatLaiMatKhau(_ten, MaSai, MatKhauMoi).Loi);
        Assert.Contains("phút", _service.DatLaiMatKhau(_ten, ma, MatKhauMoi).Loi);
        Assert.True(_auth.DangNhap(_ten, MatKhauDau).ThanhCong); // Chỉ khóa việc nhập mã, đăng nhập vẫn được.

        Chay("UPDATE dbo.NguoiDung SET MaKhoiPhucKhoaDen = DATEADD(SECOND, -1, GETDATE())");
        Assert.Equal(MaKhoiPhucService.SaiMa, _service.DatLaiMatKhau(_ten, MaSai, MatKhauMoi).Loi);
        Assert.Equal((1, DBNull.Value), ((int)Cot("MaKhoiPhucSoLanSai")!, Cot("MaKhoiPhucKhoaDen")));
        Assert.NotNull(_service.DatLaiMatKhau(_ten, ma, MatKhauMoi).MaMoi);
        Assert.Equal(0, Cot("MaKhoiPhucSoLanSai"));
    }

    [CanSqlServerFact]
    public void NhapDungOLanCuoi_VanDuoc()
    {
        var ma = TaoMa();
        for (var lan = 1; lan < MaKhoiPhucService.SoLanThuToiDa; lan++)
            _service.DatLaiMatKhau(_ten, MaSai, MatKhauMoi);
        Assert.NotNull(_service.DatLaiMatKhau(_ten, ma, MatKhauMoi).MaMoi);
        Assert.Equal((0, DBNull.Value), ((int)Cot("MaKhoiPhucSoLanSai")!, Cot("MaKhoiPhucKhoaDen")));
    }

    [CanSqlServerFact]
    public void TenLa_ChuaCoMa_BiKhoa_KhongPhaiChuQuan_CungMotCauBaoLoi()
    {
        Assert.Equal(MaKhoiPhucService.SaiMa, _service.DatLaiMatKhau("khong-co", MaSai, MatKhauMoi).Loi);
        Assert.Equal(MaKhoiPhucService.SaiMa, _service.DatLaiMatKhau(_ten, MaSai, MatKhauMoi).Loi);

        var ma = TaoMa();
        Chay("UPDATE dbo.NguoiDung SET TrangThai = 0");
        Assert.Equal(MaKhoiPhucService.SaiMa, _service.DatLaiMatKhau(_ten, ma, MatKhauMoi).Loi);
        Chay("UPDATE dbo.NguoiDung SET TrangThai = 1, VaiTro = N'Thu ngân'");
        Assert.Equal(MaKhoiPhucService.SaiMa, _service.DatLaiMatKhau(_ten, ma, MatKhauMoi).Loi);
        Assert.True(_auth.DangNhap(_ten, MatKhauDau).ThanhCong);
    }

    [CanSqlServerFact]
    public void TaoMa_CanDungMatKhau_ChiChuQuan_MaCuHetTacDung()
    {
        Assert.Equal("Mật khẩu không đúng.", _service.TaoMa(_ten, "sai-roi").Loi);
        var thuNgan = _ten + "tn";
        ThemTaiKhoan(thuNgan, VaiTro.ThuNgan);
        Assert.Null(_service.TaoMa(thuNgan, MatKhauDau).MaMoi);

        var cu = TaoMa();
        var moi = TaoMa();
        Assert.Null(_service.DatLaiMatKhau(_ten, cu, MatKhauMoi).MaMoi);
        Assert.NotNull(_service.DatLaiMatKhau(_ten, moi, MatKhauMoi).MaMoi);
    }

    [CanSqlServerFact]
    public async Task NhieuMayCungLuc_MaDungMotLan_VaKhongVuotSoLanThu()
    {
        var ma = TaoMa();
        var ketQua = await Task.WhenAll(Enumerable.Range(0, 4).Select(i =>
            Task.Run(() => _service.DatLaiMatKhau(_ten, ma, MatKhauMoi + i))));
        Assert.Single(ketQua, k => k.MaMoi is not null);

        Chay("UPDATE dbo.NguoiDung SET MaKhoiPhucSoLanSai = 0, MaKhoiPhucKhoaDen = NULL");
        var luot = await Task.WhenAll(Enumerable.Range(0, 20).Select(_ =>
            Task.Run(() => _kho.TinhMotLanThu(_ten, MaKhoiPhucService.SoLanThuToiDa, MaKhoiPhucService.SoPhutKhoa))));
        Assert.Equal(MaKhoiPhucService.SoLanThuToiDa, luot.Count(l => l is not null));
    }

    [CanSqlServerFact]
    public void FileNangCap_ChayLaiDuoc()
    {
        CsdlTam.ChayScript(_csdl.Db, "cap_nhat/11_ma_khoi_phuc.sql");
        Assert.Equal(4, _csdl.Doc("SELECT COUNT(*) FROM sys.columns WHERE object_id = OBJECT_ID('dbo.NguoiDung') AND name LIKE 'MaKhoiPhuc%'"));
    }
}
