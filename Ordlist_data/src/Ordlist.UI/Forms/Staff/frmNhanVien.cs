using System.Globalization;
using Ordlist.Business.Services;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Staff;

/// <summary>Thêm hoặc sửa một nhân viên. Trả về DialogResult.OK khi đã lưu.</summary>
public class frmNhanVien : FormCoSo
{
    private const int CotTrai = 32;
    private const int CotPhai = 336;
    private const int RongO = 280;

    private readonly NhanVienService _service;
    private readonly int _maNguoiThucHien;
    private readonly NguoiDung? _nhanVien;

    private readonly TextBox _txtHoTen = new() { MaxLength = 100 };
    private readonly TextBox _txtDienThoai = new() { MaxLength = 20 };
    private readonly TextBox _txtNgaySinh = new() { MaxLength = 10, PlaceholderText = "ngày/tháng/năm" };
    private readonly TextBox _txtCccd = new() { MaxLength = 12 };
    private readonly TextBox _txtEmail = new() { MaxLength = 100 };
    private readonly TextBox _txtNgayVaoLam = new() { MaxLength = 10, PlaceholderText = "ngày/tháng/năm" };
    private readonly TextBox _txtDiaChi = new() { MaxLength = 250 };
    private readonly TextBox _txtTenDangNhap = new() { MaxLength = 50 };
    private readonly ComboBox _cboVaiTro = new();
    private readonly TextBox _txtMatKhauTam = new();
    private readonly Label _lblGoiY = new();
    private readonly Label _lblThongBao = new();
    private readonly Button _btnLuu = new();
    private readonly Button _btnHuy = new();

    public frmNhanVien(NhanVienService service, int maNguoiThucHien, NguoiDung? nhanVien)
    {
        _service = service;
        _maNguoiThucHien = maNguoiThucHien;
        _nhanVien = nhanVien;
        var laThem = nhanVien is null;
        var yCuoi = laThem ? 388 : 324;

        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = laThem ? "Thêm nhân viên" : "Sửa nhân viên";
        ClientSize = new Size(648, yCuoi + 110);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;

        DatO("Họ tên", _txtHoTen, CotTrai, 16);
        DatO("Số điện thoại", _txtDienThoai, CotPhai, 16);
        DatO("Ngày sinh", _txtNgaySinh, CotTrai, 78);
        DatO("Số CCCD (12 chữ số)", _txtCccd, CotPhai, 78);
        DatO("Email", _txtEmail, CotTrai, 140);
        DatO("Ngày vào làm", _txtNgayVaoLam, CotPhai, 140);
        DatO("Địa chỉ", _txtDiaChi, CotTrai, 202, CotPhai + RongO - CotTrai);
        DatO("Tên đăng nhập", _txtTenDangNhap, CotTrai, 264);
        DatO("Vai trò", _cboVaiTro, CotPhai, 264);
        if (laThem)
        {
            DatO($"Mật khẩu tạm (ít nhất {AuthService.DoDaiMatKhauToiThieu} ký tự)", _txtMatKhauTam, CotTrai, 326);
            _lblGoiY.SetBounds(CotPhai, 340, RongO, 44);
            _lblGoiY.Font = new Font("Segoe UI", 9F);
            _lblGoiY.Text = "Nhân viên phải đổi mật khẩu này ở lần đăng nhập đầu tiên.";
            Controls.Add(_lblGoiY);
        }

        ChiNhanChuSo(_txtCccd);
        _cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboVaiTro.Items.AddRange(Enum.GetValues<VaiTro>().Select(v => v.TenHienThi()).ToArray<object>());

        _lblThongBao.SetBounds(CotTrai, yCuoi + 6, CotPhai + RongO - CotTrai, 36);
        _lblThongBao.Font = new Font("Segoe UI", 9.5F);

        DatNut(_btnLuu, laThem ? "Thêm nhân viên" : "Lưu", 336, 160, yCuoi + 48);
        _btnLuu.Click += async (_, _) => await LuuAsync();
        DatNut(_btnHuy, "Hủy", 508, 108, yCuoi + 48);
        _btnHuy.DialogResult = DialogResult.Cancel;

        Controls.AddRange([_lblThongBao, _btnLuu, _btnHuy]);
        AcceptButton = _btnLuu;
        CancelButton = _btnHuy;
        ResumeLayout(false);
        PerformLayout();

        DienThongTin();
    }

    protected override void ApDungMau(BangMau mau)
    {
        BackColor = mau.NenThe;
        foreach (Control o in Controls)
        {
            if (o is TextBox or ComboBox)
                ToMau.ONhap(o, mau);
        }
        _lblGoiY.ForeColor = mau.ChuPhu;
        _lblThongBao.ForeColor = mau.Loi;
        ToMau.NutChinh(_btnLuu, mau);
        ToMau.NutPhu(_btnHuy, mau);
    }

    private void DienThongTin()
    {
        if (_nhanVien is null)
        {
            _txtNgayVaoLam.Text = DateTime.Today.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            _cboVaiTro.SelectedIndex = (int)VaiTro.PhucVu;
            return;
        }

        _txtHoTen.Text = _nhanVien.HoTen;
        _txtDienThoai.Text = _nhanVien.DienThoai;
        _txtNgaySinh.Text = _nhanVien.NgaySinh?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        _txtCccd.Text = _nhanVien.Cccd;
        _txtEmail.Text = _nhanVien.Email;
        _txtNgayVaoLam.Text = _nhanVien.NgayVaoLam?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        _txtDiaChi.Text = _nhanVien.DiaChi;
        _txtTenDangNhap.Text = _nhanVien.TenDangNhap;
        _cboVaiTro.SelectedIndex = (int)_nhanVien.VaiTro;
        _cboVaiTro.Enabled = _nhanVien.MaNguoiDung != _maNguoiThucHien;
    }

    private async Task LuuAsync()
    {
        var nhanVien = new NguoiDung
        {
            MaNguoiDung = _nhanVien?.MaNguoiDung ?? 0,
            HoTen = _txtHoTen.Text,
            DienThoai = _txtDienThoai.Text,
            NgaySinh = DocNgay(_txtNgaySinh.Text),
            Cccd = _txtCccd.Text,
            Email = _txtEmail.Text,
            NgayVaoLam = DocNgay(_txtNgayVaoLam.Text),
            DiaChi = _txtDiaChi.Text,
            TenDangNhap = _txtTenDangNhap.Text,
            VaiTro = (VaiTro)_cboVaiTro.SelectedIndex
        };
        var matKhauTam = _txtMatKhauTam.Text;

        _btnLuu.Enabled = false;
        _lblThongBao.Text = string.Empty;
        try
        {
            var loi = await Task.Run(() => _nhanVien is null
                ? _service.Them(_maNguoiThucHien, nhanVien, matKhauTam)
                : _service.Sua(_maNguoiThucHien, nhanVien, _nhanVien));
            if (IsDisposed)
                return;
            if (loi is null)
            {
                DialogResult = DialogResult.OK;
                return;
            }
            _lblThongBao.Text = loi.ThongBao;
            OCuaTruong(loi.Truong)?.Focus();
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

    private Control? OCuaTruong(string? truong) => truong switch
    {
        nameof(NguoiDung.HoTen) => _txtHoTen,
        nameof(NguoiDung.DienThoai) => _txtDienThoai,
        nameof(NguoiDung.NgaySinh) => _txtNgaySinh,
        nameof(NguoiDung.Cccd) => _txtCccd,
        nameof(NguoiDung.Email) => _txtEmail,
        nameof(NguoiDung.NgayVaoLam) => _txtNgayVaoLam,
        nameof(NguoiDung.DiaChi) => _txtDiaChi,
        nameof(NguoiDung.TenDangNhap) => _txtTenDangNhap,
        nameof(NguoiDung.VaiTro) => _cboVaiTro,
        nameof(NguoiDung.MatKhauHash) => _txtMatKhauTam,
        _ => null
    };

    private static DateOnly? DocNgay(string chu) =>
        DateOnly.TryParseExact(chu.Trim(), ["d/M/yyyy", "d-M-yyyy"], CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var ngay) ? ngay : null;

    private static void ChiNhanChuSo(TextBox o) => o.KeyPress += (_, e) =>
        e.Handled = !char.IsControl(e.KeyChar) && !char.IsAsciiDigit(e.KeyChar);

    private void DatO(string chu, Control o, int x, int y, int rong = RongO)
    {
        var nhan = new Label { Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Text = chu };
        nhan.SetBounds(x, y, rong, 22);
        o.SetBounds(x, y + 24, rong, 27);
        o.Font = new Font("Segoe UI", 10.5F);
        if (o is TextBox txt)
            txt.BorderStyle = BorderStyle.FixedSingle;
        Controls.AddRange([nhan, o]);
    }

    private static void DatNut(Button nut, string chu, int x, int rong, int y)
    {
        nut.SetBounds(x, y, rong, 40);
        nut.FlatStyle = FlatStyle.Flat;
        nut.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        nut.Text = chu;
    }
}
