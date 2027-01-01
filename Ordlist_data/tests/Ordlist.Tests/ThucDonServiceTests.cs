using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Ordlist.Business;
using Ordlist.Business.Services;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.Core.Interfaces;
using Ordlist.Data;
using Ordlist.Data.Repositories;

namespace Ordlist.Tests;

public class ThucDonServiceTests
{
    private const int ChuQuan = 1, ThuNgan = 2, PhucVu = 3, ChuQuanBiKhoa = 4;

    private readonly KhoThucDonGia _kho = new();
    private readonly ThucDonService _service;

    public ThucDonServiceTests()
    {
        _service = new ThucDonService(_kho, new KhoNguoiDungGia
        {
            DanhSach =
            {
                new NguoiDung { MaNguoiDung = ChuQuan, VaiTro = VaiTro.ChuQuan },
                new NguoiDung { MaNguoiDung = ThuNgan, VaiTro = VaiTro.ThuNgan },
                new NguoiDung { MaNguoiDung = PhucVu, VaiTro = VaiTro.PhucVu },
                new NguoiDung { MaNguoiDung = ChuQuanBiKhoa, VaiTro = VaiTro.ChuQuan, TrangThai = false }
            }
        });
        _kho.LuuDanhMuc(new DanhMuc { KyHieu = "MONCHINH", TenDanhMuc = "Món chính" });
        _kho.LuuDanhMuc(new DanhMuc { KyHieu = "DOUONG", TenDanhMuc = "Đồ uống" });
        _kho.LuuMon(Mon("MC01", 1, 45000), false, 1);
        _kho.LuuMon(Mon("MC02", 1, 30000), false, 1);
        _kho.LuuMon(Mon("DU01", 2, 20000), false, 1);
    }

    private static MonAn Mon(string kyHieu, int maDanhMuc = 1, decimal gia = 50000) =>
        new() { KyHieu = kyHieu, TenMonAn = "Món " + kyHieu, MaDanhMuc = maDanhMuc, DonViTinh = "Phần", DonGia = gia };

    private static Combo ComboMau(decimal? gia = 80000) => new()
    {
        KyHieu = "CB01", TenCombo = "Combo trưa", GiaCombo = gia,
        ChiTiet = [new() { MaMonAn = 1, SoLuong = 1 }, new() { MaMonAn = 3, SoLuong = 2 }]
    };

    [Theory]
    [InlineData(ThuNgan)]
    [InlineData(PhucVu)]
    [InlineData(ChuQuanBiKhoa)]
    [InlineData(99)]
    public void SuaThucDon_ChiChuQuanDangHoatDong(int nguoi)
    {
        Assert.Throws<KhongDuQuyenException>(() => { _service.LuuMon(nguoi, Mon("MC09")); });
        Assert.Throws<KhongDuQuyenException>(() => { _service.LuuCombo(nguoi, ComboMau()); });
        Assert.Throws<KhongDuQuyenException>(() => { _service.LuuDanhMuc(nguoi, new DanhMuc { TenDanhMuc = "X" }); });
        Assert.Throws<KhongDuQuyenException>(() => _service.AnHienMon(nguoi, 1, false));
        Assert.Throws<KhongDuQuyenException>(() => _service.AnHienCombo(nguoi, 1, false));
        Assert.Throws<KhongDuQuyenException>(() => _service.AnHienDanhMuc(nguoi, 1, false));
        Assert.Equal(3, _service.LayMon().Count);
    }

    [Fact]
    public void DoiConHang_ChuQuanVaThuNgan_PhucVuThiKhong()
    {
        _service.DoiConHang(ThuNgan, 1, false);
        Assert.False(_service.LayMon()[0].ConHang);
        _service.DoiConHang(ChuQuan, 1, true);
        Assert.True(_service.LayMon()[0].ConHang);
        Assert.Throws<KhongDuQuyenException>(() => _service.DoiConHang(PhucVu, 1, false));
        Assert.True(_service.LayMon()[0].ConHang);
    }

    [Fact]
    public void LuuMon_ChuanHoaMaVaTen()
    {
        var mon = Mon(" mc03 ");
        mon.TenMonAn = "  Cá kho tộ ";
        Assert.Null(_service.LuuMon(ChuQuan, mon));
        Assert.Contains(_service.LayMon(), m => m is { KyHieu: "MC03", TenMonAn: "Cá kho tộ" });
    }

    [Fact]
    public void LuuMon_ThongTinSai_ChiRaDungO()
    {
        void Sai(string truong, Action<MonAn> lamSai)
        {
            var mon = Mon("MC09");
            lamSai(mon);
            Assert.Equal(truong, _service.LuuMon(ChuQuan, mon)?.Truong);
        }

        Sai(nameof(MonAn.KyHieu), m => m.KyHieu = "");
        Sai(nameof(MonAn.KyHieu), m => m.KyHieu = "MÓN 1");
        Sai(nameof(MonAn.KyHieu), m => m.KyHieu = "mc01"); // Trùng MC01
        Sai(nameof(MonAn.TenMonAn), m => m.TenMonAn = "  ");
        Sai(nameof(MonAn.TenMonAn), m => m.TenMonAn = new string('a', 151));
        Sai(nameof(MonAn.MaDanhMuc), m => m.MaDanhMuc = 0);
        Sai(nameof(MonAn.DonViTinh), m => m.DonViTinh = "");
        Sai(nameof(MonAn.DonGia), m => m.DonGia = -1);
        Sai(nameof(MonAn.DonGia), m => m.DonGia = 1000.5m);
        Sai(nameof(MonAn.DonGia), m => m.DonGia = ThucDonService.GiaToiDa + 1);
        Assert.Equal(3, _service.LayMon().Count);
    }

    [Fact]
    public void LuuCombo_ThongTinSai_ChiRaDungO()
    {
        void Sai(string truong, Action<Combo> lamSai)
        {
            var combo = ComboMau();
            lamSai(combo);
            Assert.Equal(truong, _service.LuuCombo(ChuQuan, combo)?.Truong);
        }

        Sai(nameof(Combo.TenCombo), c => c.TenCombo = "");
        Sai(nameof(Combo.GiaCombo), c => c.GiaCombo = null);
        Sai(nameof(Combo.GiaCombo), c => c.GiaCombo = 0);
        Sai(nameof(Combo.ChiTiet), c => c.ChiTiet.Clear());
        Sai(nameof(Combo.ChiTiet), c => c.ChiTiet = [new() { MaMonAn = 1, SoLuong = 1 }]);
        Sai(nameof(Combo.ChiTiet), c => c.ChiTiet[0].SoLuong = 0);
        Sai(nameof(Combo.ChiTiet), c => c.ChiTiet[0].SoLuong = 100);
        Sai(nameof(Combo.ChiTiet), c => c.ChiTiet[1].MaMonAn = 1);
        Sai(nameof(Combo.ChiTiet), c => c.ChiTiet[1].MaMonAn = 999);
        Assert.Empty(_service.LayCombo());

        Assert.Null(_service.LuuCombo(ChuQuan, ComboMau()));
        Assert.Equal(nameof(Combo.KyHieu), _service.LuuCombo(ChuQuan, ComboMau())?.Truong);
    }

    [Fact]
    public void Combo_GiaRieng_GiaLe_VaHetHangTheoMon()
    {
        Assert.Null(_service.LuuCombo(ChuQuan, ComboMau()));
        var combo = _service.LayCombo().Single();
        Assert.Equal(85000, combo.TongGiaLe);
        Assert.Equal(80000, combo.GiaBan);
        Assert.Equal(TinhTrangMon.Con, combo.TinhTrang);

        _service.DoiConHang(ThuNgan, 3, false);
        Assert.Equal(TinhTrangMon.Het, _service.LayCombo().Single().TinhTrang);
        _service.DoiConHang(ThuNgan, 3, true);

        _service.AnHienMon(ChuQuan, 3, false);
        Assert.False(_service.LayCombo().Single().ConHang);

        combo.GiaCombo = null;
        Assert.Equal(85000, combo.GiaBan);
    }

    [Fact]
    public void LayThucDonBan_BoMucAn_GiuMonHetHang()
    {
        _service.LuuCombo(ChuQuan, ComboMau());
        _service.DoiConHang(ChuQuan, 1, false);
        _service.AnHienMon(ChuQuan, 2, false);
        _service.AnHienDanhMuc(ChuQuan, 2, false);

        var thucDon = _service.LayThucDonBan();
        Assert.Equal("MONCHINH", Assert.Single(thucDon.DanhMuc).KyHieu);
        var mon = Assert.Single(thucDon.Mon);
        Assert.Equal(("MC01", false), (mon.KyHieu, mon.ConHang));
        Assert.False(Assert.Single(thucDon.Combo).ConHang);

        _service.AnHienCombo(ChuQuan, 1, false);
        Assert.Empty(_service.LayThucDonBan().Combo);
    }

    [Fact]
    public void NhanBanCombo_MaMoi_ChuaLuu_KhongDungChungDanhSach()
    {
        _service.LuuCombo(ChuQuan, ComboMau());
        var goc = _service.LayCombo().Single();
        goc.TenCombo = new string('a', 150);
        var banSao = _service.NhanBanCombo(goc);

        Assert.Equal((0, "CB02", 80000m), (banSao.MaCombo, banSao.KyHieu, banSao.GiaCombo));
        Assert.Single(_service.LayCombo());
        banSao.ChiTiet.RemoveAt(0);
        Assert.Equal(2, goc.ChiTiet.Count);
        banSao.ChiTiet[0].SoLuong = 3;
        Assert.Equal(2, goc.ChiTiet[1].SoLuong);
        Assert.Null(_service.LuuCombo(ChuQuan, banSao));
    }

    [Fact]
    public void GoiYMa_TheoMonCungDanhMuc()
    {
        var danhMuc = _service.LayDanhMuc();
        Assert.Equal("MC03", _service.GoiYKyHieuMon(danhMuc.Single(d => d.KyHieu == "MONCHINH")));
        Assert.Equal("MCH01", _service.GoiYKyHieuMon(new DanhMuc { MaDanhMuc = 50, TenDanhMuc = "Món chay Huế" }));
        Assert.Equal("CB01", _service.GoiYKyHieuCombo());
    }

    [Fact]
    public void LuuDanhMuc_TuDatMa_ChanTrungTen()
    {
        Assert.Null(_service.LuuDanhMuc(ChuQuan, new DanhMuc { TenDanhMuc = "Đồ uống!" }));
        Assert.Equal("DOUONG2", _service.LayDanhMuc()[^1].KyHieu);
        Assert.NotNull(_service.LuuDanhMuc(ChuQuan, new DanhMuc { TenDanhMuc = "món chính " }));
        Assert.NotNull(_service.LuuDanhMuc(ChuQuan, new DanhMuc { TenDanhMuc = " " }));
    }

    [Fact]
    public void TrangThaiGoiY_GonLai_ChanQuaDaiQuaNhieu()
    {
        Assert.Null(_service.LuuDanhMuc(ChuQuan, new DanhMuc { TenDanhMuc = "Nước", TrangThaiGoiY = " Ướp đá ,, ít đá; ƯỚP ĐÁ," }));
        Assert.Equal("Ướp đá, ít đá", _service.LayDanhMuc()[^1].TrangThaiGoiY);
        Assert.Equal(nameof(DanhMuc.TrangThaiGoiY),
            _service.LuuDanhMuc(ChuQuan, new DanhMuc { TenDanhMuc = "A", TrangThaiGoiY = new string('x', 31) })?.Truong);
        Assert.Equal(nameof(DanhMuc.TrangThaiGoiY),
            _service.LuuDanhMuc(ChuQuan, new DanhMuc { TenDanhMuc = "B", TrangThaiGoiY = string.Join(",", Enumerable.Range(1, 13)) })?.Truong);
    }

    [Theory]
    [InlineData("Phở bò tái nạm", "pho bo", true)]
    [InlineData("Đậu hũ chiên", " DAU HU ", true)]
    [InlineData("Phở gà", "bò", false)]
    [InlineData("Phở gà", "", true)]
    public void TimKiem_KhongCanDau(string ten, string tuKhoa, bool ketQua) =>
        Assert.Equal(ketQua, ChuViet.Chua(ten, tuKhoa));

    /// <summary>Kho trong bộ nhớ, tính tình trạng món trong combo giống câu SQL thật.</summary>
    private sealed class KhoThucDonGia : IThucDonRepository
    {
        private readonly List<DanhMuc> _danhMuc = [];
        private readonly List<MonAn> _mon = [];
        private readonly List<Combo> _combo = [];

        public IReadOnlyList<DanhMuc> LayDanhMuc() => _danhMuc;
        public IReadOnlyList<MonAn> LayMon() => _mon;

        public IReadOnlyList<Combo> LayCombo()
        {
            foreach (var ct in _combo.SelectMany(c => c.ChiTiet))
            {
                var mon = _mon.Single(m => m.MaMonAn == ct.MaMonAn);
                (ct.DonGia, ct.ConHang) = (mon.DonGia, mon.ConHang);
                ct.DangBan = mon.TrangThai && _danhMuc.Single(d => d.MaDanhMuc == mon.MaDanhMuc).TrangThai;
            }
            return _combo;
        }

        public int LuuDanhMuc(DanhMuc d) => d.MaDanhMuc = Luu(_danhMuc, d, d.MaDanhMuc);
        public IReadOnlyDictionary<int, byte[]> LayAnh(IReadOnlyCollection<int> ma) => new Dictionary<int, byte[]>();
        public int LuuMon(MonAn m, bool doiAnh, int maNguoi) => m.MaMonAn = Luu(_mon, m, m.MaMonAn);
        public int LuuCombo(Combo c, int maNguoi) => c.MaCombo = Luu(_combo, c, c.MaCombo);
        public void DatConHang(int ma, bool giaTri, int maNguoi) => _mon[ma - 1].ConHang = giaTri;
        public void DatTrangThaiDanhMuc(int ma, bool giaTri, int maNguoi) => _danhMuc[ma - 1].TrangThai = giaTri;
        public void DatTrangThaiMon(int ma, bool giaTri, int maNguoi) => _mon[ma - 1].TrangThai = giaTri;
        public void DatTrangThaiCombo(int ma, bool giaTri, int maNguoi) => _combo[ma - 1].TrangThai = giaTri;

        private static int Luu<T>(List<T> danhSach, T moi, int ma)
        {
            if (ma > 0)
            {
                danhSach[ma - 1] = moi;
                return ma;
            }
            danhSach.Add(moi);
            return danhSach.Count;
        }
    }
}

/// <summary>Chạy với SQL Server thật khi đặt ORDLIST_TEST_DB. Dữ liệu thử có mã bắt đầu bằng ZT và được dọn sau mỗi test.</summary>
[Collection("SqlServer")]
public class ThucDonSqlServerTests : IDisposable
{
    private readonly DbHelper _db = new(Environment.GetEnvironmentVariable("ORDLIST_TEST_DB") ?? "Server=khong-dung");
    private readonly ThucDonRepository _kho;
    private readonly ThucDonService _service;

    public ThucDonSqlServerTests()
    {
        _kho = new ThucDonRepository(_db);
        _service = new ThucDonService(_kho, new NguoiDungRepository(_db));
    }

    private int Admin => new NguoiDungRepository(_db).LayTheoTenDangNhap("admin")!.MaNguoiDung;

    public void Dispose()
    {
        if (Environment.GetEnvironmentVariable("ORDLIST_TEST_DB") is { Length: > 0 })
            ChaySql("""
                DELETE ct FROM dbo.ChiTietCombo ct JOIN dbo.Combo c ON c.MaCombo = ct.MaCombo WHERE c.KyHieu LIKE 'ZT%';
                DELETE dbo.Combo WHERE KyHieu LIKE 'ZT%';
                DELETE dbo.MonAn WHERE KyHieu LIKE 'ZT%';
                DELETE dbo.DanhMuc WHERE KyHieu LIKE 'ZT%';
                """);
    }

    private void ChaySql(string sql) => _db.ThucThi(connection =>
    {
        using var command = new SqlCommand(sql, connection);
        return command.ExecuteNonQuery();
    });

    private MonAn TaoMon(string kyHieu, decimal gia)
    {
        Assert.Null(_service.LuuMon(Admin, new MonAn
        {
            KyHieu = kyHieu, TenMonAn = "Gà nướng lá chanh " + kyHieu, DonViTinh = "Con", DonGia = gia,
            MaDanhMuc = _kho.LayDanhMuc()[0].MaDanhMuc, AnhMon = [1, 2, 3]
        }, doiAnh: true));
        return _kho.LayMon().Single(m => m.KyHieu == kyHieu);
    }

    [CanSqlServerFact]
    public void DuLieuMau_DuMon_ComboReHonMuaLe()
    {
        var thucDon = _service.LayThucDonBan();
        Assert.True(thucDon.DanhMuc.Count >= 6);
        Assert.True(thucDon.Mon.Count >= 40);
        foreach (var ma in new[] { "CB_TRUA1", "CB_CAPHE", "CB_NHOM4", "CB_TIEC6" })
        {
            var combo = thucDon.Combo.Single(c => c.KyHieu == ma);
            Assert.InRange(combo.GiaCombo!.Value, 1, combo.TongGiaLe - 1);
        }
    }

    [CanSqlServerFact]
    public void Mon_LuuDocLai_SuaKhongDoiTrangThai()
    {
        var mon = TaoMon("ZT01", 280000);
        Assert.Equal((280000m, "Con", true, true, true), (mon.DonGia, mon.DonViTinh, mon.CoAnh, mon.ConHang, mon.TrangThai));
        Assert.Equal(new byte[] { 1, 2, 3 }, _service.LayAnh([mon])[mon.MaMonAn]);

        // Thu ngân báo hết trong lúc Chủ quán đang mở form sửa: lưu giá không được bật lại Còn.
        _service.DoiConHang(Admin, mon.MaMonAn, false);
        mon.DonGia = 290000;
        Assert.Null(_service.LuuMon(Admin, mon));
        var sau = _kho.LayMon().Single(m => m.KyHieu == "ZT01");
        Assert.Equal((290000m, true, TinhTrangMon.Het), (sau.DonGia, sau.CoAnh, sau.TinhTrang));

        // Đổi ảnh thì bộ nhớ đệm phải lấy ảnh mới; bỏ ảnh thì không còn.
        sau.AnhMon = [9];
        Assert.Null(_service.LuuMon(Admin, sau, doiAnh: true));
        sau = _kho.LayMon().Single(m => m.KyHieu == "ZT01");
        Assert.Equal(new byte[] { 9 }, _service.LayAnh([sau])[sau.MaMonAn]);
        sau.AnhMon = null;
        Assert.Null(_service.LuuMon(Admin, sau, doiAnh: true));
        sau = _kho.LayMon().Single(m => m.KyHieu == "ZT01");
        Assert.False(sau.CoAnh);
        Assert.Empty(_service.LayAnh([sau]));
    }

    [CanSqlServerFact]
    public void HaiMayCungSua_MaySauBiBao_KhongGhiDe()
    {
        var mayA = TaoMon("ZT01", 1000);
        var mayB = _kho.LayMon().Single(m => m.KyHieu == "ZT01");
        mayA.DonGia = 2000;
        mayB.DonGia = 3000;
        Assert.Null(_service.LuuMon(Admin, mayA));
        Assert.Contains("Máy khác", _service.LuuMon(Admin, mayB)?.ThongBao);
        Assert.Equal(2000, _kho.LayMon().Single(m => m.KyHieu == "ZT01").DonGia);

        var combo = new Combo { KyHieu = "ZT_CB", TenCombo = "A", GiaCombo = 1, ChiTiet = [new() { MaMonAn = mayA.MaMonAn, SoLuong = 2 }] };
        combo.MaCombo = _kho.LuuCombo(combo, 1);
        Assert.Null(_service.LuuCombo(Admin, combo));
        combo.ChiTiet[0].SoLuong = 5;
        Assert.Contains("Máy khác", _service.LuuCombo(Admin, combo)?.ThongBao);
        Assert.Equal(2, _kho.LayCombo().Single(c => c.KyHieu == "ZT_CB").ChiTiet.Single().SoLuong);

        var danhMuc = new DanhMuc { KyHieu = "ZT_DM", TenDanhMuc = "ZT thử", TrangThaiGoiY = "Ướp đá" };
        danhMuc.MaDanhMuc = _kho.LuuDanhMuc(danhMuc);
        Assert.Null(_service.LuuDanhMuc(Admin, danhMuc));
        Assert.Contains("Máy khác", _service.LuuDanhMuc(Admin, danhMuc)?.ThongBao);

        var daSua = _service.LayDanhMuc().Single(d => d.KyHieu == "ZT_DM");
        daSua.TrangThaiGoiY += ", Ít đá";
        Assert.Null(_service.LuuDanhMuc(Admin, daSua));
        Assert.Equal("Ướp đá, Ít đá", new DonHangRepository(_db)
            .LayThucDon().Nhom.Single(n => n.Ten == "ZT thử").TrangThaiGoiY);
    }

    [CanSqlServerFact]
    public void Combo_LuuSua_TinhTrangTheoMon()
    {
        var a = TaoMon("ZT01", 100000);
        var b = TaoMon("ZT02", 50000);
        Assert.Null(_service.LuuCombo(Admin, new Combo
        {
            KyHieu = "ZT_CB", TenCombo = "Tiệc nhỏ", GiaCombo = 180000,
            ChiTiet = [new() { MaMonAn = a.MaMonAn, SoLuong = 1, GhiChu = "Ít cay" }, new() { MaMonAn = b.MaMonAn, SoLuong = 2 }]
        }));
        Combo Doc() => _kho.LayCombo().Single(c => c.KyHieu == "ZT_CB");
        var combo = Doc();
        Assert.Equal((200000m, 180000m, true, "Ít cay"), (combo.TongGiaLe, combo.GiaBan, combo.ConHang, combo.ChiTiet[0].GhiChu));

        _service.AnHienMon(Admin, a.MaMonAn, false);
        Assert.False(Doc().ConHang);

        combo.ChiTiet = [new() { MaMonAn = b.MaMonAn, SoLuong = 3 }];
        Assert.Null(_service.LuuCombo(Admin, combo));
        Assert.Equal((3, true), (Doc().ChiTiet.Single().SoLuong, Doc().ConHang));
    }

    [CanSqlServerFact]
    public void Combo_LuuHongGiuaChung_GiuNguyenBanCu()
    {
        var a = TaoMon("ZT01", 100000);
        var combo = new Combo { KyHieu = "ZT_CB", TenCombo = "Gốc", GiaCombo = 1, ChiTiet = [new() { MaMonAn = a.MaMonAn, SoLuong = 2 }] };
        combo.MaCombo = _kho.LuuCombo(combo, 1);

        combo.TenCombo = "Mới";
        combo.ChiTiet = [new() { MaMonAn = -1, SoLuong = 2 }];
        Assert.Throws<LoiCsdlException>(() => _kho.LuuCombo(combo, 1));
        var sau = _kho.LayCombo().Single(c => c.KyHieu == "ZT_CB");
        Assert.Equal(("Gốc", a.MaMonAn), (sau.TenCombo, sau.ChiTiet.Single().MaMonAn));
    }

    [CanSqlServerFact]
    public void TrungMa_BaoDungLoi()
    {
        var mon = TaoMon("ZT01", 1000);
        mon.MaMonAn = 0;
        Assert.Contains("mã khác", Assert.Throws<LoiCsdlException>(() => _kho.LuuMon(mon, false, 1)).Message);
    }

    [CanSqlServerFact]
    public void ScriptNangCap_ChayNhieuLan_KhongMatDuLieu()
    {
        var script = File.ReadAllText(Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,
            "..", "..", "..", "..", "..", "..", "database", "cap_nhat", "01_thuc_don_combo.sql")));
        void NangCap()
        {
            // Bỏ USE để chạy đúng CSDL đang thử.
            foreach (var lo in Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline))
                if (!lo.Contains("USE ORDLIST") && !string.IsNullOrWhiteSpace(lo))
                    ChaySql(lo);
        }

        var truoc = _kho.LayCombo().Select(c => (c.KyHieu, c.GiaCombo, c.ChiTiet.Count)).ToList();
        ChaySql("ALTER TABLE dbo.Combo DROP CONSTRAINT CK_Combo_GiaCombo; ALTER TABLE dbo.Combo DROP COLUMN GiaCombo; ALTER TABLE dbo.MonAn DROP CONSTRAINT DF_MonAn_PhienBan; ALTER TABLE dbo.MonAn DROP COLUMN PhienBan, AnhMon;");
        try
        {
            Assert.Contains("cập nhật", Assert.Throws<LoiCsdlException>(() => _kho.LayCombo()).Message);
        }
        finally
        {
            NangCap();
        }
        Assert.Equal(truoc, _kho.LayCombo().Select(c => (c.KyHieu, c.GiaCombo, c.ChiTiet.Count)));

        ChaySql("UPDATE dbo.Combo SET GiaCombo = 70000 WHERE KyHieu = 'CB_TRUA1'");
        NangCap();
        Assert.Equal(70000, _kho.LayCombo().Single(c => c.KyHieu == "CB_TRUA1").GiaCombo);
        ChaySql("UPDATE dbo.Combo SET GiaCombo = 89000 WHERE KyHieu = 'CB_TRUA1'");
    }
}
