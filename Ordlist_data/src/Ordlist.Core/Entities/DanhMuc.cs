namespace Ordlist.Core.Entities;

public class DanhMuc
{
    public int MaDanhMuc { get; set; }
    public string KyHieu { get; set; } = string.Empty;
    public string TenDanhMuc { get; set; } = string.Empty;
    public int ThuTu { get; set; }

    /// <summary>False là đang ẩn: danh mục và các món trong đó không hiện khi lên đơn.</summary>
    public bool TrangThai { get; set; } = true;

    /// <summary>Các trạng thái món bấm nhanh khi lên đơn, cách nhau bằng dấu phẩy. Trống là không có nút nào.</summary>
    public string TrangThaiGoiY { get; set; } = string.Empty;

    /// <summary>Tăng mỗi lần sửa nội dung, để phát hiện hai máy cùng sửa. Đổi Còn/Hết hoặc ẩn/hiện thì không tăng.</summary>
    public int PhienBan { get; set; } = 1;
}
