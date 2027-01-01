using System.Runtime.InteropServices;
using System.Text;

namespace Ordlist.UI.Forms.Main;

/// <summary>Đóng mọi hộp thoại đang mở trên một cửa sổ, dùng khi tài khoản bị khóa giữa lúc đang làm việc.</summary>
internal static class DongCuaSoCon
{
    private const int WmDong = 0x0010, WmLenh = 0x0111, MaHuy = 2, MaKhong = 7;
    private const int LanThuToiDa = 100;

    /// <summary>
    /// Thử lại tới khi đóng hết, vì có hộp thoại từ chối đóng khi đang ghi vào CSDL, và đóng hộp này có thể làm hộp khác hiện lên.
    /// Dừng sau khoảng 20 giây.
    /// </summary>
    public static async Task DongHetAsync(Form chinh)
    {
        for (var lan = 0; lan < LanThuToiDa && !chinh.IsDisposed; lan++)
        {
            var form = Application.OpenForms.Cast<Form>().Where(f => f != chinh && f.Visible).ToList();
            var hopThoai = HopThoaiWindows();
            if (form.Count == 0 && hopThoai.Count == 0)
                return;
            foreach (var h in hopThoai)
            {
                // Hủy, rồi Không: luôn là câu trả lời không làm gì thêm.
                PostMessage(h, WmLenh, MaHuy, 0);
                PostMessage(h, WmLenh, MaKhong, 0);
                PostMessage(h, WmDong, 0, 0);
            }
            if (hopThoai.Count == 0)
                foreach (var f in form.Where(f => !f.IsDisposed))
                {
                    f.DialogResult = DialogResult.Abort; // Màn hình khóa chỉ chịu đóng với kết quả này.
                    f.Close();
                }
            await Task.Delay(200);
        }
    }

    /// <summary>Hộp thoại do Windows vẽ (MessageBox, TaskDialog, chọn tệp) không nằm trong Application.OpenForms.</summary>
    private static List<nint> HopThoaiWindows()
    {
        var ketQua = new List<nint>();
        EnumThreadWindows(GetCurrentThreadId(), (h, _) =>
        {
            var lop = new StringBuilder(16);
            GetClassName(h, lop, lop.Capacity);
            if (lop.ToString() == "#32770" && IsWindowVisible(h))
                ketQua.Add(h);
            return true;
        }, 0);
        return ketQua;
    }

    private delegate bool NhanCuaSo(nint h, nint thamSo);

    [DllImport("user32.dll")]
    private static extern bool EnumThreadWindows(uint luong, NhanCuaSo nhan, nint thamSo);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetClassName(nint h, StringBuilder ten, int toiDa);

    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(nint h);

    [DllImport("user32.dll")]
    private static extern bool PostMessage(nint h, int thongDiep, nint w, nint l);

    [DllImport("kernel32.dll")]
    private static extern uint GetCurrentThreadId();
}
