namespace Ordlist.UI.Theme;

/// <summary>Logo Ordlist. Muốn thay thì chép đè logo-ordlist.png và logo-ordlist.ico trong thư mục HinhAnh rồi build lại.</summary>
public static class HinhAnhApp
{
    public static Icon BieuTuongApp { get; } = Doc("logo-ordlist.ico", luong => new Icon(luong));
    public static Image Logo { get; } = Doc("logo-ordlist.png", luong => new Bitmap(luong));

    private static T Doc<T>(string ten, Func<Stream, T> doc)
    {
        // Bitmap cần luồng còn mở suốt thời gian dùng; đây là tài nguyên trong bộ nhớ nên để mở.
        return doc(typeof(HinhAnhApp).Assembly.GetManifestResourceStream(ten)!);
    }
}
