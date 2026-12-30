using System.Text.RegularExpressions;

namespace Ordlist.Data;

/// <summary>Đọc các script SQL nhúng trong ứng dụng.</summary>
public static partial class KichBanSql
{
    private const string ScriptGoc = "csdl_sql_server_ordlist.sql";
    private const string ThuMucCapNhat = "cap_nhat/";

    public static IReadOnlyList<string> CauTruc() => TachLo(LayPhan("CAU_TRUC"));

    public static IReadOnlyList<string> DuLieuMau() => TachLo(LayPhan("DU_LIEU_MAU"));

    /// <summary>Tên và nội dung các file cập nhật, theo thứ tự chạy.</summary>
    public static IReadOnlyList<(string Ten, IReadOnlyList<string> CacLo)> CapNhat() =>
        typeof(KichBanSql).Assembly.GetManifestResourceNames()
            .Where(ten => ten.StartsWith(ThuMucCapNhat, StringComparison.Ordinal))
            .Order(StringComparer.Ordinal)
            .Select(ten => (ten[ThuMucCapNhat.Length..], TachLo(Doc(ten))))
            .ToList();

    /// <summary>Tách theo dòng GO như SSMS và bỏ dòng USE ORDLIST, vì tên CSDL lấy theo appsettings.json.</summary>
    public static IReadOnlyList<string> TachLo(string sql) =>
        DongGo().Split(DongUseOrdlist().Replace(sql, string.Empty))
            .Select(lo => lo.Trim())
            .Where(lo => lo.Length > 0)
            .ToList();

    // Script gốc có cả phần xóa bảng, nên chỉ lấy đúng phần nằm giữa hai dấu. Thiếu dấu thì dừng, không đoán.
    private static string LayPhan(string ten)
    {
        var sql = Doc(ScriptGoc);
        var dau = sql.IndexOf($"-- [ORDLIST:{ten}]", StringComparison.Ordinal);
        var cuoi = sql.IndexOf($"-- [ORDLIST:HET_{ten}]", StringComparison.Ordinal);
        if (dau < 0 || cuoi < dau)
            throw new InvalidOperationException($"{ScriptGoc} thiếu dấu [ORDLIST:{ten}] hoặc [ORDLIST:HET_{ten}].");
        return sql[dau..cuoi];
    }

    private static string Doc(string ten)
    {
        using var luong = typeof(KichBanSql).Assembly.GetManifestResourceStream(ten)
                          ?? throw new InvalidOperationException($"Ứng dụng thiếu script {ten}.");
        using var reader = new StreamReader(luong);
        return reader.ReadToEnd();
    }

    [GeneratedRegex(@"^[ \t]*GO[ \t]*;?[ \t]*\r?$", RegexOptions.Multiline | RegexOptions.IgnoreCase)]
    private static partial Regex DongGo();

    [GeneratedRegex(@"^[ \t]*USE[ \t]+\[?ORDLIST\]?[ \t]*;?[ \t]*\r?$", RegexOptions.Multiline | RegexOptions.IgnoreCase)]
    private static partial Regex DongUseOrdlist();
}
