using System.Drawing.Drawing2D;
using Ordlist.Core.Entities;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Controls;

/// <summary>Phần chung của hai biểu đồ: một dãy số, một màu, rê chuột vào thì hiện số chính xác.</summary>
public abstract class BieuDo : Control
{
    private readonly ToolTip _toolTip = new() { InitialDelay = 0, ReshowDelay = 0, AutoPopDelay = 20000 };
    private readonly string _donViSoLuong;
    private int _dangChi = -1;

    protected IReadOnlyList<MucDoanhThu> Muc { get; private set; } = [];
    protected int DangChi => _dangChi;

    protected BieuDo(string donViSoLuong)
    {
        _donViSoLuong = donViSoLuong;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                 | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        Dock = DockStyle.Fill;
        Font = new Font("Segoe UI", 9F);
    }

    public void Dat(IReadOnlyList<MucDoanhThu> muc)
    {
        Muc = muc;
        BoChi();
        Invalidate();
    }

    protected abstract int TimMuc(Point viTri);
    protected abstract void Ve(Graphics g, BangMau mau, decimal lonNhat);

    /// <summary>Đổi kích thước thiết kế ở 96 DPI sang DPI của màn hình.</summary>
    protected int Px(int giaTri) => LogicalToDeviceUnits(giaTri);

    /// <summary>Con số quyết định độ dài cột hoặc thanh.</summary>
    protected virtual decimal GiaTri(MucDoanhThu muc) => muc.Tien;

    protected string TienCua(MucDoanhThu muc) => DinhDang.Tien(muc.Tien);
    protected string SoLuongCua(MucDoanhThu muc) => $"{DinhDang.So(muc.SoLuong)} {_donViSoLuong}";
    protected virtual string DienGiai(MucDoanhThu muc) => $"{TienCua(muc)} ({SoLuongCua(muc)})";

    protected void Viet(Graphics g, string chu, Rectangle o, Color mau, TextFormatFlags canh) =>
        TextRenderer.DrawText(g, chu, Font, o, mau,
            canh | TextFormatFlags.NoPadding | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);

    protected override void OnPaint(PaintEventArgs e)
    {
        var mau = GiaoDien.Mau;
        e.Graphics.Clear(mau.NenThe);
        var lonNhat = Muc.Count == 0 ? 0 : Muc.Max(GiaTri);
        if (lonNhat <= 0)
        {
            Viet(e.Graphics, "Chưa có doanh thu trong khoảng này", ClientRectangle, mau.ChuPhu, TextFormatFlags.HorizontalCenter);
            return;
        }
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        Ve(e.Graphics, mau, lonNhat);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        var moi = Muc.Any(m => m.Tien > 0) ? TimMuc(e.Location) : -1;
        if (moi == _dangChi)
            return;
        BoChi();
        _dangChi = moi;
        if (moi >= 0)
            _toolTip.Show($"{Muc[moi].Ten}: {DienGiai(Muc[moi])}", this, e.X + Px(12), e.Y + Px(16));
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        BoChi();
        Invalidate();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _toolTip.Dispose();
        base.Dispose(disposing);
    }

    private void BoChi()
    {
        _dangChi = -1;
        _toolTip.Hide(this);
    }
}

/// <summary>Biểu đồ cột cho doanh thu theo giờ, ngày, thứ.</summary>
public class BieuDoCot(string donViSoLuong) : BieuDo(donViSoLuong)
{
    private Rectangle Khung => Rectangle.FromLTRB(Px(52), Px(24), Width - Px(4), Height - Px(26));

    protected override int TimMuc(Point viTri)
    {
        var khung = Khung;
        // Cả dải dọc là vùng bắt chuột, nên cột thấp vẫn chỉ vào được.
        return viTri.X < khung.Left || viTri.X >= khung.Right
            ? -1
            : Math.Min(Muc.Count - 1, (viTri.X - khung.Left) * Muc.Count / khung.Width);
    }

    protected override void Ve(Graphics g, BangMau mau, decimal lonNhat)
    {
        var khung = Khung;
        if (khung.Width <= 0 || khung.Height <= 0)
            return;
        var buoc = BuocTron(lonNhat);
        var dinh = Math.Ceiling(lonNhat / buoc) * buoc;

        using (var but = new Pen(mau.Vien))
        {
            for (var moc = 0m; moc <= dinh; moc += buoc)
            {
                var y = khung.Bottom - (int)(khung.Height * moc / dinh);
                g.DrawLine(but, khung.Left, y, khung.Right, y);
                Viet(g, RutGon(moc), new Rectangle(0, y - Px(9), khung.Left - Px(6), Px(18)), mau.ChuPhu, TextFormatFlags.Right);
            }
        }

        var rongO = (float)khung.Width / Muc.Count;
        var rongCot = Math.Max(Px(2), Math.Min(Px(28), rongO * 0.65f));
        var cachNhan = Math.Max(1, (int)Math.Ceiling(Px(44) / rongO));
        var caoNhat = Muc.Select((m, i) => (m.Tien, i)).MaxBy(c => c.Tien).i;
        for (var i = 0; i < Muc.Count; i++)
        {
            var giua = khung.Left + rongO * (i + 0.5f);
            if (Muc[i].Tien > 0)
            {
                var cao = Math.Max(Px(2), (float)(khung.Height * Muc[i].Tien / dinh));
                using var hinh = CotTronDau(new RectangleF(giua - rongCot / 2, khung.Bottom - cao, rongCot, cao), Px(4));
                using var to = new SolidBrush(i == DangChi ? NutBo.Pha(mau.BieuDo, mau.NenThe, 0.35f) : mau.BieuDo);
                g.FillPath(to, hinh);
                if (i == caoNhat)
                    Viet(g, RutGon(Muc[i].Tien), new Rectangle((int)giua - Px(40), (int)(khung.Bottom - cao) - Px(20), Px(80), Px(18)),
                        mau.Chu, TextFormatFlags.HorizontalCenter);
            }
            if (i % cachNhan == 0)
            {
                var rongNhan = (int)(rongO * cachNhan);
                Viet(g, Muc[i].Ten, new Rectangle((int)giua - rongNhan / 2, khung.Bottom + Px(5), rongNhan, Px(18)),
                    mau.ChuPhu, TextFormatFlags.HorizontalCenter);
            }
        }
    }

    /// <summary>Bước 1, 2 hoặc 5 nhân lũy thừa 10, để trục có khoảng 3 đến 5 vạch với số tròn.</summary>
    private static decimal BuocTron(decimal lonNhat)
    {
        var tho = lonNhat / 4;
        var mu = 1m;
        while (mu * 10 <= tho)
            mu *= 10;
        foreach (var heSo in new[] { 1, 2, 5 })
        {
            if (mu * heSo >= tho)
                return mu * heSo;
        }
        return mu * 10;
    }

    /// <summary>1500000 thành "1,5 tr", 45000 thành "45k".</summary>
    private static string RutGon(decimal tien) => tien switch
    {
        >= 1_000_000_000 => Gon(tien / 1_000_000_000) + " tỷ",
        >= 1_000_000 => Gon(tien / 1_000_000) + " tr",
        >= 1_000 => Gon(tien / 1_000) + "k",
        _ => Gon(tien)
    };

    private static string Gon(decimal so) =>
        Math.Round(so, 1).ToString("0.#", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');

    private static GraphicsPath CotTronDau(RectangleF o, float banKinh)
    {
        var d = Math.Min(Math.Min(banKinh * 2, o.Width), o.Height);
        var hinh = new GraphicsPath();
        hinh.AddArc(o.Left, o.Top, d, d, 180, 90);
        hinh.AddArc(o.Right - d, o.Top, d, d, 270, 90);
        hinh.AddLine(o.Right, o.Bottom, o.Left, o.Bottom);
        hinh.CloseFigure();
        return hinh;
    }
}

/// <summary>Biểu đồ thanh ngang: tên bên trái, số bên phải, thanh ở dưới. Dùng cho món, nhóm món, loại đơn.</summary>
/// <param name="theoSoLuong">True thì độ dài thanh theo số lượng, false thì theo tiền.</param>
public class BieuDoThanh(string donViSoLuong, int soMucToiDa, bool theoSoLuong = false) : BieuDo(donViSoLuong)
{
    protected override decimal GiaTri(MucDoanhThu muc) => theoSoLuong ? muc.SoLuong : muc.Tien;

    protected override string DienGiai(MucDoanhThu muc) =>
        theoSoLuong ? $"{SoLuongCua(muc)} ({TienCua(muc)})" : base.DienGiai(muc);

    private int CaoMuc => Math.Min(Px(48), Height / soMucToiDa);

    protected override int TimMuc(Point viTri)
    {
        var i = viTri.Y / Math.Max(1, CaoMuc);
        return i < Math.Min(Muc.Count, soMucToiDa) ? i : -1;
    }

    protected override void Ve(Graphics g, BangMau mau, decimal lonNhat)
    {
        var cao = CaoMuc;
        for (var i = 0; i < Math.Min(Muc.Count, soMucToiDa); i++)
        {
            var y = i * cao;
            // Không đủ chỗ cho cả tên lẫn số thì bỏ phần trong ngoặc; rê chuột vẫn xem được đủ.
            var so = DienGiai(Muc[i]);
            if (TextRenderer.MeasureText(g, Muc[i].Ten + so, Font).Width > Width - Px(12))
                so = theoSoLuong ? SoLuongCua(Muc[i]) : TienCua(Muc[i]);
            var rongSo = TextRenderer.MeasureText(g, so, Font).Width + Px(4);
            var oChu = new Rectangle(0, y, Width, cao - Px(10));
            Viet(g, Muc[i].Ten, new Rectangle(0, oChu.Y, Math.Max(0, Width - rongSo - Px(6)), oChu.Height), mau.Chu, TextFormatFlags.Left);
            Viet(g, so, new Rectangle(Width - rongSo, oChu.Y, rongSo, oChu.Height), i == DangChi ? mau.Chu : mau.ChuPhu, TextFormatFlags.Right);

            var thanh = new Rectangle(0, y + cao - Px(9), Width, Px(6));
            using (var ray = new SolidBrush(mau.Ranh))
            using (var hinhRay = NutBo.Khung(thanh, Px(3)))
                g.FillPath(ray, hinhRay);
            using var to = new SolidBrush(i == DangChi ? NutBo.Pha(mau.BieuDo, mau.NenThe, 0.35f) : mau.BieuDo);
            var dai = (float)(thanh.Width * GiaTri(Muc[i]) / lonNhat);
            if (dai < 1)
                continue;
            using var hinh = NutBo.Khung(new RectangleF(thanh.X, thanh.Y, Math.Max(thanh.Height, dai), thanh.Height), Px(3));
            g.FillPath(to, hinh);
        }
    }
}
