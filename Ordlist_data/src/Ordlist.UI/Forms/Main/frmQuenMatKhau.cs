using Ordlist.Business.Services;
using Ordlist.Core.Exceptions;
using Ordlist.UI.Controls;
using Ordlist.UI.Forms.Setup;

namespace Ordlist.UI.Forms.Main;

/// <summary>Chủ quán quên mật khẩu: nhập mã khôi phục và đặt mật khẩu mới. Trả về DialogResult.OK khi đã đổi xong.</summary>
public class frmQuenMatKhau : FormThietLap
{
    private const int RongNua = 256;
    private const int CotPhai = Le + RongNoiDung - RongNua;

    private readonly MaKhoiPhucService _service;
    private readonly TextBox _txtTenDangNhap = new() { MaxLength = 50 };
    private readonly TextBox _txtMa = new() { MaxLength = 40, CharacterCasing = CharacterCasing.Upper };
    private readonly TextBox _txtMatKhau = new() { UseSystemPasswordChar = true };
    private readonly TextBox _txtNhapLai = new() { UseSystemPasswordChar = true };
    private bool _dangXuLy;

    public string TenDangNhap => _txtTenDangNhap.Text.Trim();

    public frmQuenMatKhau(MaKhoiPhucService service, string tenDangNhap) : base("Ordlist - Quên mật khẩu", 424)
    {
        _service = service;
        DatChu("Nhân viên quên mật khẩu", Le, 18, RongNoiDung, 26, dam: true);
        DatChu("Nhờ Chủ quán đặt lại trong mục Nhân viên.", Le, 44, RongNoiDung, 22, phu: true);
        DatChu("Chủ quán quên mật khẩu", Le, 80, RongNoiDung, 26, dam: true);
        DatChu("Nhập mã khôi phục đã ghi ra giấy. Nếu không có mã, nhờ một Chủ quán khác đặt lại.",
            Le, 106, RongNoiDung, 22, phu: true);
        DatO("Tên đăng nhập", _txtTenDangNhap, Le, 138, RongNua);
        DatO("Mã khôi phục", _txtMa, CotPhai, 138, RongNua);
        DatO($"Mật khẩu mới (ít nhất {AuthService.DoDaiMatKhauToiThieu} ký tự)", _txtMatKhau, Le, 204, RongNua);
        DatO("Nhập lại mật khẩu mới", _txtNhapLai, CotPhai, 204, RongNua);
        NutHienMatKhau.Gan(_txtMatKhau);
        NutHienMatKhau.Gan(_txtNhapLai);
        _txtTenDangNhap.Text = tenDangNhap;
        ActiveControl = tenDangNhap.Length == 0 ? _txtTenDangNhap : _txtMa;

        BtnChinh.Text = "Đặt mật khẩu mới";
        BtnChinh.Click += async (_, _) => await LuuAsync();
        BtnPhu.Text = "Hủy";
        BtnPhu.DialogResult = DialogResult.Cancel;
        CancelButton = BtnPhu;
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        // Đóng giữa chừng thì mật khẩu có thể đã đổi mà mã mới chưa kịp hiện.
        e.Cancel = _dangXuLy && e.CloseReason == CloseReason.UserClosing;
        base.OnFormClosing(e);
    }

    private async Task LuuAsync()
    {
        LblThongBao.Text = string.Empty;
        if (_txtMatKhau.Text != _txtNhapLai.Text)
        {
            LblThongBao.Text = "Hai lần nhập mật khẩu không giống nhau.";
            _txtNhapLai.Focus();
            return;
        }

        var (ten, ma, matKhau) = (TenDangNhap, _txtMa.Text, _txtMatKhau.Text);
        DatDangXuLy(true);
        KetQuaMaKhoiPhuc ketQua;
        try
        {
            ketQua = await Task.Run(() => _service.DatLaiMatKhau(ten, ma, matKhau));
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
        LblTinhTrang.Text = dangXuLy ? "Đang kiểm tra mã..." : string.Empty;
    }
}
