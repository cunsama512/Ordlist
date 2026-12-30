using Ordlist.Business.Services;
using Ordlist.Core.Entities;
using Ordlist.Core.Exceptions;

namespace Ordlist.UI.Forms.Setup;

/// <summary>Nhập thông tin quán và tạo Chủ quán đầu tiên. Chỉ hiện khi CSDL chưa có tài khoản nào.</summary>
public class frmThietLapQuan : FormThietLap
{
    private const int RongNua = 256;
    private const int CotPhai = Le + RongNoiDung - RongNua;

    private readonly ThietLapService _service;
    private readonly TextBox _txtTenQuan = new() { MaxLength = 150 };
    private readonly TextBox _txtDiaChi = new() { MaxLength = 250 };
    private readonly TextBox _txtDienThoai = new() { MaxLength = 20 };
    private readonly NumericUpDown _numVat = new() { DecimalPlaces = 1, Maximum = 100 };
    private readonly TextBox _txtHoTen = new() { MaxLength = 100 };
    private readonly TextBox _txtTenDangNhap = new() { MaxLength = 50 };
    private readonly TextBox _txtMatKhau = new() { UseSystemPasswordChar = true };
    private readonly TextBox _txtNhapLai = new() { UseSystemPasswordChar = true };

    /// <summary>Tên đăng nhập Chủ quán vừa tạo.</summary>
    public string TenDangNhap => _txtTenDangNhap.Text.Trim();

    /// <summary>Để tạo mã khôi phục ngay sau khi lưu.</summary>
    internal string MatKhau => _txtMatKhau.Text;

    public frmThietLapQuan(ThietLapService service) : base("Ordlist - Thiết lập quán", 604)
    {
        _service = service;

        DatChu("Thông tin quán", Le, 18, RongNoiDung, 26, dam: true);
        DatChu("In trên hóa đơn, sửa lại được trong mục Cài đặt.", Le, 44, RongNoiDung, 22, phu: true);
        DatO("Tên quán", _txtTenQuan, Le, 70, RongNoiDung);
        DatO("Địa chỉ", _txtDiaChi, Le, 130, RongNoiDung);
        DatO("Số điện thoại quán", _txtDienThoai, Le, 190, RongNua);
        DatO("VAT (%)", _numVat, CotPhai, 190, RongNua);
        // Mức giảm còn 8% (Nghị quyết 204/2025/QH15) chỉ áp dụng tới hết 31/12/2026.
        _numVat.Value = 10;

        DatChu("Tài khoản Chủ quán", Le, 262, RongNoiDung, 26, dam: true);
        DatChu("Dùng để đăng nhập và tạo tài khoản cho nhân viên. Hãy giữ kỹ mật khẩu này.", Le, 288, RongNoiDung, 22, phu: true);
        DatO("Họ tên", _txtHoTen, Le, 314, RongNua);
        DatO("Tên đăng nhập (không dấu)", _txtTenDangNhap, CotPhai, 314, RongNua);
        DatO($"Mật khẩu (ít nhất {AuthService.DoDaiMatKhauToiThieu} ký tự)", _txtMatKhau, Le, 374, RongNua);
        DatO("Nhập lại mật khẩu", _txtNhapLai, CotPhai, 374, RongNua);

        BtnChinh.Text = "Lưu và bắt đầu";
        BtnChinh.Click += async (_, _) => await LuuAsync();
        BtnPhu.Text = "Để sau";
        BtnPhu.DialogResult = DialogResult.Cancel;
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

        var quan = new ThongTinQuan
        {
            TenQuan = _txtTenQuan.Text,
            DiaChi = _txtDiaChi.Text,
            DienThoai = _txtDienThoai.Text,
            VatMacDinh = _numVat.Value
        };
        var chuQuan = new NguoiDung { HoTen = _txtHoTen.Text, TenDangNhap = _txtTenDangNhap.Text };
        var matKhau = _txtMatKhau.Text;

        BtnChinh.Enabled = false;
        LblTinhTrang.Text = "Đang lưu thông tin quán...";
        try
        {
            var loi = await Task.Run(() => _service.Luu(quan, chuQuan, matKhau));
            if (IsDisposed)
                return;
            if (loi is null)
            {
                DialogResult = DialogResult.OK;
                return;
            }
            LblThongBao.Text = loi.ThongBao;
            OCuaTruong(loi.Truong)?.Focus();
        }
        catch (LoiCsdlException ex)
        {
            LblThongBao.Text = ex.Message;
        }
        finally
        {
            LblTinhTrang.Text = string.Empty;
            BtnChinh.Enabled = true;
        }
    }

    private Control? OCuaTruong(string? truong) => truong switch
    {
        nameof(ThongTinQuan.TenQuan) => _txtTenQuan,
        nameof(ThongTinQuan.DiaChi) => _txtDiaChi,
        nameof(ThongTinQuan.DienThoai) => _txtDienThoai,
        nameof(ThongTinQuan.VatMacDinh) => _numVat,
        nameof(NguoiDung.HoTen) => _txtHoTen,
        nameof(NguoiDung.TenDangNhap) => _txtTenDangNhap,
        nameof(NguoiDung.MatKhauHash) => _txtMatKhau,
        _ => null
    };
}
