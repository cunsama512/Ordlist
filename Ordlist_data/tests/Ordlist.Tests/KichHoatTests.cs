using System.Security.Cryptography;
using Microsoft.Data.SqlClient;
using Ordlist.Business.KichHoat;
using Ordlist.Business.Services;
using Ordlist.Core.Enums;
using Ordlist.Core.Interfaces;
using Ordlist.Data;
using Ordlist.Data.Repositories;

namespace Ordlist.Tests;

public sealed class KichHoatTests : IDisposable
{
    private sealed class KhoGia : IKichHoatRepository
    {
        public Dictionary<string, string> Ma { get; } = [];
        public IReadOnlyList<MaKichHoatDaLuu> LayTatCa() => [.. Ma.Select(m => new MaKichHoatDaLuu(m.Key, m.Value))];
        public void Luu(MaKichHoatDaLuu kichHoat) => Ma[kichHoat.MaMay] = kichHoat.Ma;
    }

    private static readonly string MayA = MaKichHoat.TaoMaMay("0f1e2d3c-aaaa-bbbb-cccc-000000000001");
    private static readonly string MayB = MaKichHoat.TaoMaMay("0f1e2d3c-aaaa-bbbb-cccc-000000000002");

    private readonly ECDsa _khoa = ECDsa.Create(ECCurve.NamedCurves.nistP256);
    private readonly KhoGia _kho = new();
    private readonly KichHoatService _service;

    public KichHoatTests() => _service = new(_kho, CongKhai(_khoa));

    public void Dispose() => _khoa.Dispose();

    private static string CongKhai(ECDsa khoa) => Convert.ToBase64String(khoa.ExportSubjectPublicKeyInfo());

    private static string TaoMa(ECDsa khoa, string maMay) =>
        MaKichHoat.TuChuKy(khoa.SignData(MaKichHoat.NoiDungKy(maMay), HashAlgorithmName.SHA256));

    [Fact]
    public void MaMay_OnDinh_DocLaiDuoc_BatLoiGo()
    {
        Assert.Matches("^([0-9A-HJKMNP-TV-Z]{4}-){3}[0-9A-HJKMNP-TV-Z]{4}$", MayA);
        Assert.Equal(MayA, MaKichHoat.TaoMaMay(" 0F1E2D3C-AAAA-BBBB-CCCC-000000000001 "));
        Assert.NotEqual(MayA, MayB);
        Assert.Equal(MayA, MaKichHoat.DocMaMay(MayA.Replace("-", " ").ToLowerInvariant()));
        Assert.Null(MaKichHoat.DocMaMay(MayA[..^1]));
        // Một chữ kiểm tra bắt được khoảng 31/32 lỗi gõ sai một chữ.
        var sai = Enumerable.Range(0, 1000).Count(i =>
        {
            var ma = MaKichHoat.TaoMaMay($"may-{i}").ToCharArray();
            ma[0] = ma[0] == '7' ? '8' : '7';
            return MaKichHoat.DocMaMay(new string(ma)) is null;
        });
        Assert.InRange(sai, 930, 1000);
    }

    [Fact]
    public void MaDung_KichHoatMotLan_MaiMaiDung()
    {
        Assert.False(_service.DaKichHoat(MayA));
        Assert.False(_service.QuanDaKichHoat());
        Assert.Null(_service.KichHoat(MayA, TaoMa(_khoa, MayA)));
        Assert.True(_service.DaKichHoat(MayA));
        Assert.True(_service.QuanDaKichHoat());
    }

    [Fact]
    public void NhanMaChuThuong_XuongDong_VaChuDeNham()
    {
        for (var i = 0; i < 50; i++)
        {
            var may = MaKichHoat.TaoMaMay($"may-{i}");
            var ma = TaoMa(_khoa, may).Replace("-", "\r\n ").Replace('0', 'o').Replace('1', 'l').ToLowerInvariant();
            Assert.Null(_service.KichHoat(may, ma));
        }
    }

    [Fact]
    public void MaCuaMayKhac_KhoaKhac_SaiMotChu_HoacThieuChu_BiTuChoi()
    {
        using var khoaKhac = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        var dung = TaoMa(_khoa, MayA);
        Assert.NotNull(_service.KichHoat(MayB, dung));
        Assert.NotNull(_service.KichHoat(MayA, TaoMa(khoaKhac, MayA)));
        for (var i = 0; i < 20; i++)
        {
            var sai = dung.Replace("-", "").ToCharArray();
            sai[i * 5] = sai[i * 5] == 'A' ? 'B' : 'A';
            Assert.NotNull(_service.KichHoat(MayA, new string(sai)));
        }
        Assert.Contains("đã nhập 102", _service.KichHoat(MayA, dung[..^1]));
        Assert.NotNull(_service.KichHoat(MayA, "  "));
        Assert.NotNull(_service.KichHoat(MayA, new string('é', MaKichHoat.DoDai)));
        Assert.Empty(_kho.Ma);
    }

    [Fact]
    public void DuLieuChepSangMayKhac_PhaiCoMaMoi()
    {
        _service.KichHoat(MayA, TaoMa(_khoa, MayA));
        Assert.False(_service.DaKichHoat(MayB));
        Assert.Null(_service.KichHoat(MayB, TaoMa(_khoa, MayB)));
        // Mã sửa tay trong CSDL không qua được.
        _kho.Ma.Clear();
        _kho.Ma[MayA] = new string('A', MaKichHoat.DoDai);
        Assert.False(_service.DaKichHoat(MayA));
        Assert.False(_service.QuanDaKichHoat());
    }

    [Fact]
    public void ChuaGanKhoaCongKhai_KhongMaNaoQua()
    {
        var service = new KichHoatService(_kho, "");
        _kho.Ma[MayA] = TaoMa(_khoa, MayA);
        Assert.False(service.DaKichHoat(MayA));
        Assert.Contains("chưa gắn khóa", service.KichHoat(MayA, TaoMa(_khoa, MayA)));
    }

    /// <summary>Dán nhầm khóa (thiếu chữ, hoặc nhầm khóa bí mật) thì phải biết ngay ở đây, không phải ở máy của quán.</summary>
    [Fact]
    public void KhoaCongKhaiTrongApp_NeuCoThiDocDuoc()
    {
        if (KhoaCongKhai.GiaTri.Length == 0)
            return;
        using var khoa = ECDsa.Create();
        khoa.ImportSubjectPublicKeyInfo(Convert.FromBase64String(KhoaCongKhai.GiaTri), out _);
        Assert.Equal(256, khoa.KeySize);
    }

    [CanSqlServerFact]
    public void LuuTrongCsdl_NhapLaiThiThay_MayNoiQuaMangDocDuoc()
    {
        var ketNoi = new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("ORDLIST_TEST_DB"))
        {
            Pooling = false,
            InitialCatalog = $"ORDLIST_THU_{Guid.NewGuid():N}"
        };
        var db = new DbHelper(ketNoi.ConnectionString);
        try
        {
            new KhoiTaoCsdl(db.ConnectionString).ChuanBi(BanCaiDat.NhaHang);
            var service = new KichHoatService(new KichHoatRepository(db), CongKhai(_khoa));
            Assert.False(service.DaKichHoat(MayA));
            Assert.Null(service.KichHoat(MayA, TaoMa(_khoa, MayA)));
            Assert.Null(service.KichHoat(MayA, TaoMa(_khoa, MayA)));
            Assert.Single(new KichHoatRepository(db).LayTatCa());

            // Mở lại và cập nhật app không làm mất mã.
            new KhoiTaoCsdl(db.ConnectionString).ChuanBi(BanCaiDat.NhaHang);
            Assert.True(service.DaKichHoat(MayA));

            const string MatKhau = "Kh'oa-2345-ABCD-wxyz";
            new QuanLyCsdl(db.ConnectionString).DatTaiKhoanMang(MatKhau);
            var quaMang = new DbHelper(ChuoiKetNoi.QuaMang(ketNoi.DataSource, ketNoi.InitialCatalog, MatKhau));
            Assert.True(new KichHoatService(new KichHoatRepository(quaMang), CongKhai(_khoa)).QuanDaKichHoat());
        }
        finally
        {
            SqlConnection.ClearAllPools();
            var ten = ketNoi.InitialCatalog;
            ketNoi.InitialCatalog = "master";
            using var master = new SqlConnection(ketNoi.ConnectionString);
            master.Open();
            using var xoa = new SqlCommand($"IF DB_ID(N'{ten}') IS NOT NULL DROP DATABASE [{ten}]", master);
            xoa.ExecuteNonQuery();
        }
    }
}
