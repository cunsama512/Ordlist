using Ordlist.Core.Enums;

namespace Ordlist.Core.BanHang;

// Dữ liệu chỉ đọc mà màn hình lên đơn cần từ thực đơn, khuyến mãi, phụ phí và cài đặt.

public enum CachTinh
{
    PhanTram,
    SoTien
}

public enum NhomPhi
{
    GiaoHang,
    Khac
}

/// <param name="TrangThaiGoiY">Các trạng thái món bấm nhanh, cách nhau bằng dấu phẩy.</param>
public sealed record NhomMon(int MaDanhMuc, string Ten, string TrangThaiGoiY = "");

public sealed record MonBan(int MaMonAn, string TenMonAn, int MaDanhMuc, string DonViTinh, decimal DonGia, bool ConHang);

public sealed record MonTrongCombo(int MaMonAn, string TenMonAn, string DonViTinh, decimal DonGia, int SoLuong, string? GhiChu, bool ConHang);

/// <param name="GiaCombo">null nghĩa là chưa đặt giá riêng, bán theo tổng giá lẻ.</param>
public sealed record ComboBan(int MaCombo, string TenCombo, string? GhiChu, decimal? GiaCombo, IReadOnlyList<MonTrongCombo> Mon)
{
    public decimal GiaBan => GiaCombo ?? Mon.Sum(m => m.DonGia * m.SoLuong);
    public bool ConHang => Mon.Count > 0 && Mon.All(m => m.ConHang);
}

/// <param name="ChiGiaoHang">true: chỉ trừ vào phí giao hàng. false: trừ vào tiền món.</param>
public sealed record MaGiam(int MaGiamGia, string MaCode, string Ten, bool ChiGiaoHang, CachTinh Cach, decimal GiaTri, decimal? GiamToiDa,
    decimal DonToiThieu = 0)
{
    /// <summary>Tiền món chưa giảm, chưa phụ phí và VAT.</summary>
    public bool DuTien(decimal tamTinh) => tamTinh >= DonToiThieu;
}

public sealed record KhoanPhi(int MaPhuPhi, string Ten, NhomPhi Nhom, CachTinh Cach, decimal GiaTri, LoaiDonApDung ApDung);

public sealed record KhachQuen(int MaKhachHang, string HoTen, string? DiaChi);

public sealed record QuanTrenPhieu(string TenQuan, string DiaChi, string DienThoai, decimal TyLeVat, string? GhiChuCuoi = null);

public sealed record ThucDonBanHang(IReadOnlyList<NhomMon> Nhom, IReadOnlyList<MonBan> Mon, IReadOnlyList<ComboBan> Combo,
    IReadOnlyList<MaGiam> MaGiam, IReadOnlyList<KhoanPhi> PhuPhi, QuanTrenPhieu Quan)
{
    /// <summary>Các trạng thái bấm nhanh của món, theo danh mục. Món đã ngừng bán thì không có.</summary>
    public IReadOnlyList<string> TrangThaiGoiY(int maMonAn) =>
        Mon.FirstOrDefault(m => m.MaMonAn == maMonAn) is { } mon
            ? TrangThaiMon.Tach(Nhom.FirstOrDefault(n => n.MaDanhMuc == mon.MaDanhMuc)?.TrangThaiGoiY)
            : [];

    /// <summary>Thực đơn sau khi một món đổi Còn/Hết, kể cả món đó nằm trong combo.</summary>
    public ThucDonBanHang DoiConHang(int maMonAn, bool conHang) => this with
    {
        Mon = [.. Mon.Select(m => m.MaMonAn == maMonAn ? m with { ConHang = conHang } : m)],
        Combo = [.. Combo.Select(c => c with { Mon = [.. c.Mon.Select(m => m.MaMonAn == maMonAn ? m with { ConHang = conHang } : m)] })]
    };
}

/// <param name="Mau">null nghĩa là quán dùng mẫu đi kèm ứng dụng.</param>
public sealed record MauPhieu(QuanTrenPhieu Quan, byte[]? Logo, byte[]? Mau);
