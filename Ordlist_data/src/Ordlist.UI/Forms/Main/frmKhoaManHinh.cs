using Ordlist.Business.Services;
using Ordlist.Core.Entities;
using Ordlist.Core.Exceptions;
using Ordlist.UI.Controls;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Main;

/// <summary>Màn hình khóa. Trả về OK khi đúng mật khẩu của người đang dùng, Abort khi chọn Đăng xuất.</summary>
public class frmKhoaManHinh : FormCoSo
{
    private readonly AuthService _authService;
    private readonly NguoiDung _nguoiDung;
    private readonly bool _coDonChuaLuu;

    private readonly Label _lblTieuDe = new();
    private readonly Label _lblNguoiDung = new();
    private readonly Label _lblMatKhau = new();
    private readonly TextBox _txtMatKhau = new();
    private readonly Label _lblThongBao = new();
    private readonly Button _btnTiepTuc = new();
    private readonly Button _btnDangXuat = new();

    public frmKhoaManHinh(AuthService authService, NguoiDung nguoiDung, bool coDonChuaLuu)
    {
        _authService = authService;
        _nguoiDung = nguoiDung;
        _coDonChuaLuu = coDonChuaLuu;

        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Ordlist - Đã khóa";
        ClientSize = new Size(424, 340);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        ControlBox = false;
        // Cửa sổ chính đang trong suốt, nên màn hình khóa phải tự có mặt trên thanh tác vụ.
        ShowInTaskbar = true;
        StartPosition = FormStartPosition.CenterScreen;

        _lblTieuDe.SetBounds(40, 24, 344, 34);
        _lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        _lblTieuDe.Text = "Màn hình đã khóa";

        _lblNguoiDung.SetBounds(40, 64, 344, 44);
        _lblNguoiDung.Font = new Font("Segoe UI", 10F);
        _lblNguoiDung.UseMnemonic = false;
        _lblNguoiDung.Text = $"{nguoiDung.HoTen} ({nguoiDung.TenDangNhap}) nhập mật khẩu để làm tiếp. Phần đang làm vẫn được giữ nguyên.";

        _lblMatKhau.SetBounds(40, 120, 344, 22);
        _lblMatKhau.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _lblMatKhau.Text = "Mật khẩu";
        _txtMatKhau.SetBounds(40, 146, 344, 27);
        _txtMatKhau.BorderStyle = BorderStyle.FixedSingle;
        _txtMatKhau.Font = new Font("Segoe UI", 11F);
        NutHienMatKhau.Gan(_txtMatKhau);

        _lblThongBao.SetBounds(40, 182, 344, 72);
        _lblThongBao.Font = new Font("Segoe UI", 9.5F);
        _lblThongBao.UseMnemonic = false;

        DatNut(_btnTiepTuc, "Tiếp tục", 40, 216);
        _btnTiepTuc.Click += async (_, _) => await MoKhoaAsync();
        DatNut(_btnDangXuat, "Đăng xuất", 268, 116);
        _btnDangXuat.Click += (_, _) => DangXuat();

        Controls.AddRange([_lblTieuDe, _lblNguoiDung, _lblMatKhau, _txtMatKhau, _lblThongBao, _btnTiepTuc, _btnDangXuat]);
        AcceptButton = _btnTiepTuc;
        ResumeLayout(false);
        PerformLayout();
    }

    protected override void ApDungMau(BangMau mau)
    {
        BackColor = mau.NenThe;
        _lblNguoiDung.ForeColor = mau.ChuPhu;
        ToMau.ONhap(_txtMatKhau, mau);
        _lblThongBao.ForeColor = mau.Loi;
        ToMau.NutChinh(_btnTiepTuc, mau);
        ToMau.NutPhu(_btnDangXuat, mau);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        Activate();
        _txtMatKhau.Focus();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        // Alt+F4 không được dùng để bỏ qua màn hình khóa; Windows tắt máy thì vẫn cho đóng.
        if (e.CloseReason == CloseReason.UserClosing && DialogResult is not (DialogResult.OK or DialogResult.Abort))
            e.Cancel = true;
    }

    private async Task MoKhoaAsync()
    {
        var matKhau = _txtMatKhau.Text;
        if (matKhau.Length == 0)
        {
            _lblThongBao.Text = "Vui lòng nhập mật khẩu.";
            return;
        }

        DatDangXuLy(true);
        try
        {
            var ketQua = await Task.Run(() => _authService.MoKhoa(_nguoiDung, matKhau));
            if (IsDisposed)
                return;
            if (ketQua.NguoiDung is { } nguoiDung && (!nguoiDung.PhaiDoiMatKhau || DaDoiMatKhauTam(matKhau)))
            {
                DialogResult = DialogResult.OK;
                return;
            }
            _lblThongBao.Text = ketQua.ThanhCong ? "Bạn cần đổi mật khẩu tạm để làm tiếp." : ketQua.ThongBao;
            _txtMatKhau.Clear();
        }
        catch (LoiCsdlException ex)
        {
            if (IsDisposed)
                return;
            _lblThongBao.Text = ex.Message;
        }
        finally
        {
            if (!IsDisposed)
                DatDangXuLy(false);
        }
        _txtMatKhau.Focus();
    }

    /// <summary>Chủ quán vừa đặt lại mật khẩu trong lúc máy này đang khóa.</summary>
    private bool DaDoiMatKhauTam(string matKhauTam)
    {
        using var form = new frmDoiMatKhau(_authService, _nguoiDung.TenDangNhap, matKhauTam);
        return form.ShowDialog(this) == DialogResult.OK;
    }

    private void DangXuat()
    {
        var chon = MessageBox.Show(this,
            (_coDonChuaLuu ? "Đơn đang lập chưa lưu sẽ bị mất." : "Phần đang nhập mà chưa lưu sẽ bị mất.") + " Vẫn đăng xuất?",
            "Ordlist", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        if (chon == DialogResult.Yes)
            DialogResult = DialogResult.Abort;
    }

    private void DatDangXuLy(bool dangXuLy)
    {
        if (dangXuLy)
            _lblThongBao.Text = string.Empty;
        _txtMatKhau.Enabled = _btnTiepTuc.Enabled = _btnDangXuat.Enabled = !dangXuLy;
        _btnTiepTuc.Text = dangXuLy ? "Đang kiểm tra..." : "Tiếp tục";
    }

    private static void DatNut(Button nut, string chu, int x, int rong)
    {
        nut.SetBounds(x, 270, rong, 42);
        nut.FlatStyle = FlatStyle.Flat;
        nut.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        nut.Text = chu;
    }
}
