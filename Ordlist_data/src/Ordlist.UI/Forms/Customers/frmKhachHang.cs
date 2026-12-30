using Ordlist.Business.Services;
using Ordlist.Core.Entities;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Customers;

public class frmKhachHang : FormNhapLieu
{
    private readonly KhachHangService _service;
    private readonly int _maNguoiThucHien;
    private readonly KhachHang? _khach;
    private readonly TextBox _txtDienThoai = new() { MaxLength = 20 };
    private readonly TextBox _txtHoTen = new() { MaxLength = 100 };
    private readonly TextBox _txtDiaChi = new() { MaxLength = 250 };

    public frmKhachHang(KhachHangService service, int maNguoiThucHien, KhachHang? khach)
        : base(khach is null ? "Thêm khách hàng" : "Sửa khách hàng")
    {
        _service = service;
        _maNguoiThucHien = maNguoiThucHien;
        _khach = khach;
        ThemO("Số điện thoại", _txtDienThoai, nameof(KhachHang.DienThoai));
        ThemO("Tên khách", _txtHoTen, nameof(KhachHang.HoTen));
        ThemO("Địa chỉ giao hàng (có thể để trống)", _txtDiaChi, nameof(KhachHang.DiaChi));
        HoanTat();

        _txtDienThoai.Text = khach?.DienThoai;
        _txtHoTen.Text = khach?.HoTen;
        _txtDiaChi.Text = khach?.DiaChi;
    }

    protected override Func<LoiNhapLieu?> ChuanBiLuu()
    {
        var moi = new KhachHang
        {
            MaKhachHang = _khach?.MaKhachHang ?? 0,
            DienThoai = _txtDienThoai.Text,
            HoTen = _txtHoTen.Text,
            DiaChi = _txtDiaChi.Text,
            TrangThai = _khach?.TrangThai ?? true,
            PhienBan = _khach?.PhienBan ?? []
        };
        return () => _khach is null ? _service.Them(_maNguoiThucHien, moi) : _service.Sua(_maNguoiThucHien, moi);
    }
}
