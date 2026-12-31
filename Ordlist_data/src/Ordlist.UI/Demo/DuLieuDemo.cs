using System.Data;
using Microsoft.Data.SqlClient;
using Ordlist.Business.Services;
using Ordlist.Core.BanHang;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.Data;
using Ordlist.Data.Repositories;

namespace Ordlist.UI.Demo;

/// <summary>
/// Chỉ có trong bản demo: thêm ảnh món, khoảng 30 ngày đơn mẫu, và đặt lại dữ liệu về ban đầu.
/// Tiền của mỗi đơn do chính <see cref="TinhTienService"/> tính, nên khớp với đơn lập bằng tay.
/// </summary>
public static class DuLieuDemo
{
    /// <summary>Mọi việc ở đây chỉ chạy trên CSDL có đúng tên này, để không bao giờ đụng tới dữ liệu khác.</summary>
    public const string TenCsdl = "ORDLIST_DEMO";
    public const int SoNgay = 30;
    public const int SoDonHomNayItNhat = 8;

    private const string DauDaThem = "demo_30_ngay_don_mau";
    private const string DauDaNapAnh = "demo_anh_mon_2";
    private const string DauDaDienSlogan = "demo_slogan";
    private const string ThuMucAnh = "anh-mon/";
    private const int MaChuQuan = 1, MaThuNgan = 2, MaPhucVu = 3; // Theo thứ tự trong script dữ liệu mẫu.
    private const decimal TienDauCa = 500_000m;

    private static readonly (string Ten, string So, string DiaChi)[] KhachMau =
    [
        ("Lê Minh Anh", "0911223344", "45 Hoàng Diệu 2, Thủ Đức"),
        ("Phạm Gia Huy", "0922334455", "102 Đặng Văn Bi, Thủ Đức"),
        ("Võ Ngọc Hân", "0933445566", "78 Lê Văn Việt, Thủ Đức"),
        ("Đặng Quốc Bảo", "0900000104", "15 Dân Chủ, Thủ Đức"),
        ("Bùi Thanh Trúc", "0900000105", "220 Kha Vạn Cân, Thủ Đức"),
        ("Ngô Hải Đăng", "0900000106", "9 Tô Ngọc Vân, Thủ Đức"),
        ("Hồ Khánh Linh", "0900000107", "31 Thống Nhất, Thủ Đức"),
        ("Trương Nhật Nam", "0900000108", "64 Đường số 17, Thủ Đức")
    ];

    private static readonly string[] LyDoHuy =
        ["Khách đổi ý", "Khách đặt nhầm món", "Món hết giữa chừng", "Khách chờ lâu", "Trùng đơn"];

    /// <summary>
    /// Thêm ảnh món và đơn mẫu nếu CSDL demo này chưa từng được thêm. Đã có rồi thì chỉ bù đơn mẫu cho những ngày
    /// chưa có đơn, để mở demo ngày nào cũng có đơn của hôm nay. Tất cả nằm trong một giao dịch.
    /// </summary>
    /// <param name="bayGio">Đơn mẫu trải từ 30 ngày trước tới lúc này.</param>
    public static void ThemDonMau(string chuoiKetNoi, DateTime? bayGio = null) => Chay(() =>
    {
        KiemTraTen(chuoiKetNoi);
        var thucDon = new DonHangRepository(new DbHelper(chuoiKetNoi)).LayThucDon();
        using var ketNoi = Mo(chuoiKetNoi);
        Lenh(ketNoi, null, "SET XACT_ABORT ON");
        using var giaoDich = ketNoi.BeginTransaction();
        // Cùng khóa với KhoiTaoCsdl, để nhiều cửa sổ mở một lúc chỉ có một bên thêm.
        Lenh(ketNoi, giaoDich,
            """
            DECLARE @KetQua INT;
            EXEC @KetQua = sp_getapplock @Resource = N'Ordlist.KhoiTao', @LockMode = 'Exclusive', @LockTimeout = 60000;
            IF @KetQua < 0 THROW 50001, N'Cửa sổ khác đang chuẩn bị dữ liệu.', 1;
            """);
        NapAnhMon(ketNoi, giaoDich);
        // Có dấu riêng để CSDL demo cũ cũng được điền, còn Chủ quán đã xóa slogan thì không tự hiện lại.
        Lenh(ketNoi, giaoDich,
            $"""
            IF NOT EXISTS (SELECT 1 FROM dbo.PhienBanCsdl WHERE TenCapNhat = N'{DauDaDienSlogan}')
            BEGIN
                UPDATE dbo.CauHinh SET Slogan = N'Gọi món nhanh, tính tiền gọn' WHERE Slogan IS NULL;
                INSERT INTO dbo.PhienBanCsdl (TenCapNhat) VALUES (N'{DauDaDienSlogan}');
            END
            """);
        if (Lay<int>(ketNoi, giaoDich, $"SELECT COUNT(*) FROM dbo.PhienBanCsdl WHERE TenCapNhat = N'{DauDaThem}'") > 0)
        {
            BuNgayTrong(ketNoi, giaoDich, thucDon, bayGio ?? Lay<DateTime>(ketNoi, giaoDich, "SELECT GETDATE()"));
            giaoDich.Commit();
            return;
        }

        // Đơn mẫu duy nhất của script có ngày cố định và VAT cũ, làm lệch số của ca ngày đó: thay bằng các đơn bên dưới.
        foreach (var bang in new[] { "ThanhToan", "ChiTietPhuPhi", "ChiTietDonHang", "DonHang" })
            Lenh(ketNoi, giaoDich,
                $"""
                DELETE FROM dbo.{bang} WHERE MaDonHang IN (SELECT MaDonHang FROM dbo.DonHang WHERE MaDonHang = 1 AND SoDon = '20261216-001')
                    AND NOT EXISTS (SELECT 1 FROM dbo.PhieuBep WHERE MaDonHang = 1)
                """);

        // Demo cần đăng nhập nhanh bằng cả ba vai trò, nên tài khoản Phục vụ mẫu không bắt đổi mật khẩu.
        Lenh(ketNoi, giaoDich, "UPDATE dbo.NguoiDung SET PhaiDoiMatKhau = 0 WHERE TenDangNhap = 'phucvu'");
        // Bản demo gửi thử trước đây để tên và địa chỉ có chữ [MẪU], hiện cả trên hóa đơn.
        Lenh(ketNoi, giaoDich,
            """
            UPDATE dbo.CauHinh SET TenQuan = N'Ordlist' WHERE TenQuan LIKE N'[[]MẪU]%';
            UPDATE dbo.CauHinh SET DiaChi = LTRIM(REPLACE(DiaChi, N'[MẪU]', N''));
            """);
        Lenh(ketNoi, giaoDich, "UPDATE dbo.CauHinh SET LogoAnh = @Logo WHERE LogoAnh IS NULL", ("@Logo", DocFile("logo-demo.png")));
        foreach (var (ten, so, diaChi) in KhachMau)
            Lenh(ketNoi, giaoDich,
                """
                IF NOT EXISTS (SELECT 1 FROM dbo.KhachHang WHERE DienThoai = @So)
                    INSERT INTO dbo.KhachHang (HoTenKhachHang, DienThoai, DiaChi) VALUES (@Ten, @So, @DiaChi)
                """, ("@Ten", ten), ("@So", so), ("@DiaChi", diaChi));

        var luc = bayGio ?? Lay<DateTime>(ketNoi, giaoDich, "SELECT GETDATE()");
        var ngauNhien = new Random(20261230); // Cố định để lần đặt lại nào cũng ra dữ liệu giống nhau.
        var don = TaoDon(thucDon, ngauNhien, CacNgay(luc), luc, out var ca);
        ThemDonNhap(don, thucDon, ngauNhien, luc);
        GhiDon(ketNoi, giaoDich, don);
        GhiCa(ketNoi, giaoDich, ca);
        Lenh(ketNoi, giaoDich, "INSERT INTO dbo.PhienBanCsdl (TenCapNhat) VALUES (@Ten)", ("@Ten", DauDaThem));
        giaoDich.Commit();
    });

    /// <summary>
    /// Bù đơn mẫu cho các ngày trong 30 ngày qua chưa có đơn nào, và cho hôm nay nếu chưa có đơn nào thu tiền.
    /// Chỉ thêm đơn mới, không sửa đơn hay ca đã có.
    /// </summary>
    private static void BuNgayTrong(SqlConnection ketNoi, SqlTransaction giaoDich, ThucDonBanHang thucDon, DateTime bayGio)
    {
        if (!thucDon.Mon.Any(m => m.ConHang))
            return;
        bool Co(string sql, DateTime ngay)
        {
            using var lenh = new SqlCommand($"SELECT CASE WHEN EXISTS ({sql}) THEN 1 ELSE 0 END", ketNoi, giaoDich);
            lenh.Parameters.AddWithValue("@Tu", ngay);
            lenh.Parameters.AddWithValue("@Den", ngay.AddDays(1));
            return (int)lenh.ExecuteScalar() == 1;
        }

        foreach (var ngay in CacNgay(bayGio))
        {
            if (Co("SELECT 1 FROM dbo.ThanhToan WHERE NgayThanhToan >= @Tu AND NgayThanhToan < @Den", ngay)
                || (ngay < bayGio.Date && Co("SELECT 1 FROM dbo.DonHang WHERE NgayDat >= @Tu AND NgayDat < @Den", ngay)))
                continue;
            var don = TaoDon(thucDon, new Random(DateOnly.FromDateTime(ngay).DayNumber), [ngay], bayGio, out var ca);
            // Thu ngân có ca của chính người dùng trong ngày này: ghi tiền cho Chủ quán (thu ngoài ca), để số tiền
            // phải có trong két của ca đó không đổi.
            if (Co($"SELECT 1 FROM dbo.CaLam WHERE MaThuNgan = {MaThuNgan} AND MoLuc < @Den AND (DongLuc IS NULL OR DongLuc > @Tu)", ngay))
            {
                don = don.Where(d => d.LucHuy is null).Select(d => d with { MaNguoiThu = MaChuQuan }).ToList();
                ca = [];
            }
            GhiDon(ketNoi, giaoDich, don);
            GhiCa(ketNoi, giaoDich, ca);
        }
    }

    private static IEnumerable<DateTime> CacNgay(DateTime bayGio) =>
        Enumerable.Range(0, SoNgay + 1).Select(i => bayGio.Date.AddDays(i - SoNgay));

    /// <summary>Lúc dữ liệu demo được tạo; null nếu chưa có.</summary>
    public static DateTime? LucTao(string chuoiKetNoi)
    {
        DateTime? luc = null;
        Chay(() =>
        {
            using var ketNoi = Mo(chuoiKetNoi);
            using var lenh = new SqlCommand($"SELECT NgayChay FROM dbo.PhienBanCsdl WHERE TenCapNhat = N'{DauDaThem}'", ketNoi);
            luc = lenh.ExecuteScalar() as DateTime?;
        });
        return luc;
    }

    /// <summary>Xóa CSDL demo rồi tạo lại từ đầu. Các cửa sổ khác phải đóng trước.</summary>
    public static void DatLai(string chuoiKetNoi)
    {
        KiemTraTen(chuoiKetNoi);
        SqlConnection.ClearAllPools();
        Chay(() =>
        {
            using var master = Mo(chuoiKetNoi, "master");
            // SINGLE_USER cắt nốt kết nối còn sót của cửa sổ vừa đóng.
            Lenh(master, null,
                $"""
                IF DB_ID(N'{TenCsdl}') IS NOT NULL
                BEGIN
                    IF DATABASEPROPERTYEX(N'{TenCsdl}', 'Status') = 'ONLINE'
                        ALTER DATABASE [{TenCsdl}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                    DROP DATABASE [{TenCsdl}];
                END
                """);
        });
        new KhoiTaoCsdl(chuoiKetNoi).ChuanBi(BanCaiDat.Demo);
        ThemDonMau(chuoiKetNoi);
    }

    /// <summary>False khi appsettings.json trỏ tới một CSDL khác: ứng dụng vẫn chạy nhưng không có phần dữ liệu demo.</summary>
    public static bool LaCsdlDemo(string chuoiKetNoi) =>
        new SqlConnectionStringBuilder(chuoiKetNoi).InitialCatalog.Equals(TenCsdl, StringComparison.OrdinalIgnoreCase);

    private static void KiemTraTen(string chuoiKetNoi)
    {
        if (!LaCsdlDemo(chuoiKetNoi))
            throw new LoiCsdlException($"Chỉ làm được việc này trên cơ sở dữ liệu {TenCsdl}. Chưa có gì thay đổi.");
    }

    // ----- Sinh đơn -----

    private sealed record DonMau(DonHang Don, int MaNguoiLap, KhoanThu? Thu, DateTime? LucThu, int MaNguoiThu)
    {
        public string? LyDo { get; init; }
        public DateTime? LucHuy { get; init; }
    }

    private sealed record CaMau(DateTime Mo, DateTime Dong, decimal DuKien, decimal Dem, string? LyDo);

    private static List<DonMau> TaoDon(ThucDonBanHang thucDon, Random ngauNhien, IEnumerable<DateTime> cacNgay, DateTime bayGio,
        out List<CaMau> cacCa)
    {
        var ketQua = new List<DonMau>();
        cacCa = [];
        var hetHan = bayGio.AddMinutes(-5);

        foreach (var ngay in cacNgay)
        {
            var cuoiTuan = ngay.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
            var soDon = ngauNhien.Next(18, 27) + (cuoiTuan ? 11 : 0);
            var trongNgay = Enumerable.Range(0, soDon).Select(_ => ChonGio(ngauNhien, ngay)).Order()
                .Select(luc => TaoMotDon(thucDon, ngauNhien, luc))
                .Where(d => (d.LucHuy ?? d.LucThu) <= hetHan)
                .ToList();
            var moCua = ngay.AddHours(6);
            if (ngay == bayGio.Date && trongNgay.Count(d => d.LucThu is not null) < SoDonHomNayItNhat)
            {
                // Mở demo sớm thì chưa tới giờ đông khách: dồn vài đơn vào trước lúc này để trang chủ không toàn số 0.
                moCua = bayGio.Hour >= 8 ? moCua : ngay > bayGio.AddHours(-2) ? ngay : bayGio.AddHours(-2);
                trongNgay = TaoDonSom(thucDon, ngauNhien, moCua, hetHan);
            }
            ketQua.AddRange(trongNgay);

            // Hai ca: sáng tới 14:30, chiều tới khi đóng cửa. Hôm nay thì ca cuối đóng ngay trước lúc này.
            DateTime dauNgay = moCua, giuaNgay = ngay.AddHours(14.5), cuoiNgay = ngay.AddHours(23.5);
            foreach (var (mo, dongDu) in new[] { (dauNgay, giuaNgay), (giuaNgay, cuoiNgay) })
            {
                var dong = dongDu < bayGio ? dongDu : bayGio.AddMinutes(-1);
                if (dong > mo && trongNgay.Any(d => d.LucThu >= mo && d.LucThu < dong))
                    cacCa.Add(TaoCa(ketQua, mo, dong, cacCa.Count));
            }
        }

        return ketQua;
    }

    private static List<DonMau> TaoDonSom(ThucDonBanHang thucDon, Random r, DateTime tu, DateTime den)
    {
        if (den - tu < TimeSpan.FromMinutes(10))
            return []; // Vừa qua nửa đêm: lần mở sau sẽ thêm.
        LoaiDon[] loai = [LoaiDon.TaiCho, LoaiDon.MangDi, LoaiDon.TaiCho, LoaiDon.GiaoHang];
        return Enumerable.Range(0, SoDonHomNayItNhat).Select(i =>
        {
            var luc = tu + (den - tu) * ((i + r.NextDouble() * 0.6) / SoDonHomNayItNhat);
            var don = TaoMotDon(thucDon, r, luc, loai[i % loai.Length]);
            return don with { LucThu = luc + (den - luc) * 0.5 < luc.AddMinutes(8) ? luc + (den - luc) * 0.5 : luc.AddMinutes(8) };
        }).ToList();
    }

    /// <summary>Hai đơn nháp đang chờ và một đơn đang đi giao chưa thu tiền, để Thu ngân có việc làm ngay khi mở demo.</summary>
    private static void ThemDonNhap(List<DonMau> ketQua, ThucDonBanHang thucDon, Random ngauNhien, DateTime bayGio)
    {
        foreach (var (ban, phut) in new[] { ("Bàn 3", 12), ("Bàn 7", 6) })
        {
            var nhap = TaoMotDon(thucDon, ngauNhien, bayGio.AddMinutes(-phut), LoaiDon.TaiCho).Don;
            nhap.BanHoacDiaChi = ban;
            nhap.TrangThai = TrangThaiDon.Nhap;
            ketQua.Add(new DonMau(nhap, MaPhucVu, null, null, 0));
        }
        var giao = TaoMotDon(thucDon, ngauNhien, bayGio.AddMinutes(-25), LoaiDon.GiaoHang).Don;
        (giao.TrangThai, giao.TrangThaiGiao, giao.NgayDiGiao) = (TrangThaiDon.Nhap, TrangThaiGiao.DangGiao, bayGio.AddMinutes(-9));
        ketQua.Add(new DonMau(giao, MaThuNgan, null, null, 0));
    }

    private static DateTime ChonGio(Random r, DateTime ngay)
    {
        // Đông nhất buổi trưa và tối, sáng bán cà phê và phở, chiều vắng.
        var (tu, den) = r.Next(100) switch
        {
            < 20 => (6.5, 9.5),
            < 58 => (11.0, 13.2),
            < 68 => (14.6, 17.0),
            _ => (17.5, 21.0)
        };
        return ngay.AddSeconds((int)((tu + r.NextDouble() * (den - tu)) * 3600));
    }

    private static DonMau TaoMotDon(ThucDonBanHang thucDon, Random r, DateTime luc, LoaiDon? loaiCoDinh = null)
    {
        var loai = loaiCoDinh ?? r.Next(100) switch { < 62 => LoaiDon.TaiCho, < 82 => LoaiDon.MangDi, _ => LoaiDon.GiaoHang };
        var don = new DonHang { LoaiDon = loai, NgayDat = luc, TyLeVat = thucDon.Quan.TyLeVat };
        ChonMon(thucDon, r, don, luc.Hour);

        if (loai == LoaiDon.TaiCho)
            don.BanHoacDiaChi = $"Bàn {r.Next(1, 16)}";
        else if (loai == LoaiDon.GiaoHang || r.Next(3) == 0)
        {
            var khach = KhachMau[r.Next(KhachMau.Length)];
            (don.TenKhach, don.SoDienThoai) = (khach.Ten, khach.So);
            if (loai == LoaiDon.GiaoHang)
                don.BanHoacDiaChi = khach.DiaChi;
        }
        if (loai != LoaiDon.TaiCho && thucDon.PhuPhi.FirstOrDefault(p => p.Nhom == NhomPhi.Khac && p.Cach == CachTinh.SoTien && p.ApDung.Gom(loai)) is { } hop)
            don.PhuPhi.Add(DonHangService.TaoPhuPhi(hop));
        var phiGiao = thucDon.PhuPhi.Where(p => p.Nhom == NhomPhi.GiaoHang).ToList();
        if (loai == LoaiDon.GiaoHang && phiGiao.Count > 0)
            don.PhuPhi.Add(DonHangService.TaoPhuPhi(phiGiao[r.Next(phiGiao.Count)]));
        var maGiam = thucDon.MaGiam.Where(m => !m.ChiGiaoHang || loai == LoaiDon.GiaoHang).ToList();
        if (maGiam.Count > 0 && r.Next(100) < 10)
            don.MaGiam = maGiam[r.Next(maGiam.Count)];
        TinhTienService.Tinh(don);

        var hinhThuc = r.Next(100) switch { < 55 => HinhThucThanhToan.TienMat, < 90 => HinhThucThanhToan.ChuyenKhoan, _ => HinhThucThanhToan.The };
        var canThu = TinhTienService.TinhCanThu(don.TongTien, hinhThuc);
        // Khách trả tiền mặt thường đưa tờ chẵn.
        var khachDua = hinhThuc == HinhThucThanhToan.TienMat ? Math.Ceiling(canThu / 50_000m) * 50_000m : canThu;
        var thu = new KhoanThu(hinhThuc, canThu, canThu - don.TongTien, khachDua, khachDua - canThu);
        var lucThu = luc.AddMinutes(loai == LoaiDon.TaiCho ? r.Next(25, 70) : r.Next(5, 15));
        var nguoiLap = loai == LoaiDon.TaiCho && r.Next(100) < 85 ? MaPhucVu : MaThuNgan;

        don.TrangThai = TrangThaiDon.DaThanhToan;
        var ketQua = new DonMau(don, nguoiLap, thu, lucThu, MaThuNgan);
        var huy = r.Next(100);
        if (huy >= 5 || loaiCoDinh is not null)
            return ketQua;

        don.TrangThai = TrangThaiDon.DaHuy;
        ketQua = ketQua with { LyDo = LyDoHuy[r.Next(LyDoHuy.Length)], LucHuy = lucThu.AddMinutes(r.Next(2, 10)) };
        // Khoảng một nửa bị hủy trước khi khách trả tiền.
        return huy < 3 ? ketQua : ketQua with { Thu = null, LucThu = null, LucHuy = luc.AddMinutes(r.Next(3, 12)) };
    }

    private static void ChonMon(ThucDonBanHang thucDon, Random r, DonHang don, int gio)
    {
        // Nhóm theo thứ tự trong dữ liệu mẫu: 0 khai vị, 1 cơm, 2 bún phở, 3 lẩu nướng, 4 đồ uống, 5 tráng miệng.
        var nhom = thucDon.Nhom.Select(n => thucDon.Mon.Where(m => m.MaDanhMuc == n.MaDanhMuc && m.ConHang).ToList()).ToList();
        var combo = thucDon.Combo.Where(c => c.ConHang && c.GiaBan < (gio >= 17 ? 1_000_000m : 100_000m)).ToList();
        if (combo.Count > 0 && r.Next(100) < 14)
            DonHangService.ThemCombo(don, combo[r.Next(combo.Count)]);

        var soNguoi = don.LoaiDon == LoaiDon.TaiCho ? r.Next(1, 5) : r.Next(1, 4);
        if (gio >= 17 && soNguoi >= 3 && r.Next(2) == 0)
        {
            Them(3);
            Them(0);
        }
        else if (don.Combo.Count == 0)
        {
            for (var i = 0; i < soNguoi; i++)
                Them(gio < 10 ? 2 : r.Next(100) < 65 ? 1 : 2);
        }
        for (var i = 0; i < soNguoi; i++)
            if (r.Next(100) < 75)
                Them(4);
        if (r.Next(100) < 20)
            Them(5);
        if (don.Trong)
            DonHangService.ThemMon(don, thucDon.Mon.First(m => m.ConHang));

        void Them(int viTri)
        {
            if (viTri >= nhom.Count || nhom[viTri] is not { Count: > 0 } mon)
                return;
            // Món đứng đầu nhóm bán chạy hơn, để biểu đồ món bán chạy có thứ hạng rõ.
            var chon = mon[Math.Min(r.Next(mon.Count), r.Next(mon.Count))];
            var ghiChu = viTri == 4 && r.Next(3) == 0 ? "Ít đá" : viTri is 1 or 2 && r.Next(6) == 0 ? "Không hành" : null;
            DonHangService.ThemMon(don, chon, ghiChu);
        }
    }

    private static CaMau TaoCa(List<DonMau> don, DateTime mo, DateTime dong, int thuTu)
    {
        var tienMat = don.Where(d => d.Thu is { HinhThuc: HinhThucThanhToan.TienMat }).ToList();
        var duKien = TienDauCa
                     + tienMat.Where(d => d.LucThu >= mo && d.LucThu < dong).Sum(d => d.Thu!.CanThu)
                     - tienMat.Where(d => d.LucHuy >= mo && d.LucHuy < dong).Sum(d => d.Thu!.CanThu);
        // Thỉnh thoảng một ca đếm lệch, để thấy cột chênh lệch và lý do trong báo cáo.
        return (thuTu % 13) switch
        {
            4 => new CaMau(mo, dong, duKien, duKien - 20_000m, "Thối nhầm tiền cho khách"),
            9 => new CaMau(mo, dong, duKien, duKien + 5_000m, "Khách không lấy tiền thối"),
            _ => new CaMau(mo, dong, duKien, duKien, null)
        };
    }

    // ----- Ghi vào CSDL -----

    private static void GhiDon(SqlConnection ketNoi, SqlTransaction giaoDich, List<DonMau> cacDon)
    {
        int MaCuoi(string bang, string cot) => Lay<int>(ketNoi, giaoDich, $"SELECT ISNULL(MAX({cot}), 0) FROM dbo.{bang}");
        var maDon = MaCuoi("DonHang", "MaDonHang");
        var maCombo = MaCuoi("DonHangCombo", "MaDonHangCombo");
        var maKhach = Bang(ketNoi, giaoDich, "SELECT DienThoai, MIN(MaKhachHang) FROM dbo.KhachHang WHERE DienThoai IS NOT NULL GROUP BY DienThoai");
        var soCuoi = Bang(ketNoi, giaoDich,
            "SELECT LEFT(SoDon, 8), MAX(TRY_CAST(SUBSTRING(SoDon, 10, 20) AS INT)) FROM dbo.DonHang WHERE SoDon LIKE '[0-9]%-%' GROUP BY LEFT(SoDon, 8)");

        var don = TaoBang("MaDonHang", "SoDon", "MaNguoiDung", "MaKhachHang", "TenKhach", "SoDienThoai", "BanHoacDiaChi", "LoaiDon", "NgayDat",
            "MaGiamGia", "TamTinh", "TienGiam", "TongPhuPhi", "TyLeVAT", "TienVAT", "TongTien", "TrangThai", "LyDoHuy", "MaNguoiHuy", "NgayHuy",
            "TrangThaiGiao", "NgayDiGiao", "NgayGiao");
        var combo = TaoBang("MaDonHangCombo", "MaDonHang", "MaCombo", "TenCombo", "SoLuong", "DonGia", "ThanhTien", "GhiChu");
        var chiTiet = TaoBang("MaDonHang", "MaMonAn", "TenMonAn", "DonViTinh", "SoLuong", "DonGia", "ThanhTien", "GhiChu", "MaDonHangCombo");
        var phuPhi = TaoBang("MaDonHang", "MaPhuPhi", "TenPhuPhi", "NhomPhuPhi", "LoaiPhuPhi", "GiaTri", "ThanhTienPhuPhi");
        var thanhToan = TaoBang("MaDonHang", "HinhThuc", "SoTienCanThu", "TienLamTron", "TienKhachDua", "TienThua", "NgayThanhToan", "MaNguoiThu");

        foreach (var mau in cacDon.OrderBy(d => d.Don.NgayDat))
        {
            var d = mau.Don;
            var ma = ++maDon;
            var ngay = d.NgayDat.ToString("yyyyMMdd");
            // Đơn mẫu đã thu tiền coi như giao xong ngay sau đó; đơn hủy thì chưa đi giao.
            if (d is { LoaiDon: LoaiDon.GiaoHang, TrangThai: TrangThaiDon.DaThanhToan })
                (d.TrangThaiGiao, d.NgayDiGiao, d.NgayGiao) = (TrangThaiGiao.DaGiao, mau.LucThu, mau.LucThu);
            var so = soCuoi[ngay] = soCuoi.GetValueOrDefault(ngay) + 1;
            Them(don, ma, $"{ngay}-{so:000}", mau.MaNguoiLap, d.SoDienThoai is { } dt && maKhach.TryGetValue(dt, out var k) ? k : null,
                d.TenKhach, d.SoDienThoai, d.BanHoacDiaChi, d.LoaiDon.ToString(), d.NgayDat, d.MaGiam?.MaGiamGia, d.TamTinh, d.TienGiam,
                d.TongPhuPhi, d.TyLeVat, d.TienVat, d.TongTien, (int)d.TrangThai, mau.LyDo, mau.LyDo is null ? null : MaThuNgan, mau.LucHuy,
                (int)d.TrangThaiGiao, d.NgayDiGiao, d.NgayGiao);

            foreach (var c in d.Combo)
            {
                Them(combo, ++maCombo, ma, c.MaCombo, c.TenCombo, c.SoLuong, c.DonGia, c.ThanhTien, c.GhiChu);
                var phan = c.ChiaTien();
                for (var i = 0; i < c.Mon.Count; i++)
                    ThemMon(c.Mon[i], c.Mon[i].SoLuong * c.SoLuong, phan[i], maCombo);
            }
            foreach (var mon in d.Mon)
                ThemMon(mon, mon.SoLuong, mon.ThanhTien, null);
            foreach (var p in d.PhuPhiApDung)
                Them(phuPhi, ma, p.MaPhuPhi, p.Ten, p.Nhom.ToString(), p.Cach.ToString(), p.GiaTri, p.ThanhTien);
            if (mau.Thu is { } thu)
                Them(thanhToan, ma, thu.HinhThuc.ToString(), thu.CanThu, thu.TienLamTron, thu.TienKhachDua, thu.TienThua, mau.LucThu, mau.MaNguoiThu);

            void ThemMon(DongMon mon, int soLuong, decimal thanhTien, int? cuaCombo) =>
                Them(chiTiet, ma, mon.MaMonAn, mon.TenMonAn, mon.DonViTinh, soLuong, mon.DonGia, thanhTien, mon.GhiChu, cuaCombo);
        }

        GhiBang(ketNoi, giaoDich, "DonHang", don);
        GhiBang(ketNoi, giaoDich, "DonHangCombo", combo);
        GhiBang(ketNoi, giaoDich, "ChiTietDonHang", chiTiet);
        GhiBang(ketNoi, giaoDich, "ChiTietPhuPhi", phuPhi);
        GhiBang(ketNoi, giaoDich, "ThanhToan", thanhToan);
    }

    private static void GhiCa(SqlConnection ketNoi, SqlTransaction giaoDich, List<CaMau> cacCa)
    {
        var bang = TaoBang("MaThuNgan", "MoLuc", "TienDauCa", "DongLuc", "TienDuKien", "TienDem", "LyDoLech");
        foreach (var ca in cacCa)
            Them(bang, MaThuNgan, ca.Mo, TienDauCa, ca.Dong, ca.DuKien, ca.Dem, ca.LyDo);
        GhiBang(ketNoi, giaoDich, "CaLam", bang);
    }

    private static DataTable TaoBang(params string[] cot)
    {
        var bang = new DataTable();
        foreach (var ten in cot)
            bang.Columns.Add(ten, typeof(object));
        return bang;
    }

    private static void Them(DataTable bang, params object?[] giaTri) =>
        bang.Rows.Add(giaTri.Select(g => g ?? DBNull.Value).ToArray());

    private static void GhiBang(SqlConnection ketNoi, SqlTransaction giaoDich, string ten, DataTable bang)
    {
        // CheckConstraints: dữ liệu mẫu cũng phải đúng mọi ràng buộc như đơn thật.
        using var chep = new SqlBulkCopy(ketNoi, SqlBulkCopyOptions.KeepIdentity | SqlBulkCopyOptions.CheckConstraints, giaoDich)
        {
            DestinationTableName = $"dbo.{ten}",
            BulkCopyTimeout = 120
        };
        foreach (DataColumn cot in bang.Columns)
            chep.ColumnMappings.Add(cot.ColumnName, cot.ColumnName);
        chep.WriteToServer(bang);
    }

    // ----- Ảnh món -----

    /// <summary>
    /// Chỉ nạp một lần, và chỉ cho món chưa có ảnh, chưa ai sửa. Nhờ vậy CSDL demo tạo từ trước cũng có ảnh,
    /// còn ảnh người dùng tự chọn hay đã bỏ thì giữ nguyên. Nguồn và giấy phép ghi trong AnhMon/NGUON_ANH.txt.
    /// </summary>
    private static void NapAnhMon(SqlConnection ketNoi, SqlTransaction giaoDich)
    {
        if (Lay<int>(ketNoi, giaoDich, $"SELECT COUNT(*) FROM dbo.PhienBanCsdl WHERE TenCapNhat = N'{DauDaNapAnh}'") > 0)
            return;
        foreach (var ten in typeof(DuLieuDemo).Assembly.GetManifestResourceNames()
                     .Where(t => t.StartsWith(ThuMucAnh, StringComparison.Ordinal) && t.EndsWith(".jpg", StringComparison.Ordinal)))
            // Tăng PhienBan để các máy đang mở tải ảnh mới.
            Lenh(ketNoi, giaoDich,
                "UPDATE dbo.MonAn SET AnhMon = @Anh, PhienBan += 1 WHERE KyHieu = @KyHieu AND AnhMon IS NULL AND PhienBan = 1",
                ("@Anh", DocFile(ten)), ("@KyHieu", Path.GetFileNameWithoutExtension(ten[ThuMucAnh.Length..])));
        Lenh(ketNoi, giaoDich, "INSERT INTO dbo.PhienBanCsdl (TenCapNhat) VALUES (@Ten)", ("@Ten", DauDaNapAnh));
    }

    // ----- Hàm nhỏ -----

    private static byte[] DocFile(string ten)
    {
        using var luong = typeof(DuLieuDemo).Assembly.GetManifestResourceStream(ten)
                          ?? throw new InvalidOperationException($"Ứng dụng thiếu {ten}.");
        using var bo = new MemoryStream();
        luong.CopyTo(bo);
        return bo.ToArray();
    }

    private static SqlConnection Mo(string chuoiKetNoi, string? tenCsdl = null)
    {
        var chuoi = new SqlConnectionStringBuilder(chuoiKetNoi) { Pooling = false };
        if (tenCsdl is not null)
            chuoi.InitialCatalog = tenCsdl;
        var ketNoi = new SqlConnection(chuoi.ConnectionString);
        try
        {
            ketNoi.Open();
            return ketNoi;
        }
        catch
        {
            ketNoi.Dispose();
            throw;
        }
    }

    private static Dictionary<string, int> Bang(SqlConnection ketNoi, SqlTransaction giaoDich, string sql)
    {
        using var lenh = new SqlCommand(sql, ketNoi, giaoDich);
        using var reader = lenh.ExecuteReader();
        var ketQua = new Dictionary<string, int>();
        while (reader.Read())
            if (!reader.IsDBNull(1))
                ketQua[reader.GetString(0)] = reader.GetInt32(1);
        return ketQua;
    }

    private static T Lay<T>(SqlConnection ketNoi, SqlTransaction giaoDich, string sql)
    {
        using var lenh = new SqlCommand(sql, ketNoi, giaoDich);
        return (T)lenh.ExecuteScalar();
    }

    private static void Lenh(SqlConnection ketNoi, SqlTransaction? giaoDich, string sql, params (string Ten, object GiaTri)[] thamSo)
    {
        using var lenh = new SqlCommand(sql, ketNoi, giaoDich) { CommandTimeout = 120 };
        foreach (var (ten, giaTri) in thamSo)
            lenh.Parameters.AddWithValue(ten, giaTri);
        lenh.ExecuteNonQuery();
    }

    private static void Chay(Action viec)
    {
        try
        {
            viec();
        }
        catch (SqlException ex)
        {
            throw new LoiCsdlException($"Chưa chuẩn bị xong dữ liệu demo. Bấm Thử lại, hoặc đóng Ordlist rồi mở lại.\nLỗi {ex.Number}: {ex.Message}", ex);
        }
    }
}
