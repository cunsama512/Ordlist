using Microsoft.Win32;
using Ordlist.Business.KichHoat;
using Ordlist.Core.Exceptions;

namespace Ordlist.UI.Settings;

/// <summary>Mã của máy này, dùng khi kích hoạt. Lấy từ định danh Windows tạo lúc cài, nên cài lại Windows thì mã đổi.</summary>
public static class MaMay
{
    public static string Lay()
    {
        using var goc = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
        using var muc = goc.OpenSubKey(@"SOFTWARE\Microsoft\Cryptography");
        return muc?.GetValue("MachineGuid") is string { Length: > 0 } dinhDanh
            ? MaKichHoat.TaoMaMay(dinhDanh)
            : throw new LoiCsdlException("Không đọc được định danh Windows của máy này nên chưa kiểm tra được mã kích hoạt. " +
                                         "Hãy khởi động lại máy rồi mở lại Ordlist.");
    }
}
