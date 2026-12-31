namespace Ordlist.Business.KichHoat;

/// <summary>
/// Khóa công khai để kiểm tra mã kích hoạt. Khóa này để lộ được: có nó chỉ kiểm tra được mã, không tạo được mã.
/// Khóa bí mật chỉ nằm trên máy của người bán, KHÔNG BAO GIỜ đưa vào kho mã nguồn này.
/// </summary>
public static class KhoaCongKhai
{
    // Dán dòng "Khóa công khai" của công cụ tạo mã vào giữa hai dấu nháy. Đổi khóa thì mọi mã đã cấp hết dùng được.
    public const string GiaTri = "MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAEdFYQaGn+ty+/ubCKOti51xYRqTMKro6UrIqigW4l+rE0HroPXM5qF1xchSS5p3WU9B+CwadahnSe825B6HI/yA==";
}
