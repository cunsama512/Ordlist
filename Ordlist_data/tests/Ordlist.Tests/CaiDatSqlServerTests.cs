using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.Data;
using Ordlist.Data.Repositories;

namespace Ordlist.Tests;

/// <summary>Tạo một CSDL riêng bằng script chính, để thử sao lưu và phục hồi mà không đụng tới CSDL đang dùng.</summary>
public sealed class CsdlTam : IDisposable
{
    public const string Ten = "ORDLIST_THU_CAI_DAT";
    private readonly DbHelper? _master;

    public DbHelper Db { get; } = new("");

    public CsdlTam()
    {
        if (Environment.GetEnvironmentVariable("ORDLIST_TEST_DB") is not { Length: > 0 } chuoi)
            return;
        _master = new DbHelper(new SqlConnectionStringBuilder(chuoi) { InitialCatalog = "master" }.ConnectionString);
        Db = new DbHelper(new SqlConnectionStringBuilder(chuoi) { InitialCatalog = Ten }.ConnectionString);
        Xoa();
        ChayScript(_master, "csdl_sql_server_ordlist.sql");
    }

    public static void ChayScript(DbHelper db, string tep)
    {
        var duongDan = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "..", "database", tep));
        var script = Regex.Replace(File.ReadAllText(duongDan), @"\bORDLIST\b", Ten);
        db.ThucThi(connection =>
        {
            foreach (var lo in Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline).Where(l => l.Trim().Length > 0))
                new SqlCommand(lo, connection).ExecuteNonQuery();
            return true;
        });
    }

    public object? Doc(string cau) => Db.ThucThi(connection => new SqlCommand(cau, connection).ExecuteScalar());

    public void Dispose() => Xoa();

    private void Xoa()
    {
        SqlConnection.ClearAllPools();
        _master?.ThucThi(connection => new SqlCommand(
            $"IF DB_ID('{Ten}') IS NOT NULL BEGIN ALTER DATABASE {Ten} SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE {Ten}; END",
            connection).ExecuteNonQuery());
    }
}

[Collection("SqlServer")]
public class CaiDatSqlServerTests(CsdlTam csdl) : IClassFixture<CsdlTam>
{
    [CanSqlServerFact]
    public void CauHinh_LuuAnhVaMau_ChanGhiDe()
    {
        var kho = new CauHinhRepository(csdl.Db);
        var may1 = kho.Lay();
        var may2 = kho.Lay();
        var anh = new byte[200_000];
        Random.Shared.NextBytes(anh);
        (may1.TenQuan, may1.VatMacDinh, may1.AnhQR) = ("Quán Đậu Đỏ", 8.25m, anh);
        may1.Slogan = "Ngon như cơm nhà";
        may1.GhiChuCuoi = "Cảm ơn quý khách\r\nHẹn gặp lại";
        Assert.Equal(KetQuaGhi.ThanhCong, kho.Luu(may1, 1));

        var sau = kho.Lay();
        Assert.Equal(("Quán Đậu Đỏ", 8.25m, "Exports"), (sau.TenQuan, sau.VatMacDinh, sau.ThuMucXuat));
        Assert.Equal(anh, sau.AnhQR);
        Assert.Equal("Ngon như cơm nhà", sau.Slogan);
        Assert.Equal("Cảm ơn quý khách\r\nHẹn gặp lại", sau.GhiChuCuoi);
        Assert.Equal(KetQuaGhi.NguoiKhacDaSua, kho.Luu(may2, 1));
        Assert.Equal("Quán Đậu Đỏ", kho.Lay().TenQuan);
    }

    [CanSqlServerFact]
    public void CauHinh_BangTrong_LanLuuDauTienThemDong()
    {
        csdl.Doc("DELETE FROM dbo.CauHinh");
        var kho = new CauHinhRepository(csdl.Db);
        var c = kho.Lay();
        (c.TenQuan, c.DiaChi, c.DienThoai) = ("Quán mới", "Thủ Đức", "0281234567");
        Assert.Equal(KetQuaGhi.ThanhCong, kho.Luu(c, 1));
        Assert.Equal(KetQuaGhi.NguoiKhacDaSua, kho.Luu(c, 1));
        Assert.Equal("Quán mới", kho.Lay().TenQuan);
    }

    [CanSqlServerFact]
    public void GiamGia_Them_Sua_Trung_ChanGhiDe()
    {
        var kho = new KhuyenMaiRepository(csdl.Db);
        var moi = new GiamGia
        {
            MaCode = "THU75", TenGiamGia = "Thử", PhamVi = PhamViGiam.GiaoHang, Loai = LoaiGiaTri.PhanTram, GiaTri = 7.5m, GiamToiDa = 15000
        };
        Assert.Equal(KetQuaGhi.ThanhCong, kho.ThemGiamGia(moi, 1));
        Assert.Equal(KetQuaGhi.BiTrung, kho.ThemGiamGia(moi, 1));

        GiamGia Doc() => kho.LayGiamGia().Single(g => g.MaCode == "THU75");
        var (may1, may2) = (Doc(), Doc());
        Assert.Equal((PhamViGiam.GiaoHang, 7.5m, 15000m), (may1.PhamVi, may1.GiaTri, may1.GiamToiDa));
        (may1.GiamToiDa, may1.TrangThai) = (null, false);
        Assert.Equal(KetQuaGhi.ThanhCong, kho.SuaGiamGia(may1, 1));
        Assert.Equal(KetQuaGhi.NguoiKhacDaSua, kho.SuaGiamGia(may2, 1));
        Assert.True(Doc() is { GiamToiDa: null, TrangThai: false });
    }

    [CanSqlServerFact]
    public void GiamGia_HanDung_TinhHetNgay_TheoNgayMayChu()
    {
        var kho = new KhuyenMaiRepository(csdl.Db);
        var homNay = DateOnly.FromDateTime((DateTime)csdl.Doc("SELECT CONVERT(DATE, GETDATE())")!);
        void Them(string ma, DateOnly? han) => kho.ThemGiamGia(new GiamGia
        {
            MaCode = ma, TenGiamGia = ma, Loai = LoaiGiaTri.SoTien, GiaTri = 1000, NgayHetHan = han, DonToiThieu = 200000
        }, 1);
        Them("HAN_HOMNAY", homNay);
        Them("HAN_HOMQUA", homNay.AddDays(-1));
        Them("HAN_KHONG", null);

        var ma = kho.LayGiamGia().ToDictionary(g => g.MaCode);
        Assert.Equal((homNay, 200000m, false), (ma["HAN_HOMNAY"].NgayHetHan, ma["HAN_HOMNAY"].DonToiThieu, ma["HAN_HOMNAY"].DaHetHan));
        Assert.True(ma["HAN_HOMQUA"].DaHetHan);
        Assert.True(ma["HAN_KHONG"] is { NgayHetHan: null, DaHetHan: false });

        var sua = ma["HAN_HOMQUA"];
        (sua.NgayHetHan, sua.DonToiThieu) = (homNay.AddDays(1), 0);
        Assert.Equal(KetQuaGhi.ThanhCong, kho.SuaGiamGia(sua, 1));
        Assert.True(kho.LayGiamGia().Single(g => g.MaCode == "HAN_HOMQUA") is { DaHetHan: false, DonToiThieu: 0 });
    }

    [CanSqlServerFact]
    public void LichSuMua_BoDonHuyVaNhap_GomDonChiGhiSoDienThoai()
    {
        var kho = new KhachHangRepository(csdl.Db);
        var khach = new KhachHang { HoTen = "Khách quen", DienThoai = "0912000111" };
        kho.Them(khach);
        Assert.True(kho.LayLichSuMua(khach, 10) is { SoDon: 0, TongChi: 0, DonGanDay.Count: 0 });

        void Don(string so, string ma, string dienThoai, int trangThai, int tien, int gio) => csdl.Doc($"""
            INSERT INTO dbo.DonHang (SoDon, MaNguoiDung, MaKhachHang, SoDienThoai, LoaiDon, NgayDat, TongTien, TrangThai)
            VALUES ('{so}', 1, {ma}, '{dienThoai}', N'MangDi', '2026-12-20T{gio}:00:00', {tien}, {trangThai});
            INSERT INTO dbo.ChiTietDonHang (MaDonHang, MaMonAn, TenMonAn, DonViTinh, SoLuong, DonGia, ThanhTien)
            VALUES (SCOPE_IDENTITY(), 1, N'Món của {so}', N'Phần', 2, {tien}, {tien});
            IF {trangThai} = 2 -- Thu tiền mặt làm tròn lên 400 đ.
                INSERT INTO dbo.ThanhToan (MaDonHang, NgayThanhToan, HinhThuc, SoTienCanThu, TienKhachDua, TienThua)
                SELECT MaDonHang, NgayDat, N'TienMat', TongTien + 400, TongTien + 400, 0 FROM dbo.DonHang WHERE SoDon = '{so}';
            """);
        var maKhach = khach.MaKhachHang.ToString();
        Don("LS-1", maKhach, "0912000111", 2, 100000, 10);
        Don("LS-2", "NULL", "0912000111", 2, 50000, 11);
        Don("LS-HUY", maKhach, "0912000111", 0, 900000, 12);
        Don("LS-NHAP", maKhach, "0912000111", 1, 800000, 13);
        Don("LS-KHAC", "1", "0912000111", 2, 700000, 14); // Đã gắn khách khác.

        var ls = kho.LayLichSuMua(khach, 10);
        Assert.Equal((2, 150800m), (ls.SoDon, ls.TongChi));
        Assert.Equal(["LS-2", "LS-1"], ls.DonGanDay.Select(d => d.SoDon));
        Assert.Equal(new MonDaMua("Món của LS-1", "Phần", 2, 100000), Assert.Single(ls.DonGanDay[1].CacMon));

        // Chỉ hiện 1 đơn mới nhất nhưng tổng vẫn đủ.
        var gon = kho.LayLichSuMua(khach, 1);
        Assert.Equal((2, 150800m, "LS-2"), (gon.SoDon, gon.TongChi, Assert.Single(gon.DonGanDay).SoDon));
        Assert.Single(gon.DonGanDay[0].CacMon);
    }

    [CanSqlServerFact]
    public void PhuPhi_Them_Sua_ChanGhiDe()
    {
        var kho = new KhuyenMaiRepository(csdl.Db);
        kho.ThemPhuPhi(new PhuPhi { TenPhuPhi = "Phí đóng gói thử", Nhom = NhomPhuPhi.Khac, Loai = LoaiGiaTri.SoTien, GiaTri = 3000,
            ApDung = LoaiDonApDung.TaiCho | LoaiDonApDung.GiaoHang }, 1);
        PhuPhi Doc() => kho.LayPhuPhi().Single(p => p.TenPhuPhi == "Phí đóng gói thử");
        var (may1, may2) = (Doc(), Doc());
        Assert.Equal(LoaiDonApDung.TaiCho | LoaiDonApDung.GiaoHang, may1.ApDung);
        (may1.GiaTri, may1.ApDung) = (4000, LoaiDonApDung.MangDi);
        Assert.Equal(KetQuaGhi.ThanhCong, kho.SuaPhuPhi(may1, 1));
        Assert.Equal(KetQuaGhi.NguoiKhacDaSua, kho.SuaPhuPhi(may2, 1));
        Assert.Equal((4000, LoaiDonApDung.MangDi), (Doc().GiaTri, Doc().ApDung));
    }

    [CanSqlServerFact]
    public void CapNhat17_SuaKhoanMau_GiuKhoanCuaQuan_VaKhongDeLenLuaChonSauDo()
    {
        var kho = new KhuyenMaiRepository(csdl.Db);
        csdl.Doc("ALTER TABLE dbo.PhuPhi DROP CONSTRAINT CK_PhuPhi_ApDung, DF_PhuPhi_ApDungTaiCho, DF_PhuPhi_ApDungMangDi, DF_PhuPhi_ApDungGiaoHang; "
                 + "ALTER TABLE dbo.PhuPhi DROP COLUMN ApDungTaiCho, ApDungMangDi, ApDungGiaoHang");
        csdl.Doc("INSERT dbo.PhuPhi (KyHieu, TenPhuPhi, NhomPhuPhi, LoaiPhuPhi, GiaTri) VALUES ('PP_RIENG', N'Khoản riêng', N'Khac', N'SoTien', 1000)");
        LoaiDonApDung ApDung(string ten) => kho.LayPhuPhi().First(p => p.TenPhuPhi.Contains(ten)).ApDung;

        CsdlTam.ChayScript(csdl.Db, "cap_nhat/17_phu_phi_loai_don.sql");
        Assert.Equal(LoaiDonApDung.TaiCho, ApDung("phòng lạnh"));
        Assert.Equal(LoaiDonApDung.TatCa, ApDung("khăn lạnh"));
        Assert.Equal(LoaiDonApDung.MangDi | LoaiDonApDung.GiaoHang, ApDung("hộp xốp"));
        Assert.Equal(LoaiDonApDung.MangDi | LoaiDonApDung.GiaoHang, ApDung("Khoản riêng"));
        Assert.Equal(LoaiDonApDung.GiaoHang, ApDung("nội khu"));

        var phi = kho.LayPhuPhi().First(p => p.TenPhuPhi.Contains("phòng lạnh"));
        phi.ApDung = LoaiDonApDung.TatCa;
        kho.SuaPhuPhi(phi, 1);
        CsdlTam.ChayScript(csdl.Db, "cap_nhat/17_phu_phi_loai_don.sql");
        Assert.Equal(LoaiDonApDung.TatCa, ApDung("phòng lạnh"));
    }

    [CanSqlServerFact]
    public void KhachHang_PhanBietTrungSo_VoiMayKhacVuaSua()
    {
        var kho = new KhachHangRepository(csdl.Db);
        var a = new KhachHang { HoTen = "Khách Ấ", DienThoai = "0900000001", DiaChi = "Đường Ở" };
        Assert.Equal(KetQuaGhi.ThanhCong, kho.Them(a));
        Assert.True(a.MaKhachHang > 0);
        Assert.Equal(KetQuaGhi.BiTrung, kho.Them(new KhachHang { HoTen = "B", DienThoai = "0900000001" }));

        var (may1, may2) = (kho.LayTheoDienThoai("0900000001")!, kho.LayTheoDienThoai("0900000001")!);
        Assert.Equal(("Khách Ấ", "Đường Ở"), (may1.HoTen, may1.DiaChi));
        may1.DienThoai = "0911223344"; // Số của khách mẫu Lê Minh Anh.
        Assert.Equal(KetQuaGhi.BiTrung, kho.Sua(may1));
        may1.DienThoai = "0900000002";
        Assert.Equal(KetQuaGhi.ThanhCong, kho.Sua(may1));
        Assert.Equal(KetQuaGhi.NguoiKhacDaSua, kho.Sua(may2));
    }

    [CanSqlServerFact]
    public async Task HaiMayCungThemMotSo_ChiMotKhach()
    {
        var kho = new KhachHangRepository(csdl.Db);
        for (var lan = 0; lan < 20; lan++)
        {
            var so = $"09800000{lan:00}";
            await Task.WhenAll(Enumerable.Range(0, 4).Select(i => Task.Run(() =>
            {
                try { kho.Them(new KhachHang { HoTen = $"K{i}", DienThoai = so }); }
                catch (LoiCsdlException) { } // SQL Server hủy một bên khi hai bên chờ nhau.
            })));
            Assert.Equal(1, csdl.Doc($"SELECT COUNT(*) FROM dbo.KhachHang WHERE DienThoai = '{so}'"));
        }
    }

    [CanSqlServerFact]
    public void FileCapNhat_ChayLaiNhieuLan_KhongMatDuLieu()
    {
        var truoc = csdl.Doc("SELECT COUNT(*) FROM dbo.MonAn");
        // Đưa về cấu trúc cũ rồi chạy hai lần.
        csdl.Doc("ALTER TABLE dbo.GiamGia DROP CONSTRAINT DF_GiamGia_DonToiThieu, CK_GiamGia_DonToiThieu; ALTER TABLE dbo.GiamGia DROP COLUMN DonToiThieu, NgayHetHan");
        for (var lan = 0; lan < 2; lan++)
        {
            CsdlTam.ChayScript(csdl.Db, "cap_nhat/03_cai_dat.sql");
            CsdlTam.ChayScript(csdl.Db, "cap_nhat/03b_ma_giam_gia.sql");
        }
        Assert.DoesNotContain(new KhuyenMaiRepository(csdl.Db).LayGiamGia(), g => g.DonToiThieu != 0 || g.NgayHetHan is not null);
        Assert.Equal(truoc, csdl.Doc("SELECT COUNT(*) FROM dbo.MonAn"));
    }

    [CanSqlServerFact]
    public void SaoLuu_PhucHoi_KhiMayKhacDangNoi_VaBanCuThieuCot()
    {
        var kho = new SaoLuuRepository(csdl.Db);
        // Giả làm dữ liệu của phiên bản app cũ: chưa có cột AnhQR, cũng chưa ghi là đã chạy cập nhật nào.
        csdl.Doc("DROP TABLE IF EXISTS dbo.PhienBanCsdl");
        csdl.Doc("ALTER TABLE dbo.CauHinh DROP COLUMN AnhQR");
        var ban = kho.SaoLuu();
        Assert.NotNull(kho.LayDanhSach().Single(b => b.TenTep == ban).ThoiGian);
        csdl.Doc("INSERT INTO dbo.KhachHang (HoTenKhachHang, DienThoai) VALUES (N'Sau sao lưu', '0977777777')");

        // Máy khác đang mở giao dịch dở; phục hồi phải ngắt được máy này chứ không treo.
        using var mayKhac = new SqlConnection(
            new SqlConnectionStringBuilder(csdl.Db.ConnectionString) { WorkstationID = "MAY-THU-NGAN", Pooling = false }.ConnectionString);
        mayKhac.Open();
        new SqlCommand("BEGIN TRAN; UPDATE dbo.MonAn SET DonGia = DonGia + 1", mayKhac).ExecuteNonQuery();
        Assert.Contains("MAY-THU-NGAN", kho.LayMayDangNoi());

        var banTruocDo = kho.PhucHoi(ban, 1);

        Assert.Null(new KhachHangRepository(csdl.Db).LayTheoDienThoai("0977777777"));
        Assert.Null(new CauHinhRepository(csdl.Db).Lay().AnhQR); // Cột AnhQR đã được thêm lại.
        Assert.Equal("MULTI_USER", csdl.Doc("SELECT user_access_desc FROM sys.databases WHERE database_id = DB_ID()"));

        // Bấm nhầm thì phục hồi lại được từ bản tự lưu.
        kho.PhucHoi(banTruocDo, 1);
        Assert.NotNull(new KhachHangRepository(csdl.Db).LayTheoDienThoai("0977777777"));
    }

    [CanSqlServerFact]
    public void TuSaoLuu_MoiNgayMotBan_GhiDeBanCuNhat()
    {
        // Lùi nhật ký để giả làm đã qua n ngày.
        void QuaNgay(int n) => csdl.Doc(
            $"UPDATE msdb.dbo.backupset SET backup_finish_date = DATEADD(DAY, -{n}, backup_finish_date) WHERE database_name = '{CsdlTam.Ten}'");
        csdl.Doc($"EXEC msdb.dbo.sp_delete_database_backuphistory '{CsdlTam.Ten}'");
        var kho = new SaoLuuRepository(csdl.Db);
        Assert.Null(kho.LayLanTuDongGanNhat());

        var ngay1 = kho.SaoLuuTuDong(3);
        QuaNgay(1);
        var ngay2 = kho.SaoLuuTuDong(3);
        Assert.Equal(ngay2, kho.SaoLuuTuDong(3)); // Chốt ca lần hai trong ngày.
        QuaNgay(5); // Quán nghỉ vài ngày.
        var ngay3 = kho.SaoLuuTuDong(3);
        QuaNgay(1);
        Assert.Equal(3, new[] { ngay1, ngay2, ngay3 }.Distinct().Count());

        // Phục hồi bản cũ không làm lùi thứ tự: bản cũ nhất vẫn là bản bị thay.
        csdl.Doc("INSERT INTO dbo.KhachHang (HoTenKhachHang, DienThoai) VALUES (N'Sau tự lưu', '0966666666')");
        kho.PhucHoi(ngay2, 1);
        Assert.Null(new KhachHangRepository(csdl.Db).LayTheoDienThoai("0966666666"));
        Assert.Equal(ngay1, kho.SaoLuuTuDong(3));

        var trongDanhSach = kho.LayDanhSach().Where(b => b.LaTuDong && new[] { ngay1, ngay2, ngay3 }.Contains(b.TenTep)).ToList();
        Assert.Equal(3, trongDanhSach.Count);
        Assert.All(trongDanhSach, b => Assert.NotNull(b.ThoiGian));

        // CSDL mới dùng VAT 10%.
        Assert.Equal(10m, csdl.Doc("SELECT VATMacDinh FROM dbo.CauHinh"));
    }

    [CanSqlServerFact]
    public void TuSaoLuu_NhieuMayChotCaCungLuc_DeuXong_VaChiMotBan()
    {
        csdl.Doc($"EXEC msdb.dbo.sp_delete_database_backuphistory '{CsdlTam.Ten}'");
        var ten = new string[4];
        Parallel.For(0, ten.Length, new ParallelOptions { MaxDegreeOfParallelism = ten.Length },
            i => ten[i] = new SaoLuuRepository(csdl.Db).SaoLuuTuDong(30));
        Assert.Single(ten.Distinct());
    }

    [CanSqlServerFact]
    public void MayNoiQuaMang_SaoLuuDuoc_NhungKhongPhucHoi()
    {
        const string ten = "ordlist_thu_may_khac";
        void XoaTaiKhoan() => csdl.Doc($"DROP USER IF EXISTS {ten}; IF SUSER_ID('{ten}') IS NOT NULL DROP LOGIN {ten};");
        XoaTaiKhoan();
        csdl.Doc($"""
                  CREATE LOGIN {ten} WITH PASSWORD = 'Mat-khau-thu-1!';
                  CREATE USER {ten} FOR LOGIN {ten};
                  ALTER ROLE db_datareader ADD MEMBER {ten};
                  ALTER ROLE db_datawriter ADD MEMBER {ten};
                  GRANT BACKUP DATABASE TO {ten};
                  """);
        try
        {
            var chuoi = new SqlConnectionStringBuilder(csdl.Db.ConnectionString) { UserID = ten, Password = "Mat-khau-thu-1!", Pooling = false };
            var kho = new SaoLuuRepository(new DbHelper(chuoi.ConnectionString));
            var ban = kho.SaoLuu();
            Assert.Contains(new SaoLuuRepository(csdl.Db).LayDanhSach(), b => b.TenTep == ban);
            // Tự sao lưu lúc chốt ca chạy bằng quyền này, và lần hai phải ghi đè được tệp đã có.
            var tuDong = kho.SaoLuuTuDong(30);
            Assert.Equal(tuDong, kho.SaoLuuTuDong(30));
            Assert.NotNull(kho.LayLanTuDongGanNhat());
            Assert.False(kho.CoQuyenPhucHoi());
            Assert.NotEmpty(kho.LayNoiLuu().May);
            Assert.Contains("máy chủ dữ liệu", Assert.Throws<LoiCsdlException>(() => kho.PhucHoi(ban, 1)).Message);
        }
        finally
        {
            XoaTaiKhoan();
        }
    }

    [CanSqlServerFact]
    public void PhucHoi_TepHongHoacLa_BiTuChoi_DuLieuVanConNguyen()
    {
        var kho = new SaoLuuRepository(csdl.Db);
        Assert.Throws<LoiCsdlException>(() => kho.PhucHoi(@"..\khac.bak", 1));

        // Bản sao lưu của CSDL khác nhưng đặt tên giống.
        var thuMuc = kho.LayNoiLuu().ThuMuc;
        var tenLa = CsdlTam.Ten + "_20200101_000000.bak";
        csdl.Doc($"BACKUP DATABASE model TO DISK = N'{thuMuc}/{tenLa}' WITH COPY_ONLY, INIT");
        Assert.Contains("không phải bản sao lưu đầy đủ", Assert.Throws<LoiCsdlException>(() => kho.PhucHoi(tenLa, 1)).Message);
        Assert.Equal(40, csdl.Doc("SELECT COUNT(*) FROM dbo.MonAn"));
    }
}
