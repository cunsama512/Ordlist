using System.Globalization;
using System.Text;

namespace Ordlist.Business;

public static class TimKiem
{
    /// <summary>So sánh không phân biệt hoa thường và dấu, để gõ "han" vẫn tìm ra "Hân".</summary>
    public static bool Chua(string giaTri, string tuKhoa) =>
        BoDau(giaTri).Contains(BoDau(tuKhoa.Trim()), StringComparison.OrdinalIgnoreCase);

    private static string BoDau(string chu) =>
        string.Concat(chu.Normalize(NormalizationForm.FormD)
                .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark))
            .Replace('đ', 'd').Replace('Đ', 'D');
}
