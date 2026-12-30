using System.Globalization;
using Ordlist.Business.Services;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.UI.Controls;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Promotions;

public class frmGiamGia : FormNhapLieu
{
    private readonly KhuyenMaiService _service;
    private readonly int _maNguoiThucHien;
    private readonly GiamGia? _cu;
    private readonly TextBox _txtMa = new() { MaxLength = 30, CharacterCasing = CharacterCasing.Upper };
    private readonly TextBox _txtTen = new() { MaxLength = 120 };
    private readonly ComboBox _cboPhamVi = TaoOChon(TenKhuyenMai.PhamVi);
    private readonly ComboBox _cboLoai = TaoOChon(TenKhuyenMai.Loai);
    private readonly OTien _txtGiaTri = new();
    private readonly OTien _txtToiDa = new() { PlaceholderText = "không giới hạn" };
    private readonly OTien _txtDonTu = new() { PlaceholderText = "đơn nào cũng được" };
    private readonly TextBox _txtHetHan = new() { MaxLength = 10, PlaceholderText = "ngày/tháng/năm" };
    private readonly Label _lblGiaTri;

    public frmGiamGia(KhuyenMaiService service, int maNguoiThucHien, GiamGia? cu)
        : base(cu is null ? "Thêm mã giảm giá" : "Sửa mã giảm giá")
    {
        _service = service;
        _maNguoiThucHien = maNguoiThucHien;
        _cu = cu;
        ThemO(cu is null ? "Mã, ví dụ GIAM10" : "Mã (không đổi được, vì đã in trên phiếu cũ)", _txtMa, nameof(GiamGia.MaCode));
        ThemO("Tên khuyến mãi", _txtTen, nameof(GiamGia.TenGiamGia));
        ThemO("Giảm vào", _cboPhamVi, nameof(GiamGia.PhamVi));
        ThemO("Cách giảm", _cboLoai, nameof(GiamGia.Loai));
        _lblGiaTri = ThemO("", _txtGiaTri, nameof(GiamGia.GiaTri), nuaDong: true);
        ThemO("Giảm nhiều nhất (đ)", _txtToiDa, nameof(GiamGia.GiamToiDa), nuaDong: true);
        ThemO("Cho đơn từ (đ tiền món)", _txtDonTu, nameof(GiamGia.DonToiThieu), nuaDong: true);
        ThemO("Dùng đến hết ngày", _txtHetHan, nameof(GiamGia.NgayHetHan), nuaDong: true);
        HoanTat();

        if (cu is not null)
        {
            _txtMa.Text = cu.MaCode;
            _txtMa.ReadOnly = true;
            _txtTen.Text = cu.TenGiamGia;
            _cboPhamVi.SelectedIndex = (int)cu.PhamVi;
            _cboLoai.SelectedIndex = (int)cu.Loai;
            _txtGiaTri.LaPhanTram = cu.Loai == LoaiGiaTri.PhanTram;
            _txtGiaTri.Text = TenKhuyenMai.GhiGiaTri(cu.Loai, cu.GiaTri);
            _txtToiDa.GiaTri = cu.GiamToiDa;
            _txtDonTu.GiaTri = cu.DonToiThieu > 0 ? cu.DonToiThieu : null;
            _txtHetHan.Text = cu.NgayHetHan?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        }
        _cboLoai.SelectedIndexChanged += (_, _) => CapNhatTheoLoai();
        CapNhatTheoLoai();
    }

    private LoaiGiaTri Loai => (LoaiGiaTri)_cboLoai.SelectedIndex;

    private void CapNhatTheoLoai()
    {
        _lblGiaTri.Text = TenKhuyenMai.NhanGiaTri(Loai);
        _txtGiaTri.LaPhanTram = Loai == LoaiGiaTri.PhanTram;
        _txtToiDa.Enabled = Loai == LoaiGiaTri.PhanTram;
    }

    protected override Func<LoiNhapLieu?> ChuanBiLuu()
    {
        var hetHan = _txtHetHan.Text.Trim();
        DateOnly? ngayHetHan = null;
        if (hetHan.Length > 0)
        {
            if (!DateOnly.TryParseExact(hetHan, ["d/M/yyyy", "d-M-yyyy"], CultureInfo.InvariantCulture, DateTimeStyles.None, out var ngay))
                return () => new LoiNhapLieu("Ngày hết hạn phải đúng dạng ngày/tháng/năm, hoặc để trống.", nameof(GiamGia.NgayHetHan));
            ngayHetHan = ngay;
        }
        var moi = new GiamGia
        {
            MaGiamGia = _cu?.MaGiamGia ?? 0,
            MaCode = _txtMa.Text,
            TenGiamGia = _txtTen.Text,
            PhamVi = (PhamViGiam)_cboPhamVi.SelectedIndex,
            Loai = Loai,
            GiaTri = TenKhuyenMai.DocGiaTri(Loai, _txtGiaTri.Text),
            GiamToiDa = _txtToiDa.GiaTri,
            DonToiThieu = _txtDonTu.GiaTri ?? 0,
            NgayHetHan = ngayHetHan,
            TrangThai = _cu?.TrangThai ?? true,
            PhienBan = _cu?.PhienBan ?? []
        };
        return () => _service.LuuGiamGia(_maNguoiThucHien, moi);
    }
}
