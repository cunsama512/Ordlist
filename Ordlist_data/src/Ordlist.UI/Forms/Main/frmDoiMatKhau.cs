using Ordlist.Business.Services;
using Ordlist.Core.Exceptions;
using Ordlist.UI.Controls;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Main;

/// <summary>
/// Đổi mật khẩu của chính người đang dùng. Có matKhauTam: bắt thay mật khẩu tạm lúc đăng nhập.
/// Không có: người dùng tự đổi và phải nhập mật khẩu hiện tại. Trả về DialogResult.OK khi đã đổi xong.
/// </summary>
public class frmDoiMatKhau : FormCoSo
{
    private readonly AuthService _authService;
    private readonly string _tenDangNhap;
    private readonly string? _matKhauTam;

    private readonly Label _lblHuongDan = new();
    private readonly Label _lblHienTai = new();
    private readonly Label _lblMoi = new();
    private readonly Label _lblNhapLai = new();
    private readonly TextBox _txtHienTai = new();
    private readonly TextBox _txtMoi = new();
    private readonly TextBox _txtNhapLai = new();
    private readonly Label _lblThongBao = new();
    private readonly Button _btnLuu = new();
    private readonly Button _btnHuy = new();

    public frmDoiMatKhau(AuthService authService, string tenDangNhap, string? matKhauTam = null)
    {
        _authService = authService;
        _tenDangNhap = tenDangNhap;
        _matKhauTam = matKhauTam;

        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Ordlist - Đổi mật khẩu";
        ClientSize = new Size(424, 372);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;

        _lblHuongDan.SetBounds(40, 24, 344, 48);
        _lblHuongDan.Font = new Font("Segoe UI", 10F);
        _lblHuongDan.Text = "Bạn đang dùng mật khẩu tạm. Hãy đặt mật khẩu riêng để tiếp tục.";
        _lblHuongDan.Visible = matKhauTam is not null;
        _lblHienTai.Visible = _txtHienTai.Visible = matKhauTam is null;
        // Ô mật khẩu hiện tại nằm đúng chỗ câu hướng dẫn, vì hai chế độ không bao giờ hiện cả hai.
        DatO(_lblHienTai, _txtHienTai, "Mật khẩu hiện tại", 12);

        DatO(_lblMoi, _txtMoi, $"Mật khẩu mới (ít nhất {AuthService.DoDaiMatKhauToiThieu} ký tự)", 84);
        DatO(_lblNhapLai, _txtNhapLai, "Nhập lại mật khẩu mới", 156);

        _lblThongBao.SetBounds(40, 226, 344, 44);
        _lblThongBao.Font = new Font("Segoe UI", 9.5F);

        DatNut(_btnLuu, "Đổi mật khẩu", 40, 216);
        _btnLuu.Click += async (_, _) => await LuuAsync();
        DatNut(_btnHuy, "Hủy", 268, 116);
        _btnHuy.DialogResult = DialogResult.Cancel;

        Controls.AddRange([_lblHuongDan, _lblHienTai, _txtHienTai, _lblMoi, _txtMoi, _lblNhapLai, _txtNhapLai, _lblThongBao, _btnLuu, _btnHuy]);
        AcceptButton = _btnLuu;
        CancelButton = _btnHuy;
        ResumeLayout(false);
        PerformLayout();
    }

    protected override void ApDungMau(BangMau mau)
    {
        BackColor = mau.NenThe;
        ToMau.ONhap(_txtHienTai, mau);
        ToMau.ONhap(_txtMoi, mau);
        ToMau.ONhap(_txtNhapLai, mau);
        _lblThongBao.ForeColor = mau.Loi;
        ToMau.NutChinh(_btnLuu, mau);
        ToMauNutPhu(_btnHuy, mau);
    }

    private async Task LuuAsync()
    {
        var matKhauHienTai = _matKhauTam ?? _txtHienTai.Text;
        var matKhauMoi = _txtMoi.Text;
        if (matKhauHienTai.Length == 0)
        {
            _lblThongBao.Text = "Vui lòng nhập mật khẩu hiện tại.";
            return;
        }
        if (matKhauMoi != _txtNhapLai.Text)
        {
            _lblThongBao.Text = "Hai lần nhập mật khẩu không giống nhau.";
            return;
        }

        _btnLuu.Enabled = false;
        try
        {
            var loi = await Task.Run(() => _authService.DoiMatKhau(_tenDangNhap, matKhauHienTai, matKhauMoi));
            if (IsDisposed)
                return;
            if (loi is null)
                DialogResult = DialogResult.OK;
            else
                _lblThongBao.Text = loi;
        }
        catch (LoiCsdlException ex)
        {
            _lblThongBao.Text = ex.Message;
        }
        finally
        {
            _btnLuu.Enabled = true;
        }
    }

    private static void DatO(Label nhan, TextBox o, string chu, int y)
    {
        nhan.SetBounds(40, y, 344, 22);
        nhan.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        nhan.Text = chu;
        o.SetBounds(40, y + 26, 344, 27);
        o.BorderStyle = BorderStyle.FixedSingle;
        o.Font = new Font("Segoe UI", 11F);
        NutHienMatKhau.Gan(o);
    }

    private static void DatNut(Button nut, string chu, int x, int rong)
    {
        nut.SetBounds(x, 296, rong, 42);
        nut.FlatStyle = FlatStyle.Flat;
        nut.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        nut.Text = chu;
    }
}
