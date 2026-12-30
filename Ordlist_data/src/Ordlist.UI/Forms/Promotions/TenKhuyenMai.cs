using Ordlist.Business;
using Ordlist.Core.Enums;

namespace Ordlist.UI.Forms.Promotions;

/// <summary>Chữ hiển thị cho mã giảm giá và phụ phí. Thứ tự trong mảng trùng thứ tự enum để dùng làm ô chọn.</summary>
internal static class TenKhuyenMai
{
    public static readonly string[] PhamVi = ["Cả đơn (tiền món)", "Phí giao hàng"];
    public static readonly string[] Nhom = ["Phí giao hàng", "Phí khác"];
    public static readonly string[] Loai = ["Theo phần trăm", "Số tiền cố định"];

    public static string GiaTri(LoaiGiaTri loai, decimal giaTri) =>
        loai == LoaiGiaTri.PhanTram ? DinhDangSo.PhanTram(giaTri) + "%" : DinhDangSo.Tien(giaTri) + " đ";

    public static string NhanGiaTri(LoaiGiaTri loai) =>
        loai == LoaiGiaTri.PhanTram ? "Phần trăm (%)" : "Số tiền (đ)";

    public static string GhiGiaTri(LoaiGiaTri loai, decimal giaTri) =>
        loai == LoaiGiaTri.PhanTram ? DinhDangSo.PhanTram(giaTri) : DinhDangSo.Tien(giaTri);

    /// <summary>Gõ sai thì trả về -1, service sẽ báo lỗi đúng ô.</summary>
    public static decimal DocGiaTri(LoaiGiaTri loai, string chu) =>
        (loai == LoaiGiaTri.PhanTram ? DinhDangSo.DocPhanTram(chu) : DinhDangSo.DocTien(chu)) ?? -1;
}
