using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Controls;

/// <summary>
/// Nút hình con mắt nằm trong ô mật khẩu, bấm để hiện hoặc ẩn. Dùng: <c>NutHienMatKhau.Gan(txtMatKhau)</c>.
/// Ban đầu luôn ẩn, và tự ẩn lại mỗi khi ô bị xóa trống (đăng nhập xong hoặc nhập sai).
/// </summary>
public sealed class NutHienMatKhau : Control
{
    private const int EmSetPasswordChar = 0x00CC;
    private const int EmGetPasswordChar = 0x00D2;
    private const int EmSetMargins = 0x00D3;
    private const int GwlStyle = -16;
    private const int WsClipChildren = 0x02000000;
    private const int LePhai = 2;
    private const int Vien = 2;

    private readonly TextBox _o;
    private readonly ToolTip _toolTip = new();
    private IntPtr _kyTuChe;
    private bool _dangHien;

    private NutHienMatKhau(TextBox o)
    {
        _o = o;
        // Không nhận con trỏ, để bấm xong gõ tiếp được ngay trong ô mật khẩu.
        SetStyle(ControlStyles.Selectable, false);
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                 | ControlStyles.ResizeRedraw, true);
        TabStop = false;
        Cursor = Cursors.Hand;
        AccessibleRole = AccessibleRole.PushButton;

        o.HandleCreated += (_, _) => GanVaoO();
        o.SizeChanged += (_, _) => XepCho();
        o.TextChanged += (_, _) =>
        {
            if (o.TextLength == 0)
                DatHien(false);
        };
        GhiTen();
        if (o.IsHandleCreated)
            GanVaoO();
        else
            XepCho();
    }

    public static void Gan(TextBox o)
    {
        o.UseSystemPasswordChar = true;
        o.Controls.Add(new NutHienMatKhau(o));
    }

    protected override void OnClick(EventArgs e)
    {
        base.OnClick(e);
        DatHien(!_dangHien);
        _o.Focus();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(_o.BackColor);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var donVi = Height / 24F;
        g.TranslateTransform(Width / 2F, Height / 2F);
        g.ScaleTransform(donVi, donVi);

        using var but = new Pen(GiaoDien.Mau.ChuPhu, 1.5F) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        using var mat = new GraphicsPath();
        mat.AddBezier(-9, 0, -5, -7, 5, -7, 9, 0);
        mat.AddBezier(9, 0, 5, 7, -5, 7, -9, 0);
        g.DrawPath(but, mat);
        g.DrawEllipse(but, -2.5F, -2.5F, 5, 5);
        if (_dangHien)
            g.DrawLine(but, -7, 7, 7, -7);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _toolTip.Dispose();
        base.Dispose(disposing);
    }

    private void DatHien(bool hien)
    {
        if (hien == _dangHien)
            return;
        _dangHien = hien;
        ApDungKieuHien();
        GhiTen();
        Invalidate();
    }

    /// <summary>Chạy mỗi khi Windows tạo ô chữ, kể cả khi ô bị tạo lại.</summary>
    private void GanVaoO()
    {
        // Ô chữ của Windows vẽ đè lên mọi thứ nằm trong nó, trừ khi có kiểu này.
        _ = SetWindowLong(_o.Handle, GwlStyle, GetWindowLong(_o.Handle, GwlStyle) | WsClipChildren);
        _kyTuChe = SendMessage(_o.Handle, EmGetPasswordChar, IntPtr.Zero, IntPtr.Zero);
        if (_kyTuChe == IntPtr.Zero)
            _kyTuChe = '●'; // Không để lúc bấm ẩn lại mà chữ vẫn hiện.
        if (_dangHien)
            ApDungKieuHien();
        XepCho();
        Invalidate();
    }

    /// <summary>
    /// Đổi ký tự che ngay trên ô đang có. Không đổi UseSystemPasswordChar, vì việc đó hủy ô chữ rồi tạo lại,
    /// kéo theo con mắt bên trong, và lúc đó con mắt có thể hiện thành ô đen.
    /// </summary>
    private void ApDungKieuHien()
    {
        if (!_o.IsHandleCreated)
            return;
        SendMessage(_o.Handle, EmSetPasswordChar, _dangHien ? IntPtr.Zero : _kyTuChe, IntPtr.Zero);
        _o.Invalidate();
    }

    private void GhiTen()
    {
        AccessibleName = _dangHien ? "Ẩn mật khẩu" : "Hiện mật khẩu";
        _toolTip.SetToolTip(this, AccessibleName);
    }

    /// <summary>Nằm sát bên phải nhưng lùi vào để không che viền của ô, và chừa lề để chữ dài không chạy xuống dưới con mắt.</summary>
    private void XepCho()
    {
        var cao = Math.Max(0, _o.ClientSize.Height - 2 * Vien);
        var rong = cao * 5 / 4;
        SetBounds(_o.ClientSize.Width - rong - Vien, Vien, rong, cao);
        if (_o.IsHandleCreated)
            SendMessage(_o.Handle, EmSetMargins, LePhai, (rong + Vien) << 16);
    }

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll", EntryPoint = "GetWindowLongW")]
    private static extern int GetWindowLong(IntPtr hWnd, int viTri);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongW")]
    private static extern int SetWindowLong(IntPtr hWnd, int viTri, int giaTri);
}
