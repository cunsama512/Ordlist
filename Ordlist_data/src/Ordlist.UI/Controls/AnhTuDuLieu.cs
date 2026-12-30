namespace Ordlist.UI.Controls;

public static class AnhTuDuLieu
{
    /// <summary>Đọc ảnh lưu trong CSDL. Không có hoặc hỏng thì trả null để màn hình vẫn dùng được.</summary>
    /// <param name="toiDa">Thu nhỏ để cạnh dài không quá số điểm ảnh này. 0 là giữ nguyên.</param>
    public static Image? Doc(byte[]? duLieu, int toiDa = 0)
    {
        if (duLieu is null)
            return null;
        try
        {
            using var dong = new MemoryStream(duLieu);
            using var anh = Image.FromStream(dong);
            var tiLe = toiDa == 0 ? 1 : Math.Min(1, (double)toiDa / Math.Max(anh.Width, anh.Height));
            // Chép sang Bitmap mới vì Image.FromStream cần dòng dữ liệu còn mở.
            return new Bitmap(anh, Math.Max(1, (int)(anh.Width * tiLe)), Math.Max(1, (int)(anh.Height * tiLe)));
        }
        catch (Exception ex) when (ex is ArgumentException or OutOfMemoryException or System.Runtime.InteropServices.ExternalException)
        {
            return null;
        }
    }
}
