using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Printing;
using Ordlist.Business.Printing;
using Ordlist.Business.Services;
using Ordlist.Core.BanHang;
using Ordlist.Core.Enums;
using Ordlist.UI.Forms.Sales;
using Ordlist.UI.Settings;

namespace Ordlist.UI.Printing;

/// <summary>Hai cách đưa hóa đơn cho khách: in thẳng ra máy in nhiệt, hoặc xuất file Word.</summary>
public sealed class XuatPhieu(DonHangService service, VaiTro vaiTro)
{
    private static readonly string ThuMuc = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Ordlist", "HoaDon");

    /// <summary>Hỏi ngay sau khi thanh toán.</summary>
    public async Task HoiSauThanhToanAsync(IWin32Window cha, DonHang don)
    {
        CachXuat chon;
        using (var form = new frmXuatPhieu(don))
        {
            form.ShowDialog(cha);
            chon = form.Chon;
        }
        if (chon == CachXuat.In)
            await InAsync(cha, don);
        else if (chon == CachXuat.Word)
            await XuatWordAsync(cha, don);
    }

    public async Task XuatWordAsync(IWin32Window cha, DonHang don)
    {
        var lucIn = DateTime.Now;
        var file = Path.Combine(ThuMuc, $"HoaDon_{don.SoDon}_{lucIn:yyyyMMdd_HHmmss}.docx");
        try
        {
            await Task.Run(() =>
            {
                var mau = service.LayMauPhieu();
                PhieuDatMonExporter.Xuat(NoiDungPhieu.Tao(don, mau.Quan, lucIn), mau.Logo, mau.Mau ?? DocMauCoSan(), file);
            });
        }
        catch (Exception ex) when (HopThoai.LaLoiDaBiet(ex))
        {
            HopThoai.BaoLoi(cha, ex.Message);
            return;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            HopThoai.BaoLoi(cha, $"Không ghi được file vào {ThuMuc}.\n{ex.Message}");
            return;
        }
        catch (Exception ex) when (ex is DocumentFormat.OpenXml.Packaging.OpenXmlPackageException or FormatException
                                       or InvalidDataException or NullReferenceException)
        {
            HopThoai.BaoLoi(cha, "File mẫu hóa đơn của quán bị hỏng hoặc không phải file Word .docx. Chủ quán hãy tải lại mẫu trong mục Cài đặt.");
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo(file) { UseShellExecute = true });
        }
        catch (Win32Exception)
        {
            MessageBox.Show(cha, $"Đã xuất hóa đơn nhưng máy này chưa có ứng dụng mở file Word.\n\n{file}", "Ordlist",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    public async Task InAsync(IWin32Window cha, DonHang don)
    {
        if (LayMayIn(cha) is not { } mayIn)
            return;
        try
        {
            await Task.Run(() =>
            {
                var mau = service.LayMauPhieu();
                PhieuNhiet.In(mayIn, $"Hoa don {don.SoDon}", doChu => new HoaDonNhiet(NoiDungPhieu.Tao(don, mau.Quan, DateTime.Now), mau.Logo, doChu));
            });
        }
        catch (Exception ex) when (HopThoai.LaLoiDaBiet(ex))
        {
            HopThoai.BaoLoi(cha, ex.Message);
        }
        catch (Exception ex) when (ex is InvalidPrinterException or Win32Exception)
        {
            HopThoai.BaoLoi(cha, $"Không in được ra \"{mayIn}\". Hãy kiểm tra máy in đang bật và còn giấy, rồi in lại từ mục Đơn hàng.");
        }
    }

    /// <summary>Trả về máy in hóa đơn đã chọn, null nếu người dùng bỏ qua.</summary>
    public static string? ChonMayIn(IWin32Window cha, VaiTro vaiTro)
    {
        using var form = new frmMayIn(vaiTro);
        return form.ShowDialog(cha) == DialogResult.OK ? CaiDatNguoiDung.HienTai.MayInHoaDon : null;
    }

    /// <summary>Máy in đã nhớ; chưa chọn hoặc đã gỡ khỏi máy thì hỏi.</summary>
    private string? LayMayIn(IWin32Window cha) =>
        PhieuNhiet.BanDemo ? "Demo" :
        CaiDatNguoiDung.HienTai.MayInHoaDon is { } ten && new PrinterSettings { PrinterName = ten }.IsValid ? ten : ChonMayIn(cha, vaiTro);

    private static byte[] DocMauCoSan()
    {
        using var nguon = typeof(XuatPhieu).Assembly.GetManifestResourceStream("PhieuDatMon_Mau.docx")!;
        using var boNho = new MemoryStream();
        nguon.CopyTo(boNho);
        return boNho.ToArray();
    }
}
