using Microsoft.Data.SqlClient;
using Ordlist.Core.BanHang;
using Ordlist.Core.Enums;
using Ordlist.Core.Interfaces;
using static Ordlist.Data.LenhSql;

namespace Ordlist.Data.Repositories;

public class PhieuBepRepository : IPhieuBepRepository
{
    // Phiếu chờ quá lâu thì bếp không cần nữa: mở máy sáng hôm sau không in lại đơn tối qua.
    private const int GioConHieuLuc = 12;
    // Nhận phiếu mà quá thời gian này chưa báo xong thì coi như máy đã tắt giữa chừng.
    private const int PhutChoIn = 2;

    /// <summary>Biểu thức SQL trên bảng PhieuBep p, số càng lớn càng cần chú ý. Đọc bằng <see cref="TuMucChuY"/>.</summary>
    internal static readonly string MucChuY = $"""
        CASE WHEN p.TrangThai = 2 THEN 0
             WHEN p.TrangThai = 1 AND p.NgayNhan < DATEADD(MINUTE, -{PhutChoIn}, GETDATE()) THEN 3
             WHEN p.TrangThai = 0 AND p.NgayGui < DATEADD(HOUR, -{GioConHieuLuc}, GETDATE()) THEN 3
             WHEN p.LoiIn IS NOT NULL THEN 2
             ELSE 1 END
        """;

    private readonly DbHelper _dbHelper;

    public PhieuBepRepository(DbHelper dbHelper)
    {
        _dbHelper = dbHelper;
    }

    internal static TrangThaiInBep TuMucChuY(int muc) => muc switch
    {
        0 => TrangThaiInBep.DaIn,
        1 => TrangThaiInBep.ChoIn,
        2 => TrangThaiInBep.LoiIn,
        _ => TrangThaiInBep.KhongRo
    };

    public PhieuBep? NhanPhieuCho(string tenMay) => _dbHelper.ThucThi(connection => DocPhieu(connection, Doc(connection, null,
        // READPAST: máy kia đang nhận phiếu nào thì bỏ qua phiếu đó, không chờ và không nhận trùng.
        $"""
        WITH Cho AS (
            SELECT TOP (1) * FROM dbo.PhieuBep WITH (ROWLOCK, UPDLOCK, READPAST)
            WHERE TrangThai = 0 AND NgayGui >= DATEADD(HOUR, -{GioConHieuLuc}, GETDATE())
            ORDER BY MaPhieuBep)
        UPDATE Cho SET TrangThai = 1, MayIn = @May, NgayNhan = GETDATE() OUTPUT INSERTED.MaPhieuBep;
        """,
        r => r.GetInt32(0), ("@May", tenMay))));

    public PhieuBep? Nhan(int maPhieuBep, string tenMay) => _dbHelper.ThucThi(connection => DocPhieu(connection, Doc(connection, null,
        $"""
        UPDATE dbo.PhieuBep SET TrangThai = 1, MayIn = @May, NgayNhan = GETDATE() OUTPUT INSERTED.MaPhieuBep
        WHERE MaPhieuBep = @Ma AND (TrangThai <> 1 OR NgayNhan < DATEADD(MINUTE, -{PhutChoIn}, GETDATE()));
        """,
        r => r.GetInt32(0), ("@Ma", maPhieuBep), ("@May", tenMay))));

    public void BaoDaIn(int maPhieuBep) => _dbHelper.ThucThi(connection => Chay(connection, null,
        "UPDATE dbo.PhieuBep SET TrangThai = 2, NgayIn = GETDATE(), LoiIn = NULL WHERE MaPhieuBep = @Ma", ("@Ma", maPhieuBep)));

    public void BaoLoi(int maPhieuBep, string loi) => _dbHelper.ThucThi(connection => Chay(connection, null,
        "UPDATE dbo.PhieuBep SET TrangThai = 0, LoiIn = @Loi WHERE MaPhieuBep = @Ma AND TrangThai = 1",
        ("@Ma", maPhieuBep), ("@Loi", loi.Length > 300 ? loi[..300] : loi)));

    public IReadOnlyList<PhieuBep> DanhSach() => _dbHelper.ThucThi(connection => DocDanhSach(connection,
        "p.NgayGui >= DATEADD(HOUR, -24, GETDATE())"));

    private static PhieuBep? DocPhieu(SqlConnection connection, List<int> ma) =>
        ma.Count == 0 ? null : DocDanhSach(connection, "p.MaPhieuBep = @Ma", ("@Ma", ma[0])).Single();

    private static List<PhieuBep> DocDanhSach(SqlConnection connection, string dieuKien, params (string, object?)[] thamSo)
    {
        var dong = Doc(connection, null,
            $"""
            SELECT ct.MaPhieuBep, ct.MaMonAn, ct.TenMonAn, ct.SoLuong, ct.GhiChu
            FROM dbo.ChiTietPhieuBep ct JOIN dbo.PhieuBep p ON p.MaPhieuBep = ct.MaPhieuBep
            WHERE {dieuKien} ORDER BY ct.MaChiTietPhieuBep
            """,
            r => (MaPhieu: r.GetInt32(0), Dong: new DongBep(r.GetInt32(1), r.GetString(2), r.GetInt32(3), Chu(r, 4))), thamSo)
            .ToLookup(x => x.MaPhieu, x => x.Dong);
        return Doc(connection, null,
            $"""
            SELECT p.MaPhieuBep, d.SoDon, p.LanGui, p.LaHuyDon, p.LoaiDon, p.Ban, p.GhiChu, n.HoTen, p.NgayGui, {MucChuY}, p.LoiIn
            FROM dbo.PhieuBep p
            JOIN dbo.DonHang d ON d.MaDonHang = p.MaDonHang
            JOIN dbo.NguoiDung n ON n.MaNguoiDung = p.MaNguoiGui
            WHERE {dieuKien} ORDER BY p.MaPhieuBep DESC
            """,
            r => new PhieuBep(r.GetInt32(0), r.GetString(1), r.GetInt32(2), r.GetBoolean(3), Enum.Parse<LoaiDon>(r.GetString(4)), Chu(r, 5),
                Chu(r, 6), r.GetString(7), r.GetDateTime(8), TuMucChuY(r.GetInt32(9)), Chu(r, 10), dong[r.GetInt32(0)].ToList()), thamSo);
    }

    // ----- Xếp phiếu, chạy chung giao dịch với lần lưu hoặc hủy đơn -----

    internal static void GuiThayDoi(SqlConnection connection, SqlTransaction tran, DonHang don, int maDon, int maNguoi, bool guiBep)
    {
        var lanTruoc = Doc(connection, tran,
            "SELECT TOP (1) LanGui, LoaiDon, Ban, GhiChu FROM dbo.PhieuBep WHERE MaDonHang = @Ma ORDER BY LanGui DESC",
            r => (Lan: r.GetInt32(0), LoaiDon: r.GetString(1), Ban: Chu(r, 2), GhiChu: Chu(r, 3)), ("@Ma", maDon)).FirstOrDefault();
        if (!guiBep && lanTruoc.Lan == 0)
            return;

        // Bếp không cần địa chỉ của khách nhận giao hàng.
        var ban = don.LoaiDon == LoaiDon.TaiCho ? don.BanHoacDiaChi : null;
        var thayDoi = SoSanhBep.TinhThayDoi(DocDaGui(connection, tran, maDon), SoSanhBep.LayMon(don));
        var doiThongTin = (lanTruoc.LoaiDon, lanTruoc.Ban, lanTruoc.GhiChu) != (don.LoaiDon.ToString(), ban, don.GhiChu);
        if (thayDoi.Count > 0 || doiThongTin)
            ThemPhieu(connection, tran, maDon, maNguoi, lanTruoc.Lan + 1, false, don.LoaiDon.ToString(), ban, don.GhiChu, thayDoi);
    }

    internal static void GuiHuyDon(SqlConnection connection, SqlTransaction tran, int maDon, int maNguoi)
    {
        var lanTruoc = Doc(connection, tran,
            """
            SELECT TOP (1) p.LanGui, p.LoaiDon, p.Ban FROM dbo.PhieuBep p JOIN dbo.DonHang d ON d.MaDonHang = p.MaDonHang
            WHERE p.MaDonHang = @Ma AND d.NgayDat >= CAST(GETDATE() AS DATE) AND d.TrangThaiGiao = 0 ORDER BY p.LanGui DESC
            """, // Đơn của hôm trước, hoặc món đã mang đi giao, thì bếp không còn gì để dừng.
            r => (Lan: r.GetInt32(0), LoaiDon: r.GetString(1), Ban: Chu(r, 2)), ("@Ma", maDon)).FirstOrDefault();
        if (lanTruoc.Lan == 0)
            return;
        ThemPhieu(connection, tran, maDon, maNguoi, lanTruoc.Lan + 1, true, lanTruoc.LoaiDon, lanTruoc.Ban, null,
            SoSanhBep.TinhThayDoi(DocDaGui(connection, tran, maDon), []));
    }

    private static List<DongBep> DocDaGui(SqlConnection connection, SqlTransaction tran, int maDon) => Doc(connection, tran,
        """
        SELECT ct.MaMonAn, ct.TenMonAn, ct.SoLuong, ct.GhiChu
        FROM dbo.ChiTietPhieuBep ct JOIN dbo.PhieuBep p ON p.MaPhieuBep = ct.MaPhieuBep
        WHERE p.MaDonHang = @Ma ORDER BY ct.MaChiTietPhieuBep
        """,
        r => new DongBep(r.GetInt32(0), r.GetString(1), r.GetInt32(2), Chu(r, 3)), ("@Ma", maDon));

    private static void ThemPhieu(SqlConnection connection, SqlTransaction tran, int maDon, int maNguoi, int lan, bool laHuy,
        string loaiDon, string? ban, string? ghiChu, IReadOnlyList<DongBep> dong)
    {
        var maPhieu = Doc(connection, tran,
            """
            INSERT INTO dbo.PhieuBep (MaDonHang, LanGui, LaHuyDon, MaNguoiGui, LoaiDon, Ban, GhiChu) OUTPUT INSERTED.MaPhieuBep
            VALUES (@Don, @Lan, @LaHuy, @Nguoi, @Loai, @Ban, @GhiChu)
            """,
            r => r.GetInt32(0), ("@Don", maDon), ("@Lan", lan), ("@LaHuy", laHuy), ("@Nguoi", maNguoi), ("@Loai", loaiDon),
            ("@Ban", ban), ("@GhiChu", ghiChu)).Single();
        foreach (var d in dong)
            Chay(connection, tran,
                "INSERT INTO dbo.ChiTietPhieuBep (MaPhieuBep, MaMonAn, TenMonAn, SoLuong, GhiChu) VALUES (@Phieu, @Mon, @Ten, @SoLuong, @GhiChu)",
                ("@Phieu", maPhieu), ("@Mon", d.MaMonAn), ("@Ten", d.TenMonAn), ("@SoLuong", d.SoLuong), ("@GhiChu", d.GhiChu));
    }
}
