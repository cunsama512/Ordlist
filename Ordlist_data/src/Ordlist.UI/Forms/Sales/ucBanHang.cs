using Ordlist.Business;
using Ordlist.Business.Services;
using Ordlist.Core.BanHang;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.UI.Forms.Main;
using Ordlist.UI.Forms.Shifts;
using Ordlist.UI.Controls;
using Ordlist.UI.Printing;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Sales;

/// <summary>Lên đơn: thẻ món và combo bên trái, đơn đang lập bên phải.</summary>
public class ucBanHang : TrangCoSo, INhanThayDoi
{
    private const int RongDon = 486, RongDonItNhat = 404;
    private const int RongNhom = 172;
    private const int NhomTatCa = 0, NhomCombo = -1;
    private const string GoiYTim = "Tìm món, gõ không dấu cũng được, Enter để thêm";

    private readonly DonHangService _service;
    private readonly ThucDonService _thucDonService;
    private readonly CaLamService _caLam;
    private readonly NguoiDung _nguoiDung;
    private readonly PhienBanHang _phien;
    private readonly XuatPhieu _xuatPhieu;

    private readonly TextBox _txtTim = new();
    private readonly Button _btnConHet = new();
    private readonly Label _lblConHet = new();
    private readonly FlowLayoutPanel _pnlNhom = new();
    private readonly FlowLayoutPanel _pnlThe = new();
    private readonly FlowLayoutPanel _pnlChonNhanh = new();
    private readonly Label _lblTrangThai = new();
    private readonly KhungThe _pnlDon = new();
    private readonly Panel _pnlBenPhai = new();
    private readonly KhungO _khungTim;
    private readonly Label _lblTieuDeDon = new();
    private readonly RadioButton[] _nutLoai;
    private readonly TableLayoutPanel _pnlKhach = new();
    private readonly TextBox _txtDienThoai = new();
    private readonly TextBox _txtTenKhach = new();
    private readonly TextBox _txtDiaChi = new();
    private readonly Panel _pnlDong = new();
    private readonly Label _lblTrong = new();
    private readonly TableLayoutPanel _pnlTien = new();
    private readonly TextBox _txtGhiChu = new();
    private readonly ComboBox _cboMaGiam = new();
    private readonly Button _btnPhuPhi = new();
    private readonly Label _lblChiTietTien = new();
    private readonly Label _lblTong = new();
    private readonly Button _btnMoi = new();
    private readonly Button _btnLuuNhap = new();
    private readonly Button _btnGuiBep = new();
    private readonly Button _btnThanhToan = new();
    private readonly ToolTip _toolTip = new();

    private readonly Dictionary<int, TheMonControl> _theMon = [];
    private readonly Dictionary<int, TheMonControl> _theCombo = [];
    private readonly Dictionary<int, Image> _anh = [];
    private ThucDonBanHang? _thucDon;
    private DonHang _don = new();
    private int _nhomDangChon = NhomTatCa;
    private Size _coThe = new(200, 96);
    private (bool ThanhCot, bool MotHang) _kieuNhom;
    private DongMon? _vuaThem; // Dòng chứa món vừa bấm thêm, để bấm nhanh trạng thái cho đúng một phần đó.
    private bool _dangNap;
    private bool _dangLamMoi;
    private bool _canLamMoi = true; // Thực đơn trên màn hình có thể đã cũ. Chỉ hết khi tải lại xong.
    private bool _dangXuLy;
    private bool _dangChinhConHet; // Bấm vào thẻ thì đổi Còn/Hết, không thêm vào đơn.
    private readonly HashSet<int> _monDangDoi = [];
    private int _luotDoiConHet;
    private (string So, string Ten, string DiaChi)? _khachTuDien;

    public ucBanHang(DonHangService service, ThucDonService thucDonService, CaLamService caLam, NguoiDung nguoiDung, PhienBanHang phien)
    {
        _service = service;
        _thucDonService = thucDonService;
        _caLam = caLam;
        _nguoiDung = nguoiDung;
        _phien = phien;
        _xuatPhieu = new XuatPhieu(service, nguoiDung.VaiTro);

        _khungTim = new KhungO(_txtTim);

        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1180, 620);
        _nutLoai = Enum.GetValues<LoaiDon>().Select(TaoNutLoai).ToArray();
        var pnlTrai = TaoBenTrai();
        TaoBenPhai();
        Controls.AddRange([pnlTrai, _pnlBenPhai]);
        ResumeLayout(false);
        PerformLayout();

        _pnlDon.Enabled = false;
    }

    private bool DuocThuTien => DonHangService.DuocThuTien(_nguoiDung.VaiTro);
    private bool DuocDoiConHet => _nguoiDung.VaiTro is VaiTro.ChuQuan or VaiTro.ThuNgan;

    // ----- Dựng giao diện -----

    private Panel TaoBenTrai()
    {
        var pnl = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14, 4, 8, 6) };

        var hangTim = new Panel { Dock = DockStyle.Top, Height = 44 };
        _khungTim.Dock = DockStyle.Fill;
        hangTim.Controls.Add(_khungTim);
        if (DuocDoiConHet)
        {
            DatNut(_btnConHet, "Còn/Hết món", 44, () => DatChinhConHet(!_dangChinhConHet));
            _btnConHet.Dock = DockStyle.Right;
            _btnConHet.Width = 148;
            NutBo.DatHinh(_btnConHet, BieuTuong.ConHet);
            _toolTip.SetToolTip(_btnConHet, "Đổi món còn hàng hoặc hết hàng");
            hangTim.Controls.Add(new Panel { Dock = DockStyle.Right, Width = 8 });
            hangTim.Controls.Add(_btnConHet);
        }
        _lblConHet.Dock = DockStyle.Top;
        _lblConHet.Height = 32;
        _lblConHet.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblConHet.TextAlign = ContentAlignment.BottomLeft;
        _lblConHet.AutoEllipsis = true;
        _lblConHet.Text = "Bấm vào món để đổi Còn/Hết";
        _lblConHet.Visible = false;
        _txtTim.Font = new Font("Segoe UI", 12F);
        _txtTim.PlaceholderText = GoiYTim;
        _txtTim.TextChanged += (_, _) => LocThe();
        _txtTim.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Enter)
                return;
            e.SuppressKeyPress = true; // Không để Windows kêu "ding".
            ThemKetQuaDauTien();
        };

        _pnlNhom.Dock = DockStyle.Top;
        _pnlNhom.AutoSize = true;
        _pnlNhom.Padding = new Padding(0, 10, 0, 4);

        _pnlThe.Dock = DockStyle.Fill;
        _pnlThe.AutoScroll = true;
        _pnlThe.Padding = new Padding(0, 10, 0, 0);
        _pnlThe.ClientSizeChanged += (_, _) => XepThe();
        pnl.SizeChanged += (_, _) => XepNhom(pnl.Size);

        _lblTrangThai.Dock = DockStyle.Bottom;
        _lblTrangThai.Height = 24;
        _lblTrangThai.Font = new Font("Segoe UI", 9F);
        _lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
        _lblTrangThai.Text = "Đang tải thực đơn...";

        _pnlChonNhanh.Dock = DockStyle.Bottom;
        _pnlChonNhanh.AutoSize = true;
        _pnlChonNhanh.Padding = new Padding(0, 6, 0, 0);
        _pnlChonNhanh.Visible = false;

        pnl.Controls.AddRange([_pnlThe, _pnlNhom, _lblConHet, hangTim, _pnlChonNhanh, _lblTrangThai]);
        return pnl;
    }

    private void TaoBenPhai()
    {
        _pnlBenPhai.Dock = DockStyle.Right;
        _pnlBenPhai.Width = RongDon;
        _pnlBenPhai.Padding = new Padding(4, 4, 12, 10);
        _pnlDon.Padding = new Padding(14, 10, 14, 12);
        _pnlBenPhai.Controls.Add(_pnlDon);

        var pnlTieuDe = new Panel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(0, 0, 0, 6) };
        _lblTieuDeDon.Dock = DockStyle.Fill;
        _lblTieuDeDon.TextAlign = ContentAlignment.MiddleLeft;
        _lblTieuDeDon.AutoEllipsis = true;
        _lblTieuDeDon.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _lblTieuDeDon.UseMnemonic = false;

        DatNut(_btnMoi, "Đơn mới", 44, TaoDonMoi);
        _btnMoi.Dock = DockStyle.Right;
        _btnMoi.Width = 110;
        _toolTip.SetToolTip(_btnMoi, "Phím F2");
        pnlTieuDe.Controls.AddRange([_lblTieuDeDon, _btnMoi]);

        var pnlLoai = new TableLayoutPanel { Dock = DockStyle.Top, Height = 50, ColumnCount = 3 };
        foreach (var nut in _nutLoai)
        {
            pnlLoai.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            pnlLoai.Controls.Add(nut);
        }

        _pnlKhach.Dock = DockStyle.Top;
        _pnlKhach.AutoSize = true;
        _pnlKhach.ColumnCount = 2;
        _pnlKhach.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        _pnlKhach.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        DatONhap(_txtDienThoai, 20, () => _don.SoDienThoai = _txtDienThoai.Text);
        DatONhap(_txtTenKhach, 100, () => _don.TenKhach = _txtTenKhach.Text);
        DatONhap(_txtDiaChi, 250, () => _don.BanHoacDiaChi = _txtDiaChi.Text);
        _pnlKhach.Controls.Add(_txtDienThoai, 0, 0);
        _pnlKhach.Controls.Add(_txtTenKhach, 1, 0);
        _pnlKhach.Controls.Add(_txtDiaChi, 0, 1);
        _pnlKhach.SetColumnSpan(_txtDiaChi, 2);
        _txtDienThoai.TextChanged += async (_, _) => await TuDienKhachAsync();

        _pnlDong.Dock = DockStyle.Fill;
        _pnlDong.AutoScroll = true;
        _lblTrong.Dock = DockStyle.Fill;
        _lblTrong.TextAlign = ContentAlignment.MiddleCenter;
        _lblTrong.Font = new Font("Segoe UI", 10F);
        _lblTrong.Text = "Bấm vào món bên trái để thêm vào đơn";

        TaoPhanTien();
        _pnlDon.Controls.AddRange([_pnlDong, _pnlTien, _pnlKhach, pnlLoai, pnlTieuDe]);
    }

    private void TaoPhanTien()
    {
        _pnlTien.Dock = DockStyle.Bottom;
        _pnlTien.AutoSize = true;
        _pnlTien.ColumnCount = 6;
        for (var i = 0; i < 6; i++)
            _pnlTien.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / 6));
        _pnlTien.Padding = new Padding(0, 6, 0, 0);

        DatONhap(_txtGhiChu, 300, () => _don.GhiChu = _txtGhiChu.Text);
        _txtGhiChu.PlaceholderText = "Ghi chú cho cả đơn";
        ThemO(_txtGhiChu, 0, 0, 6);

        _cboMaGiam.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboMaGiam.Dock = DockStyle.Fill;
        _cboMaGiam.Font = new Font("Segoe UI", 11F);
        _cboMaGiam.AccessibleName = "Mã giảm giá";
        _cboMaGiam.DropDownWidth = 400;
        // Tự vẽ để mỗi dòng đủ cao cho ngón tay.
        _cboMaGiam.DrawMode = DrawMode.OwnerDrawFixed;
        _cboMaGiam.ItemHeight = LogicalToDeviceUnits(38);
        _cboMaGiam.DrawItem += (_, e) =>
        {
            e.DrawBackground();
            if (e.Index >= 0)
                TextRenderer.DrawText(e.Graphics, _cboMaGiam.GetItemText(_cboMaGiam.Items[e.Index]), e.Font, e.Bounds, e.ForeColor,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        };
        _cboMaGiam.SelectedIndexChanged += (_, _) =>
        {
            if (_dangNap)
                return;
            _don.MaGiam = (_cboMaGiam.SelectedItem as MucMaGiam)?.Ma;
            DaSua();
        };
        ThemO(_cboMaGiam, 0, 1, 3);
        DatNut(_btnPhuPhi, "Phụ phí", 44, MoPhuPhi);
        ThemO(_btnPhuPhi, 3, 1, 3);

        _lblChiTietTien.AutoSize = true;
        _lblChiTietTien.Dock = DockStyle.Fill;
        _lblChiTietTien.Font = new Font("Segoe UI", 9.5F);
        _lblChiTietTien.UseMnemonic = false;
        ThemO(_lblChiTietTien, 0, 2, 3);
        _lblTong.AutoSize = true;
        _lblTong.Dock = DockStyle.Fill;
        _lblTong.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        _lblTong.TextAlign = ContentAlignment.BottomRight;
        ThemO(_lblTong, 3, 2, 3);

        DatNut(_btnLuuNhap, DuocThuTien ? "Lưu đơn" : "Lưu nháp", 54, async () => await LuuNhapAsync());
        DatNut(_btnGuiBep, "Gửi bếp", 54, async () => await GuiBepAsync());
        DatNut(_btnThanhToan, "Thanh toán", 54, async () => await ThanhToanAsync());
        NutBo.DatHinh(_btnMoi, BieuTuong.Them);
        NutBo.DatHinh(_btnLuuNhap, BieuTuong.Luu);
        NutBo.DatHinh(_btnGuiBep, BieuTuong.PhieuBep);
        _btnThanhToan.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _toolTip.SetToolTip(_btnThanhToan, "Phím F9");
        if (DuocThuTien)
        {
            // Quầy chỉ thu tiền. Bếp nhận món qua Phục vụ, lúc thanh toán, hoặc lúc lưu đơn giao hàng.
            ThemO(_btnLuuNhap, 0, 3, 3);
            ThemO(_btnThanhToan, 3, 3, 3);
        }
        else
        {
            ThemO(_btnLuuNhap, 0, 3, 3);
            ThemO(_btnGuiBep, 3, 3, 3);
        }

        void ThemO(Control o, int cot, int dong, int soCot)
        {
            _pnlTien.Controls.Add(o, cot, dong);
            _pnlTien.SetColumnSpan(o, soCot);
        }
    }

    private RadioButton TaoNutLoai(LoaiDon loai)
    {
        var nut = new RadioButton
        {
            Appearance = Appearance.Button, Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Margin = new Padding(2, 2, 2, 2), Text = loai.TenHienThi(), TextAlign = ContentAlignment.MiddleCenter
        };
        NutBo.DatHinh(nut, loai switch
        {
            LoaiDon.TaiCho => BieuTuong.TaiQuan,
            LoaiDon.MangDi => BieuTuong.MangDi,
            _ => BieuTuong.GiaoHang
        });
        nut.CheckedChanged += (_, _) =>
        {
            if (_dangNap || !nut.Checked)
                return;
            _don.LoaiDon = loai;
            // Mã giao hàng và địa chỉ không dùng được cho loại đơn khác.
            if (loai != LoaiDon.GiaoHang && _don.MaGiam is { ChiGiaoHang: true })
                _don.MaGiam = null;
            _don.BanHoacDiaChi = null;
            HienDon();
            DaSua();
        };
        return nut;
    }

    private void DatONhap(TextBox o, int toiDa, Action ghi)
    {
        o.Dock = DockStyle.Fill;
        o.Font = new Font("Segoe UI", 10F);
        o.BorderStyle = BorderStyle.FixedSingle;
        o.MaxLength = toiDa;
        o.TextChanged += (_, _) =>
        {
            if (_dangNap)
                return;
            ghi();
            _phien.ChuaLuu = true;
        };
    }

    private static void DatNut(Button nut, string chu, int cao, Action thaoTac)
    {
        nut.Dock = DockStyle.Fill;
        nut.Height = cao;
        nut.FlatStyle = FlatStyle.Flat;
        nut.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        nut.Text = chu;
        nut.Click += (_, _) => thaoTac();
    }

    // ----- Phím tắt, frmMain gọi vào. PerformClick tự bỏ qua khi nút đang khóa -----

    public void BamDonMoi()
    {
        _btnMoi.PerformClick();
        VaoOTim();
    }

    /// <summary>Đưa con trỏ vào ô tìm để gõ món được ngay.</summary>
    public void VaoOTim()
    {
        _txtTim.Clear();
        _txtTim.Focus();
    }

    public void BamThanhToan()
    {
        if (DuocThuTien)
            _btnThanhToan.PerformClick();
    }

    /// <summary>Esc lùi từng bước: xóa chữ đang tìm, về ô tìm, rồi mới để frmMain quay lại mục trước.</summary>
    protected override bool ProcessDialogKey(Keys keyData)
    {
        if (keyData != Keys.Escape || (_txtTim.TextLength == 0 && _txtTim.Focused))
        {
            if (keyData != Keys.Escape || !_dangChinhConHet)
                return base.ProcessDialogKey(keyData);
            DatChinhConHet(false);
            return true;
        }
        VaoOTim();
        return true;
    }

    /// <summary>Cửa sổ hẹp thì phần đơn nhỏ lại, để bên trái vẫn đủ chỗ cho hai cột món.</summary>
    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        _pnlBenPhai.Width = Math.Clamp(Width * 42 / 100, LogicalToDeviceUnits(RongDonItNhat), LogicalToDeviceUnits(RongDon));
    }

    /// <summary>
    /// Đủ rộng thì các nhóm món xếp thành cột bên trái, hẹp thì xếp thành các hàng phía trên.
    /// Vừa hẹp vừa thấp thì chỉ một hàng cuộn ngang, để còn chỗ cho món.
    /// </summary>
    private void XepNhom(Size co)
    {
        var thanhCot = co.Width >= LogicalToDeviceUnits(690);
        var motHang = !thanhCot && co.Height < LogicalToDeviceUnits(560);
        if ((thanhCot, motHang) == _kieuNhom)
            return;
        _kieuNhom = (thanhCot, motHang);
        _pnlNhom.SuspendLayout();
        _pnlNhom.AutoSize = !thanhCot && !motHang;
        _pnlNhom.AutoScroll = thanhCot || motHang;
        _pnlNhom.WrapContents = _pnlNhom.AutoSize;
        _pnlNhom.FlowDirection = thanhCot ? FlowDirection.TopDown : FlowDirection.LeftToRight;
        _pnlNhom.Dock = thanhCot ? DockStyle.Left : DockStyle.Top;
        if (thanhCot)
            _pnlNhom.Width = LogicalToDeviceUnits(RongNhom);
        else if (motHang)
            _pnlNhom.Height = LogicalToDeviceUnits(58) + SystemInformation.HorizontalScrollBarHeight;
        foreach (Button nut in _pnlNhom.Controls)
            DatCoNutNhom(nut);
        _pnlNhom.ResumeLayout();
    }

    private void DatCoNutNhom(Button nut)
    {
        var thanhCot = _pnlNhom.Dock == DockStyle.Left;
        nut.AutoSize = !thanhCot;
        nut.TextAlign = thanhCot ? ContentAlignment.MiddleLeft : ContentAlignment.MiddleCenter;
        nut.MinimumSize = LogicalToDeviceUnits(new Size(64, 44));
        nut.Size = LogicalToDeviceUnits(new Size(thanhCot ? RongNhom - 18 : 64, 44));
    }

    /// <summary>Chia đều bề ngang cho các thẻ, để không chừa khoảng trống bên phải.</summary>
    private void XepThe()
    {
        var rong = _pnlThe.Width - SystemInformation.VerticalScrollBarWidth - LogicalToDeviceUnits(2);
        var cach = LogicalToDeviceUnits(10);
        var soCot = Math.Max(1, rong / (LogicalToDeviceUnits(TheMonControl.RongItNhat) + cach));
        var co = new Size(rong / soCot - cach, LogicalToDeviceUnits(TheMonControl.Cao));
        if (co.Width <= 0 || co == _coThe)
            return;
        _coThe = co;
        _pnlThe.SuspendLayout();
        foreach (Control the in _pnlThe.Controls)
            the.Size = co;
        _pnlThe.ResumeLayout();
    }

    protected override void ApDungMau(BangMau mau)
    {
        _pnlDon.ApDungMau(mau);
        _khungTim.ApDungMau(mau);
        foreach (var o in new Control[] { _txtDienThoai, _txtTenKhach, _txtDiaChi, _txtGhiChu, _cboMaGiam })
            ToMau.ONhap(o, mau);
        foreach (var nut in new[] { _btnPhuPhi, _btnMoi, _btnLuuNhap, _btnGuiBep })
            ToMau.NutPhu(nut, mau);
        ToMau.NutChinhCoKhoa(DuocThuTien ? _btnThanhToan : _btnGuiBep);
        _lblTrong.ForeColor = _lblChiTietTien.ForeColor = _lblTrangThai.ForeColor = mau.ChuPhu;
        _lblTong.ForeColor = _lblConHet.ForeColor = mau.ChuNhanManh;
        ToMauNutConHet();
        ToMauNhom();
        ToMauLoai();
        foreach (Control the in _pnlThe.Controls)
            the.Invalidate();
        VeDong();
    }

    // ----- Tải và làm mới thực đơn -----

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        await LamMoiAsync();
        await TaiAnhAsync();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _toolTip.Dispose();
            foreach (var anh in _anh.Values)
                anh.Dispose();
        }
        base.Dispose(disposing);
    }

    public async void DaHoi(bool coDoi)
    {
        _canLamMoi |= coDoi;
        if (_canLamMoi)
            await LamMoiAsync();
    }

    public void MatKetNoi(string thongBao)
    {
        _lblTrangThai.ForeColor = GiaoDien.Mau.Loi;
        _lblTrangThai.Text = $"{thongBao} Đơn đang lập vẫn được giữ, ứng dụng đang tự thử lại.";
    }

    /// <summary>Tải lại thực đơn. Mất kết nối hoặc đang bận thì giữ nguyên màn hình, lần hỏi sau thử lại.</summary>
    private async Task LamMoiAsync()
    {
        if (_dangLamMoi || _dangXuLy)
            return;
        _dangLamMoi = true;
        var luot = _luotDoiConHet;
        _canLamMoi = false; // Đặt trước khi đọc: có thay đổi mới trong lúc đọc thì vẫn được tải thêm lần nữa.
        try
        {
            var moi = await Task.Run(_service.LayThucDon);
            // Vừa đổi Còn/Hết trong lúc đọc thì bản đọc được có thể đã cũ, chờ lượt sau.
            if (IsDisposed || luot != _luotDoiConHet)
            {
                _canLamMoi = true;
                return;
            }
            NhanThucDon(moi);
            _lblTrangThai.ForeColor = GiaoDien.Mau.ChuPhu;
            _lblTrangThai.Text = $"{moi.Mon.Count} món, {moi.Combo.Count} combo. Tự cập nhật khi có thay đổi.";
        }
        catch (Exception ex) when (HopThoai.LaLoiDaBiet(ex))
        {
            _canLamMoi = true;
            if (!IsDisposed)
                MatKetNoi(ex.Message);
        }
        finally
        {
            _dangLamMoi = false;
        }
    }

    private void NhanThucDon(ThucDonBanHang moi)
    {
        var cu = _thucDon;
        _thucDon = moi;

        if (cu is null || !cu.Nhom.SequenceEqual(moi.Nhom))
        {
            VeNhom();
            VeChonNhanh();
        }
        // Chỉ dựng lại thẻ khi thêm bớt món; đổi giá hay Còn/Hết thì sửa ngay trên thẻ.
        if (cu is null || !cu.Mon.Select(m => (m.MaMonAn, m.MaDanhMuc)).SequenceEqual(moi.Mon.Select(m => (m.MaMonAn, m.MaDanhMuc)))
                       || !cu.Combo.Select(c => c.MaCombo).SequenceEqual(moi.Combo.Select(c => c.MaCombo)))
            VeThe();
        foreach (var mon in moi.Mon)
            _theMon[mon.MaMonAn].DatDuLieu(mon.TenMonAn, mon.DonGia, mon.ConHang);
        foreach (var combo in moi.Combo)
        {
            _theCombo[combo.MaCombo].DatDuLieu(combo.TenCombo, combo.GiaBan, combo.ConHang);
            _toolTip.SetToolTip(_theCombo[combo.MaCombo], string.Join("\n", combo.Mon.Select(m => $"{m.SoLuong} × {m.TenMonAn}")));
        }
        LocThe();

        if (cu is null)
        {
            if (_phien.Don is null)
                _phien.Mo(new DonHang { TyLeVat = moi.Quan.TyLeVat });
            _don = _phien.Don!;
            _pnlDon.Enabled = true;
            HienDon();
        }
        else if (!cu.MaGiam.SequenceEqual(moi.MaGiam) && !_cboMaGiam.DroppedDown)
            HienMaGiam();
    }

    private async Task TaiAnhAsync()
    {
        try
        {
            var canh = LogicalToDeviceUnits(TheMonControl.Cao) * 2;
            var anh = await Task.Run(() => _service.LayAnhMon()
                .Select(a => (a.Key, Anh: AnhTuDuLieu.Doc(a.Value, canh))).Where(a => a.Anh is not null).ToList());
            foreach (var (ma, hinh) in anh)
            {
                if (IsDisposed)
                {
                    hinh!.Dispose();
                    continue;
                }
                _anh[ma] = hinh!;
                if (_theMon.TryGetValue(ma, out var the))
                    the.DatAnh(hinh);
            }
            if (!IsDisposed)
                DatAnhCombo();
        }
        catch (Exception ex) when (HopThoai.LaLoiDaBiet(ex))
        {
            // Thiếu ảnh vẫn bán được; trạng thái kết nối đã báo ở thanh dưới.
        }
    }

    /// <summary>Combo chưa có ảnh riêng nên mượn ảnh của món đắt nhất có ảnh, để lẩu không hiện hình lon nước.</summary>
    private void DatAnhCombo()
    {
        foreach (var combo in _thucDon?.Combo ?? [])
            _theCombo[combo.MaCombo].DatAnh(combo.Mon.OrderByDescending(m => m.DonGia).Select(m => _anh.GetValueOrDefault(m.MaMonAn)).FirstOrDefault(a => a is not null));
    }

    // ----- Bên trái: nhóm và thẻ -----

    private void VeNhom()
    {
        if (_nhomDangChon > 0 && _thucDon!.Nhom.All(n => n.MaDanhMuc != _nhomDangChon))
            _nhomDangChon = NhomTatCa;
        XoaCon(_pnlNhom);
        foreach (var (ma, ten) in new[] { (NhomTatCa, "Tất cả"), (NhomCombo, "Combo") }
                     .Concat(_thucDon!.Nhom.Select(n => (n.MaDanhMuc, n.Ten))))
        {
            var nut = new Button
            {
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F),
                Margin = new Padding(0, 0, 8, 8),
                Tag = ma, Text = ten, UseMnemonic = false
            };
            nut.Click += (_, _) =>
            {
                _nhomDangChon = ma;
                ToMauNhom();
                LocThe();
            };
            DatCoNutNhom(nut);
            _pnlNhom.Controls.Add(nut);
        }
        ToMauNhom();
    }

    private void ToMauNhom()
    {
        foreach (Button nut in _pnlNhom.Controls)
        {
            nut.Enabled = !_dangChinhConHet || (int)nut.Tag! != NhomCombo;
            if ((int)nut.Tag! == _nhomDangChon)
                ToMau.NutChinh(nut, GiaoDien.Mau);
            else
                ToMau.NutPhu(nut, GiaoDien.Mau);
        }
    }

    // ----- Đổi Còn/Hết ngay trên thẻ món, chỉ Chủ quán và Thu ngân -----

    /// <summary>Combo không có Còn/Hết riêng, nên trong lúc chỉnh chỉ hiện món.</summary>
    private void DatChinhConHet(bool bat)
    {
        if (_thucDon is null || bat == _dangChinhConHet)
            return;
        _dangChinhConHet = bat;
        if (bat && _nhomDangChon == NhomCombo)
            _nhomDangChon = NhomTatCa;
        _lblConHet.Visible = bat;
        _btnConHet.Text = bat ? "Xong" : "Còn/Hết món";
        NutBo.DatHinh(_btnConHet, bat ? BieuTuong.Dung : BieuTuong.ConHet);
        _txtTim.PlaceholderText = bat ? "Tìm món cần đổi Còn hoặc Hết" : GoiYTim;
        foreach (var the in _theMon.Values)
            the.ChinhConHet = bat;
        ToMauNutConHet();
        ToMauNhom();
        LocThe();
    }

    private void ToMauNutConHet()
    {
        if (_dangChinhConHet)
            ToMau.NutChinh(_btnConHet, GiaoDien.Mau);
        else
            ToMau.NutPhu(_btnConHet, GiaoDien.Mau);
    }

    private async Task DoiConHetAsync(int maMonAn)
    {
        // Đang lưu món này thì bỏ qua lần bấm thừa; món khác vẫn bấm được.
        if (_thucDon?.Mon.FirstOrDefault(m => m.MaMonAn == maMonAn) is not { } mon || !_monDangDoi.Add(maMonAn))
            return;
        var conHang = !mon.ConHang;
        try
        {
            await Task.Run(() => _thucDonService.DoiConHang(_nguoiDung.MaNguoiDung, maMonAn, conHang));
            if (IsDisposed)
                return;
            _luotDoiConHet++;
            NhanThucDon(_thucDon.DoiConHang(maMonAn, conHang));
            _lblTrangThai.ForeColor = GiaoDien.Mau.ChuPhu;
            _lblTrangThai.Text = conHang ? $"{mon.TenMonAn} đã còn hàng." : $"{mon.TenMonAn} đã hết hàng. Combo có món này cũng báo hết.";
        }
        catch (Exception ex) when (HopThoai.LaLoiDaBiet(ex))
        {
            if (!IsDisposed)
                HopThoai.BaoLoi(this, ex.Message);
        }
        finally
        {
            _monDangDoi.Remove(maMonAn);
        }
    }

    private void VeThe()
    {
        _pnlThe.SuspendLayout();
        XoaCon(_pnlThe);
        _theMon.Clear();
        _theCombo.Clear();
        foreach (var combo in _thucDon!.Combo)
            _theCombo[combo.MaCombo] = TaoThe(() =>
                DonHangService.ThemCombo(_don, _thucDon.Combo.First(c => c.MaCombo == combo.MaCombo)));
        foreach (var mon in _thucDon.Mon)
        {
            _theMon[mon.MaMonAn] = TaoThe(() => _vuaThem = DonHangService.ThemMon(_don, _thucDon.Mon.First(m => m.MaMonAn == mon.MaMonAn)), mon.MaMonAn);
            _theMon[mon.MaMonAn].ChinhConHet = _dangChinhConHet;
            _theMon[mon.MaMonAn].DatAnh(_anh.GetValueOrDefault(mon.MaMonAn));
        }
        DatAnhCombo();
        _pnlThe.Controls.AddRange([.. _theCombo.Values, .. _theMon.Values]);
        _pnlThe.ResumeLayout();
    }

    /// <param name="maMonAn">null với combo, vì combo không đổi Còn/Hết được.</param>
    private TheMonControl TaoThe(Action them, int? maMonAn = null)
    {
        var the = new TheMonControl { Size = _coThe, Margin = new Padding(0, 0, 10, 10) };
        the.Click += async (_, _) =>
        {
            if (_dangChinhConHet)
            {
                if (maMonAn is { } ma)
                    await DoiConHetAsync(ma);
            }
            else if (!_dangXuLy)
                ThucHien(them, cuonXuongCuoi: true);
        };
        return the;
    }

    private void LocThe()
    {
        if (_thucDon is null)
            return;
        _pnlThe.SuspendLayout();
        foreach (var combo in _thucDon.Combo)
            _theCombo[combo.MaCombo].Visible = DangHien(combo);
        foreach (var mon in _thucDon.Mon)
            _theMon[mon.MaMonAn].Visible = DangHien(mon);
        _pnlThe.ResumeLayout();
    }

    private bool DangHien(ComboBan combo) => !_dangChinhConHet && _nhomDangChon is NhomTatCa or NhomCombo && Chua(combo.TenCombo, _txtTim.Text.Trim());

    private bool DangHien(MonBan mon) =>
        (_nhomDangChon == NhomTatCa || _nhomDangChon == mon.MaDanhMuc) && Chua(mon.TenMonAn, _txtTim.Text.Trim());

    /// <summary>Thêm thẻ còn hàng đầu tiên đang hiện, theo đúng thứ tự trên màn hình.</summary>
    private void ThemKetQuaDauTien()
    {
        if (_thucDon is null || _dangXuLy || _dangChinhConHet || _txtTim.Text.Trim().Length == 0)
            return;
        string ten;
        if (_thucDon.Combo.FirstOrDefault(c => c.ConHang && DangHien(c)) is { } combo)
        {
            ThucHien(() => DonHangService.ThemCombo(_don, combo), cuonXuongCuoi: true);
            ten = combo.TenCombo;
        }
        else if (_thucDon.Mon.FirstOrDefault(m => m.ConHang && DangHien(m)) is { } mon)
        {
            ThucHien(() => _vuaThem = DonHangService.ThemMon(_don, mon), cuonXuongCuoi: true);
            ten = mon.TenMonAn;
        }
        else
        {
            _lblTrangThai.ForeColor = GiaoDien.Mau.Loi;
            _lblTrangThai.Text = "Không có món còn hàng nào khớp với chữ đang tìm.";
            return;
        }
        _txtTim.Clear();
        _lblTrangThai.ForeColor = GiaoDien.Mau.ChuPhu;
        _lblTrangThai.Text = $"Đã thêm {ten}.";
    }

    /// <summary>Tìm không phân biệt hoa thường và dấu: gõ "pho" ra "Phở".</summary>
    private static bool Chua(string ten, string tuKhoa) =>
        tuKhoa.Length == 0 || BoDau(ten).Contains(BoDau(tuKhoa), StringComparison.OrdinalIgnoreCase);

    private static string BoDau(string chu) =>
        string.Concat(chu.Normalize(System.Text.NormalizationForm.FormD)
                .Where(c => char.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark))
            .Replace('đ', 'd').Replace('Đ', 'D');

    /// <summary>Hàng nút trạng thái của món vừa thêm. Món thuộc danh mục không đặt trạng thái thì ẩn cả hàng.</summary>
    private void VeChonNhanh()
    {
        var goiY = _vuaThem is null || _thucDon is null ? [] : _thucDon.TrangThaiGoiY(_vuaThem.MaMonAn);
        if (goiY.Count == 0)
        {
            _pnlChonNhanh.Visible = false;
            return;
        }
        // Cùng các nút thì chỉ tô lại màu, để không nháy và không mất vị trí con trỏ.
        var noiDung = $"{_vuaThem!.MaMonAn}|{_vuaThem.TenMonAn}|{TrangThaiMon.Ghep(goiY)}";
        if (!noiDung.Equals(_pnlChonNhanh.Tag))
        {
            _pnlChonNhanh.Tag = noiDung;
            _pnlChonNhanh.SuspendLayout();
            XoaCon(_pnlChonNhanh);
            _pnlChonNhanh.Controls.Add(new Label
            {
                AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold), Margin = new Padding(0, 12, 8, 0),
                Text = $"{_vuaThem.TenMonAn} vừa thêm:", UseMnemonic = false
            });
            foreach (var y in goiY)
            {
                var nut = new Button
                {
                    AutoSize = true, MinimumSize = LogicalToDeviceUnits(new Size(64, 44)), FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 10F), Margin = new Padding(0, 0, 8, 6), Text = y, UseMnemonic = false
                };
                nut.Click += (_, _) => SauSuKien(() =>
                {
                    if (_vuaThem is { } dong)
                        ThucHien(() => _vuaThem = DonHangService.DoiMotPhan(_don, dong, TrangThaiMon.BatTat(dong.GhiChu, y, goiY)));
                });
                _pnlChonNhanh.Controls.Add(nut);
            }
            _pnlChonNhanh.ResumeLayout();
        }
        foreach (var nut in _pnlChonNhanh.Controls.OfType<Button>())
            if (TrangThaiMon.Co(_vuaThem.GhiChu, nut.Text))
                ToMau.NutChinh(nut, GiaoDien.Mau);
            else
                ToMau.NutPhu(nut, GiaoDien.Mau);
        _pnlChonNhanh.Visible = true;
    }

    // ----- Bên phải: đơn đang lập -----

    /// <summary>Chép toàn bộ đơn lên màn hình.</summary>
    private void HienDon()
    {
        _vuaThem = null;
        _dangNap = true;
        _nutLoai[(int)_don.LoaiDon].Checked = true;
        _txtDienThoai.Text = _don.SoDienThoai ?? string.Empty;
        _txtTenKhach.Text = _don.TenKhach ?? string.Empty;
        _txtDiaChi.Text = _don.BanHoacDiaChi ?? string.Empty;
        _txtGhiChu.Text = _don.GhiChu ?? string.Empty;

        var giaoHang = _don.LoaiDon == LoaiDon.GiaoHang;
        var batBuoc = giaoHang ? " (bắt buộc)" : string.Empty;
        _txtDienThoai.Visible = _txtTenKhach.Visible = _don.LoaiDon != LoaiDon.TaiCho;
        _txtDienThoai.PlaceholderText = "Điện thoại" + batBuoc;
        _txtTenKhach.PlaceholderText = "Tên khách" + batBuoc;
        _txtDiaChi.Visible = _don.LoaiDon != LoaiDon.MangDi;
        _txtDiaChi.PlaceholderText = giaoHang ? "Địa chỉ giao (bắt buộc)" : "Số bàn (không bắt buộc)";
        _lblTieuDeDon.Text = _don.MaDonHang == 0 ? "Đơn đang lập" : $"Đơn {_don.SoThuTu} ({(_don.LaDonCu ? $"đơn cũ, {_don.NgayDat:dd'/'MM}" : _don.DaGuiBep ? "đã gửi bếp" : "nháp")})";
        _dangNap = false;

        HienMaGiam();
        ToMauLoai();
        VeDong();
        HienTien();
    }

    private sealed record MucMaGiam(MaGiam? Ma)
    {
        public override string ToString() => Ma is null ? "Không dùng mã giảm giá" : $"{Ma.MaCode} - {Ma.Ten}";
    }

    private void HienMaGiam()
    {
        _dangNap = true;
        _cboMaGiam.Items.Clear();
        _cboMaGiam.Items.Add(new MucMaGiam(null));
        foreach (var ma in _thucDon!.MaGiam.Where(m => !m.ChiGiaoHang || _don.LoaiDon == LoaiDon.GiaoHang))
            _cboMaGiam.Items.Add(new MucMaGiam(ma));
        var viTri = _cboMaGiam.Items.Cast<MucMaGiam>().ToList().FindIndex(m => m.Ma?.MaGiamGia == _don.MaGiam?.MaGiamGia);
        // Mã vừa bị chủ quán tắt: vẫn hiện trên đơn, lúc lưu sẽ báo và bỏ ra.
        if (viTri < 0)
            viTri = _cboMaGiam.Items.Add(new MucMaGiam(_don.MaGiam));
        _cboMaGiam.SelectedIndex = viTri;
        _dangNap = false;
    }

    private void ToMauLoai()
    {
        var mau = GiaoDien.Mau;
        foreach (var nut in _nutLoai)
            ToMau.NutChon(nut, mau);
    }

    private void VeDong(bool cuonXuongCuoi = false)
    {
        VeChonNhanh();
        var viTri = _pnlDong.AutoScrollPosition;
        _pnlDong.SuspendLayout();
        _pnlDong.Controls.Remove(_lblTrong);
        XoaCon(_pnlDong);

        var dong = new List<Control>();
        foreach (var combo in _don.Combo)
        {
            var moTa = string.Join(", ", combo.Mon.Select(m => $"{m.SoLuong} {m.TenMonAn}" + (m.GhiChu is null ? "" : $" ({m.GhiChu})")));
            dong.Add(TaoDong(new DongDonControl(combo.TenCombo, moTa, "", combo.SoLuong, () => combo.ThanhTien),
                () => combo.SoLuong, so => combo.SoLuong = so, () => _don.Combo.Remove(combo), () => SuaCombo(combo)));
        }
        foreach (var mon in _don.Mon)
            dong.Add(TaoDong(new DongDonControl(mon.TenMonAn, mon.GhiChu, "Thêm trạng thái món", mon.SoLuong, () => mon.ThanhTien),
                () => mon.SoLuong, so => mon.SoLuong = so, () => _don.Mon.Remove(mon), () => SuaMon(mon)));

        if (dong.Count == 0)
            _pnlDong.Controls.Add(_lblTrong);
        // Biết bề ngang trước thì chiều cao từng dòng đúng ngay, không phải xếp lại sau khi thêm.
        foreach (var d in dong)
            d.Width = _pnlDong.ClientSize.Width;
        // Dock Top xếp ngược thứ tự thêm.
        dong.Reverse();
        _pnlDong.Controls.AddRange(dong.ToArray());
        _pnlDong.ResumeLayout();
        _pnlDong.PerformLayout();
        if (cuonXuongCuoi && dong.Count > 0)
            _pnlDong.ScrollControlIntoView(dong[0]);
        else
            _pnlDong.AutoScrollPosition = new Point(-viTri.X, -viTri.Y);
    }

    private DongDonControl TaoDong(DongDonControl dong, Func<int> laySo, Action<int> datSo, Action xoa, Action sua)
    {
        dong.Them += () => SauSuKien(() => ThucHien(() => datSo(Math.Min(laySo() + 1, DonHangService.SoLuongToiDa))));
        dong.Bot += () => SauSuKien(() => ThucHien(() =>
        {
            if (laySo() > 1)
                datSo(laySo() - 1);
            else
                xoa();
        }));
        // Gõ tới đâu tính tiền tới đó mà không vẽ lại dòng, để con trỏ còn nguyên trong ô số.
        dong.DoiSo += so =>
        {
            if (_dangXuLy)
                return;
            datSo(so);
            _phien.ChuaLuu = true;
            HienTien();
        };
        dong.Xoa += () => SauSuKien(() => ThucHien(xoa));
        dong.Sua += () => SauSuKien(sua);
        return dong;
    }

    /// <summary>Các thao tác này hủy chính dòng vừa bấm, nên phải chờ sự kiện bấm chuột xử lý xong.</summary>
    private void SauSuKien(Action thaoTac) => BeginInvoke(() =>
    {
        if (!IsDisposed && !_dangXuLy)
            thaoTac();
    });

    /// <summary>Sửa đơn rồi tính tiền và vẽ lại. Bị từ chối thì báo lý do.</summary>
    private void ThucHien(Action sua, bool cuonXuongCuoi = false)
    {
        _vuaThem = null; // Thao tác khác thì cất hàng bấm nhanh; thêm món sẽ đặt lại.
        try
        {
            sua();
        }
        catch (Exception ex) when (HopThoai.LaLoiDaBiet(ex))
        {
            HopThoai.BaoLoi(this, ex.Message);
        }
        DaSua(cuonXuongCuoi);
    }

    private void DaSua(bool cuonXuongCuoi = false)
    {
        _phien.ChuaLuu = true;
        TinhTienService.Tinh(_don);
        VeDong(cuonXuongCuoi);
        HienTien();
    }

    private void HienTien()
    {
        TinhTienService.Tinh(_don);
        var dong = new List<string> { $"Tạm tính: {TienTe.Tien(_don.TamTinh)}" };
        if (_don.MaGiam is { } ma)
            dong.Add(ma.DuTien(_don.TamTinh)
                ? $"Giảm ({ma.MaCode}): -{TienTe.Tien(_don.TienGiam)}"
                : $"{ma.MaCode} cần đơn từ {TienTe.Tien(ma.DonToiThieu)}");
        if (_don.TongPhuPhi > 0)
            dong.Add($"Phụ phí: {TienTe.Tien(_don.TongPhuPhi)}");
        dong.Add($"VAT {TienTe.PhanTram(_don.TyLeVat)}%: {TienTe.Tien(_don.TienVat)}");
        _lblChiTietTien.Text = string.Join("\n", dong);
        _lblTong.Text = TienTe.Tien(_don.TongTien);

        var soPhi = _don.PhuPhiApDung.Count();
        _btnPhuPhi.Text = soPhi == 0 ? "Thêm phụ phí" : $"Phụ phí ({soPhi})";
        _btnThanhToan.Enabled = _btnGuiBep.Enabled = !_don.Trong;
        // Đơn bếp đã nhận thì mỗi lần sửa phải báo bếp, không lưu lặng lẽ được. Lưu đơn ở quầy tự báo bếp.
        _btnLuuNhap.Enabled = !_don.Trong && (DuocThuTien || !_don.DaGuiBep);
    }

    private void SuaMon(DongMon mon)
    {
        using var form = new frmSuaMon(mon.TenMonAn, mon.SoLuong, mon.GhiChu, _thucDon!.TrangThaiGoiY(mon.MaMonAn));
        if (form.ShowDialog(this) == DialogResult.OK)
            ThucHien(() =>
            {
                mon.SoLuong = form.SoLuong;
                DonHangService.DoiGhiChu(_don, mon, form.TrangThai);
            });
    }

    private void SuaCombo(DongCombo combo)
    {
        using var form = new frmSuaCombo(combo, _thucDon!.TrangThaiGoiY);
        if (form.ShowDialog(this) == DialogResult.OK)
            ThucHien(() =>
            {
                if (form.CoBotMon)
                    DonHangService.BotMonTrongCombo(_don, combo, form.GiuLai);
            });
    }

    private void MoPhuPhi()
    {
        using var form = new frmPhuPhi(_don, _thucDon!.PhuPhi);
        if (form.ShowDialog(this) != DialogResult.OK)
            return;
        // Khoản không hợp loại đơn không hiện trong hộp thoại nhưng vẫn giữ, để đổi lại loại đơn không phải chọn lại.
        var an = _don.PhuPhi.Except(_don.PhuPhiApDung).ToList();
        _don.PhuPhi = [.. form.DaChon.Except(an), .. an];
        DaSua();
    }

    private async Task TuDienKhachAsync()
    {
        var so = _txtDienThoai.Text;
        if (_dangNap || so.Count(char.IsAsciiDigit) < 10)
            return;
        try
        {
            var khach = await Task.Run(() => _service.TimKhach(so));
            // Người dùng đã gõ tiếp hoặc đổi đơn trong lúc chờ thì bỏ kết quả cũ.
            if (khach is null || IsDisposed || _txtDienThoai.Text != so)
                return;
            // Chỉ điền vào ô trống hoặc ô do lần tự điền trước, không đè lên chữ vừa gõ.
            if (_txtTenKhach.TextLength == 0 || _txtTenKhach.Text == _khachTuDien?.Ten)
                _txtTenKhach.Text = khach.HoTen;
            if (_don.LoaiDon == LoaiDon.GiaoHang && (_txtDiaChi.TextLength == 0 || _txtDiaChi.Text == _khachTuDien?.DiaChi))
                _txtDiaChi.Text = khach.DiaChi ?? string.Empty;
            _khachTuDien = (so, _txtTenKhach.Text, _txtDiaChi.Text);
        }
        catch (Exception ex) when (HopThoai.LaLoiDaBiet(ex))
        {
            // Không tra được khách cũ thì nhập tay như bình thường.
        }
    }

    // ----- Lưu và thanh toán -----

    private void TaoDonMoi()
    {
        if (_phien.DongYBo(this))
            MoDonTrong();
    }

    private void MoDonTrong()
    {
        _phien.Mo(new DonHang { TyLeVat = _thucDon!.Quan.TyLeVat });
        _don = _phien.Don!;
        _khachTuDien = null;
        HienDon();
        VaoOTim();
    }

    private async Task LuuNhapAsync()
    {
        if (DuocThuTien)
        {
            await LuuDonAsync();
            return;
        }
        if (await GoiServiceAsync(() => _service.LuuNhap(_don, _nguoiDung.MaNguoiDung)) is not { } daLuu)
            return;
        MoDonTrong();
        _lblTrangThai.ForeColor = GiaoDien.Mau.ChuPhu;
        _lblTrangThai.Text = $"Đã lưu đơn {daLuu.SoThuTu} vào danh sách nháp. Mở lại ở mục Đơn hàng.";
    }

    /// <summary>Nút Lưu đơn ở quầy: service tự quyết có báo bếp không, ở đây chỉ nói rõ cho thu ngân biết.</summary>
    private async Task LuuDonAsync()
    {
        var suaDonDaGui = _don.DaGuiBep;
        if (DonHangService.LuuSeBaoBep(_don) && !await QuaDonTrungAsync())
            return;
        if (await GoiServiceAsync(() => _service.LuuDon(_don, _nguoiDung.MaNguoiDung), "lưu đơn") is not { } daLuu)
            return;
        MoDonTrong();
        _lblTrangThai.ForeColor = GiaoDien.Mau.ChuPhu;
        _lblTrangThai.Text = suaDonDaGui ? $"Đã lưu đơn {daLuu.SoThuTu} và báo bếp phần thay đổi."
            : daLuu.DaGuiBep ? $"Đã lưu đơn {daLuu.SoThuTu} và báo bếp."
            : $"Đã lưu đơn {daLuu.SoThuTu}. Bếp nhận món khi đơn được thu tiền.";
    }

    /// <summary>
    /// Bàn hoặc số điện thoại này đang có đơn khác chưa thu thì hỏi, để bếp không làm hai lần.
    /// False khi dừng lại: người dùng đóng hộp thoại, chuyển sang đơn kia, hoặc không hỏi được CSDL.
    /// </summary>
    private async Task<bool> QuaDonTrungAsync()
    {
        DonTrung? trung = null;
        if (await GoiServiceAsync(() =>
            {
                trung = _service.TimDonTrung(_don, _nguoiDung.MaNguoiDung);
                return _don;
            }) is null)
            return false;
        if (trung is null)
            return true;
        _dangXuLy = true;
        var chon = HopThoai.HoiDonTrung(this, _don, trung);
        _dangXuLy = false;
        if (chon == ChonDonTrung.MoDonDo)
            await ChuyenSangDonAsync(trung.Don.MaDonHang);
        return chon == ChonDonTrung.VanTaoMoi;
    }

    /// <summary>Bỏ phần đang lập, mở đơn đã có và nhắc những món vừa bấm để thêm vào nếu khách gọi thêm thật.</summary>
    private async Task ChuyenSangDonAsync(int maDonHang)
    {
        var cu = _don;
        DonMoRa? mo = null;
        if (await GoiServiceAsync(() => (mo = _service.MoNhap(maDonHang, _nguoiDung.MaNguoiDung)).Don) is null || mo is null)
            return;
        _phien.Mo(mo.Don);
        _don = mo.Don;
        _khachTuDien = null;
        HienDon();
        var cau = $"Đã mở đơn {_don.SoThuTu}.";
        if (PhanChuaLuu(cu) is { Count: > 0 } them)
            cau += $"\n\nCác món bạn vừa lập không nằm trong đơn này. Khách gọi thêm thì hãy thêm lại:\n{string.Join("\n", them)}";
        if (mo.ThayDoi.Count > 0)
            cau += "\n\n" + string.Join("\n", mo.ThayDoi);
        MessageBox.Show(this, cau, "Ordlist", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private static List<string> PhanChuaLuu(DonHang don) =>
        don.Mon.Where(m => m.SoLuong > m.SoLuongDaLuu).Select(m => $"• {m.SoLuong - m.SoLuongDaLuu} x {m.TenMonAn}")
            .Concat(don.Combo.Where(c => c.SoLuong > c.SoLuongDaLuu).Select(c => $"• {c.SoLuong - c.SoLuongDaLuu} x {c.TenCombo}")).ToList();

    private async Task GuiBepAsync()
    {
        var suaDonDaGui = _don.DaGuiBep;
        if (await GoiServiceAsync(() => _service.GuiBep(_don, _nguoiDung.MaNguoiDung), "gửi bếp") is not { } daLuu)
            return;
        MoDonTrong();
        _lblTrangThai.ForeColor = GiaoDien.Mau.ChuPhu;
        _lblTrangThai.Text = $"Đã gửi bếp {(suaDonDaGui ? "phần thay đổi của " : "")}đơn {daLuu.SoThuTu}. Xem đã in chưa ở mục Đơn hàng, cột Bếp.";
    }

    private async Task ThanhToanAsync()
    {
        if (!await QuaDonTrungAsync())
            return;
        // Đối chiếu thực đơn trước, để số tiền trên màn hình thanh toán là số cuối cùng.
        while (true)
        {
            var chuaMoCa = false;
            if (await GoiServiceAsync(() =>
                {
                    try
                    {
                        _service.KiemTraTruocKhiThanhToan(_don, _nguoiDung.MaNguoiDung);
                    }
                    catch (ChuaMoCaException)
                    {
                        chuaMoCa = true;
                    }
                    return _don;
                }, "thanh toán") is null)
                return;
            if (!chuaMoCa)
                break;
            // Hỏi tiền đầu ca ngay tại đây, đơn đang lập giữ nguyên. Đóng hộp thoại thì quay về đơn.
            if (!MoCa(this))
                return;
        }

        _dangXuLy = true;
        DonHang? daTra;
        bool donDaDoi;
        using (var form = new frmThanhToan(_service, _don, _nguoiDung.MaNguoiDung, MoCa))
        {
            form.ShowDialog(this);
            daTra = form.KetQua;
            donDaDoi = form.DonDaDoi;
        }
        _dangXuLy = false;
        if (donDaDoi)
        {
            await TaiLaiDonAsync();
            return;
        }
        if (daTra is null)
        {
            HienDon();
            return;
        }
        MoDonTrong();
        await _xuatPhieu.HoiSauThanhToanAsync(this, daTra);
    }

    private bool MoCa(IWin32Window chuSoHuu)
    {
        var dangXuLy = _dangXuLy; // Gọi từ hộp thoại thanh toán thì vẫn đang xử lý.
        _dangXuLy = true;
        using var form = new frmMoCa(_caLam, _nguoiDung.MaNguoiDung);
        var daMo = form.ShowDialog(chuSoHuu) == DialogResult.OK;
        _dangXuLy = dangXuLy;
        return daMo;
    }

    /// <summary>Gọi service trên luồng nền, khóa đơn trong lúc chờ. Bị từ chối thì báo lý do và trả null.</summary>
    /// <param name="viecDangLam">Dùng trong câu hỏi khi đơn có món đã hết. Nhân viên đồng ý thì gọi lại.</param>
    private async Task<DonHang?> GoiServiceAsync(Func<DonHang> thaoTac, string viecDangLam = "tiếp tục")
    {
        if (_dangXuLy)
            return null;
        _dangXuLy = true;
        _pnlDon.Enabled = false;
        // Mạng chập chờn có thể phải chờ lâu, nên nói rõ là app đang làm.
        _lblTrangThai.ForeColor = GiaoDien.Mau.ChuPhu;
        _lblTrangThai.Text = "Đang kiểm tra và lưu, vui lòng chờ...";
        string? loi = null;
        MonHetException? monHet = null;
        string? matKetNoi = null;
        var donDaDoi = false;
        DonHang? ketQua = null;
        try
        {
            ketQua = await Task.Run(thaoTac);
        }
        catch (MonHetException ex)
        {
            monHet = ex;
        }
        catch (DonDaDoiException)
        {
            donDaDoi = true;
        }
        catch (LoiCsdlException ex)
        {
            matKetNoi = ex.Message;
        }
        catch (Exception ex) when (HopThoai.LaLoiDaBiet(ex))
        {
            loi = ex.Message;
        }
        _dangXuLy = false;
        if (IsDisposed)
            return null;
        _pnlDon.Enabled = true;
        _lblTrangThai.Text = string.Empty;
        // Service có thể đã cập nhật giá, VAT hoặc mã giảm trong đơn.
        HienDon();
        if (monHet is not null)
        {
            _dangXuLy = true; // Không cho đồng hồ làm mới hay phím tắt chen vào lúc đang hỏi.
            var dongY = HopThoai.VanBanMonHet(this, _don, monHet, viecDangLam);
            _dangXuLy = false;
            if (dongY)
                return await GoiServiceAsync(thaoTac, viecDangLam);
            await LamMoiAsync();
        }
        if (matKetNoi is not null)
        {
            _dangXuLy = true;
            var thuLai = frmThuLai.Hoi(this, matKetNoi);
            _dangXuLy = false;
            return thuLai ? await GoiServiceAsync(thaoTac, viecDangLam) : null;
        }
        if (donDaDoi)
            await TaiLaiDonAsync();
        if (loi is not null)
        {
            HopThoai.BaoLoi(this, loi);
            await LamMoiAsync();
        }
        return ketQua;
    }

    /// <summary>Máy khác đã lưu đơn này trước. Bỏ bản đang sửa, mở bản mới nhất và nhắc những món vừa thêm mà chưa lưu.</summary>
    private async Task TaiLaiDonAsync()
    {
        if (_dangXuLy)
            return;
        var cu = _don;
        _dangXuLy = true;
        _pnlDon.Enabled = false;
        DonMoRa? moi = null;
        string? loi = null;
        var conKetNoi = true;
        try
        {
            moi = await Task.Run(() => _service.MoNhap(cu.MaDonHang, _nguoiDung.MaNguoiDung));
        }
        catch (Exception ex) when (HopThoai.LaLoiDaBiet(ex))
        {
            loi = ex.Message;
            conKetNoi = ex is not LoiCsdlException;
        }
        _dangXuLy = false;
        if (IsDisposed)
            return;
        _pnlDon.Enabled = true;
        if (moi is null && !conKetNoi)
        {
            // Giữ đơn đang sửa. Lần lưu sau sẽ lại nhận ra đơn đã đổi rồi tải lại.
            HienDon();
            HopThoai.BaoLoi(this, loi!);
            return;
        }

        if (moi is not null)
        {
            _phien.Mo(moi.Don);
            _don = moi.Don;
            _khachTuDien = null;
            HienDon();
        }
        else
            MoDonTrong(); // Đơn đã thanh toán, đi giao hoặc hủy ở máy khác.

        var them = PhanChuaLuu(cu);
        var cau = moi is not null
            ? $"Đơn {cu.SoThuTu} vừa được lưu ở máy khác trước bạn. Đơn trên màn hình đã được tải lại bản mới nhất."
            : $"Đơn {cu.SoThuTu} vừa được thanh toán, mang đi giao hoặc hủy ở máy khác nên không sửa được nữa.";
        if (them.Count > 0)
            cau += $"\n\nPhần bạn vừa thêm chưa được lưu, hãy thêm lại nếu cần:\n{string.Join("\n", them)}";
        else
            cau += "\n\nPhần bạn vừa sửa chưa được lưu, hãy kiểm tra lại đơn.";
        if (moi?.ThayDoi.Count > 0)
            cau += "\n\n" + string.Join("\n", moi.ThayDoi);
        MessageBox.Show(this, cau, "Ordlist", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private static void XoaCon(Control cha)
    {
        var con = cha.Controls.Cast<Control>().ToArray();
        cha.Controls.Clear();
        foreach (var c in con)
            c.Dispose();
    }
}
