namespace Ordlist.Core.Entities;

public class KhachHang
{
    public int MaKhachHang { get; set; }
    public string HoTen { get; set; } = string.Empty;
    public string DienThoai { get; set; } = string.Empty;
    public string DiaChi { get; set; } = string.Empty;

    /// <summary>False là đã ẩn: không hiện trong danh sách thường và không được gợi ý khi lên đơn.</summary>
    public bool TrangThai { get; set; } = true;

    /// <summary>Phiên bản lúc đọc từ CSDL, dùng để phát hiện máy khác đã sửa.</summary>
    public byte[] PhienBan { get; set; } = [];
}
