namespace Ordlist.UI.Theme;

/// <summary>
/// Trang nằm trong cửa sổ chính, tự đổi màu theo sáng/tối như <see cref="FormCoSo"/>.
/// Trang mới thì kế thừa lớp này rồi khai báo trong frmMain.TaoDanhSachMuc.
/// </summary>
public class TrangCoSo : UserControl
{
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode)
            return;
        GiaoDien.DaDoi += CapNhatMau;
        CapNhatMau();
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

    private void CapNhatMau()
    {
        BackColor = GiaoDien.Mau.Nen;
        ForeColor = GiaoDien.Mau.Chu;
        ApDungMau(GiaoDien.Mau);
    }
}
