namespace Ordlist.UI.Forms.Sales;

/// <summary>Mất kết nối lúc đang lưu. Đơn vẫn nằm trên màn hình; "Thử lại" trả DialogResult.OK.</summary>
public sealed class frmThuLai : HopThoai
{
    private frmThuLai(string loi) : base("Ordlist - Chưa lưu được", "Thử lại", 420)
    {
        ThemNhan("Chưa lưu được đơn", 6).Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        ThemNhan(loi, 8).MaximumSize = new Size(420, 0);
        ThemNhan("Đơn đang lập vẫn còn nguyên trên màn hình.", 0).MaximumSize = new Size(420, 0);
        NutChinh.DialogResult = DialogResult.OK;
        ActiveControl = NutChinh;
    }

    public static bool Hoi(IWin32Window chuSoHuu, string loi)
    {
        using var form = new frmThuLai(loi);
        return form.ShowDialog(chuSoHuu) == DialogResult.OK;
    }
}
