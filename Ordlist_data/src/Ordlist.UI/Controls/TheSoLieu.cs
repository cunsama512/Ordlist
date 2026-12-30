using Ordlist.UI.Theme;

namespace Ordlist.UI.Controls;

/// <summary>Khung thẻ nền NenThe bo góc, dùng cho các ô ở trang chủ và trang ca làm.</summary>
public class KhungThe : Panel
{
    private const int BanKinh = 14;

    public KhungThe()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        Dock = DockStyle.Fill;
        Margin = new Padding(6);
        Padding = new Padding(16, 12, 16, 12);
    }

    public virtual void ApDungMau(BangMau mau)
    {
        BackColor = mau.NenThe;
        ForeColor = mau.Chu;
        Invalidate();
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent?.BackColor ?? GiaoDien.Mau.Nen);
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using var khung = NutBo.Khung(new RectangleF(0.5F, 0.5F, Width - 1.5F, Height - 1.5F), LogicalToDeviceUnits(BanKinh));
        using var nen = new SolidBrush(BackColor);
        using var but = new Pen(GiaoDien.Mau.Vien);
        g.FillPath(nen, khung);
        g.DrawPath(but, khung);
    }
}

/// <summary>
/// Ô số lớn: tên, giá trị và một hoặc hai dòng phụ. Tự vẽ chữ, để cả ba phần thẳng cùng một lề trái
/// và luôn cách nhau một khoảng dù phóng màn hình bao nhiêu phần trăm.
/// </summary>
public class TheSoLieu : KhungThe
{
    private const TextFormatFlags Kieu = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis;
    private const TextFormatFlags KieuDo = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;

    private readonly Font _phongTen = new("Segoe UI", 10F);
    private readonly Font _phongTenNho = new("Segoe UI", 8F);
    private readonly Font _phongPhu = new("Segoe UI", 9F);
    private readonly string _ten;
    private readonly BieuTuong _hinh;
    private string _giaTri = "…";
    private string _phu = string.Empty;

    public TheSoLieu(string ten, BieuTuong hinh)
    {
        (_ten, _hinh) = (ten, hinh);
        AccessibleName = ten;
        AccessibleRole = AccessibleRole.StaticText;
    }

    public void Dat(string giaTri, string phu)
    {
        (_giaTri, _phu) = (giaTri, phu);
        AccessibleName = $"{_ten}: {giaTri}. {phu}";
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var (g, mau) = (e.Graphics, GiaoDien.Mau);
        int trai = Padding.Left, rong = Width - Padding.Horizontal, y = Padding.Top;
        int canh = LogicalToDeviceUnits(18), cach = LogicalToDeviceUnits(8);

        // Ô hẹp thì bỏ hình trước, rồi mới thu nhỏ tên.
        var coTen = TextRenderer.MeasureText(g, _ten, _phongTen, Size.Empty, KieuDo);
        var coHinh = coTen.Width <= rong - canh - cach;
        if (coHinh)
            HinhVe.Ve(g, _hinh, new Rectangle(trai, y + (coTen.Height - canh) / 2, canh, canh), mau.ChuNhanManh);
        TextRenderer.DrawText(g, _ten, coHinh || coTen.Width <= rong ? _phongTen : _phongTenNho,
            coHinh ? new Rectangle(trai + canh + cach, y, rong - canh - cach, coTen.Height) : new Rectangle(trai, y, rong, coTen.Height),
            mau.ChuPhu, Kieu | TextFormatFlags.VerticalCenter);
        y += coTen.Height + LogicalToDeviceUnits(3);

        // Số tiền dài trong ô hẹp thì thu nhỏ chữ, không cắt mất chữ số.
        for (var co = 19F; ; co -= 1F)
        {
            using var phong = new Font("Segoe UI", co, FontStyle.Bold);
            var kichThuoc = TextRenderer.MeasureText(g, _giaTri, phong, Size.Empty, KieuDo);
            if (kichThuoc.Width > rong && co > 11F)
                continue;
            TextRenderer.DrawText(g, _giaTri, phong, new Rectangle(trai, y, rong, kichThuoc.Height), mau.Chu, Kieu);
            y += kichThuoc.Height + LogicalToDeviceUnits(4);
            break;
        }

        foreach (var dong in _phu.Split('\n'))
        {
            var cao = TextRenderer.MeasureText(g, dong, _phongPhu, new Size(rong, 0), KieuDo | TextFormatFlags.WordBreak).Height;
            TextRenderer.DrawText(g, dong, _phongPhu, new Rectangle(trai, y, rong, cao), mau.ChuPhu, Kieu | TextFormatFlags.WordBreak);
            y += cao + LogicalToDeviceUnits(1);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _phongTen.Dispose();
            _phongTenNho.Dispose();
            _phongPhu.Dispose();
        }
        base.Dispose(disposing);
    }
}
