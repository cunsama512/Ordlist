using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Main;

/// <summary>Nửa bên trái của màn hình đăng nhập: tên quán, slogan và hình món ăn. Chưa có slogan thì ẩn dòng đó.</summary>
public sealed class KhungGioiThieu : Panel
{
    private const TextFormatFlags Kieu = TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis;

    private readonly Image _hinhMon = Image.FromStream(
        typeof(KhungGioiThieu).Assembly.GetManifestResourceStream("dang-nhap-mon-an.png")!);
    private readonly Font _phongSlogan = new("Segoe UI", 12.5F);
    private string _tenQuan = "Ordlist";
    private string _slogan = string.Empty;

    public KhungGioiThieu()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    public void Dat(string tenQuan, string slogan)
    {
        (_tenQuan, _slogan) = (tenQuan, slogan);
        AccessibleName = $"{tenQuan}. {slogan}";
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var (g, mau) = (e.Graphics, GiaoDien.Mau);
        int le = Px(36), rong = Width - 2 * le, y = Math.Clamp(Height / 11, Px(20), Px(56));

        // Tên quán dài thì thu nhỏ dần, tối đa ba dòng.
        for (var co = 28F; ; co -= 2F)
        {
            using var phong = new Font("Segoe UI", co, FontStyle.Bold);
            var kichThuoc = TextRenderer.MeasureText(g, _tenQuan, phong, new Size(rong, 0), Kieu);
            var toiDa = phong.Height * (co > 18F ? 2 : 3);
            if ((kichThuoc.Height > toiDa + phong.Height / 2 || kichThuoc.Width > rong) && co > 14F)
                continue;
            var cao = Math.Min(kichThuoc.Height, toiDa);
            TextRenderer.DrawText(g, _tenQuan, phong, new Rectangle(le, y, rong, cao), mau.Chu, Kieu);
            y += cao;
            break;
        }

        if (_slogan.Length > 0)
        {
            y += Px(10);
            var cao = Math.Min(_phongSlogan.Height * 3, TextRenderer.MeasureText(g, _slogan, _phongSlogan, new Size(rong, 0), Kieu).Height);
            TextRenderer.DrawText(g, _slogan, _phongSlogan, new Rectangle(le, y, rong, cao), mau.ChuMenu, Kieu);
            y += cao;
        }

        // Hình phủ hết bề ngang ở đáy; cửa sổ thấp thì hình tụt xuống chứ không đè lên chữ.
        var caoHinh = Width * _hinhMon.Height / _hinhMon.Width;
        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
        g.DrawImage(_hinhMon, new Rectangle(0, Math.Max(Height - caoHinh, y + Px(18)), Width, caoHinh));
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _hinhMon.Dispose();
            _phongSlogan.Dispose();
        }
        base.Dispose(disposing);
    }

    private int Px(int giaTri) => LogicalToDeviceUnits(giaTri);
}
