using System.Text.RegularExpressions;

namespace Ordlist.Business;

/// <summary>Số bàn do nhân viên tự gõ, nên "Bàn 5", "ban so 05" và "5" phải được hiểu là một bàn.</summary>
public static partial class SoBan
{
    /// <summary>Dạng chung để so sánh, không dùng để hiện. Null khi để trống.</summary>
    public static string? ChuanHoa(string? ban)
    {
        var chu = ChuViet.BoDau(ban ?? string.Empty).ToLowerInvariant();
        var gon = SoKhongDau().Replace(KyTuThua().Replace(TuBan().Replace(chu, string.Empty), string.Empty), string.Empty);
        return gon.Length == 0 ? null : gon;
    }

    [GeneratedRegex(@"\A\s*ban(?![a-z])\s*(so(?![a-z]))?")]
    private static partial Regex TuBan();

    [GeneratedRegex(@"[^\p{L}\p{Nd}]")]
    private static partial Regex KyTuThua();

    [GeneratedRegex(@"(?<!\d)0+(?=\d)")]
    private static partial Regex SoKhongDau();
}
