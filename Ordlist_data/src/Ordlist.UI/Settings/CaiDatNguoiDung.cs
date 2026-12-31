using System.Text.Json;

namespace Ordlist.UI.Settings;

/// <summary>Lựa chọn riêng trên máy này, lưu ở %AppData%\Ordlist\caidat.json. Không bao giờ lưu mật khẩu ở đây.</summary>
public sealed class CaiDatNguoiDung
{
    private static readonly string ThuMuc = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Ordlist");
    private static string _duongDan = Path.Combine(ThuMuc, "caidat.json");

    public static CaiDatNguoiDung HienTai { get; private set; } = Doc();

#if BAN_DEMO
    /// <summary>Mỗi cửa sổ vai trò có file riêng, để đổi giao diện hay tên đăng nhập không ảnh hưởng cửa sổ khác.</summary>
    public static void DungRieng(string ten)
    {
        _duongDan = Path.Combine(ThuMuc, $"caidat-demo-{ten}.json");
        HienTai = Doc();
    }
#endif

    /// <summary>Lựa chọn ở màn hình đăng nhập, lúc chưa biết ai đang dùng.</summary>
    public bool GiaoDienToi { get; set; }
    /// <summary>Tên đăng nhập viết thường, true là giao diện tối.</summary>
    public Dictionary<string, bool> GiaoDienToiTheoTaiKhoan { get; set; } = [];
    /// <summary>Tên đăng nhập viết thường của những người đã tắt màn hình "Việc cần làm".</summary>
    public HashSet<string> TatHuongDan { get; set; } = [];
    public string? TenDangNhap { get; set; }
    public string? MayInHoaDon { get; set; }
    /// <summary>null là dùng chung máy in hóa đơn.</summary>
    public string? MayInPhieuBep { get; set; }
    /// <summary>Máy này in phiếu bếp cho cả quán. null là theo vai trò: máy Thu ngân in.</summary>
    public bool? InPhieuBep { get; set; }

    public bool HienHuongDan(string tenDangNhap) => !TatHuongDan.Contains(tenDangNhap.ToLowerInvariant());

    public void DatHienHuongDan(string tenDangNhap, bool hien)
    {
        var ten = tenDangNhap.ToLowerInvariant();
        if (hien ? TatHuongDan.Remove(ten) : TatHuongDan.Add(ten))
            Luu();
    }

    /// <summary>Không lưu được thì bỏ qua: đây chỉ là tiện ích, không được chặn đăng nhập.</summary>
    public void Luu()
    {
        try
        {
            Directory.CreateDirectory(ThuMuc);
            File.WriteAllText(_duongDan, JsonSerializer.Serialize(this));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
        }
    }

    /// <summary>Dùng khi gỡ cài đặt.</summary>
    public static void Xoa()
    {
        if (!Directory.Exists(ThuMuc))
            return;
        foreach (var tep in Directory.GetFiles(ThuMuc, "caidat*.json"))
            File.Delete(tep);
    }

    private static CaiDatNguoiDung Doc()
    {
        try
        {
            return JsonSerializer.Deserialize<CaiDatNguoiDung>(File.ReadAllText(_duongDan)) ?? new();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return new();
        }
    }
}
