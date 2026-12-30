using Microsoft.Data.SqlClient;
using Microsoft.Win32;

namespace Ordlist.UI.Settings;

public static class SqlServerTrenMay
{
    /// <summary>Tên các SQL Server đã cài trên máy này, dạng dùng được trong chuỗi kết nối. SQLEXPRESS đứng đầu.</summary>
    public static IReadOnlyList<string> LayDanhSach()
    {
        using var goc = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
        using var khoa = goc.OpenSubKey(@"SOFTWARE\Microsoft\Microsoft SQL Server\Instance Names\SQL");
        return (khoa?.GetValueNames() ?? [])
            .Select(ten => ten.Equals("MSSQLSERVER", StringComparison.OrdinalIgnoreCase) ? "." : $@".\{ten}")
            .OrderByDescending(ten => ten.Equals(@".\SQLEXPRESS", StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    /// <summary>
    /// Bản demo ưu tiên LocalDB vì nhẹ, không cần dịch vụ và tự tắt. Máy không có LocalDB thì dùng SQL Server đã cài.
    /// Server ghi rõ tên khác trong appsettings.json thì giữ nguyên.
    /// </summary>
    public static string TimChoDemo(string chuoiKetNoi)
    {
        SqlConnectionStringBuilder ketNoi;
        try
        {
            ketNoi = new SqlConnectionStringBuilder(chuoiKetNoi);
        }
        catch (ArgumentException)
        {
            return chuoiKetNoi; // Bước kết nối sẽ báo lỗi này cho người dùng.
        }
        if (!LaLocalDb(ketNoi.DataSource) || CoLocalDb())
            return chuoiKetNoi;

        var coSan = LayDanhSach();
        if (coSan.Count > 0)
            ketNoi.DataSource = coSan.Contains(".") ? "." : coSan[0];
        return ketNoi.ConnectionString;
    }

    public static bool LaLocalDb(string server) => server.StartsWith("(localdb)", StringComparison.OrdinalIgnoreCase);

    public static bool CoLocalDb() => PhienBanLocalDb().Any();

    /// <summary>Tên dịch vụ Windows của một SQL Server trên máy này; null nếu là LocalDB hoặc máy khác.</summary>
    public static string? TenDichVu(string server) => server switch
    {
        "." or "(local)" => "MSSQLSERVER",
        _ when server.StartsWith(@".\", StringComparison.Ordinal) => "MSSQL$" + server[2..].ToUpperInvariant(),
        _ => null
    };

    public static string? TimSqlLocalDbExe() => PhienBanLocalDb()
        .Select(v => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            "Microsoft SQL Server", $"{v.Major}0", "Tools", "Binn", "SqlLocalDB.exe"))
        .FirstOrDefault(File.Exists);

    private static IEnumerable<Version> PhienBanLocalDb()
    {
        using var goc = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
        using var khoa = goc.OpenSubKey(@"SOFTWARE\Microsoft\Microsoft SQL Server Local DB\Installed Versions");
        return (khoa?.GetSubKeyNames() ?? [])
            .Select(ten => Version.TryParse(ten, out var v) ? v : null).OfType<Version>()
            .OrderDescending().ToList();
    }
}
