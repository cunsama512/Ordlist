using System.Text.Json;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.Data;

namespace Ordlist.UI.Settings;

/// <summary>Nội dung appsettings.json. Bản nhà hàng không dùng ChuoiKetNoi ở đây mà dùng <see cref="KetNoiMay"/>.</summary>
public sealed record CauHinhUngDung(BanCaiDat Ban, string ChuoiKetNoi)
{
    /// <summary>
    /// Thiếu file hoặc thiếu BanCaiDat thì coi là bản nhà hàng, để không bao giờ tự tạo
    /// tài khoản mẫu có mật khẩu ai cũng biết trên máy của khách.
    /// </summary>
    public static CauHinhUngDung Doc()
    {
        var duongDan = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(duongDan))
            return new(BanCaiDat.NhaHang, DbHelper.ChuoiKetNoiMacDinh);

        try
        {
            using var json = JsonDocument.Parse(File.ReadAllText(duongDan));
            var goc = json.RootElement;
            var ban = goc.TryGetProperty("BanCaiDat", out var giaTri)
                ? Enum.Parse<BanCaiDat>(giaTri.GetString() ?? string.Empty, ignoreCase: true)
                : BanCaiDat.NhaHang;
            var chuoi = goc.TryGetProperty("ConnectionStrings", out var nhom) && nhom.TryGetProperty("Ordlist", out var ketNoi)
                ? ketNoi.GetString()
                : null;
            chuoi ??= DbHelper.ChuoiKetNoiMacDinh;
            return new(ban, ban == BanCaiDat.Demo ? SqlServerTrenMay.TimChoDemo(chuoi) : chuoi);
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException or InvalidOperationException or IOException)
        {
            throw new LoiCsdlException(
                "File appsettings.json bị sai nên Ordlist chưa mở được. BanCaiDat phải là Demo hoặc NhaHang, " +
                $"và dấu \\ trong tên Server phải viết hai lần, ví dụ .\\\\SQLEXPRESS.\nChi tiết: {ex.Message}", ex);
        }
    }
}
