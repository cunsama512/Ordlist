using System.ComponentModel;
using System.Diagnostics;
using System.ServiceProcess;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Ordlist.Core.Exceptions;
using Ordlist.UI.Settings;

namespace Ordlist.UI.Demo;

/// <summary>
/// Chỉ có trong bản demo. Máy để SQL Server tắt cho nhẹ thì hỏi rồi bật lên; đóng hết cửa sổ Ordlist thì tắt lại.
/// Việc bật và tắt do một tiến trình Ordlist chạy ngầm có quyền quản trị làm, nên Windows chỉ hỏi quyền một lần
/// và ứng dụng có bị tắt đột ngột thì SQL Server vẫn được tắt theo.
/// Bản nhà hàng không có phần này: máy giữ dữ liệu không được tự tắt SQL Server vì máy khác đang dùng.
/// </summary>
internal static partial class SqlServerDemo
{
    public const string ThamSoGiuSql = "--giu-sql";
    private const string ThamSoTraVeDisabled = "--tra-ve-disabled";
    private const string TenKhoa = @"Local\Ordlist.GiuSql";
    private const int MaLoiKhongCoQuyen = 1223; // Người dùng bấm No ở bảng hỏi quyền của Windows.
    private static readonly TimeSpan ChoBatTat = TimeSpan.FromSeconds(90);

    // Có file này nghĩa là SQL Server đang chạy do Ordlist bật.
    private static readonly string DauDaBat = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Ordlist", "sql-do-ordlist-bat.txt");

    // ----- Phía ứng dụng -----

    /// <summary>Gọi trước khi kết nối. Ném <see cref="LoiCsdlException"/> kèm cách xử lý nếu chưa có SQL Server để dùng.</summary>
    public static async Task BaoDamDangChayAsync(IWin32Window? chuSoHuu, string chuoiKetNoi, Action<string> baoTrangThai)
    {
        var server = new SqlConnectionStringBuilder(chuoiKetNoi).DataSource;
        if (SqlServerTrenMay.LaLocalDb(server) && !SqlServerTrenMay.CoLocalDb())
            throw new LoiCsdlException(
                "Máy này chưa có LocalDB và cũng chưa cài SQL Server, nên bản demo chưa có chỗ lưu dữ liệu.\n" +
                "Hãy bấm \"Cách cài LocalDB\" (miễn phí, của Microsoft), cài xong thì bấm Thử lại.");

        if (SqlServerTrenMay.TenDichVu(server) is not { } ten)
            return;
        using var dichVu = new ServiceController(ten);
        ServiceControllerStatus trangThai;
        try
        {
            trangThai = dichVu.Status;
        }
        catch (InvalidOperationException)
        {
            return; // Không có dịch vụ này: bước kết nối sẽ báo lỗi.
        }

        if (trangThai == ServiceControllerStatus.StopPending)
        {
            baoTrangThai("Đang chờ SQL Server tắt xong...");
            trangThai = await ChoAsync(dichVu, ServiceControllerStatus.Stopped);
        }
        if (trangThai is ServiceControllerStatus.Running or ServiceControllerStatus.StartPending)
        {
            NhanLaiSauSuCo(chuSoHuu, ten);
            if (trangThai == ServiceControllerStatus.StartPending)
                await ChoAsync(dichVu, ServiceControllerStatus.Running);
            return;
        }

        var hoi = MessageBox.Show(chuSoHuu,
            (SqlServerTrenMay.CoLocalDb() ? string.Empty : "Máy này chưa có LocalDB nên Ordlist dùng SQL Server đã cài.\n") +
            "SQL Server đang tắt, Ordlist cần nó để đọc dữ liệu.\n\n" +
            "Bật SQL Server bây giờ? Windows sẽ hỏi quyền quản trị một lần. " +
            "Khi bạn đóng hết cửa sổ Ordlist, SQL Server sẽ tự tắt lại.",
            "Ordlist", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (hoi != DialogResult.Yes)
            throw new LoiCsdlException("SQL Server đang tắt nên chưa mở được dữ liệu. Bấm Thử lại khi bạn muốn bật.");

        baoTrangThai("Đang bật SQL Server...");
        var biTatHan = dichVu.StartType == ServiceStartMode.Disabled;
        using var nguoiGiu = MoNguoiGiu(ten, biTatHan)
                             ?? throw new LoiCsdlException("Windows chưa được cấp quyền nên SQL Server vẫn tắt. Bấm Thử lại rồi chọn Yes.");
        GhiDau(ten, biTatHan);
        if (await ChoAsync(dichVu, ServiceControllerStatus.Running, nguoiGiu) != ServiceControllerStatus.Running)
        {
            XoaDau();
            throw new LoiCsdlException(
                $"Không bật được SQL Server (dịch vụ {ten}). Hãy khởi động lại máy rồi thử lại. " +
                "Nếu vẫn lỗi, cài LocalDB để bản demo không cần dịch vụ này.");
        }
    }

    /// <summary>Gọi khi đóng ứng dụng. LocalDB tự tắt sau ít phút; ở đây tắt luôn nếu không ai khác đang dùng.</summary>
    public static void DongLocalDb(string chuoiKetNoi)
    {
        if (!SqlServerTrenMay.LaLocalDb(new SqlConnectionStringBuilder(chuoiKetNoi).DataSource)
            || CoCuaSoOrdlist() || SqlServerTrenMay.TimSqlLocalDbExe() is not { } exe)
            return;
        try
        {
            SqlConnection.ClearAllPools();
            if (CoNguoiKhacDung(chuoiKetNoi))
                return;
            using var _ = Process.Start(new ProcessStartInfo(exe, "stop MSSQLLocalDB") { CreateNoWindow = true, UseShellExecute = false });
        }
        catch (Exception ex) when (ex is SqlException or Win32Exception or InvalidOperationException)
        {
            // Không tắt được thì LocalDB vẫn tự tắt sau.
        }
    }

    /// <summary>Lần trước máy tắt ngang hoặc tiến trình chạy ngầm bị dừng, nên SQL Server do Ordlist bật vẫn còn chạy.</summary>
    private static void NhanLaiSauSuCo(IWin32Window? chuSoHuu, string ten)
    {
        if (DocDau() is not { } dau || dau.Ten != ten || NguoiGiuDangChay())
            return;
        var hoi = MessageBox.Show(chuSoHuu,
            "Lần trước Ordlist đã bật SQL Server nhưng chưa kịp tắt lại.\n\n" +
            "Tự tắt SQL Server khi bạn đóng Ordlist lần này? Windows sẽ hỏi quyền quản trị một lần.",
            "Ordlist", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (hoi != DialogResult.Yes)
            XoaDau();
        else
            MoNguoiGiu(ten, dau.BiTatHan)?.Dispose();
    }

    private static Process? MoNguoiGiu(string ten, bool biTatHan)
    {
        try
        {
            return Process.Start(new ProcessStartInfo(Environment.ProcessPath!)
            {
                Arguments = $"{ThamSoGiuSql} {ten}" + (biTatHan ? $" {ThamSoTraVeDisabled}" : string.Empty),
                UseShellExecute = true,
                Verb = "runas"
            });
        }
        catch (Win32Exception ex) when (ex.NativeErrorCode == MaLoiKhongCoQuyen)
        {
            return null;
        }
        catch (Win32Exception ex)
        {
            throw new LoiCsdlException($"Windows không cho Ordlist bật SQL Server: {ex.Message}", ex);
        }
    }

    private static async Task<ServiceControllerStatus> ChoAsync(ServiceController dichVu, ServiceControllerStatus can, Process? nguoiGiu = null)
    {
        for (var bam = Stopwatch.StartNew(); bam.Elapsed < ChoBatTat; await Task.Delay(300))
        {
            dichVu.Refresh();
            if (dichVu.Status == can || nguoiGiu is { HasExited: true })
                break;
        }
        dichVu.Refresh();
        return dichVu.Status;
    }

    private static bool NguoiGiuDangChay()
    {
        try
        {
            if (!Mutex.TryOpenExisting(TenKhoa, out var khoa))
                return false;
            khoa.Dispose();
            return true;
        }
        catch (UnauthorizedAccessException)
        {
            return true; // Khóa của tiến trình có quyền quản trị: có tồn tại nhưng không mở được.
        }
    }

    private static (string Ten, bool BiTatHan)? DocDau()
    {
        try
        {
            var dong = File.ReadAllLines(DauDaBat);
            return dong.Length < 2 ? null : (dong[0], dong[1] == bool.TrueString);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    private static void GhiDau(string ten, bool biTatHan)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DauDaBat)!);
            File.WriteAllLines(DauDaBat, [ten, biTatHan.ToString()]);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
        }
    }

    private static void XoaDau()
    {
        try
        {
            File.Delete(DauDaBat);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
        }
    }

    // ----- Phía tiến trình chạy ngầm, có quyền quản trị -----

    /// <summary>Bật dịch vụ, chờ mọi cửa sổ Ordlist đóng rồi tắt. Trả về mã thoát khác 0 nếu không bật được.</summary>
    public static int GiuSql(string[] thamSo)
    {
        // Có quyền quản trị nên chỉ nhận đúng tên dịch vụ SQL Server.
        if (thamSo.Length < 2 || !MauTenDichVu().IsMatch(thamSo[1]))
            return 2;
        using var khoa = new Mutex(true, TenKhoa, out var laDauTien);
        if (!laDauTien)
            return 0;

        var traVeDisabled = thamSo.Contains(ThamSoTraVeDisabled);
        using var dichVu = new ServiceController(thamSo[1]);
        try
        {
            if (traVeDisabled)
                DatKieuKhoiDong(thamSo[1], "demand");
            if (dichVu.Status == ServiceControllerStatus.Stopped)
                dichVu.Start();
            dichVu.WaitForStatus(ServiceControllerStatus.Running, ChoBatTat);
        }
        catch (Exception ex) when (ex is InvalidOperationException or System.ServiceProcess.TimeoutException or Win32Exception)
        {
            if (traVeDisabled)
                DatKieuKhoiDong(thamSo[1], "disabled");
            return 1;
        }

        // Hai lần liền không thấy cửa sổ nào mới coi là đã đóng, để người dùng kịp mở lại ngay.
        for (var soLanVang = 0; soLanVang < 2; soLanVang = CoCuaSoOrdlist() ? 0 : soLanVang + 1)
            Thread.Sleep(1500);

        try
        {
            dichVu.Refresh();
            if (dichVu.Status == ServiceControllerStatus.Running && DongYTat(dichVu))
            {
                dichVu.Stop();
                dichVu.WaitForStatus(ServiceControllerStatus.Stopped, ChoBatTat);
            }
        }
        catch (Exception ex) when (ex is InvalidOperationException or System.ServiceProcess.TimeoutException or Win32Exception)
        {
            MessageBox.Show($"Chưa tắt được SQL Server. Bạn có thể tắt trong services.msc.\nChi tiết: {ex.Message}",
                "Ordlist", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        if (traVeDisabled)
            DatKieuKhoiDong(thamSo[1], "disabled");
        XoaDau();
        return 0;
    }

    private static bool DongYTat(ServiceController dichVu)
    {
        var server = dichVu.ServiceName == "MSSQLSERVER" ? "." : $@".\{dichVu.ServiceName["MSSQL$".Length..]}";
        string lyDo;
        try
        {
            var coAgent = dichVu.DependentServices.Any(d => d.Status == ServiceControllerStatus.Running);
            if (!coAgent && !CoNguoiKhacDung(
                    $"Server={server};Database=master;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=15"))
                return true;
            lyDo = "Có chương trình khác đang dùng SQL Server.";
        }
        catch (Exception ex) when (ex is SqlException or InvalidOperationException or Win32Exception)
        {
            lyDo = "Không kiểm tra được có chương trình nào khác đang dùng SQL Server hay không.";
        }
        return MessageBox.Show($"{lyDo}\n\nVẫn tắt SQL Server mà Ordlist đã bật?", "Ordlist", MessageBoxButtons.YesNo,
            MessageBoxIcon.Question, MessageBoxDefaultButton.Button2, MessageBoxOptions.DefaultDesktopOnly) == DialogResult.Yes;
    }

    /// <summary>Không tính dịch vụ thu thập thông tin của chính SQL Server, vì nó luôn nối vào.</summary>
    private static bool CoNguoiKhacDung(string chuoiKetNoi)
    {
        var chuoi = new SqlConnectionStringBuilder(chuoiKetNoi) { InitialCatalog = "master", Pooling = false };
        using var ketNoi = new SqlConnection(chuoi.ConnectionString);
        ketNoi.Open();
        using var lenh = new SqlCommand(
            """
            IF HAS_PERMS_BY_NAME(NULL, NULL, 'VIEW SERVER STATE') = 0
                THROW 50001, N'Không có quyền xem các kết nối.', 1;
            SELECT COUNT(*) FROM sys.dm_exec_sessions
            WHERE is_user_process = 1 AND session_id <> @@SPID AND ISNULL(program_name, N'') NOT LIKE N'SQLServerCEIP%'
            """, ketNoi);
        return (int)lenh.ExecuteScalar() > 0;
    }

    /// <summary>Có tiến trình nào khác chạy từ đúng file .exe này không. Tiến trình ngầm giữ SQL không tính.</summary>
    internal static bool CoCuaSoOrdlist()
    {
        var co = false;
        foreach (var tienTrinh in LayTienTrinhOrdlist())
            using (tienTrinh)
                co = true;
        return co;
    }

    internal static List<Process> LayTienTrinhOrdlist()
    {
        var ketQua = new List<Process>();
        foreach (var tienTrinh in Process.GetProcessesByName(Path.GetFileNameWithoutExtension(Environment.ProcessPath!)))
        {
            try
            {
                // Tiến trình ngầm có quyền quản trị nên bản thường không đọc được đường dẫn: rơi vào catch và được bỏ qua.
                if (tienTrinh.Id != Environment.ProcessId && !tienTrinh.HasExited
                    && string.Equals(tienTrinh.MainModule?.FileName, Environment.ProcessPath, StringComparison.OrdinalIgnoreCase))
                {
                    ketQua.Add(tienTrinh);
                    continue;
                }
            }
            catch (Exception ex) when (ex is Win32Exception or InvalidOperationException)
            {
            }
            tienTrinh.Dispose();
        }
        return ketQua;
    }

    private static void DatKieuKhoiDong(string ten, string kieu)
    {
        var sc = Path.Combine(Environment.SystemDirectory, "sc.exe");
        using var lenh = Process.Start(new ProcessStartInfo(sc, $"config \"{ten}\" start= {kieu}") { CreateNoWindow = true, UseShellExecute = false });
        lenh?.WaitForExit(10_000);
    }

    [GeneratedRegex(@"\AMSSQL(SERVER|\$[A-Za-z0-9_]{1,16})\z", RegexOptions.IgnoreCase)]
    private static partial Regex MauTenDichVu();
}
