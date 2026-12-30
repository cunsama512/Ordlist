using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Ordlist.UI.Theme;

/// <summary>Tô lại viền của ô chữ kiểu FixedSingle theo bảng màu; Windows luôn vẽ viền này bằng màu đen. ToMau.ONhap tự gắn.</summary>
internal sealed class VienONhap : NativeWindow
{
    private const int WmNcPaint = 0x0085;
    private const int WmPaint = 0x000F;

    private static readonly ConditionalWeakTable<TextBoxBase, VienONhap> DaGan = [];
    private readonly TextBoxBase _o;

    private VienONhap(TextBoxBase o)
    {
        _o = o;
        o.HandleCreated += (_, _) => AssignHandle(o.Handle);
        o.HandleDestroyed += (_, _) => ReleaseHandle();
        o.GotFocus += (_, _) => VeVien();
        o.LostFocus += (_, _) => VeVien();
        if (o.IsHandleCreated)
            AssignHandle(o.Handle);
    }

    public static void Gan(TextBoxBase o)
    {
        if (o.BorderStyle != BorderStyle.FixedSingle)
            return;
        if (DaGan.TryGetValue(o, out var vien))
            vien.VeVien();
        else
            DaGan.Add(o, new VienONhap(o));
    }

    protected override void WndProc(ref Message m)
    {
        base.WndProc(ref m);
        if (m.Msg is WmNcPaint or WmPaint)
            VeVien();
    }

    private void VeVien()
    {
        if (Handle == IntPtr.Zero)
            return;
        var dc = GetWindowDC(Handle);
        if (dc == IntPtr.Zero)
            return;
        using (var g = Graphics.FromHdc(dc))
        using (var but = new Pen(_o.Focused ? GiaoDien.Mau.ChuNhanManh : GiaoDien.Mau.VienO))
            g.DrawRectangle(but, 0, 0, _o.Width - 1, _o.Height - 1);
        _ = ReleaseDC(Handle, dc);
    }

    [DllImport("user32.dll")]
    private static extern IntPtr GetWindowDC(IntPtr cuaSo);

    [DllImport("user32.dll")]
    private static extern int ReleaseDC(IntPtr cuaSo, IntPtr dc);
}
