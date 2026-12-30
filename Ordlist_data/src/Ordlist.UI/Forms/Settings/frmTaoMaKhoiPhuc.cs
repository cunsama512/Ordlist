using Ordlist.Business.Services;
using Ordlist.Core.Exceptions;
using Ordlist.UI.Controls;
using Ordlist.UI.Forms.Main;
using Ordlist.UI.Forms.Setup;

namespace Ordlist.UI.Forms.Settings;

/// <summary>Chủ quán đang đăng nhập tạo mã khôi phục mới, sau khi nhập lại mật khẩu.</summary>
public class frmTaoMaKhoiPhuc : FormThietLap
{
    private readonly MaKhoiPhucService _service;
    private readonly string _tenDangNhap;
    private readonly TextBox _txtMatKhau = new() { UseSystemPasswordChar = true };
    private bool _dangXuLy;

    public frmTaoMaKhoiPhuc(MaKhoiPhucService service, string tenDangNhap) : base("Ordlist - Tạo mã khôi phục", 316)
    {
        _service = service;
        _tenDangNhap = tenDangNhap;
        DatChu("Tạo mã khôi phục mới", Le, 18, RongNoiDung, 26, dam: true);
        DatChu($"Mã này giúp bạn đặt mật khẩu mới cho tài khoản {tenDangNhap} khi quên mật khẩu. Nếu trước đây đã có mã, mã cũ sẽ hết tác dụng.",
            Le, 46, RongNoiDung, 44, phu: true);
        DatO("Mật khẩu hiện tại", _txtMatKhau, Le, 104, RongNoiDung);
        NutHienMatKhau.Gan(_txtMatKhau);
        ActiveControl = _txtMatKhau;

        BtnChinh.Text = "Tạo mã";
        BtnChinh.Click += async (_, _) => await TaoAsync();
        BtnPhu.Text = "Hủy";
        BtnPhu.DialogResult = DialogResult.Cancel;
        CancelButton = BtnPhu;
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        // Đóng giữa chừng thì mã cũ có thể đã hết tác dụng mà mã mới chưa kịp hiện.
        e.Cancel = _dangXuLy && e.CloseReason == CloseReason.UserClosing;
        base.OnFormClosing(e);
    }

    private async Task TaoAsync()
    {
        if (_txtMatKhau.TextLength == 0)
        {
            LblThongBao.Text = "Vui lòng nhập mật khẩu hiện tại.";
            return;
        }
        LblThongBao.Text = string.Empty;
        var matKhau = _txtMatKhau.Text;
        DatDangXuLy(true);
        KetQuaMaKhoiPhuc ketQua;
        try
        {
            ketQua = await Task.Run(() => _service.TaoMa(_tenDangNhap, matKhau));
        }
        catch (LoiCsdlException ex)
        {
            ketQua = new(null, ex.Message);
        }
        if (IsDisposed)
            return;
        DatDangXuLy(false);
        if (ketQua.MaMoi is null)
        {
            LblThongBao.Text = ketQua.Loi;
            return;
        }
        using (var form = new frmMaKhoiPhuc(ketQua.MaMoi))
            form.ShowDialog(this);
        DialogResult = DialogResult.OK;
    }

    private void DatDangXuLy(bool dangXuLy)
    {
        _dangXuLy = dangXuLy;
        BtnChinh.Enabled = BtnPhu.Enabled = !dangXuLy;
        LblTinhTrang.Text = dangXuLy ? "Đang tạo mã..." : string.Empty;
    }
}
