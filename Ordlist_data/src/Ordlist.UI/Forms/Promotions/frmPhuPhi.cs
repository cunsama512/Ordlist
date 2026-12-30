using Ordlist.Business.Services;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.UI.Controls;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Promotions;

public class frmPhuPhi : FormNhapLieu
{
    private readonly KhuyenMaiService _service;
    private readonly int _maNguoiThucHien;
    private readonly PhuPhi? _cu;
    private readonly TextBox _txtTen = new() { MaxLength = 120 };
    private readonly ComboBox _cboNhom = TaoOChon(TenKhuyenMai.Nhom);
    private readonly ComboBox _cboLoai = TaoOChon(TenKhuyenMai.Loai);
    private readonly OTien _txtGiaTri = new();
    private readonly Label _lblGiaTri;

    public frmPhuPhi(KhuyenMaiService service, int maNguoiThucHien, PhuPhi? cu)
        : base(cu is null ? "Thêm phụ phí" : "Sửa phụ phí")
    {
        _service = service;
        _maNguoiThucHien = maNguoiThucHien;
        _cu = cu;
        ThemO("Tên phụ phí, sẽ in trên phiếu", _txtTen, nameof(PhuPhi.TenPhuPhi));
        ThemO("Nhóm", _cboNhom, nameof(PhuPhi.Nhom));
        ThemO("Cách tính", _cboLoai, nameof(PhuPhi.Loai));
        _lblGiaTri = ThemO("", _txtGiaTri, nameof(PhuPhi.GiaTri));
        HoanTat();

        _cboLoai.SelectedIndex = (int)(cu?.Loai ?? LoaiGiaTri.SoTien);
        if (cu is not null)
        {
            _txtTen.Text = cu.TenPhuPhi;
            _cboNhom.SelectedIndex = (int)cu.Nhom;
            _txtGiaTri.LaPhanTram = cu.Loai == LoaiGiaTri.PhanTram;
            _txtGiaTri.Text = TenKhuyenMai.GhiGiaTri(cu.Loai, cu.GiaTri);
        }
        _cboLoai.SelectedIndexChanged += (_, _) => CapNhatTheoLoai();
        CapNhatTheoLoai();
    }

    private void CapNhatTheoLoai()
    {
        _lblGiaTri.Text = TenKhuyenMai.NhanGiaTri(Loai);
        _txtGiaTri.LaPhanTram = Loai == LoaiGiaTri.PhanTram;
    }

    private LoaiGiaTri Loai => (LoaiGiaTri)_cboLoai.SelectedIndex;

    protected override Func<LoiNhapLieu?> ChuanBiLuu()
    {
        var moi = new PhuPhi
        {
            MaPhuPhi = _cu?.MaPhuPhi ?? 0,
            TenPhuPhi = _txtTen.Text,
            Nhom = (NhomPhuPhi)_cboNhom.SelectedIndex,
            Loai = Loai,
            GiaTri = TenKhuyenMai.DocGiaTri(Loai, _txtGiaTri.Text),
            TrangThai = _cu?.TrangThai ?? true,
            PhienBan = _cu?.PhienBan ?? []
        };
        return () => _service.LuuPhuPhi(_maNguoiThucHien, moi);
    }
}
