using Ordlist.UI.Theme;

namespace Ordlist.UI.Controls;

/// <summary>Khung bo góc bọc quanh một ô chữ không viền, bấm vào đâu trong khung cũng vào được ô.</summary>
public sealed class KhungO : Panel
{
    private readonly TextBox _o;

    public KhungO(TextBox o)
    {
        _o = o;
        DoubleBuffered = true;
        ResizeRedraw = true;
        Cursor = Cursors.IBeam;
        o.BorderStyle = BorderStyle.None;
        Controls.Add(o);
        o.GotFocus += (_, _) => Invalidate();
        o.LostFocus += (_, _) => Invalidate();
        Click += (_, _) => o.Focus();
    }

    public void ApDungMau(BangMau mau)
    {
        BackColor = _o.BackColor = mau.OChu;
        _o.ForeColor = mau.Chu;
        Invalidate();
    }

    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);
        var le = LogicalToDeviceUnits(12);
        _o.SetBounds(le, (Height - _o.Height) / 2, Math.Max(0, Width - 2 * le + LogicalToDeviceUnits(6)), _o.Height);
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        var (g, mau) = (e.Graphics, GiaoDien.Mau);
        g.Clear(Parent?.BackColor ?? mau.NenThe);
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using var khung = NutBo.Khung(new RectangleF(0.75F, 0.75F, Width - 2, Height - 2), LogicalToDeviceUnits(11));
        using var nen = new SolidBrush(BackColor);
        using var but = new Pen(_o.Focused ? mau.ChuNhanManh : mau.VienO, LogicalToDeviceUnits(_o.Focused ? 2 : 1));
        g.FillPath(nen, khung);
        g.DrawPath(but, khung);
    }
}
