using System.Globalization;

namespace Ordlist.UI;

public static class DinhDang
{
    private static readonly NumberFormatInfo SoViet = new() { NumberGroupSeparator = ".", NumberDecimalSeparator = "," };

    /// <summary>45000 thành "45.000", không phụ thuộc cài đặt vùng của Windows.</summary>
    public static string So(decimal giaTri) => giaTri.ToString("N0", SoViet);

    public static string Tien(decimal giaTri) => So(giaTri) + " đ";
}
