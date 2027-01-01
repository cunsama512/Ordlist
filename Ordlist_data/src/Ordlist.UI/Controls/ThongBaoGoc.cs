using Ordlist.UI.Theme;

namespace Ordlist.UI.Controls;

/// <summary>
/// Thông báo nhỏ ở góc dưới bên trái vùng nội dung, tránh các nút thu tiền ở bên phải. Không cướp con trỏ đang gõ,
/// không có hiệu ứng chuyển động để máy yếu không phải vẽ nhiều. Bấm vào thì tắt.
/// </summary>
public sealed class ThongBaoGoc : Control
{
    private const int Giay = 8, Rong = 350, SoDongToiDa = 4;
    private const TextFormatFlags KieuChu = TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;

    private readonly System.Windows.Forms.Timer _dongHo = new() { Interval = Giay * 1000 };
    private readonly Font _phongDam = new("Segoe UI", 10F, FontStyle.Bold);
    private readonly Control _vung;
    private readonly List<string> _dong = [];

    private ThongBaoGoc(Control vung)
    {
        _vung = vung;
        DoubleBuffered = true;
        SetStyle(ControlStyles.Selectable, false);
        Font = new Font("Segoe UI", 9.5F);
        Cursor = Cursors.Hand;
        TabStop = false;
        Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        AccessibleRole = AccessibleRole.Alert;
        _dongHo.Tick += (_, _) => Dispose();
        Click += (_, _) => Dispose();
        GiaoDien.DaDoi += Invalidate;
    }

    /// <summary>Đang có thông báo cùng tiêu đề thì thêm vào đó, để nhiều thay đổi liền nhau chỉ hiện một lần.</summary>
    /// <param name="vung">Thông báo nằm ở góc dưới bên trái của control này.</param>
    /// <param name="tuTat">False thì giữ tới khi người dùng bấm vào.</param>
    public static void Hien(Control vung, string tieuDe, IEnumerable<string> dong, bool tuTat = true)
    {
        if (vung.FindForm() is not { IsDisposed: false } cuaSo)
            return;
        var o = cuaSo.Controls.OfType<ThongBaoGoc>().FirstOrDefault();
        if (o is not null && o.Text != tieuDe)
        {
            o.Dispose();
            o = null;
        }
        if (o is null)
        {
            o = new ThongBaoGoc(vung) { Text = tieuDe };
            cuaSo.Controls.Add(o);
        }
        o._dong.AddRange(dong.Where(d => !o._dong.Contains(d)));
        o.Xep(cuaSo);
        o._dongHo.Stop();
        if (tuTat)
            o._dongHo.Start();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            GiaoDien.DaDoi -= Invalidate;
            _dongHo.Dispose();
            _phongDam.Dispose();
        }
        base.Dispose(disposing);
    }

    private int Px(int so) => LogicalToDeviceUnits(so);

    private string NoiDung
    {
        get
        {
            if (_dong.Count <= SoDongToiDa)
                return string.Join("\n", _dong);
            // Giữ những thay đổi mới nhất.
            return string.Join("\n", _dong.TakeLast(SoDongToiDa - 1).Append($"và {_dong.Count - SoDongToiDa + 1} thay đổi khác"));
        }
    }

    private void Xep(Form cuaSo)
    {
        var goc = cuaSo.RectangleToClient(_vung.RectangleToScreen(_vung.ClientRectangle));
        var rong = Math.Min(Px(Rong), goc.Width - Px(24));
        var rongChu = new Size(rong - Px(30), int.MaxValue);
        var cao = Px(26) + TextRenderer.MeasureText(Text, _phongDam, rongChu, KieuChu).Height
                  + TextRenderer.MeasureText(NoiDung, Font, rongChu, KieuChu).Height;
        SetBounds(goc.Left + Px(12), goc.Bottom - cao - Px(12), rong, cao);
        AccessibleName = $"{Text}. {NoiDung}";
        BringToFront();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var mau = GiaoDien.Mau;
        e.Graphics.Clear(mau.NenThe);
        using (var vien = new Pen(mau.VienO))
            e.Graphics.DrawRectangle(vien, 0, 0, Width - 1, Height - 1);
        using (var vach = new SolidBrush(mau.NhanManh))
            e.Graphics.FillRectangle(vach, 0, 0, Px(5), Height);
        var rongChu = Width - Px(30);
        var caoDau = TextRenderer.MeasureText(Text, _phongDam, new Size(rongChu, int.MaxValue), KieuChu).Height;
        TextRenderer.DrawText(e.Graphics, Text, _phongDam, new Rectangle(Px(17), Px(10), rongChu, caoDau), mau.ChuNhanManh, KieuChu);
        TextRenderer.DrawText(e.Graphics, NoiDung, Font, new Rectangle(Px(17), Px(14) + caoDau, rongChu, Height), mau.Chu, KieuChu);
    }
}
