using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;

namespace Ordlist.UI.Theme;

/// <summary>
/// Vẽ lại nút thường và nút chọn thành nút bo góc. <see cref="ToMau"/> tự gắn cho mọi nút nó tô, nên màn hình không phải gọi.
/// Màu vẫn lấy từ BackColor, ForeColor và FlatAppearance.BorderColor của chính nút đó.
/// </summary>
public static class NutBo
{
    private const int BanKinh = 9;

    private sealed class TinhTrang
    {
        public bool DangTro, DangNhan, VaoBangPhim, ChiHinh;
        public BieuTuong? Hinh;
    }

    private static readonly ConditionalWeakTable<ButtonBase, TinhTrang> DaGan = [];

    public static void Gan(ButtonBase nut) => Lay(nut);

    /// <param name="chiHinh">True thì chỉ hiện hình; chữ của nút vẫn còn cho trình đọc màn hình và nên có chú thích khi trỏ chuột.</param>
    public static void DatHinh(ButtonBase nut, BieuTuong hinh, bool chiHinh = false)
    {
        var tinhTrang = Lay(nut);
        (tinhTrang.Hinh, tinhTrang.ChiHinh) = (hinh, chiHinh);
        nut.Invalidate();
    }

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern short GetKeyState(int phim);

    /// <summary>Chỉ hiện vòng chấm khi người dùng đang đi giữa các nút bằng Tab hoặc phím mũi tên.</summary>
    private static bool DangBamPhimChuyen() =>
        new[] { Keys.Tab, Keys.Left, Keys.Up, Keys.Right, Keys.Down }.Any(phim => GetKeyState((int)phim) < 0);

    private static TinhTrang Lay(ButtonBase nut)
    {
        if (DaGan.TryGetValue(nut, out var tinhTrang))
            return tinhTrang;
        tinhTrang = new TinhTrang();
        DaGan.Add(nut, tinhTrang);
        nut.Paint += Ve;
        nut.MouseEnter += (_, _) => Doi(() => tinhTrang.DangTro = true);
        nut.MouseLeave += (_, _) => Doi(() => tinhTrang.DangTro = tinhTrang.DangNhan = false);
        nut.MouseDown += (_, _) => Doi(() => tinhTrang.DangNhan = true);
        nut.MouseUp += (_, _) => Doi(() => tinhTrang.DangNhan = false);
        nut.GotFocus += (_, _) => Doi(() => tinhTrang.VaoBangPhim = DangBamPhimChuyen());
        nut.LostFocus += (_, _) => Doi(() => tinhTrang.VaoBangPhim = false);
        return tinhTrang;

        void Doi(Action doi)
        {
            doi();
            nut.Invalidate();
        }
    }

    private static void Ve(object? nguon, PaintEventArgs e)
    {
        var nut = (ButtonBase)nguon!;
        var tinhTrang = Lay(nut);
        var mau = GiaoDien.Mau;
        var g = e.Graphics;
        g.Clear(nut.Parent?.BackColor ?? mau.Nen);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;

        var laChinh = nut.BackColor.ToArgb() == mau.NhanManh.ToArgb();
        var nen = !nut.Enabled ? mau.NenKhoa
            : tinhTrang.DangNhan ? Pha(nut.BackColor, laChinh ? Color.Black : mau.NhanManh, 0.18F)
            : tinhTrang.DangTro ? Pha(nut.BackColor, laChinh ? Color.Black : mau.NhanManh, 0.09F)
            : nut.BackColor;
        var chu = nut.Enabled ? nut.ForeColor : mau.ChuKhoa;

        var o = new RectangleF(0.5F, 0.5F, nut.Width - 1, nut.Height - 1);
        o.Inflate(-(nut.LogicalToDeviceUnits(1) - 1) / 2F - 0.5F, -(nut.LogicalToDeviceUnits(1) - 1) / 2F - 0.5F); // Viền dày không bị cắt ở mép.
        var banKinh = nut.LogicalToDeviceUnits(BanKinh);
        using (var hinh = Khung(o, banKinh))
        {
            using var to = new SolidBrush(nen);
            g.FillPath(to, hinh);
            if (nut.FlatAppearance.BorderSize > 0 && !laChinh)
            {
                using var but = new Pen(nut.Enabled ? nut.FlatAppearance.BorderColor : mau.Vien, nut.LogicalToDeviceUnits(1));
                g.DrawPath(but, hinh);
            }
        }
        if (nut.Focused && tinhTrang.VaoBangPhim)
        {
            var lui = nut.LogicalToDeviceUnits(3);
            using var vong = Khung(RectangleF.Inflate(o, -lui, -lui), banKinh - lui);
            using var but = new Pen(chu, nut.LogicalToDeviceUnits(1)) { DashStyle = DashStyle.Dot };
            g.DrawPath(but, vong);
        }
        g.PixelOffsetMode = PixelOffsetMode.Default;
        VeNoiDung(g, nut, tinhTrang, chu);
    }

    private static void VeNoiDung(Graphics g, ButtonBase nut, TinhTrang tinhTrang, Color mauChu)
    {
        var le = nut.LogicalToDeviceUnits(6);
        var vung = Rectangle.Inflate(nut.ClientRectangle, -le, 0);
        if (tinhTrang.Hinh is { } hinh)
        {
            var canh = nut.LogicalToDeviceUnits(tinhTrang.ChiHinh ? 20 : 18);
            var y = (nut.Height - canh) / 2;
            if (tinhTrang.ChiHinh)
            {
                HinhVe.Ve(g, hinh, new Rectangle((nut.Width - canh) / 2, y, canh, canh), mauChu);
                return;
            }
            var cach = nut.LogicalToDeviceUnits(7);
            var rongChu = TextRenderer.MeasureText(g, nut.Text, nut.Font, Size.Empty, TextFormatFlags.NoPadding).Width;
            var x = nut.TextAlign == ContentAlignment.MiddleLeft ? 2 * le : Math.Max(le, (nut.Width - canh - cach - rongChu) / 2);
            HinhVe.Ve(g, hinh, new Rectangle(x, y, canh, canh), mauChu);
            vung = Rectangle.FromLTRB(x + canh + cach, 0, nut.Width - le / 2, nut.Height);
            TextRenderer.DrawText(g, nut.Text, nut.Font, vung, mauChu, KieuChu(nut) | TextFormatFlags.Left | TextFormatFlags.VerticalCenter
                | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
            return;
        }

        var canhNgang = nut.TextAlign switch
        {
            ContentAlignment.MiddleLeft or ContentAlignment.TopLeft or ContentAlignment.BottomLeft => TextFormatFlags.Left,
            ContentAlignment.MiddleRight or ContentAlignment.TopRight or ContentAlignment.BottomRight => TextFormatFlags.Right,
            _ => TextFormatFlags.HorizontalCenter
        };
        if (canhNgang != TextFormatFlags.HorizontalCenter)
            vung.Inflate(-le, 0);
        var kieu = KieuChu(nut) | canhNgang;
        if (TextRenderer.MeasureText(g, nut.Text, nut.Font, Size.Empty, kieu).Width <= vung.Width)
        {
            TextRenderer.DrawText(g, nut.Text, nut.Font, vung, mauChu, kieu | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            return;
        }
        // Chữ dài hơn nút thì xuống dòng. GDI không tự canh giữa theo chiều dọc khi có nhiều dòng.
        var cao = Math.Min(nut.Height, TextRenderer.MeasureText(g, nut.Text, nut.Font, vung.Size, kieu | TextFormatFlags.WordBreak).Height);
        TextRenderer.DrawText(g, nut.Text, nut.Font, new Rectangle(vung.X, (nut.Height - cao) / 2, vung.Width, cao), mauChu,
            kieu | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);
    }

    private static TextFormatFlags KieuChu(ButtonBase nut) =>
        TextFormatFlags.NoPadding | (nut.UseMnemonic ? TextFormatFlags.HidePrefix : TextFormatFlags.NoPrefix);

    public static Color Pha(Color nen, Color them, float phan) => Color.FromArgb(
        (int)(nen.R + (them.R - nen.R) * phan),
        (int)(nen.G + (them.G - nen.G) * phan),
        (int)(nen.B + (them.B - nen.B) * phan));

    /// <summary>Hình chữ nhật bo bốn góc.</summary>
    public static GraphicsPath Khung(RectangleF o, float banKinh)
    {
        var d = Math.Max(1, Math.Min(banKinh * 2, Math.Min(o.Width, o.Height)));
        var hinh = new GraphicsPath();
        hinh.AddArc(o.Left, o.Top, d, d, 180, 90);
        hinh.AddArc(o.Right - d, o.Top, d, d, 270, 90);
        hinh.AddArc(o.Right - d, o.Bottom - d, d, d, 0, 90);
        hinh.AddArc(o.Left, o.Bottom - d, d, d, 90, 90);
        hinh.CloseFigure();
        return hinh;
    }
}
