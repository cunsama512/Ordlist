using Ordlist.UI.Forms.Setup;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Main;

/// <summary>Hiện mã khôi phục một lần duy nhất. Phải đánh dấu đã ghi ra giấy mới đóng được.</summary>
public class frmMaKhoiPhuc : FormThietLap
{
    private readonly TextBox _txtMa = new() { ReadOnly = true, TextAlign = HorizontalAlignment.Center, TabStop = false };
    private readonly CheckBox _chkDaGhi = new() { Text = "Tôi đã ghi mã này ra giấy" };

    public frmMaKhoiPhuc(string ma) : base("Ordlist - Mã khôi phục", 330)
    {
        DatChu("Hãy ghi mã này ra giấy và cất ở nơi an toàn", Le, 20, RongNoiDung, 28, dam: true);
        DatChu("Khi quên mật khẩu, Chủ quán bấm \"Quên mật khẩu\" ở màn hình đăng nhập và nhập mã này để đặt mật khẩu mới. Ai có mã này đều đổi được mật khẩu của bạn.",
            Le, 52, RongNoiDung, 62, phu: true);
        _txtMa.SetBounds(Le, 122, RongNoiDung, 48);
        _txtMa.BorderStyle = BorderStyle.FixedSingle;
        _txtMa.Font = new Font("Consolas", 22F, FontStyle.Bold);
        _txtMa.Text = ma;
        DatChu("Ordlist chỉ hiện mã này một lần. Mã dùng được một lần, dùng xong sẽ có mã mới.",
            Le, 180, RongNoiDung, 24, phu: true);
        _chkDaGhi.SetBounds(Le, 214, RongNoiDung, 28);
        _chkDaGhi.Font = new Font("Segoe UI", 10.5F);
        Controls.AddRange([_txtMa, _chkDaGhi]);
        LblThongBao.Visible = BtnPhu.Visible = false;
        ControlBox = false;

        BtnChinh.Text = "Xong";
        BtnChinh.Enabled = false;
        BtnChinh.DialogResult = DialogResult.OK;
        _chkDaGhi.CheckedChanged += (_, _) => BtnChinh.Enabled = _chkDaGhi.Checked;
        ActiveControl = _chkDaGhi;
    }

    protected override void ApDungMau(BangMau mau)
    {
        base.ApDungMau(mau);
        _chkDaGhi.ForeColor = mau.Chu;
        ToMau.NutChinhCoKhoa(BtnChinh);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        // Alt+F4 khi chưa ghi thì mất mã luôn, vì không xem lại được.
        e.Cancel = !_chkDaGhi.Checked && e.CloseReason == CloseReason.UserClosing;
        base.OnFormClosing(e);
    }
}
