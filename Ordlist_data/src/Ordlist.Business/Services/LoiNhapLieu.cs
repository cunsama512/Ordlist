namespace Ordlist.Business.Services;

/// <summary>Lỗi khi lưu. Truong là tên thuộc tính bị sai, để form đưa con trỏ tới đúng ô.</summary>
public record LoiNhapLieu(string ThongBao, string? Truong = null)
{
    public static readonly LoiNhapLieu NguoiKhacDaSua =
        new("Máy khác vừa sửa mục này nên app chưa lưu. Hãy mở lại mục này từ menu rồi sửa trên dữ liệu mới.");
}
