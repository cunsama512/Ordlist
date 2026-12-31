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
    private readonly CheckBox[] _chkLoaiDon = [.. Enum.GetValues<LoaiDon>().Select(l => new CheckBox
    {
        AutoSize = true, Text = l.TenHienThi(), Margin = new Padding(0, 2, 18, 0)
    })];
    private LoaiDonApDung _apDungPhiKhac;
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
        var oLoaiDon = new FlowLayoutPanel { WrapContents = false };
        oLoaiDon.Controls.AddRange(_chkLoaiDon);
        ThemO("Thu ở loại đơn", oLoaiDon, nameof(PhuPhi.ApDung));
        HoanTat();

        _cboLoai.SelectedIndex = (int)(cu?.Loai ?? LoaiGiaTri.SoTien);
        if (cu is not null)
        {
            _txtTen.Text = cu.TenPhuPhi;
            _cboNhom.SelectedIndex = (int)cu.Nhom;
            _txtGiaTri.LaPhanTram = cu.Loai == LoaiGiaTri.PhanTram;
            _txtGiaTri.Text = TenKhuyenMai.GhiGiaTri(cu.Loai, cu.GiaTri);
        }
        if (cu is { Nhom: NhomPhuPhi.Khac })
            ApDung = cu.ApDung;
        CapNhatTheoNhom();
        _cboNhom.SelectedIndexChanged += (_, _) => CapNhatTheoNhom();
        _cboLoai.SelectedIndexChanged += (_, _) => CapNhatTheoLoai();
        CapNhatTheoLoai();
    }

    private void CapNhatTheoLoai()
    {
        _lblGiaTri.Text = TenKhuyenMai.NhanGiaTri(Loai);
        _txtGiaTri.LaPhanTram = Loai == LoaiGiaTri.PhanTram;
    }

    /// <summary>Phí giao hàng chỉ có ở đơn giao hàng nên khóa các ô chọn. Quay lại nhóm khác thì trả lại các ô đã đánh dấu.</summary>
    private void CapNhatTheoNhom()
    {
        var phiGiao = _cboNhom.SelectedIndex == (int)NhomPhuPhi.GiaoHang;
        if (phiGiao && _chkLoaiDon[0].Enabled)
            (_apDungPhiKhac, ApDung) = (ApDung, LoaiDonApDung.GiaoHang);
        else if (!phiGiao && !_chkLoaiDon[0].Enabled)
            ApDung = _apDungPhiKhac;
        foreach (var chk in _chkLoaiDon)
            chk.Enabled = !phiGiao;
    }

    private LoaiDonApDung ApDung
    {
        get => Enum.GetValues<LoaiDon>().Where(l => _chkLoaiDon[(int)l].Checked)
            .Aggregate(LoaiDonApDung.KhongCo, (gop, l) => gop | l.ThanhApDung());
        set
        {
            foreach (var l in Enum.GetValues<LoaiDon>())
                _chkLoaiDon[(int)l].Checked = value.Gom(l);
        }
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
            ApDung = ApDung,
            TrangThai = _cu?.TrangThai ?? true,
            PhienBan = _cu?.PhienBan ?? []
        };
        return () => _service.LuuPhuPhi(_maNguoiThucHien, moi);
    }
}
