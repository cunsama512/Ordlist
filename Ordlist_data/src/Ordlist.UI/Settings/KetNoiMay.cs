using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Ordlist.Core.Exceptions;
using Ordlist.Data;

namespace Ordlist.UI.Settings;

/// <summary>
/// Cách máy này nối tới dữ liệu của quán, chọn ở lần mở đầu tiên của bản nhà hàng.
/// Lưu ở %ProgramData%\Ordlist\ketnoi.json để mọi người dùng Windows trên máy đều dùng chung.
/// </summary>
/// <param name="GiuDuLieu">True: CSDL nằm trên máy này. False: nối tới máy khác.</param>
/// <param name="DiaChi">Tên SQL Server trên máy này, hoặc tên/địa chỉ IP của máy giữ dữ liệu.</param>
/// <param name="MatKhauMaHoa">Mật khẩu kết nối đã mã hóa bằng Windows, chỉ giải mã được trên chính máy này.</param>
public sealed record KetNoiMay(bool GiuDuLieu, string DiaChi, string? MatKhauMaHoa = null)
{
    public const string TenCsdl = "ORDLIST_NHAHANG";

    private static readonly string DuongDan = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Ordlist", "ketnoi.json");

    public static KetNoiMay TaiCho(string server) => new(true, server);

    public static KetNoiMay ToiMayKhac(string diaChi, string matKhau) => new(false, diaChi,
        Convert.ToBase64String(ProtectedData.Protect(Encoding.UTF8.GetBytes(matKhau), null, DataProtectionScope.LocalMachine)));

    public string TaoChuoiKetNoi()
    {
        if (GiuDuLieu)
            return ChuoiKetNoi.TaiCho(DiaChi, TenCsdl);
        try
        {
            var matKhau = ProtectedData.Unprotect(
                Convert.FromBase64String(MatKhauMaHoa ?? string.Empty), null, DataProtectionScope.LocalMachine);
            return ChuoiKetNoi.QuaMang(DiaChi, TenCsdl, Encoding.UTF8.GetString(matKhau));
        }
        catch (Exception ex) when (ex is CryptographicException or FormatException)
        {
            throw new LoiCsdlException("Không đọc được mật khẩu kết nối đã lưu trên máy này. Hãy bấm Đổi kết nối và nhập lại.", ex);
        }
    }

    /// <summary>Null khi máy này chưa chọn.</summary>
    public static KetNoiMay? Doc()
    {
        if (!File.Exists(DuongDan))
            return null;
        try
        {
            return JsonSerializer.Deserialize<KetNoiMay>(File.ReadAllText(DuongDan)) is { DiaChi: not null } ketNoi
                ? ketNoi
                : throw new JsonException("Thiếu địa chỉ.");
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            throw new LoiCsdlException($"Không đọc được file {DuongDan}. Hãy bấm Đổi kết nối để chọn lại.", ex);
        }
    }

    public void Luu()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DuongDan)!);
            File.WriteAllText(DuongDan, JsonSerializer.Serialize(this));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new LoiCsdlException(
                $"Không lưu được lựa chọn vào {DuongDan}. Hãy mở Ordlist bằng tài khoản Windows đã cài đặt lần đầu.", ex);
        }
    }

    public static void Xoa()
    {
        if (File.Exists(DuongDan))
            File.Delete(DuongDan);
    }
}
