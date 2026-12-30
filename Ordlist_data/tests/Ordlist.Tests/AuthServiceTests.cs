using System.Text.RegularExpressions;
using Ordlist.Business.Security;
using Ordlist.Business.Services;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.Data;
using Ordlist.Data.Repositories;

namespace Ordlist.Tests;

public class AuthServiceTests
{
    private static AuthService TaoService(bool trangThai = true)
    {
        var (hash, salt) = MatKhauHasher.TaoHash("123456");
        return new AuthService(new KhoNguoiDungGia
        {
            DanhSach =
            {
                new NguoiDung
                {
                    MaNguoiDung = 1, TenDangNhap = "admin", MatKhauHash = hash, MatKhauSalt = salt, TrangThai = trangThai
                }
            }
        });
    }

    [Theory]
    [InlineData("admin")]
    [InlineData("  admin ")]
    public void DangNhap_DungThongTin_ThanhCong(string ten) =>
        Assert.Equal("admin", TaoService().DangNhap(ten, "123456").NguoiDung?.TenDangNhap);

    [Theory]
    [InlineData("admin", "sai")]
    [InlineData("admin", "123456 ")]
    [InlineData("khongco", "123456")]
    public void DangNhap_SaiTenHoacMatKhau_CungMotThongBao(string ten, string matKhau)
    {
        var ketQua = TaoService().DangNhap(ten, matKhau);
        Assert.False(ketQua.ThanhCong);
        Assert.Equal(AuthService.SaiThongTin, ketQua.ThongBao);
    }

    [Theory]
    [InlineData("", "123456")]
    [InlineData("  ", "123456")]
    [InlineData("admin", "")]
    public void DangNhap_ThieuThongTin_BaoNhapDu(string ten, string matKhau) =>
        Assert.Equal(AuthService.ThieuThongTin, TaoService().DangNhap(ten, matKhau).ThongBao);

    [Fact]
    public void DangNhap_TaiKhoanKhoa_ChiBaoKhoaKhiDungMatKhau()
    {
        var service = TaoService(trangThai: false);
        Assert.Equal(AuthService.TaiKhoanBiKhoa, service.DangNhap("admin", "123456").ThongBao);
        Assert.Equal(AuthService.SaiThongTin, service.DangNhap("admin", "sai").ThongBao);
    }

    [Fact]
    public void DoiMatKhau_DungMatKhauCu_DungDuocMatKhauMoi()
    {
        var service = TaoService();
        Assert.NotNull(service.DoiMatKhau("admin", "sai", "matkhaumoi"));
        Assert.NotNull(service.DoiMatKhau("admin", "123456", "ngan"));
        Assert.NotNull(service.DoiMatKhau("admin", "123456", "123456"));
        Assert.True(service.DangNhap("admin", "123456").ThanhCong);

        Assert.Null(service.DoiMatKhau("admin", "123456", "matkhaumoi"));
        Assert.True(service.DangNhap("admin", "matkhaumoi").ThanhCong);
        Assert.False(service.DangNhap("admin", "123456").ThanhCong);
    }

    [Fact]
    public void DatLaiMatKhau_ChiChuQuanLamDuoc()
    {
        var service = TaoService();
        Assert.NotNull(service.DatLaiMatKhau(new NguoiDung { VaiTro = VaiTro.ThuNgan }, 1, "matkhaumoi"));
        Assert.True(service.DangNhap("admin", "123456").ThanhCong);

        Assert.Null(service.DatLaiMatKhau(new NguoiDung { VaiTro = VaiTro.ChuQuan }, 1, "matkhaumoi"));
        Assert.True(service.DangNhap("admin", "matkhaumoi").NguoiDung?.PhaiDoiMatKhau);

        Assert.Null(service.DoiMatKhau("admin", "matkhaumoi", "matkhaurieng"));
        Assert.False(service.DangNhap("admin", "matkhaurieng").NguoiDung?.PhaiDoiMatKhau);
    }

    [Fact]
    public void TaoHash_CungMatKhau_RaSaltVaHashKhacNhau() =>
        Assert.NotEqual(MatKhauHasher.TaoHash("123456"), MatKhauHasher.TaoHash("123456"));

    [Theory]
    [InlineData("admin")]
    [InlineData("thungan")]
    [InlineData("phucvu")]
    public void ScriptSql_HashMauKhopMatKhau123456(string ten)
    {
        var duongDan = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,
            "..", "..", "..", "..", "..", "..", "database", "csdl_sql_server_ordlist.sql"));
        var khop = Regex.Match(File.ReadAllText(duongDan), $@"'{ten}',\s*'([0-9A-F]{{64}})',\s*'([^']+)'");
        Assert.True(khop.Success);
        Assert.True(MatKhauHasher.KiemTra("123456", khop.Groups[1].Value, khop.Groups[2].Value));
    }
}

/// <summary>Chỉ chạy khi có SQL Server thật để thử.</summary>
public sealed class CanSqlServerFactAttribute : FactAttribute
{
    public CanSqlServerFactAttribute()
    {
        if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ORDLIST_TEST_DB")))
            Skip = "Chưa đặt ORDLIST_TEST_DB";
    }
}

/// <summary>Chạy với SQL Server thật khi đặt biến môi trường ORDLIST_TEST_DB là chuỗi kết nối.</summary>
[Collection("SqlServer")]
public class DangNhapSqlServerTests
{
    private static readonly string? ChuoiKetNoi = Environment.GetEnvironmentVariable("ORDLIST_TEST_DB");

    private static AuthService TaoService(string chuoiKetNoi) =>
        new(new NguoiDungRepository(new DbHelper(chuoiKetNoi)));

    [CanSqlServerFact]
    public void BaTaiKhoanMau_DangNhapDuoc_DungVaiTro()
    {
        var service = TaoService(ChuoiKetNoi!);
        Assert.Equal(VaiTro.ChuQuan, service.DangNhap("admin", "123456").NguoiDung?.VaiTro);
        Assert.Equal(VaiTro.ThuNgan, service.DangNhap("thungan", "123456").NguoiDung?.VaiTro);
        Assert.Equal(VaiTro.PhucVu, service.DangNhap("phucvu", "123456").NguoiDung?.VaiTro);
    }

    [CanSqlServerFact]
    public void SaiThongTin_HoacChenSql_BiTuChoi()
    {
        var service = TaoService(ChuoiKetNoi!);
        Assert.Equal(AuthService.SaiThongTin, service.DangNhap("admin", "sai").ThongBao);
        Assert.Equal(AuthService.SaiThongTin, service.DangNhap("' OR 1=1 --", "123456").ThongBao);
    }

    [CanSqlServerFact]
    public void DoiMatKhau_GhiVaoCsdl()
    {
        var service = TaoService(ChuoiKetNoi!);
        var phucVu = service.DangNhap("phucvu", "123456").NguoiDung!;
        Assert.Null(service.DoiMatKhau("phucvu", "123456", "tam-thoi-1"));
        try
        {
            Assert.False(service.DangNhap("phucvu", "tam-thoi-1").NguoiDung?.PhaiDoiMatKhau);
            Assert.False(service.DangNhap("phucvu", "123456").ThanhCong);
        }
        finally
        {
            var chuQuan = service.DangNhap("admin", "123456").NguoiDung!;
            Assert.Null(service.DatLaiMatKhau(chuQuan, phucVu.MaNguoiDung, "123456"));
            Assert.True(service.DangNhap("phucvu", "123456").NguoiDung?.PhaiDoiMatKhau);
        }
    }

    [CanSqlServerFact]
    public void ThieuCsdl_KhongKhuyenChayLaiScriptXoaDuLieu()
    {
        var service = TaoService(ChuoiKetNoi!.Replace("ORDLIST", "ORDLIST_KHONG_CO"));
        var loi = Assert.Throws<LoiCsdlException>(() => service.DangNhap("admin", "123456"));
        Assert.Contains("ORDLIST_KHONG_CO", loi.Message);
        Assert.DoesNotContain(".sql", loi.Message);
    }
}
