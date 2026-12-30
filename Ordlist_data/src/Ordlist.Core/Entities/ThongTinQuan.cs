namespace Ordlist.Core.Entities;

/// <summary>Thông tin quán nhập ở lần mở đầu tiên, lưu vào bảng CauHinh.</summary>
public class ThongTinQuan
{
    public string TenQuan { get; set; } = string.Empty;
    public string DiaChi { get; set; } = string.Empty;
    public string DienThoai { get; set; } = string.Empty;
    public decimal VatMacDinh { get; set; }
}
