using Microsoft.Data.SqlClient;
using Ordlist.Business.Services;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.Data;
using Ordlist.Data.Repositories;

namespace Ordlist.Tests;

/// <summary>Chạy với SQL Server thật, trên một CSDL riêng tên ngẫu nhiên và tự xóa sau mỗi test.</summary>
public sealed class KhoiTaoCsdlTests : IDisposable
{
    private readonly string _ten = $"ORDLIST_THU_{Guid.NewGuid():N}";
    private readonly string _chuoi;
    private readonly string _master;
    private readonly string _diaChi;

    public KhoiTaoCsdlTests()
    {
        var goc = new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("ORDLIST_TEST_DB") ?? DbHelper.ChuoiKetNoiMacDinh)
        {
            Pooling = false,
            InitialCatalog = "master"
        };
        _master = goc.ConnectionString;
        goc.InitialCatalog = _ten;
        _chuoi = goc.ConnectionString;
        _diaChi = goc.DataSource;
    }

    public void Dispose()
    {
        if (Environment.GetEnvironmentVariable("ORDLIST_TEST_DB") is null)
            return;
        SqlConnection.ClearAllPools();
        Lay<int>(_master, $"IF DB_ID(N'{_ten}') IS NOT NULL DROP DATABASE [{_ten}]; SELECT 1");
    }

    private static T Lay<T>(string chuoi, string sql)
    {
        using var ketNoi = new SqlConnection(chuoi);
        ketNoi.Open();
        using var lenh = new SqlCommand(sql, ketNoi);
        return (T)lenh.ExecuteScalar();
    }

    private int Dem(string bang) => Lay<int>(_chuoi, $"SELECT COUNT(*) FROM dbo.{bang}");

    private bool CoCsdl => Lay<int>(_master, $"SELECT COUNT(*) FROM sys.databases WHERE name = N'{_ten}'") == 1;

    private void TaoVaThietLapQuan()
    {
        new KhoiTaoCsdl(_chuoi).ChuanBi(BanCaiDat.NhaHang);
        Assert.Null(new ThietLapService(new ThietLapRepository(new DbHelper(_chuoi)))
            .Luu(ThietLapServiceTests.Quan(), ThietLapServiceTests.ChuQuan(), "mat-khau"));
    }

    [CanSqlServerFact]
    public void Demo_CoDuLieuMau_DangNhapDuoc()
    {
        new KhoiTaoCsdl(_chuoi).ChuanBi(BanCaiDat.Demo);
        Assert.Equal((40, 3, 1), (Dem("MonAn"), Dem("NguoiDung"), Dem("DonHang")));
        Assert.True(new AuthService(new NguoiDungRepository(new DbHelper(_chuoi))).DangNhap("admin", "123456").ThanhCong);
        Assert.False(new ThietLapRepository(new DbHelper(_chuoi)).CanThietLap());
    }

    [CanSqlServerFact]
    public void NhaHang_MoiBangDeuTrong_ThietLapXongThiDangNhapDuoc()
    {
        new KhoiTaoCsdl(_chuoi).ChuanBi(BanCaiDat.NhaHang);
        Assert.Equal(0L, Lay<long>(_chuoi,
            """
            SELECT ISNULL(SUM(p.rows), 0) FROM sys.partitions AS p JOIN sys.tables AS t ON t.object_id = p.object_id
            WHERE p.index_id IN (0, 1) AND t.name <> N'PhienBanCsdl'
            """));

        TaoVaThietLapQuan();
        var auth = new AuthService(new NguoiDungRepository(new DbHelper(_chuoi)));
        var chu = auth.DangNhap("chuquan", "mat-khau").NguoiDung!;
        Assert.Equal((VaiTro.ChuQuan, false), (chu.VaiTro, chu.PhaiDoiMatKhau));
        Assert.False(auth.DangNhap("admin", "123456").ThanhCong);
        Assert.Equal("Quán Bếp Nhà", Lay<string>(_chuoi, "SELECT TenQuan FROM dbo.CauHinh"));
        Assert.Equal(10m, Lay<decimal>(_chuoi, "SELECT VATMacDinh FROM dbo.CauHinh"));
    }

    [CanSqlServerFact]
    public void MoLaiNhieuLan_VaDoiNhamBan_DuLieuGiuNguyen()
    {
        TaoVaThietLapQuan();
        Lay<int>(_chuoi, "INSERT INTO dbo.DanhMuc (KyHieu, TenDanhMuc) VALUES ('A', N'Món của quán'); SELECT 1");
        var ngayTao = Lay<DateTime>(_master, $"SELECT create_date FROM sys.databases WHERE name = N'{_ten}'");

        foreach (var ban in new[] { BanCaiDat.NhaHang, BanCaiDat.NhaHang, BanCaiDat.Demo })
            new KhoiTaoCsdl(_chuoi).ChuanBi(ban);

        Assert.Equal((1, 1, 0), (Dem("DanhMuc"), Dem("NguoiDung"), Dem("MonAn")));
        Assert.Equal(ngayTao, Lay<DateTime>(_master, $"SELECT create_date FROM sys.databases WHERE name = N'{_ten}'"));
        // Thiết lập lần hai không được thêm Chủ quán mới.
        Assert.NotNull(new ThietLapService(new ThietLapRepository(new DbHelper(_chuoi)))
            .Luu(ThietLapServiceTests.Quan(), ThietLapServiceTests.ChuQuan(), "mat-khau"));
        Assert.Equal(1, Dem("NguoiDung"));
    }

    [CanSqlServerFact]
    public void CapNhat_ChayMotLan_LoiThiHoanTacCaFile()
    {
        TaoVaThietLapQuan();
        (string, IReadOnlyList<string>) them = ("90_thu.sql", KichBanSql.TachLo(
            "USE ORDLIST;\nGO\nALTER TABLE dbo.CauHinh ADD CotThu INT NULL;\nGO\nUPDATE dbo.CauHinh SET CotThu = ISNULL(CotThu, 0) + 1;\n"));
        for (var i = 0; i < 2; i++)
            new KhoiTaoCsdl(_chuoi, [them]).ChuanBi(BanCaiDat.NhaHang);
        Assert.Equal(1, Lay<int>(_chuoi, "SELECT CotThu FROM dbo.CauHinh"));

        (string, IReadOnlyList<string>) hong = ("91_hong.sql", KichBanSql.TachLo(
            "UPDATE dbo.CauHinh SET TenQuan = N'Hỏng';\nGO\nSELECT * FROM dbo.KhongCo;\n"));
        var loi = Assert.Throws<LoiCsdlException>(() => new KhoiTaoCsdl(_chuoi, [them, hong]).ChuanBi(BanCaiDat.NhaHang));
        Assert.Contains("91_hong.sql", loi.Message);
        Assert.Equal("Quán Bếp Nhà", Lay<string>(_chuoi, "SELECT TenQuan FROM dbo.CauHinh"));
        Assert.Equal(0, Lay<int>(_chuoi, "SELECT COUNT(*) FROM dbo.PhienBanCsdl WHERE TenCapNhat = N'91_hong.sql'"));
    }

    [CanSqlServerFact]
    public void CapNhat10_CsdlCu_DanhMucCoSanTrangThai()
    {
        TaoVaThietLapQuan();
        Lay<int>(_chuoi,
            """
            ALTER TABLE dbo.DanhMuc DROP CONSTRAINT DF_DanhMuc_TrangThaiGoiY;
            ALTER TABLE dbo.DanhMuc DROP COLUMN TrangThaiGoiY;
            DELETE dbo.PhienBanCsdl WHERE TenCapNhat = N'10_trang_thai_mon.sql';
            INSERT INTO dbo.DanhMuc (KyHieu, TenDanhMuc) VALUES ('DOUONG', N'Đồ uống'), ('LA', N'Món lạ');
            SELECT 1
            """);
        new KhoiTaoCsdl(_chuoi).ChuanBi(BanCaiDat.NhaHang);
        Assert.StartsWith("Ướp đá", Lay<string>(_chuoi, "SELECT TrangThaiGoiY FROM dbo.DanhMuc WHERE KyHieu = 'DOUONG'"));
        Assert.EndsWith("Mang về", Lay<string>(_chuoi, "SELECT TrangThaiGoiY FROM dbo.DanhMuc WHERE KyHieu = 'LA'"));
    }

    [CanSqlServerFact]
    public void CsdlCuaPhanMemKhac_KhongBiDungToi()
    {
        Lay<int>(_master, $"CREATE DATABASE [{_ten}]; SELECT 1");
        Lay<int>(_chuoi, "CREATE TABLE dbo.BangLa (A INT); SELECT 1");
        Assert.Throws<LoiCsdlException>(() => new KhoiTaoCsdl(_chuoi).ChuanBi(BanCaiDat.Demo));
        Assert.Equal(1, Lay<int>(_chuoi, "SELECT COUNT(*) FROM sys.tables"));
    }

    [CanSqlServerFact]
    public void CsdlRongDoLanTruocBiNgat_DuocTaoTiep()
    {
        Lay<int>(_master, $"CREATE DATABASE [{_ten}]; SELECT 1");
        new KhoiTaoCsdl(_chuoi).ChuanBi(BanCaiDat.Demo);
        Assert.Equal(40, Dem("MonAn"));
    }

    [CanSqlServerFact]
    public async Task NamMayMoCungLuc_ChiTaoMotLan()
    {
        await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => Task.Run(() => new KhoiTaoCsdl(_chuoi).ChuanBi(BanCaiDat.Demo))));
        Assert.Equal((40, 3), (Dem("MonAn"), Dem("NguoiDung")));
    }

    [CanSqlServerFact]
    public void MayNoiQuaMang_KhongTaoGi_ChiDocGhi()
    {
        Assert.Throws<LoiCsdlException>(() => new KhoiTaoCsdl(_chuoi).KiemTra());
        Assert.False(CoCsdl);

        TaoVaThietLapQuan();
        const string MatKhau = "Kh'oa-2345-ABCD-wxyz";
        var quanLy = new QuanLyCsdl(_chuoi) { DiaChiTaiCho = _diaChi };
        quanLy.DatTaiKhoanMang("Cu-2345-ABCD-wxyz");
        quanLy.DatTaiKhoanMang(MatKhau);
        Assert.Null(quanLy.KiemTraKetNoiMang(MatKhau));
        Assert.NotNull(quanLy.KiemTraKetNoiMang("Cu-2345-ABCD-wxyz"));

        var quaMang = ChuoiKetNoi.QuaMang(_diaChi, _ten, MatKhau);
        new KhoiTaoCsdl(quaMang).KiemTra();
        Assert.True(new AuthService(new NguoiDungRepository(new DbHelper(quaMang))).DangNhap("chuquan", "mat-khau").ThanhCong);
        Assert.Throws<SqlException>(() => Lay<int>(quaMang, "CREATE TABLE dbo.X (A INT); SELECT 1"));
        Assert.Throws<SqlException>(() => Lay<int>(quaMang, "DROP TABLE dbo.ThanhToan; SELECT 1"));

        var loi = Assert.Throws<LoiCsdlException>(() => new KhoiTaoCsdl(quaMang, [("99_moi.sql", ["SELECT 1"])]).KiemTra());
        Assert.Contains("cũ hơn", loi.Message);
        SqlConnection.ClearAllPools();
    }

    [CanSqlServerFact]
    public void GoCaiDat_SaoLuuRoiXoa_KhoiPhucLaiDuoc()
    {
        TaoVaThietLapQuan();
        var auth = new AuthService(new NguoiDungRepository(new DbHelper(_chuoi)));
        var service = new GoCaiDatService(auth, new SaoLuuRepository(new DbHelper(_chuoi)), new QuanLyCsdl(_chuoi));

        using (var dangMo = new SqlConnection(_chuoi))
        {
            dangMo.Open();
            Assert.Contains("máy khác", Assert.Throws<LoiCsdlException>(() => service.XoaDuLieu("chuquan", "mat-khau", false)).Message);
        }
        Assert.True(CoCsdl);

        var ketQua = service.XoaDuLieu("chuquan", "mat-khau", true);
        Assert.Null(ketQua.Loi);
        Assert.False(CoCsdl);

        Lay<int>(_master, $"RESTORE DATABASE [{_ten}] FROM DISK = N'{ketQua.FileSaoLuu}'; SELECT 1");
        new KhoiTaoCsdl(_chuoi).ChuanBi(BanCaiDat.NhaHang);
        Assert.Equal((1, "Quán Bếp Nhà"), (Dem("NguoiDung"), Lay<string>(_chuoi, "SELECT TenQuan FROM dbo.CauHinh")));
    }
}
