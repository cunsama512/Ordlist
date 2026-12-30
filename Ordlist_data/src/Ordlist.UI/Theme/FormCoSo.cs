namespace Ordlist.UI.Theme;

/// <summary>
/// Form gốc của các màn hình. Kế thừa form này rồi ghi đè <see cref="ApDungMau"/>
/// là màn hình tự đổi màu khi người dùng chuyển sáng/tối.
/// </summary>
public class FormCoSo : Form
{
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode)
            return;
        Icon = HinhAnhApp.BieuTuongApp;
        VuaManHinh();
        GiaoDien.DaDoi += CapNhatMau;
        CapNhatMau();
    }

    /// <summary>Hộp thoại cao hơn màn hình (màn hình nhỏ, phóng 150%) thì cho cuộn, để luôn bấm được các nút ở dưới.</summary>
    private void VuaManHinh()
    {
        var vung = Screen.FromControl(this).WorkingArea;
        if (FormBorderStyle != FormBorderStyle.FixedDialog || Height <= vung.Height)
            return;
        var rong = Width + SystemInformation.VerticalScrollBarWidth;
        AutoSize = false;
        AutoScroll = true;
        Size = new Size(Math.Min(rong, vung.Width), vung.Height);
        Location = new Point(Math.Clamp(Left, vung.Left, vung.Right - Width), vung.Top);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            GiaoDien.DaDoi -= CapNhatMau;
        base.Dispose(disposing);
    }

    protected virtual void ApDungMau(BangMau mau)
    {
    }

    protected static void ToMauNutPhu(Button nut, BangMau mau) => ToMau.NutPhu(nut, mau);

    private void CapNhatMau()
    {
        BackColor = GiaoDien.Mau.Nen;
        ForeColor = GiaoDien.Mau.Chu;
        ApDungMau(GiaoDien.Mau);
    }
}
