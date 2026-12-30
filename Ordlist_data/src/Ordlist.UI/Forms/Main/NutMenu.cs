using System.ComponentModel;
using System.Drawing.Drawing2D;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Main;

public enum KieuNutMenu { XepDoc, MotDong, ChiHinh }

/// <summary>Nút trên cột menu bên trái. Kích thước đều tính ở mức phóng 100%.</summary>
[DesignerCategory("")]
public sealed class NutMenu : Button
{
    public const int RongXepDoc = 92, RongMotDong = 134, RongChiHinh = 58, CaoXepDocItNhat = 50;

    private readonly BieuTuong _hinh;
    private readonly Font _phongDam;
    private KieuNutMenu _kieu;
    private bool _dangChon;
    private bool _dangTro;

    public string TenGon { get; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public KieuNutMenu Kieu { get => _kieu; set { _kieu = value; Invalidate(); } }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool DangChon { get => _dangChon; set { _dangChon = value; Invalidate(); } }

    public NutMenu(BieuTuong hinh, string tenGon)
    {
        (_hinh, TenGon) = (hinh, tenGon);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Font = new Font("Segoe UI", 9F);
        _phongDam = new Font(Font, FontStyle.Bold);
        Margin = Padding.Empty;
        UseVisualStyleBackColor = false;
        Cursor = Cursors.Hand;
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _dangTro = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _dangTro = false; Invalidate(); }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _phongDam.Dispose();
        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var (g, mau) = (e.Graphics, GiaoDien.Mau);
        g.Clear(mau.NenMenu);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        int le = Px(6), kho = Px(2);
        var o = new RectangleF(le, kho, Width - 2 * le, Height - 2 * kho);
        using (var khung = NutBo.Khung(o, Px(11)))
        {
            if (DangChon || _dangTro)
            {
                using var nen = new SolidBrush(DangChon ? mau.MenuDangChon : NutBo.Pha(mau.NenMenu, mau.MenuDangChon, 0.45F));
                g.FillPath(nen, khung);
            }
            if (Focused && ShowFocusCues)
            {
                using var but = new Pen(mau.ChuNhanManh, Px(1)) { DashStyle = DashStyle.Dot };
                g.DrawPath(but, khung);
            }
        }

        var phong = DangChon ? _phongDam : Font;
        const TextFormatFlags kieuChu = TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
        var canh = Px(21);
        switch (Kieu)
        {
            case KieuNutMenu.XepDoc:
                var caoChu = TextRenderer.MeasureText(g, TenGon, phong, Size.Empty, kieuChu).Height;
                var y = (Height - canh - caoChu - Px(3)) / 2;
                HinhVe.Ve(g, _hinh, new Rectangle((Width - canh) / 2, y, canh, canh), ForeColor);
                TextRenderer.DrawText(g, TenGon, phong, new Rectangle(le, y + canh + Px(3), Width - 2 * le, caoChu), ForeColor,
                    kieuChu | TextFormatFlags.HorizontalCenter);
                break;
            case KieuNutMenu.MotDong:
                HinhVe.Ve(g, _hinh, new Rectangle(Px(15), (Height - canh) / 2, canh, canh), ForeColor);
                TextRenderer.DrawText(g, TenGon, phong, Rectangle.FromLTRB(Px(45), 0, Width - le, Height), ForeColor,
                    kieuChu | TextFormatFlags.VerticalCenter);
                break;
            default:
                HinhVe.Ve(g, _hinh, new Rectangle((Width - canh) / 2, (Height - canh) / 2, canh, canh), ForeColor);
                break;
        }
    }

    private int Px(int giaTri) => LogicalToDeviceUnits(giaTri);
}
