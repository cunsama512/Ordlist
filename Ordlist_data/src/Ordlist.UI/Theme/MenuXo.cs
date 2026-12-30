namespace Ordlist.UI.Theme;

public sealed record MucXo(string Chu, BieuTuong Hinh, Action ThaoTac, string? Phim = null);

/// <summary>
/// Menu xổ dưới một nút, cùng kiểu với các nút: mục cao dễ bấm bằng tay, có hình, theo màu sáng/tối.
/// Bấm ra ngoài, bấm Esc hoặc màn hình khóa hiện lên thì tự đóng.
/// </summary>
public sealed class MenuXo : Form
{
    private const int CaoMuc = 44, Le = 6;
    private static (Control? Nut, long Luc) _vuaDong;

    private MenuXo(Control nut, IReadOnlyList<MucXo> cacMuc, int rongItNhat)
    {
        AutoScaleMode = AutoScaleMode.None; // Kích thước bên dưới đã tính theo mức phóng màn hình của nút.
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        KeyPreview = true;
        var mau = GiaoDien.Mau;
        BackColor = mau.NenThe;

        var (le, cao) = (nut.LogicalToDeviceUnits(Le), nut.LogicalToDeviceUnits(CaoMuc));
        var rong = Math.Max(nut.Width, nut.LogicalToDeviceUnits(rongItNhat));
        ClientSize = new Size(rong, 2 * le + cacMuc.Count * cao);
        for (var i = 0; i < cacMuc.Count; i++)
        {
            var muc = cacMuc[i];
            var o = new Button
            {
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F), Text = muc.Chu, UseMnemonic = false,
                TextAlign = ContentAlignment.MiddleLeft, Bounds = new Rectangle(le, le + i * cao, rong - 2 * le, cao)
            };
            ToMau.NutChim(o, mau.NenThe, mau);
            o.ForeColor = mau.Chu;
            NutBo.DatHinh(o, muc.Hinh);
            if (muc.Phim is not null)
                o.Paint += (_, e) => TextRenderer.DrawText(e.Graphics, muc.Phim, o.Font,
                    new Rectangle(0, 0, o.Width - 2 * le, o.Height), GiaoDien.Mau.ChuPhu,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            o.Click += (_, _) =>
            {
                var chu = Owner;
                Close();
                chu?.BeginInvoke(muc.ThaoTac); // Chạy sau khi menu đã đóng hẳn, vì thao tác có thể mở hộp thoại.
            };
            Controls.Add(o);
        }

        var goc = nut.PointToScreen(new Point(nut.Width - rong, nut.Height + nut.LogicalToDeviceUnits(4)));
        var vung = Screen.FromControl(nut).Bounds;
        Location = new Point(Math.Max(vung.Left, Math.Min(goc.X, vung.Right - Width)), Math.Min(goc.Y, vung.Bottom - Height));
        Deactivate += (_, _) => Close();
        FormClosed += (_, _) =>
        {
            _vuaDong = (nut, Environment.TickCount64);
            Dispose();
        };
    }

    public static void Mo(Control nut, IReadOnlyList<MucXo> cacMuc, int rongItNhat)
    {
        // Bấm lại vào nút lúc menu đang mở: menu vừa tự đóng vì mất chọn, đừng mở lại ngay.
        if (_vuaDong.Nut == nut && Environment.TickCount64 - _vuaDong.Luc < 250)
            return;
        new MenuXo(nut, cacMuc, rongItNhat).Show(nut.FindForm());
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode == Keys.Escape)
            Close();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var but = new Pen(GiaoDien.Mau.VienO);
        e.Graphics.DrawRectangle(but, 0, 0, Width - 1, Height - 1);
    }
}
