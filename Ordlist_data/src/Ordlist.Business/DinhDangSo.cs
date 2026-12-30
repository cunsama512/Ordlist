using System.Globalization;
using System.Text.RegularExpressions;

namespace Ordlist.Business;

/// <summary>Đọc và ghi số theo cách viết Việt Nam: 50.000 là năm mươi nghìn, 8,5 là tám phẩy năm.</summary>
public static partial class DinhDangSo
{
    private static readonly CultureInfo ViVn = CultureInfo.GetCultureInfo("vi-VN");

    public static string Tien(decimal soTien) => soTien.ToString("#,##0", ViVn);

    public static string PhanTram(decimal giaTri) => giaTri.ToString("0.##", ViVn);

    /// <summary>Nhận 50000, 50.000 hoặc 50,000. Trả về null nếu không phải số tiền nguyên, ví dụ 15.5.</summary>
    public static decimal? DocTien(string chu)
    {
        chu = chu.Trim();
        return MauTien().IsMatch(chu) ? decimal.Parse(DauNhom().Replace(chu, ""), CultureInfo.InvariantCulture) : null;
    }

    /// <summary>Nhận 8, 8,5 hoặc 8.5, tối đa 2 chữ số lẻ.</summary>
    public static decimal? DocPhanTram(string chu)
    {
        chu = chu.Trim();
        return MauPhanTram().IsMatch(chu) ? decimal.Parse(chu.Replace(',', '.'), CultureInfo.InvariantCulture) : null;
    }

    [GeneratedRegex(@"\A([0-9]{1,12}|[0-9]{1,3}(\.[0-9]{3}){1,3}|[0-9]{1,3}(,[0-9]{3}){1,3})\z")]
    private static partial Regex MauTien();

    [GeneratedRegex("[.,]")]
    private static partial Regex DauNhom();

    [GeneratedRegex(@"\A[0-9]{1,3}([.,][0-9]{1,2})?\z")]
    private static partial Regex MauPhanTram();
}
