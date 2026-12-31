using System.Security.Cryptography;
using Ordlist.UI.Forms.Sales;

namespace Ordlist.UI.Forms.Help;

/// <summary>
/// Mở file hướng dẫn Ordlist.chm. File được nhúng trong .exe rồi chép ra ổ đĩa khi cần, vì Windows chặn nội dung
/// của file .chm tải từ Internet hoặc nằm trên ổ mạng.
/// </summary>
public static class TepHuongDan
{
    private const string TenNhung = "Ordlist.chm";

    // Không dùng thư mục của người dùng: trình đọc .chm không mở được đường dẫn có dấu tiếng Việt.
    private static readonly string ThuMuc = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Ordlist");

    public static void Mo(Form chuSoHuu, string trang)
    {
        try
        {
            System.Windows.Forms.Help.ShowHelp(chuSoHuu, ChepRa(), HelpNavigator.Topic, trang);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            HopThoai.BaoLoi(chuSoHuu, "Không mở được file hướng dẫn. Hãy khởi động lại máy rồi thử lại.");
        }
    }

    /// <summary>Dùng khi gỡ cài đặt.</summary>
    public static void Xoa()
    {
        if (!Directory.Exists(ThuMuc))
            return;
        foreach (var tep in Directory.GetFiles(ThuMuc, "huong-dan-*.chm"))
        {
            try
            {
                File.Delete(tep);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Đang mở hoặc do người dùng Windows khác tạo: file này không chứa dữ liệu của quán nên bỏ qua.
            }
        }
    }

    /// <summary>Tên file có mã của nội dung, nên bản mới không phải ghi đè lên file cũ đang mở.</summary>
    private static string ChepRa()
    {
        using var nguon = typeof(TepHuongDan).Assembly.GetManifestResourceStream(TenNhung)!;
        using var bo = new MemoryStream();
        nguon.CopyTo(bo);
        var noiDung = bo.ToArray();
        var duongDan = Path.Combine(ThuMuc, $"huong-dan-{Convert.ToHexString(SHA256.HashData(noiDung))[..12].ToLowerInvariant()}.chm");
        if (File.Exists(duongDan) && new FileInfo(duongDan).Length == noiDung.Length)
            return duongDan;
        Directory.CreateDirectory(ThuMuc);
        File.WriteAllBytes(duongDan, noiDung);
        return duongDan;
    }
}
