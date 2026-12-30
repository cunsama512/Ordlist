using System.Drawing.Drawing2D;
using Ordlist.Business;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Controls;

/// <summary>
/// Thẻ món hoặc combo: ảnh, tên, giá. Món hết hàng thì mờ và không bấm được.
/// Khi <see cref="ChinhConHet"/> bật thì dòng giá đổi thành công tắc Còn/Hết và món hết cũng bấm được.
/// </summary>
public sealed class TheMonControl : Control
{
    /// <summary>Tính ở mức phóng 100%. Trang chứa thẻ tự chia bề ngang.</summary>
    public const int RongItNhat = 178, Cao = 96;

    private bool _conHang = true;
    private bool _chinhConHet;
    private bool _dangTro;
    private Image? _anh;

    public string TenMon { get; private set; } = string.Empty;
    public decimal Gia { get; private set; }

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public bool ChinhConHet
    {
        get => _chinhConHet;
        set
        {
            if (value == _chinhConHet)
                return;
            _chinhConHet = value;
            CapNhat();
        }
    }

    public TheMonControl()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint
                 | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
        Cursor = Cursors.Hand;
        AccessibleRole = AccessibleRole.PushButton;
    }

    public void DatDuLieu(string ten, decimal gia, bool conHang)
    {
        if (ten == TenMon && gia == Gia && conHang == _conHang && AccessibleName is not null)
            return;
        (TenMon, Gia, _conHang) = (ten, gia, conHang);
        CapNhat();
    }

    private void CapNhat()
    {
        AccessibleName = _chinhConHet ? $"{TenMon}, đang {(_conHang ? "còn" : "hết")}, bấm để đổi"
            : $"{TenMon}, {TienTe.Tien(Gia)}{(_conHang ? "" : ", đã hết")}";
        Enabled = _conHang || _chinhConHet;
        Invalidate();
    }

    /// <summary>Thẻ không sở hữu ảnh, trang chứa thẻ tự giải phóng.</summary>
    public void DatAnh(Image? anh)
    {
        _anh = anh;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        var mau = GiaoDien.Mau;
        g.Clear(Parent?.BackColor ?? mau.Nen);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        int le = LogicalToDeviceUnits(9), caoGia = LogicalToDeviceUnits(22);
        var noiBat = Enabled && (_dangTro || Focused);
        using (var khung = NutBo.Khung(new RectangleF(1, 1, Width - 2.5F, Height - 2.5F), LogicalToDeviceUnits(13)))
        using (var nen = new SolidBrush(mau.NenThe))
        using (var but = new Pen(noiBat ? mau.ChuNhanManh : mau.Vien, LogicalToDeviceUnits(noiBat ? 2 : 1)))
        {
            g.FillPath(nen, khung);
            g.DrawPath(but, khung);
        }

        var canh = Height - 2 * le;
        var vungAnh = new Rectangle(le, le, canh, canh);
        using (var khungAnh = NutBo.Khung(vungAnh, LogicalToDeviceUnits(9)))
        {
            using var nenAnh = new SolidBrush(mau.Ranh);
            g.FillPath(nenAnh, khungAnh);
            if (_anh is not null)
            {
                var cu = g.Save();
                g.SetClip(khungAnh);
                VePhuKin(g, _anh, vungAnh);
                g.Restore(cu);
            }
            else
            {
                var co = LogicalToDeviceUnits(30);
                HinhVe.Ve(g, BieuTuong.ThucDon, new Rectangle(vungAnh.X + (canh - co) / 2, vungAnh.Y + (canh - co) / 2, co, co), mau.ChuPhu);
            }
            if (!_conHang)
            {
                using var phu = new SolidBrush(Color.FromArgb(150, mau.NenThe));
                g.FillPath(phu, khungAnh);
            }
        }

        using var fontTen = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        using var fontGia = new Font("Segoe UI", 10F, FontStyle.Bold);
        var trai = vungAnh.Right + le;
        TextRenderer.DrawText(g, TenMon, fontTen, Rectangle.FromLTRB(trai, le, Width - le / 2, Height - le - caoGia),
            _conHang ? mau.Chu : mau.ChuPhu,
            TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
        var chuDuoi = _chinhConHet ? _conHang ? "Còn" : "Hết" : _conHang ? TienTe.Tien(Gia) : "Đã hết";
        TextRenderer.DrawText(g, chuDuoi, fontGia,
            new Rectangle(trai, Height - le - caoGia, Width - trai - le / 2, caoGia), _conHang ? mau.ChuNhanManh : mau.Loi,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        if (_chinhConHet)
            VeCongTac(g, mau, new RectangleF(Width - le - LogicalToDeviceUnits(38), Height - le - caoGia + (caoGia - LogicalToDeviceUnits(20)) / 2F,
                LogicalToDeviceUnits(36), LogicalToDeviceUnits(20)));
    }

    private void VeCongTac(Graphics g, BangMau mau, RectangleF o)
    {
        using var khung = NutBo.Khung(o, o.Height / 2);
        using var nen = new SolidBrush(_conHang ? mau.NhanManh : mau.VienO);
        g.FillPath(nen, khung);
        var lui = LogicalToDeviceUnits(3);
        var canh = o.Height - 2 * lui;
        using var num = new SolidBrush(mau.ChuTrenNhanManh);
        g.FillEllipse(num, _conHang ? o.Right - lui - canh : o.Left + lui, o.Top + lui, canh, canh);
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _dangTro = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _dangTro = false; Invalidate(); }
    protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
    protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        Focus();
        base.OnMouseDown(e);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode is Keys.Enter or Keys.Space)
            OnClick(EventArgs.Empty);
    }

    protected override bool IsInputKey(Keys keyData) => keyData == Keys.Enter || base.IsInputKey(keyData);

    /// <summary>Phóng ảnh phủ kín khung, cắt phần thừa để không méo.</summary>
    private static void VePhuKin(Graphics g, Image anh, Rectangle khung)
    {
        var tiLe = Math.Max((float)khung.Width / anh.Width, (float)khung.Height / anh.Height);
        float rong = khung.Width / tiLe, cao = khung.Height / tiLe;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.DrawImage(anh, khung, (anh.Width - rong) / 2, (anh.Height - cao) / 2, rong, cao, GraphicsUnit.Pixel);
    }
}
