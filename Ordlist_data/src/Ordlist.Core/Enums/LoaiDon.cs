namespace Ordlist.Core.Enums;

/// <summary>Tên trùng với giá trị lưu trong cột DonHang.LoaiDon.</summary>
public enum LoaiDon
{
    TaiCho,
    MangDi,
    GiaoHang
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
