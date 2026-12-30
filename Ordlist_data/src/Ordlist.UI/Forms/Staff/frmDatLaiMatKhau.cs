using Ordlist.Business.Services;
using Ordlist.Core.Entities;
using Ordlist.Core.Exceptions;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Staff;

/// <summary>Chủ quán đặt mật khẩu tạm cho nhân viên. Trả về DialogResult.OK khi đã lưu.</summary>
public class frmDatLaiMatKhau : FormCoSo
{
    private readonly NhanVienService _service;
    private readonly int _maNguoiThucHien;
    private readonly int _maNhanVien;

    private readonly Label _lblHuongDan = new();
    private readonly Label _lblMatKhau = new();
    private readonly TextBox _txtMatKhau = new();
    private readonly Label _lblThongBao = new();
    private readonly Button _btnLuu = new();
    private readonly Button _btnHuy = new();

    public frmDatLaiMatKhau(NhanVienService service, int maNguoiThucHien, NguoiDung nhanVien)
    {
        _service = service;
        _maNguoiThucHien = maNguoiThucHien;
        _maNhanVien = nhanVien.MaNguoiDung;

        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Đặt lại mật khẩu";
        ClientSize = new Size(424, 276);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;

        _lblHuongDan.SetBounds(40, 20, 344, 62);
        _lblHuongDan.Font = new Font("Segoe UI", 10F);
        _lblHuongDan.Text = $"Đặt mật khẩu tạm cho {nhanVien.HoTen} ({nhanVien.TenDangNhap}). Nhân viên phải đổi khi đăng nhập lần tới.";
        _lblHuongDan.UseMnemonic = false;

        _lblMatKhau.SetBounds(40, 90, 344, 22);
        _lblMatKhau.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblMatKhau.Text = $"Mật khẩu tạm (ít nhất {AuthService.DoDaiMatKhauToiThieu} ký tự)";
        // Hiện chữ rõ, vì chủ quán cần đọc lại mật khẩu tạm cho nhân viên.
        _txtMatKhau.SetBounds(40, 116, 344, 27);
        _txtMatKhau.BorderStyle = BorderStyle.FixedSingle;
        _txtMatKhau.Font = new Font("Segoe UI", 11F);

        _lblThongBao.SetBounds(40, 152, 344, 40);
        _lblThongBao.Font = new Font("Segoe UI", 9.5F);

        DatNut(_btnLuu, "Đặt mật khẩu tạm", 40, 216);
        _btnLuu.Click += async (_, _) => await LuuAsync();
        DatNut(_btnHuy, "Hủy", 268, 116);
        _btnHuy.DialogResult = DialogResult.Cancel;

        Controls.AddRange([_lblHuongDan, _lblMatKhau, _txtMatKhau, _lblThongBao, _btnLuu, _btnHuy]);
        AcceptButton = _btnLuu;
        CancelButton = _btnHuy;
        ResumeLayout(false);
        PerformLayout();
    }

    protected override void ApDungMau(BangMau mau)
    {
        BackColor = mau.NenThe;
        ToMau.ONhap(_txtMatKhau, mau);
        _lblThongBao.ForeColor = mau.Loi;
        ToMau.NutChinh(_btnLuu, mau);
        ToMau.NutPhu(_btnHuy, mau);
    }

    private async Task LuuAsync()
    {
        var matKhau = _txtMatKhau.Text;
        _btnLuu.Enabled = false;
        try
        {
            var loi = await Task.Run(() => _service.DatLaiMatKhau(_maNguoiThucHien, _maNhanVien, matKhau));
            if (IsDisposed)
                return;
            if (loi is null)
                DialogResult = DialogResult.OK;
            else
                _lblThongBao.Text = loi.ThongBao;
        }
        catch (Exception ex) when (ex is LoiCsdlException or KhongDuQuyenException)
        {
            _lblThongBao.Text = ex.Message;
        }
        finally
        {
            _btnLuu.Enabled = true;
        }
    }

    private static void DatNut(Button nut, string chu, int x, int rong)
    {
        nut.SetBounds(x, 206, rong, 42);
        nut.FlatStyle = FlatStyle.Flat;
        nut.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        nut.Text = chu;
    }
}
