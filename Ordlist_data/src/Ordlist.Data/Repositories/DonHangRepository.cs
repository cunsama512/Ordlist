using System.Data;
using Microsoft.Data.SqlClient;
using Ordlist.Core.BanHang;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.Core.Interfaces;
using static Ordlist.Data.LenhSql;

namespace Ordlist.Data.Repositories;

public class DonHangRepository : IDonHangRepository
{
    private readonly DbHelper _dbHelper;

    public DonHangRepository(DbHelper dbHelper)
    {
        _dbHelper = dbHelper;
    }

    // ----- Đọc thực đơn -----

    public ThucDonBanHang LayThucDon() => _dbHelper.ThucThi(connection =>
    {
        var nhom = Doc(connection, null,
            "SELECT MaDanhMuc, TenDanhMuc, TrangThaiGoiY FROM dbo.DanhMuc WHERE TrangThai = 1 ORDER BY ThuTu, TenDanhMuc",
            r => new NhomMon(r.GetInt32(0), r.GetString(1), r.GetString(2)));

        var mon = Doc(connection, null,
            """
            SELECT m.MaMonAn, m.TenMonAn, m.MaDanhMuc, m.DonViTinh, m.DonGia, m.ConHang
            FROM dbo.MonAn m JOIN dbo.DanhMuc d ON d.MaDanhMuc = m.MaDanhMuc
            WHERE m.TrangThai = 1 AND d.TrangThai = 1
            ORDER BY d.ThuTu, m.KyHieu
            """,
            r => new MonBan(r.GetInt32(0), r.GetString(1), r.GetInt32(2), r.GetString(3), r.GetDecimal(4), r.GetBoolean(5)));

        // Món ngừng bán, hoặc nằm trong danh mục đang ẩn, thì combo có món đó cũng coi như đã hết. Giống trang Combo.
        var thanhPhan = Doc(connection, null,
            """
            SELECT ct.MaCombo, m.MaMonAn, m.TenMonAn, m.DonViTinh, m.DonGia, ct.SoLuongMacDinh, ct.GhiChuMacDinh,
                   CAST(CASE WHEN m.ConHang = 1 AND m.TrangThai = 1 AND d.TrangThai = 1 THEN 1 ELSE 0 END AS BIT)
            FROM dbo.ChiTietCombo ct JOIN dbo.MonAn m ON m.MaMonAn = ct.MaMonAn JOIN dbo.DanhMuc d ON d.MaDanhMuc = m.MaDanhMuc
            ORDER BY ct.MaCombo, m.KyHieu
            """,
            r => (MaCombo: r.GetInt32(0), Mon: new MonTrongCombo(r.GetInt32(1), r.GetString(2), r.GetString(3), r.GetDecimal(4),
                r.GetInt32(5), Chu(r, 6), r.GetBoolean(7)))).ToLookup(x => x.MaCombo, x => x.Mon);

        var combo = Doc(connection, null,
            "SELECT MaCombo, TenCombo, GhiChuMacDinh, GiaCombo FROM dbo.Combo WHERE TrangThai = 1 ORDER BY KyHieu",
            r => new ComboBan(r.GetInt32(0), r.GetString(1), Chu(r, 2), r.IsDBNull(3) ? null : r.GetDecimal(3),
                thanhPhan[r.GetInt32(0)].ToList()));

        var maGiam = Doc(connection, null,
            "SELECT MaGiamGia, MaCode, TenGiamGia, PhamViApDung, LoaiGiam, GiaTri, GiamToiDa, DonToiThieu FROM dbo.GiamGia"
            + " WHERE TrangThai = 1 AND (NgayHetHan IS NULL OR NgayHetHan >= CAST(GETDATE() AS DATE)) ORDER BY MaCode",
            r => DocMaGiam(r, 0));

        var phuPhi = Doc(connection, null,
            "SELECT MaPhuPhi, TenPhuPhi, NhomPhuPhi, LoaiPhuPhi, GiaTri, ApDungTaiCho, ApDungMangDi, ApDungGiaoHang"
            + " FROM dbo.PhuPhi WHERE TrangThai = 1 ORDER BY NhomPhuPhi, TenPhuPhi",
            r => new KhoanPhi(r.GetInt32(0), r.GetString(1), Enum.Parse<NhomPhi>(r.GetString(2)), Enum.Parse<CachTinh>(r.GetString(3)), r.GetDecimal(4),
                KhuyenMaiRepository.DocApDung(r, 5)));

        var quan = DocQuan(connection);
        return new ThucDonBanHang(nhom, mon, combo, maGiam, phuPhi, quan);
    });

    public IReadOnlyDictionary<int, byte[]> LayAnhMon() => _dbHelper.ThucThi(connection => Doc(connection, null,
        "SELECT MaMonAn, AnhMon FROM dbo.MonAn WHERE TrangThai = 1 AND AnhMon IS NOT NULL",
        r => (Ma: r.GetInt32(0), Anh: (byte[])r.GetValue(1))).ToDictionary(x => x.Ma, x => x.Anh));

    public byte[]? LayAnhQr() => _dbHelper.ThucThi(connection => Doc(connection, null,
        "SELECT AnhQR FROM dbo.CauHinh", r => DuLieu(r, 0)).FirstOrDefault());

    public MauPhieu LayMauPhieu() => _dbHelper.ThucThi(connection =>
    {
        var (logo, mau) = Doc(connection, null, "SELECT LogoAnh, MauHoaDon FROM dbo.CauHinh",
            r => (DuLieu(r, 0), DuLieu(r, 1))).FirstOrDefault();
        return new MauPhieu(DocQuan(connection), logo, mau);
    });

    public KhachQuen? TimKhach(string dienThoai) => _dbHelper.ThucThi(connection => Doc(connection, null,
        "SELECT TOP (1) MaKhachHang, HoTenKhachHang, DiaChi FROM dbo.KhachHang WHERE DienThoai = @So AND TrangThai = 1 ORDER BY MaKhachHang DESC",
        r => new KhachQuen(r.GetInt32(0), r.GetString(1), Chu(r, 2)),
        ("@So", dienThoai)).FirstOrDefault());

    // ----- Đọc đơn -----

    public DonHang? LayTheoMa(int maDonHang) => _dbHelper.ThucThi(connection =>
    {
        // Giữ khóa đọc tới hết giao dịch, để đơn không bị máy khác sửa giữa các câu đọc bên dưới.
        using var tran = connection.BeginTransaction(IsolationLevel.RepeatableRead);
        var don = Doc(connection, tran,
            """
            SELECT d.MaDonHang, d.SoDon, d.PhienBan, lap.HoTen, d.NgayDat, d.TrangThai, d.LoaiDon, d.TenKhach, d.SoDienThoai,
                   d.BanHoacDiaChi, d.GhiChu, d.TamTinh, d.TienGiam, d.TongPhuPhi, d.TyLeVAT, d.TienVAT, d.TongTien,
                   d.LyDoHuy, huy.HoTen, d.NgayHuy,
                   t.HinhThuc, t.SoTienCanThu, t.TienLamTron, t.TienKhachDua, t.TienThua, t.NgayThanhToan, thu.HoTen,
                   g.MaGiamGia, g.MaCode, g.TenGiamGia, g.PhamViApDung, g.LoaiGiam, g.GiaTri, g.GiamToiDa, g.DonToiThieu,
                   d.MaNguoiDung, CAST(CASE WHEN EXISTS (SELECT 1 FROM dbo.PhieuBep p WHERE p.MaDonHang = d.MaDonHang) THEN 1 ELSE 0 END AS BIT),
                   d.HinhThucHoan, d.TienHoan, d.TrangThaiGiao, d.NgayDiGiao, d.NgayGiao
            FROM dbo.DonHang d
            JOIN dbo.NguoiDung lap ON lap.MaNguoiDung = d.MaNguoiDung
            LEFT JOIN dbo.NguoiDung huy ON huy.MaNguoiDung = d.MaNguoiHuy
            LEFT JOIN dbo.ThanhToan t ON t.MaDonHang = d.MaDonHang
            LEFT JOIN dbo.NguoiDung thu ON thu.MaNguoiDung = t.MaNguoiThu
            LEFT JOIN dbo.GiamGia g ON g.MaGiamGia = d.MaGiamGia
            WHERE d.MaDonHang = @Ma
            """,
            r => new DonHang
            {
                MaDonHang = r.GetInt32(0), SoDon = r.GetString(1), PhienBan = (byte[])r.GetValue(2), TenNguoiLap = r.GetString(3),
                NgayDat = r.GetDateTime(4), TrangThai = (TrangThaiDon)r.GetInt32(5), LoaiDon = Enum.Parse<LoaiDon>(r.GetString(6)),
                TenKhach = Chu(r, 7), SoDienThoai = Chu(r, 8), BanHoacDiaChi = Chu(r, 9), GhiChu = Chu(r, 10),
                TamTinh = r.GetDecimal(11), TienGiam = r.GetDecimal(12), TongPhuPhi = r.GetDecimal(13),
                TyLeVat = r.GetDecimal(14), TienVat = r.GetDecimal(15), TongTien = r.GetDecimal(16),
                LyDoHuy = Chu(r, 17), TenNguoiHuy = Chu(r, 18), NgayHuy = r.IsDBNull(19) ? null : r.GetDateTime(19),
                ThanhToan = r.IsDBNull(20) ? null : new ThongTinThanhToan(new KhoanThu(Enum.Parse<HinhThucThanhToan>(r.GetString(20)),
                    r.GetDecimal(21), r.GetDecimal(22), r.GetDecimal(23), r.GetDecimal(24)), r.GetDateTime(25), Chu(r, 26)),
                MaGiam = r.IsDBNull(27) ? null : DocMaGiam(r, 27),
                MaNguoiLap = r.GetInt32(35), DaGuiBep = r.GetBoolean(36),
                Hoan = r.IsDBNull(37) ? null : new KhoanHoan(Enum.Parse<HinhThucThanhToan>(r.GetString(37)), r.GetDecimal(38)),
                TrangThaiGiao = (TrangThaiGiao)r.GetInt32(39), NgayDiGiao = r.IsDBNull(40) ? null : r.GetDateTime(40),
                NgayGiao = r.IsDBNull(41) ? null : r.GetDateTime(41)
            },
            ("@Ma", maDonHang)).FirstOrDefault();
        if (don is null)
            return null;

        var combo = Doc(connection, tran,
            "SELECT MaDonHangCombo, MaCombo, TenCombo, SoLuong, DonGia, GhiChu FROM dbo.DonHangCombo WHERE MaDonHang = @Ma ORDER BY MaDonHangCombo",
            r => (Ma: r.GetInt32(0), Dong: new DongCombo
            {
                MaCombo = r.GetInt32(1), TenCombo = r.GetString(2), SoLuong = r.GetInt32(3), SoLuongDaLuu = r.GetInt32(3),
                DonGia = r.GetDecimal(4), GhiChu = Chu(r, 5)
            }),
            ("@Ma", maDonHang)).ToDictionary(x => x.Ma, x => x.Dong);
        don.Combo.AddRange(combo.OrderBy(c => c.Key).Select(c => c.Value));

        foreach (var (maCombo, dong) in Doc(connection, tran,
                     """
                     SELECT MaMonAn, TenMonAn, DonViTinh, DonGia, SoLuong, GhiChu, MaDonHangCombo
                     FROM dbo.ChiTietDonHang WHERE MaDonHang = @Ma ORDER BY MaChiTiet
                     """,
                     r => (MaCombo: r.IsDBNull(6) ? (int?)null : r.GetInt32(6), Dong: new DongMon
                     {
                         MaMonAn = r.GetInt32(0), TenMonAn = r.GetString(1), DonViTinh = r.GetString(2), DonGia = r.GetDecimal(3),
                         SoLuong = r.GetInt32(4), SoLuongDaLuu = r.GetInt32(4), GhiChu = Chu(r, 5)
                     }),
                     ("@Ma", maDonHang)))
        {
            if (maCombo is null)
            {
                don.Mon.Add(dong);
                continue;
            }
            // CSDL lưu tổng số lượng, trong bộ nhớ là số lượng của một combo.
            dong.SoLuong /= combo[maCombo.Value].SoLuong;
            combo[maCombo.Value].Mon.Add(dong);
        }

        don.PhuPhi.AddRange(Doc(connection, tran,
            """
            SELECT ct.MaPhuPhi, ct.TenPhuPhi, ct.NhomPhuPhi, ct.LoaiPhuPhi, ct.GiaTri, ct.ThanhTienPhuPhi,
                   ISNULL(p.ApDungTaiCho, 1), ISNULL(p.ApDungMangDi, 1), ISNULL(p.ApDungGiaoHang, 1)
            FROM dbo.ChiTietPhuPhi ct LEFT JOIN dbo.PhuPhi p ON p.MaPhuPhi = ct.MaPhuPhi
            WHERE ct.MaDonHang = @Ma ORDER BY ct.MaChiTietPhuPhi
            """,
            r => new DongPhuPhi
            {
                MaPhuPhi = r.IsDBNull(0) ? null : r.GetInt32(0), Ten = r.GetString(1), Nhom = Enum.Parse<NhomPhi>(r.GetString(2)),
                Cach = Enum.Parse<CachTinh>(r.GetString(3)), GiaTri = r.GetDecimal(4), ThanhTien = r.GetDecimal(5), DaLuu = true,
                // Chủ quán có đổi loại đơn áp dụng thì khoản đã lưu vẫn được tính, để tổng tiền đơn cũ không đổi.
                ApDung = KhuyenMaiRepository.DocApDung(r, 6) | don.LoaiDon.ThanhApDung()
            },
            ("@Ma", maDonHang)));
        return don;
    });

    public IReadOnlyList<DonTomTat> Tim(BoLocDon boLoc, int toiDa) => _dbHelper.ThucThi(connection => Doc(connection, null,
        $"""
        SELECT TOP (@ToiDa) d.MaDonHang, d.SoDon, d.NgayDat, d.LoaiDon, d.TenKhach, d.SoDienThoai, d.BanHoacDiaChi, d.TongTien,
               d.TrangThai, t.HinhThuc, n.HoTen,
               (SELECT MAX({PhieuBepRepository.MucChuY}) FROM dbo.PhieuBep p WHERE p.MaDonHang = d.MaDonHang), d.TrangThaiGiao
        FROM dbo.DonHang d
        JOIN dbo.NguoiDung n ON n.MaNguoiDung = d.MaNguoiDung
        LEFT JOIN dbo.ThanhToan t ON t.MaDonHang = d.MaDonHang
        WHERE (d.NgayDat >= @Tu OR (d.TrangThai = 1 AND @Den > GETDATE())) AND d.NgayDat < @Den
          AND (@TrangThai IS NULL OR d.TrangThai = @TrangThai)
          AND (@LoaiDon IS NULL OR d.LoaiDon = @LoaiDon)
          AND (@Giao IS NULL OR (d.TrangThaiGiao = @Giao AND d.LoaiDon = N'GiaoHang' AND d.TrangThai <> 0))
          AND (@TuKhoa = N'' OR CHARINDEX(@TuKhoa, d.SoDon) > 0 OR CHARINDEX(@TuKhoa, d.SoDienThoai) > 0
               OR CHARINDEX(REPLACE(@TuKhoa COLLATE Latin1_General_CI_AI, N'đ', N'd'), REPLACE(d.TenKhach COLLATE Latin1_General_CI_AI, N'đ', N'd')) > 0)
        ORDER BY CASE WHEN d.TrangThai = 1 AND d.NgayDat < CAST(GETDATE() AS DATE) THEN 0 ELSE 1 END, d.NgayDat DESC, d.MaDonHang DESC
        """,
        r => new DonTomTat(r.GetInt32(0), r.GetString(1), r.GetDateTime(2), Enum.Parse<LoaiDon>(r.GetString(3)), Chu(r, 4), Chu(r, 5),
            Chu(r, 6), r.GetDecimal(7), (TrangThaiDon)r.GetInt32(8),
            r.IsDBNull(9) ? null : Enum.Parse<HinhThucThanhToan>(r.GetString(9)), r.GetString(10),
            r.IsDBNull(11) ? TrangThaiInBep.ChuaGui : PhieuBepRepository.TuMucChuY(r.GetInt32(11)), (TrangThaiGiao)r.GetInt32(12)),
        ("@ToiDa", toiDa), ("@Tu", boLoc.TuNgay.Date), ("@Den", boLoc.DenNgay.Date.AddDays(1)),
        ("@TrangThai", (int?)boLoc.TrangThai), ("@LoaiDon", boLoc.LoaiDon?.ToString()), ("@TuKhoa", boLoc.TuKhoa),
        ("@Giao", (int?)boLoc.Giao)));

    // ----- Ghi đơn -----

    public bool CanMoCa(int maNguoi) => _dbHelper.ThucThi(connection => CanMoCa(connection, null, maNguoi));

    private static bool CanMoCa(SqlConnection connection, SqlTransaction? tran, int maNguoi) => Doc(connection, tran,
        """
        SELECT 1 FROM dbo.NguoiDung AS n
        WHERE n.MaNguoiDung = @Ma AND n.VaiTro = N'Thu ngân'
          AND NOT EXISTS (SELECT 1 FROM dbo.CaLam AS c WITH (UPDLOCK, HOLDLOCK) WHERE c.MaThuNgan = n.MaNguoiDung AND c.DongLuc IS NULL)
        """, r => r.GetInt32(0), ("@Ma", maNguoi)).Count > 0;

    public int? Luu(DonHang don, int maNguoi, KhoanThu? khoanThu, bool guiBep) =>
        _dbHelper.ThucThi<int?>(connection =>
        {
            using var tran = connection.BeginTransaction();
            // Khóa dòng ca trước khi đụng tới đơn, cùng thứ tự với thủ tục ChotCa, để ca không bị chốt giữa lúc đang thu tiền.
            var thieuCa = khoanThu is not null && CanMoCa(connection, tran, maNguoi);
            var maKhach = LuuKhach(connection, tran, don);
            var maDon = don.MaDonHang == 0
                ? ThemDon(connection, tran, don, maNguoi, maKhach)
                : CapNhatDon(connection, tran, don, maKhach);
            if (maDon is not { } ma)
                return null; // Chưa commit nên mọi thay đổi được hủy.
            // Xét sau bước trên: gửi lại một đơn đã thu xong thì không được báo thiếu ca.
            if (thieuCa)
                throw new ChuaMoCaException();

            LuuChiTiet(connection, tran, don, ma);
            if (khoanThu is { } thu)
            {
                GhiKhoanThu(connection, tran, ma, maNguoi, thu);
                Chay(connection, tran, "UPDATE dbo.DonHang SET TrangThai = 2 WHERE MaDonHang = @Ma", ("@Ma", ma));
            }
            PhieuBepRepository.GuiThayDoi(connection, tran, don, ma, maNguoi, guiBep);
            tran.Commit();
            return ma;
        });

    private static void GhiKhoanThu(SqlConnection connection, SqlTransaction tran, int maDon, int maNguoi, KhoanThu thu) =>
        Chay(connection, tran,
            """
            INSERT INTO dbo.ThanhToan (MaDonHang, HinhThuc, SoTienCanThu, TienLamTron, TienKhachDua, TienThua, MaNguoiThu)
            VALUES (@Ma, @HinhThuc, @CanThu, @LamTron, @KhachDua, @Thua, @NguoiThu)
            """,
            ("@Ma", maDon), ("@HinhThuc", thu.HinhThuc.ToString()), ("@CanThu", thu.CanThu), ("@LamTron", thu.TienLamTron),
            ("@KhachDua", thu.TienKhachDua), ("@Thua", thu.TienThua), ("@NguoiThu", maNguoi));

    // ----- Giao hàng -----

    public bool DoiTrangThaiGiao(DonHang don, TrangThaiGiao moi, int maNguoi, string? lyDo = null) => _dbHelper.ThucThi(connection =>
    {
        using var tran = connection.BeginTransaction();
        var soDong = Chay(connection, tran,
            """
            UPDATE dbo.DonHang SET TrangThaiGiao = @Moi,
                NgayDiGiao = CASE @Moi WHEN 0 THEN NULL WHEN 1 THEN GETDATE() ELSE NgayDiGiao END,
                NgayGiao = CASE @Moi WHEN 2 THEN GETDATE() END
            WHERE MaDonHang = @Ma AND LoaiDon = N'GiaoHang' AND TrangThai <> 0 AND TrangThaiGiao = @Cu AND PhienBan = @PhienBan
            """,
            ("@Moi", (int)moi), ("@Cu", (int)don.TrangThaiGiao), ("@Ma", don.MaDonHang), ("@PhienBan", don.PhienBan));
        if (soDong != 1)
            return false;
        // Đi giao và đã giao xem được ngay trên đơn. Đưa về thì hai mốc giờ bị xóa, nên phải để lại dấu.
        if (moi == TrangThaiGiao.ChoGiao)
            NhatKyRepository.Ghi(connection, tran, maNguoi, LoaiNhatKy.GiaoKhongDuoc, $"Đơn {don.SoDon}",
                $"Đang giao, {MoTaNhatKy.Tien(don.TongTien)}", "Đưa về chờ giao", lyDo);
        tran.Commit();
        return true;
    });

    public bool ThuTienGiao(DonHang don, int maNguoi, KhoanThu khoanThu) => _dbHelper.ThucThi(connection =>
    {
        using var tran = connection.BeginTransaction();
        // Khóa dòng ca trước khi đụng tới đơn, cùng thứ tự với Luu và ChotCa.
        var thieuCa = CanMoCa(connection, tran, maNguoi);
        var soDong = Chay(connection, tran,
            """
            UPDATE dbo.DonHang SET TrangThai = 2, TrangThaiGiao = 2, NgayGiao = GETDATE()
            WHERE MaDonHang = @Ma AND TrangThai = 1 AND TrangThaiGiao = 1 AND PhienBan = @PhienBan
            """,
            ("@Ma", don.MaDonHang), ("@PhienBan", don.PhienBan));
        if (soDong != 1)
            return false;
        if (thieuCa)
            throw new ChuaMoCaException();
        GhiKhoanThu(connection, tran, don.MaDonHang, maNguoi, khoanThu);
        tran.Commit();
        return true;
    });

    public TinDonMoi HoiDonMoi(int? sauMa) => _dbHelper.ThucThi(connection => Doc(connection, null,
        """
        DECLARE @Moi INT = ISNULL((SELECT MAX(MaDonHang) FROM dbo.DonHang), 0);
        SELECT @Moi,
               CAST(CASE WHEN EXISTS (SELECT 1 FROM dbo.DonHang d JOIN dbo.NguoiDung n ON n.MaNguoiDung = d.MaNguoiDung
                                      WHERE d.MaDonHang > @Sau AND d.MaDonHang <= @Moi AND d.TrangThai = 1 AND n.VaiTro = N'Phục vụ')
                          AND NOT EXISTS (SELECT 1 FROM dbo.CauHinh WHERE AmBaoDonMoi = 0) THEN 1 ELSE 0 END AS BIT)
        """,
        r => new TinDonMoi(r.GetInt32(0), r.GetBoolean(1)), ("@Sau", sauMa ?? int.MaxValue)).Single());

    public bool Huy(DonHang don, string lyDo, int maNguoi, KhoanHoan? hoan) => _dbHelper.ThucThi(connection =>
    {
        using var tran = connection.BeginTransaction();
        // Khóa dòng ca trước khi đụng tới đơn, cùng thứ tự với Luu và ChotCa.
        var caHoan = hoan is { HinhThuc: HinhThucThanhToan.TienMat } ? ChonCaHoan(connection, tran, don.MaDonHang, maNguoi) : null;
        var soDong = Chay(connection, tran,
            """
            UPDATE dbo.DonHang SET TrangThai = 0, LyDoHuy = @LyDo, MaNguoiHuy = @Nguoi, NgayHuy = GETDATE(),
                                   HinhThucHoan = @CachHoan, TienHoan = @TienHoan, MaCaHoan = @CaHoan
            WHERE MaDonHang = @Ma AND TrangThai <> 0 AND PhienBan = @PhienBan
            """,
            ("@Ma", don.MaDonHang), ("@PhienBan", don.PhienBan), ("@LyDo", lyDo), ("@Nguoi", maNguoi),
            ("@CachHoan", hoan?.HinhThuc.ToString()), ("@TienHoan", hoan?.SoTien), ("@CaHoan", caHoan));
        if (soDong != 1)
            return false;
        PhieuBepRepository.GuiHuyDon(connection, tran, don.MaDonHang, maNguoi);
        // PhienBan khớp nên trạng thái và tổng tiền trong don đúng là của đơn ngay trước khi hủy.
        NhatKyRepository.Ghi(connection, tran, maNguoi, LoaiNhatKy.HuyDon, $"Đơn {don.SoDon}",
            $"{don.TrangThai.TenHienThi()}, {MoTaNhatKy.Tien(don.TongTien)}", hoan is null ? "Đã hủy" : $"Đã hủy, trả lại {MoTaNhatKy.Tien(hoan.SoTien)} bằng {hoan.HinhThuc.TenHienThi().ToLower()}", lyDo);
        tran.Commit();
        return true;
    });

    /// <summary>
    /// Ca có két bị lấy tiền mặt ra: ca đang mở của người hủy, không có thì của người đã thu đơn, rồi tới ca mở gần nhất.
    /// Null khi không ca nào mở, lúc đó tiền không nằm trong két của ca nào.
    /// </summary>
    private static int? ChonCaHoan(SqlConnection connection, SqlTransaction tran, int maDonHang, int maNguoi)
    {
        if (CanMoCa(connection, tran, maNguoi))
            throw new ChuaMoCaException();
        return Doc(connection, tran,
            """
            SELECT TOP (1) c.MaCa FROM dbo.CaLam AS c WITH (UPDLOCK, HOLDLOCK)
            WHERE c.DongLuc IS NULL
            ORDER BY CASE WHEN c.MaThuNgan = @Nguoi THEN 0
                          WHEN c.MaThuNgan = (SELECT t.MaNguoiThu FROM dbo.ThanhToan AS t WHERE t.MaDonHang = @Ma) THEN 1 ELSE 2 END,
                     c.MoLuc DESC, c.MaCa DESC
            """, r => (int?)r.GetInt32(0), ("@Ma", maDonHang), ("@Nguoi", maNguoi)).FirstOrDefault();
    }

    /// <summary>Khách mới có tên và điện thoại thì lưu lại để lần sau tự điền. Khách cũ giữ nguyên thông tin.</summary>
    private static int? LuuKhach(SqlConnection connection, SqlTransaction tran, DonHang don)
    {
        if (don.SoDienThoai is null)
            return null;
        var maCu = Doc(connection, tran,
            "SELECT TOP (1) MaKhachHang FROM dbo.KhachHang WITH (UPDLOCK, HOLDLOCK) WHERE DienThoai = @So ORDER BY TrangThai DESC, MaKhachHang DESC",
            r => (int?)r.GetInt32(0), ("@So", don.SoDienThoai)).FirstOrDefault();
        if (maCu is not null || don.TenKhach is null)
            return maCu;
        return Doc(connection, tran,
            "INSERT INTO dbo.KhachHang (HoTenKhachHang, DienThoai, DiaChi) OUTPUT INSERTED.MaKhachHang VALUES (@Ten, @So, @DiaChi)",
            r => r.GetInt32(0), ("@Ten", don.TenKhach), ("@So", don.SoDienThoai),
            ("@DiaChi", don.LoaiDon == LoaiDon.GiaoHang ? don.BanHoacDiaChi : null)).Single();
    }

    private static int? ThemDon(SqlConnection connection, SqlTransaction tran, DonHang don, int maNguoi, int? maKhach) =>
        // Khóa vùng số đơn của hôm nay để hai máy lưu cùng lúc không ra trùng số.
        Doc(connection, tran,
            """
            DECLARE @Luc DATETIME = GETDATE();
            DECLARE @Ngay CHAR(9) = CONVERT(CHAR(8), @Luc, 112) + '-';
            DECLARE @So INT = 1 + ISNULL((SELECT MAX(TRY_CAST(SUBSTRING(SoDon, 10, 20) AS INT))
                FROM dbo.DonHang WITH (UPDLOCK, HOLDLOCK) WHERE SoDon LIKE @Ngay + '%'), 0);
            IF EXISTS (SELECT 1 FROM dbo.DonHang WHERE KhoaLuu = @KhoaLuu)
                RETURN; -- Lần lưu trước đã thành công nhưng máy chưa nhận được trả lời.
            INSERT INTO dbo.DonHang (KhoaLuu, SoDon, MaNguoiDung, NgayDat, MaKhachHang, TenKhach, SoDienThoai, BanHoacDiaChi, LoaiDon, MaGiamGia,
                TamTinh, TienGiam, TongPhuPhi, TyLeVAT, TienVAT, TongTien, GhiChu, TrangThai)
            OUTPUT INSERTED.MaDonHang
            VALUES (@KhoaLuu, @Ngay + CASE WHEN @So < 1000 THEN RIGHT('00' + CAST(@So AS VARCHAR(10)), 3) ELSE CAST(@So AS VARCHAR(10)) END,
                @Nguoi, @Luc, @MaKhach, @TenKhach, @DienThoai, @Ban, @LoaiDon, @MaGiam,
                @TamTinh, @TienGiam, @PhuPhi, @TyLeVat, @TienVat, @TongTien, @GhiChu, 1);
            """,
            r => (int?)r.GetInt32(0), [.. ThamSoDon(don, maKhach), ("@Nguoi", maNguoi), ("@KhoaLuu", don.KhoaLuu)]).FirstOrDefault();

    /// <summary>Chỉ sửa được khi đơn còn nháp, hàng chưa đi giao và chưa ai sửa kể từ lúc mở.</summary>
    private static int? CapNhatDon(SqlConnection connection, SqlTransaction tran, DonHang don, int? maKhach)
    {
        var soDong = Chay(connection, tran,
            """
            UPDATE dbo.DonHang SET MaKhachHang = @MaKhach, TenKhach = @TenKhach, SoDienThoai = @DienThoai, BanHoacDiaChi = @Ban,
                LoaiDon = @LoaiDon, MaGiamGia = @MaGiam, TamTinh = @TamTinh, TienGiam = @TienGiam, TongPhuPhi = @PhuPhi,
                TyLeVAT = @TyLeVat, TienVAT = @TienVat, TongTien = @TongTien, GhiChu = @GhiChu
            WHERE MaDonHang = @Ma AND TrangThai = 1 AND TrangThaiGiao = 0 AND PhienBan = @PhienBan
            """,
            [.. ThamSoDon(don, maKhach), ("@Ma", don.MaDonHang), ("@PhienBan", don.PhienBan)]);
        if (soDong != 1)
            return null;

        Chay(connection, tran,
            """
            DELETE FROM dbo.ChiTietDonHang WHERE MaDonHang = @Ma;
            DELETE FROM dbo.DonHangCombo WHERE MaDonHang = @Ma;
            DELETE FROM dbo.ChiTietPhuPhi WHERE MaDonHang = @Ma;
            """, ("@Ma", don.MaDonHang));
        return don.MaDonHang;
    }

    private static (string, object?)[] ThamSoDon(DonHang don, int? maKhach) =>
    [
        ("@MaKhach", maKhach), ("@TenKhach", don.TenKhach), ("@DienThoai", don.SoDienThoai),
        // Đơn mang đi không có bàn lẫn địa chỉ.
        ("@Ban", don.LoaiDon == LoaiDon.MangDi ? null : don.BanHoacDiaChi),
        ("@LoaiDon", don.LoaiDon.ToString()), ("@MaGiam", don.MaGiam?.MaGiamGia), ("@TamTinh", don.TamTinh),
        ("@TienGiam", don.TienGiam), ("@PhuPhi", don.TongPhuPhi), ("@TyLeVat", don.TyLeVat), ("@TienVat", don.TienVat),
        ("@TongTien", don.TongTien), ("@GhiChu", don.GhiChu)
    ];

    private static void LuuChiTiet(SqlConnection connection, SqlTransaction tran, DonHang don, int maDon)
    {
        foreach (var mon in don.Mon)
            ThemMon(mon, mon.SoLuong, mon.ThanhTien, null);

        foreach (var combo in don.Combo)
        {
            var maCombo = Doc(connection, tran,
                """
                INSERT INTO dbo.DonHangCombo (MaDonHang, MaCombo, TenCombo, SoLuong, DonGia, ThanhTien, GhiChu)
                OUTPUT INSERTED.MaDonHangCombo VALUES (@Don, @Combo, @Ten, @SoLuong, @DonGia, @ThanhTien, @GhiChu)
                """,
                r => r.GetInt32(0), ("@Don", maDon), ("@Combo", combo.MaCombo), ("@Ten", combo.TenCombo), ("@SoLuong", combo.SoLuong),
                ("@DonGia", combo.DonGia), ("@ThanhTien", combo.ThanhTien), ("@GhiChu", combo.GhiChu)).Single();
            var phan = combo.ChiaTien();
            for (var i = 0; i < combo.Mon.Count; i++)
                ThemMon(combo.Mon[i], combo.Mon[i].SoLuong * combo.SoLuong, phan[i], maCombo);
        }

        foreach (var phi in don.PhuPhiApDung)
            Chay(connection, tran,
                """
                INSERT INTO dbo.ChiTietPhuPhi (MaDonHang, MaPhuPhi, TenPhuPhi, NhomPhuPhi, LoaiPhuPhi, GiaTri, ThanhTienPhuPhi)
                VALUES (@Don, @Ma, @Ten, @Nhom, @Loai, @GiaTri, @ThanhTien)
                """,
                ("@Don", maDon), ("@Ma", phi.MaPhuPhi), ("@Ten", phi.Ten), ("@Nhom", phi.Nhom.ToString()),
                ("@Loai", phi.Cach.ToString()), ("@GiaTri", phi.GiaTri), ("@ThanhTien", phi.ThanhTien));

        void ThemMon(DongMon mon, int soLuong, decimal thanhTien, int? maCombo) => Chay(connection, tran,
            """
            INSERT INTO dbo.ChiTietDonHang (MaDonHang, MaMonAn, TenMonAn, DonViTinh, SoLuong, DonGia, ThanhTien, GhiChu, MaDonHangCombo)
            VALUES (@Don, @Mon, @Ten, @DonVi, @SoLuong, @DonGia, @ThanhTien, @GhiChu, @Combo)
            """,
            ("@Don", maDon), ("@Mon", mon.MaMonAn), ("@Ten", mon.TenMonAn), ("@DonVi", mon.DonViTinh), ("@SoLuong", soLuong),
            ("@DonGia", mon.DonGia), ("@ThanhTien", thanhTien), ("@GhiChu", mon.GhiChu), ("@Combo", maCombo));
    }

    // ----- Hàm nhỏ -----

    private static MaGiam DocMaGiam(SqlDataReader r, int cot) => new(r.GetInt32(cot), r.GetString(cot + 1), r.GetString(cot + 2),
        r.GetString(cot + 3) == "GiaoHang", Enum.Parse<CachTinh>(r.GetString(cot + 4)), r.GetDecimal(cot + 5),
        r.IsDBNull(cot + 6) ? null : r.GetDecimal(cot + 6), r.GetDecimal(cot + 7));

    private static QuanTrenPhieu DocQuan(SqlConnection connection) => Doc(connection, null,
        "SELECT TenQuan, DiaChi, DienThoai, VATMacDinh, GhiChuCuoi FROM dbo.CauHinh",
        r => new QuanTrenPhieu(r.GetString(0), r.GetString(1), r.GetString(2), r.GetDecimal(3), Chu(r, 4))).FirstOrDefault()
        ?? new QuanTrenPhieu("", "", "", 0);
}
