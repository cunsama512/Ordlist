namespace Ordlist.Core.Enums;

/// <summary>Tên trùng với giá trị lưu trong cột DonHang.LoaiDon.</summary>
public enum LoaiDon
{
    TaiCho,
    MangDi,
    GiaoHang
}

/// <summary>Những loại đơn được thu một phụ phí. Lưu ở ba cột ApDung... của bảng PhuPhi.</summary>
[Flags]
public enum LoaiDonApDung
{
    KhongCo = 0,
    TaiCho = 1 << LoaiDon.TaiCho,
    MangDi = 1 << LoaiDon.MangDi,
    GiaoHang = 1 << LoaiDon.GiaoHang,
    TatCa = TaiCho | MangDi | GiaoHang
}

/// <summary>Số trùng với giá trị lưu trong cột DonHang.TrangThai.</summary>
public enum TrangThaiDon
{
    DaHuy = 0,
    Nhap = 1,
    DaThanhToan = 2
}

/// <summary>
/// Đơn giao hàng đang ở đâu, tách khỏi chuyện đã thu tiền hay chưa. Số trùng với giá trị lưu trong cột DonHang.TrangThaiGiao.
/// Đơn tại quán và mang đi luôn là ChoGiao.
/// </summary>
public enum TrangThaiGiao
{
    ChoGiao = 0,
    DangGiao = 1,
    /// <summary>Khách đã nhận hàng và quán đã nhận đủ tiền.</summary>
    DaGiao = 2
}

/// <summary>Tên trùng với giá trị lưu trong cột ThanhToan.HinhThuc.</summary>
public enum HinhThucThanhToan
{
    TienMat,
    ChuyenKhoan,
    The
}

public static class TenHienThiDonHang
{
    public static string TenHienThi(this LoaiDon loai) => loai switch
    {
        LoaiDon.TaiCho => "Tại quán",
        LoaiDon.MangDi => "Mang đi",
        _ => "Giao hàng"
    };

    public static LoaiDonApDung ThanhApDung(this LoaiDon loai) => (LoaiDonApDung)(1 << (int)loai);

    public static bool Gom(this LoaiDonApDung apDung, LoaiDon loai) => apDung.HasFlag(loai.ThanhApDung());

    /// <summary>Ví dụ "Mang đi, Giao hàng".</summary>
    public static string TenHienThi(this LoaiDonApDung apDung) => apDung == LoaiDonApDung.TatCa
        ? "Mọi loại đơn"
        : string.Join(", ", Enum.GetValues<LoaiDon>().Where(l => apDung.Gom(l)).Select(l => l.TenHienThi()));

    public static string TenHienThi(this TrangThaiDon trangThai) => trangThai switch
    {
        TrangThaiDon.DaHuy => "Đã hủy",
        TrangThaiDon.Nhap => "Nháp",
        _ => "Đã thanh toán"
    };

    public static string TenHienThi(this TrangThaiGiao trangThai) => trangThai switch
    {
        TrangThaiGiao.ChoGiao => "Chờ giao",
        TrangThaiGiao.DangGiao => "Đang giao",
        _ => "Đã giao"
    };

    public static string TenHienThi(this HinhThucThanhToan hinhThuc) => hinhThuc switch
    {
        HinhThucThanhToan.TienMat => "Tiền mặt",
        HinhThucThanhToan.ChuyenKhoan => "Chuyển khoản",
        _ => "Thẻ"
    };
}
