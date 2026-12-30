using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace Ordlist.UI.Controls;

/// <summary>Đọc, thu nhỏ và vẽ ảnh món. Ảnh lưu trong CSDL ở cột MonAn.AnhMon.</summary>
public static class AnhMon
{
    private const int CanhToiDa = 480;

    /// <summary>
    /// Đọc file ảnh Chủ quán chọn và trả về bản thu nhỏ để lưu, khoảng vài chục KB. Ảnh gốc không được chép lại hay giữ trong bộ nhớ,
    /// và file được thả ra ngay để vẫn sửa, xóa được.
    /// </summary>
    public static byte[] ThuNhoTuFile(string duongDan)
    {
        using var file = File.OpenRead(duongDan);
        var huong = HuongAnh.Doc(file);
        file.Position = 0;
        using var goc = Image.FromStream(file, useEmbeddedColorManagement: false, validateImageData: false);
        return ThuNho(goc, huong);
    }

    private static Image GiaiMa(byte[] duLieu)
    {
        using var dong = new MemoryStream(duLieu);
        using var anh = Image.FromStream(dong);
        return new Bitmap(anh);
    }

    /// <summary>Thu nhỏ, xoay cho đứng theo hướng máy lúc chụp, rồi nén JPEG để lưu vào MonAn.AnhMon.</summary>
    private static byte[] ThuNho(Image anh, int huong)
    {
        var tyLe = Math.Min(1d, (double)CanhToiDa / Math.Max(anh.Width, anh.Height));
        using var banSao = VeVua(anh, new Size(
            Math.Max(1, (int)(anh.Width * tyLe)), Math.Max(1, (int)(anh.Height * tyLe))));
        // Xoay sau khi đã thu nhỏ thì không tốn bộ nhớ.
        banSao.RotateFlip(huong switch
        {
            3 or 4 => RotateFlipType.Rotate180FlipNone,
            5 or 6 => RotateFlipType.Rotate90FlipNone,
            7 or 8 => RotateFlipType.Rotate270FlipNone,
            _ => RotateFlipType.RotateNoneFlipNone
        });
        // Bốn hướng này còn bị lật gương, thường gặp ở camera trước.
        if (huong is 2 or 4 or 5 or 7)
            banSao.RotateFlip(RotateFlipType.RotateNoneFlipX);
        using var dong = new MemoryStream();
        banSao.Save(dong, ImageFormat.Jpeg);
        return dong.ToArray();
    }

    /// <summary>Ảnh nhỏ đúng khung, cắt bớt phần thừa để không bị méo. Chưa có ảnh thì vẽ ô màu với chữ cái đầu.</summary>
    public static Bitmap TaoAnhNho(byte[]? anh, string tenMon, Size khung, Color nen, Color chu)
    {
        if (anh is not null)
        {
            try
            {
                using var goc = GiaiMa(anh);
                return VeVua(goc, khung);
            }
            catch (Exception ex) when (LaLoiAnh(ex))
            {
                // Ảnh hỏng thì vẽ ô chữ như món chưa có ảnh.
            }
        }

        var oMau = new Bitmap(khung.Width, khung.Height);
        using var g = Graphics.FromImage(oMau);
        g.Clear(nen);
        using var font = new Font("Segoe UI", khung.Height * 0.4F, FontStyle.Bold, GraphicsUnit.Pixel);
        TextRenderer.DrawText(g, tenMon.Length > 0 ? tenMon[..1].ToUpper() : "?", font,
            new Rectangle(Point.Empty, khung), chu, nen,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        return oMau;
    }

    /// <summary>Các lỗi có thể gặp khi đọc hoặc ghi file ảnh. GDI+ báo ảnh hỏng bằng ArgumentException hoặc OutOfMemoryException.</summary>
    public static bool LaLoiAnh(Exception ex) =>
        ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException
            or OutOfMemoryException or System.Runtime.InteropServices.ExternalException;

    /// <summary>Vẽ ảnh lấp đầy khung, cắt đều phần thừa hai bên.</summary>
    public static Bitmap VeVua(Image anh, Size khung)
    {
        var tyLe = Math.Max((double)khung.Width / anh.Width, (double)khung.Height / anh.Height);
        var rong = (float)(khung.Width / tyLe);
        var cao = (float)(khung.Height / tyLe);
        var ketQua = new Bitmap(khung.Width, khung.Height);
        using var g = Graphics.FromImage(ketQua);
        g.Clear(Color.White); // Ảnh PNG trong suốt không bị thành nền đen khi lưu JPEG.
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.DrawImage(anh, new RectangleF(0, 0, khung.Width, khung.Height),
            new RectangleF((anh.Width - rong) / 2, (anh.Height - cao) / 2, rong, cao), GraphicsUnit.Pixel);
        return ketQua;
    }
}
