using Ordlist.Core.Enums;

namespace Ordlist.Core.Entities;

public class MonAn
{
    public int MaMonAn { get; set; }
    public string KyHieu { get; set; } = string.Empty;
    public string TenMonAn { get; set; } = string.Empty;
    public int MaDanhMuc { get; set; }
    public string TenDanhMuc { get; set; } = string.Empty;
    public string DonViTinh { get; set; } = string.Empty;
    public decimal DonGia { get; set; }

    /// <summary>Ảnh JPEG đã thu nhỏ, chỉ dùng khi lưu. Danh sách món không kèm ảnh cho nhẹ, xem ThucDonService.LayAnh.</summary>
    public byte[]? AnhMon { get; set; }

    public bool CoAnh { get; set; }

    /// <summary>Tăng mỗi lần sửa nội dung, để phát hiện hai máy cùng sửa. Đổi Còn/Hết hoặc ẩn/hiện thì không tăng.</summary>
    public int PhienBan { get; set; } = 1;

    /// <summary>False là hết hàng: thẻ món vẫn hiện khi lên đơn nhưng mờ và không bấm được.</summary>
    public bool ConHang { get; set; } = true;

    /// <summary>False là đang ẩn: món không hiện khi lên đơn.</summary>
    public bool TrangThai { get; set; } = true;

    public TinhTrangMon TinhTrang =>
        !TrangThai ? TinhTrangMon.DangAn : ConHang ? TinhTrangMon.Con : TinhTrangMon.Het;
}
