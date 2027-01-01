using Ordlist.Business;
using Ordlist.Business.Printing;
using Ordlist.Business.Services;
using Ordlist.Core.BanHang;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.UI.Controls;
using Ordlist.UI.Printing;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Sales;

/// <summary>Lịch sử đơn: lọc, xem, mở đơn nháp, nhân bản, theo dõi giao hàng, hủy, in và xuất Word. Phục vụ chỉ thấy đơn nháp.</summary>
public class ucLichSuDon : TrangCoSo
{
    private const int GiayLamMoi = 10;

    private readonly DonHangService _service;
    private readonly CaLamService _caLam;
    private readonly NguoiDung _nguoiDung;
    private readonly PhienBanHang _phien;
    private readonly Action _moManHinhLenDon;
    private readonly XuatPhieu _xuatPhieu;
    private readonly ThaoTacGiaoHang _giaoHang;

    private readonly FlowLayoutPanel _pnlLoc = new();
    private readonly DateTimePicker _tuNgay = new();
    private readonly DateTimePicker _denNgay = new();
    private readonly ComboBox _cboTrangThai = new();
    private readonly ComboBox _cboLoai = new();
    private readonly TextBox _txtTim = new();
    private readonly FlowLayoutPanel _pnlNut = new();
    private readonly Button _btnMo = new();
    private readonly Button _btnNhanBan = new();
    private readonly Button _btnIn = new();
    private readonly Button _btnWord = new();
    private readonly Button _btnHuy = new();
    private readonly Button _btnMayIn = new();
    private readonly Button _btnGiao = new();
    private readonly Button _btnGiaoLoi = new();
#if BAN_DEMO
    private readonly Button _btnMoPhong = new();
#endif
    private readonly DataGridView _bang = new();
    private readonly FlowLayoutPanel _pnlTong = new();
    private readonly Label _lblChuaThu = new();
    private readonly Label _lblMauChuaThu = new();
    private readonly Label _lblMauDonCu = new();
    private readonly Label _lblMauDangGiao = new();
    private readonly Panel _pnlXem = new();
    private readonly Label _lblTomTat = new();
    private readonly Font _fontDam = new("Segoe UI", 9.5F, FontStyle.Bold);
    private readonly Panel _pnlCuon = new();
    private readonly PictureBox _anhHoaDon = new();
    private readonly Label _lblThongBao = new();
    private readonly System.Windows.Forms.Timer _dongHo = new() { Interval = GiayLamMoi * 1000 };
    private readonly System.Windows.Forms.Timer _choGo = new() { Interval = 350 };

    private IReadOnlyList<DonTomTat> _danhSach = [];
    private MauPhieu? _mauPhieu;
    private DonHang? _don;
    private int _lanTai;
    private bool _dangVe;
    private bool _dangXuLy;

    public ucLichSuDon(DonHangService service, CaLamService caLam, NguoiDung nguoiDung, PhienBanHang phien, Action moManHinhLenDon)
    {
        _service = service;
        _caLam = caLam;
        _nguoiDung = nguoiDung;
        _phien = phien;
        _moManHinhLenDon = moManHinhLenDon;
        _xuatPhieu = new XuatPhieu(service, nguoiDung.VaiTro);
        _giaoHang = new ThaoTacGiaoHang(service, caLam, nguoiDung, phien);

        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1180, 620);
        Padding = new Padding(16, 8, 16, 6);
        TaoThanhLoc();
        TaoThanhNut();
        TaoBang();
        TaoDongTong();
        TaoKhungXem();
        _lblThongBao.Dock = DockStyle.Bottom;
        _lblThongBao.Height = 26;
        _lblThongBao.Font = new Font("Segoe UI", 9F);
        _lblThongBao.TextAlign = ContentAlignment.MiddleLeft;
        Controls.AddRange([_bang, _pnlTong, _pnlXem, _pnlNut, _pnlLoc, _lblThongBao]);
        ResumeLayout(false);
        PerformLayout();
        CapNhatNut();

        _dongHo.Tick += async (_, _) => await TaiAsync();
        _choGo.Tick += async (_, _) =>
        {
            _choGo.Stop();
            await TaiAsync();
        };
    }

    private bool DuocThuTien => DonHangService.DuocThuTien(_nguoiDung.VaiTro);
    private int? MaDangChon => (_bang.CurrentRow?.Tag as DonTomTat)?.MaDonHang;

    // ----- Dựng giao diện -----

    private void TaoThanhLoc()
    {
        _pnlLoc.Dock = DockStyle.Top;
        _pnlLoc.AutoSize = true;
        foreach (var (o, ngay) in new[] { (_tuNgay, DateTime.Today.AddDays(-7)), (_denNgay, DateTime.Today) })
        {
            o.Format = DateTimePickerFormat.Custom;
            o.CustomFormat = "dd'/'MM'/'yyyy";
            o.Width = 120;
            o.Value = ngay;
            o.ValueChanged += (_, _) => HenTai();
        }
        // Ba bước giao hàng nằm nối tiếp sau các trạng thái đơn, xem LocGiao.
        DatOChon(_cboTrangThai, ["Tất cả trạng thái", .. Enum.GetValues<TrangThaiDon>().Select(t => t.TenHienThi()),
            .. Enum.GetValues<TrangThaiGiao>().Select(t => t.TenHienThi())]);
        DatOChon(_cboLoai, ["Tất cả loại đơn", .. Enum.GetValues<LoaiDon>().Select(l => l.TenHienThi())]);
        _cboTrangThai.Visible = DuocThuTien;
        _txtTim.Width = 250;
        _txtTim.BorderStyle = BorderStyle.FixedSingle;
        _txtTim.PlaceholderText = "Số đơn, điện thoại hoặc tên khách";
        _txtTim.TextChanged += (_, _) => HenTai();

        _pnlLoc.Controls.AddRange([TaoNhan("Từ"), _tuNgay, TaoNhan("đến"), _denNgay, _cboTrangThai, _cboLoai, _txtTim]);
        foreach (Control o in _pnlLoc.Controls)
        {
            o.Font = new Font("Segoe UI", 10F);
            o.Margin = new Padding(0, 6, 8, 4);
        }

        static Label TaoNhan(string chu) => new() { AutoSize = false, Size = new Size(40, 26), Text = chu, TextAlign = ContentAlignment.MiddleLeft };
    }

    private void DatOChon(ComboBox o, string[] muc)
    {
        o.Width = 150;
        o.DropDownStyle = ComboBoxStyle.DropDownList;
        o.Items.AddRange(muc);
        o.SelectedIndex = 0;
        o.SelectedIndexChanged += (_, _) => HenTai();
    }

    private void TaoThanhNut()
    {
        _pnlNut.Dock = DockStyle.Top;
        _pnlNut.AutoSize = true;
        DatNut(_btnMo, "Mở đơn nháp", 124, async () => await DuaVaoLenDonAsync(_service.MoNhap));
        DatNut(_btnNhanBan, "Nhân bản", 104, async () => await DuaVaoLenDonAsync(_service.NhanBan));
        DatNut(_btnIn, "In hóa đơn", 110, async () => await VoiDonAsync(don => _xuatPhieu.InAsync(this, don)));
        DatNut(_btnWord, "Xuất Word", 110, async () => await VoiDonAsync(don => _xuatPhieu.XuatWordAsync(this, don)));
        DatNut(_btnHuy, "Hủy đơn", 100, async () => await HuyAsync());
        DatNut(_btnMayIn, "Chọn máy in", 114, () => XuatPhieu.ChonMayIn(this, _nguoiDung.VaiTro));
        // Hai nút giao hàng luôn có chỗ, chỉ mờ đi khi không dùng được, để các nút khác không nhảy vị trí khi chọn đơn.
        DatNut(_btnGiao, "Giao đi", 134, async () => await GiaoAsync());
        DatNut(_btnGiaoLoi, "Giao không được", 142, async () => await GiaoKhongDuocAsync());
#if BAN_DEMO
        if (DuocThuTien)
            DatNut(_btnMoPhong, "Mô phỏng giao hàng", 164, async () => await MoPhongGiaoAsync());
#endif
        _btnNhanBan.Visible = _btnIn.Visible = _btnWord.Visible = _btnMayIn.Visible = _btnGiao.Visible = _btnGiaoLoi.Visible = DuocThuTien;
    }

    private void DatNut(Button nut, string chu, int rong, Action thaoTac)
    {
        nut.Size = new Size(rong, 44);
        nut.Margin = new Padding(0, 2, 8, 8);
        nut.FlatStyle = FlatStyle.Flat;
        nut.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        nut.Text = chu;
        nut.Click += (_, _) => thaoTac();
        _pnlNut.Controls.Add(nut);
    }

    private void TaoBang()
    {
        _bang.Dock = DockStyle.Fill;
        _bang.AllowUserToAddRows = _bang.AllowUserToDeleteRows = _bang.AllowUserToResizeRows = false;
        _bang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _bang.BorderStyle = BorderStyle.None;
        _bang.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _bang.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        _bang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _bang.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _bang.ColumnHeadersDefaultCellStyle.Padding = new Padding(0, 6, 0, 6);
        _bang.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        _bang.RowTemplate.Height = LogicalToDeviceUnits(44);
        _bang.EnableHeadersVisualStyles = false;
        _bang.MultiSelect = false;
        _bang.ReadOnly = true;
        _bang.RowHeadersVisible = false;
        _bang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        foreach (var (ten, tyLe) in new[]
                 {
                     ("Đơn", 50F), ("Mã đơn", 92F), ("Lúc lập", 118F), ("Loại", 68F), ("Khách / bàn", 100F), ("Tổng tiền", 84F), ("Trạng thái", 130F), ("Bếp", 66F), ("Người lập", 110F)
                 })
            _bang.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = ten, FillWeight = tyLe, SortMode = DataGridViewColumnSortMode.NotSortable });
        // Cột khóa bề rộng nên các cột cần đọc đủ phải có mức tối thiểu.
        foreach (var (cot, rong) in new[] { (0, 50), (1, 92), (2, 118), (3, 68), (4, 90), (5, 84), (6, 130), (7, 66) })
            _bang.Columns[cot].MinimumWidth = LogicalToDeviceUnits(rong);
        _bang.Columns[0].DefaultCellStyle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        _bang.Columns[5].DefaultCellStyle.Alignment = _bang.Columns[5].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        _bang.Columns[5].DefaultCellStyle.Padding = _bang.Columns[5].HeaderCell.Style.Padding = new Padding(0, 0, 10, 0);
        _bang.SelectionChanged += async (_, _) =>
        {
            if (!_dangVe)
                await XemAsync();
        };
        // Dòng đang chọn giữ màu trạng thái, nên thêm vạch ở mép trái để vẫn thấy rõ.
        _bang.RowPostPaint += (_, e) =>
        {
            if (!_bang.Rows[e.RowIndex].Selected)
                return;
            using var to = new SolidBrush(GiaoDien.Mau.NhanManh);
            e.Graphics.FillRectangle(to, e.RowBounds.Left, e.RowBounds.Top, LogicalToDeviceUnits(4), e.RowBounds.Height - 1);
        };
        _bang.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0 && _btnMo.Enabled)
                _btnMo.PerformClick();
        };
    }

    /// <summary>Ngay trên bảng: tổng tiền chưa thu và chú thích màu của các dòng.</summary>
    private void TaoDongTong()
    {
        _pnlTong.Dock = DockStyle.Top;
        _pnlTong.AutoSize = true;
        _pnlTong.Padding = new Padding(0, 0, 0, 6);
        foreach (var (o, chu) in new[] { (_lblChuaThu, ""), (_lblMauChuaThu, "Chưa thu"), (_lblMauDonCu, "Đơn cũ chưa thu"), (_lblMauDangGiao, "Đang giao") })
        {
            o.AutoSize = true;
            o.Font = new Font("Segoe UI", 9F);
            o.Margin = new Padding(0, 4, 8, 0);
            o.Padding = new Padding(8, 3, 8, 3);
            o.Text = chu;
            _pnlTong.Controls.Add(o);
        }
        _lblChuaThu.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _lblChuaThu.Margin = new Padding(0, 0, 12, 0);
        _lblChuaThu.Padding = new Padding(0, 3, 0, 3);
        _lblChuaThu.Visible = false;
    }

    private void TaoKhungXem()
    {
        _pnlXem.Dock = DockStyle.Right;
        _pnlXem.Width = 340;
        _pnlXem.Padding = new Padding(12, 0, 0, 0);
        _lblTomTat.Dock = DockStyle.Top;
        _lblTomTat.AutoSize = true;
        _lblTomTat.MaximumSize = new Size(320, 0);
        _lblTomTat.Font = new Font("Segoe UI", 9.5F);
        _lblTomTat.UseMnemonic = false;
        _lblTomTat.Padding = new Padding(0, 0, 0, 8);
        _pnlCuon.Dock = DockStyle.Fill;
        _pnlCuon.AutoScroll = true;
        _anhHoaDon.SizeMode = PictureBoxSizeMode.AutoSize;
        _pnlCuon.Controls.Add(_anhHoaDon);
        _pnlXem.Controls.AddRange([_pnlCuon, _lblTomTat]);
    }

    /// <summary>Cửa sổ hẹp thì ẩn hai cột đã có trong phần xem đơn, để các cột còn lại đọc được đủ chữ.</summary>
    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        if (_bang.Columns.Count == 0)
            return;
        var rong = Width >= LogicalToDeviceUnits(1080);
        _bang.Columns[3].Visible = rong;
        _bang.Columns[8].Visible = Width >= LogicalToDeviceUnits(1240);
        _pnlXem.Width = LogicalToDeviceUnits(rong ? 340 : 300);
        _lblTomTat.MaximumSize = new Size(LogicalToDeviceUnits(rong ? 320 : 280), 0);
        if (_don is { } don && _mauPhieu is not null)
        {
            var cu = _anhHoaDon.Image;
            _anhHoaDon.Image = VeHoaDon(don);
            cu?.Dispose();
        }
    }

    protected override void ApDungMau(BangMau mau)
    {
        foreach (var o in new Control[] { _txtTim, _cboLoai, _cboTrangThai })
            ToMau.ONhap(o, mau);
        ToMau.NutChinhCoKhoa(_btnMo);
        foreach (var nut in new[] { _btnNhanBan, _btnIn, _btnWord, _btnHuy, _btnMayIn, _btnGiao, _btnGiaoLoi })
            ToMau.NutPhu(nut, mau);
#if BAN_DEMO
        ToMau.NutPhu(_btnMoPhong, mau);
#endif
        ToMau.Bang(_bang, mau);
        _lblThongBao.ForeColor = mau.ChuPhu;
        _lblChuaThu.ForeColor = mau.Chu;
        foreach (var (o, nen) in new[] { (_lblMauChuaThu, mau.NenChuaThu), (_lblMauDonCu, mau.NenDonCu), (_lblMauDangGiao, mau.NenDangGiao) })
            (o.BackColor, o.ForeColor) = (nen, mau.Chu);
        VeBang();
    }

    /// <summary>Bước giao hàng đang lọc, null khi ô trạng thái chọn mục khác.</summary>
    private TrangThaiGiao? LocGiao =>
        _cboTrangThai.SelectedIndex - 1 - Enum.GetValues<TrangThaiDon>().Length is >= 0 and var giao ? (TrangThaiGiao)giao : null;

    // ----- Tải danh sách -----

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        _dongHo.Start();
        await TaiAsync();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _dongHo.Dispose();
            _choGo.Dispose();
            _anhHoaDon.Image?.Dispose();
            _fontDam.Dispose();
        }
        base.Dispose(disposing);
    }

    private void HenTai()
    {
        _choGo.Stop();
        _choGo.Start();
    }

    private async Task TaiAsync()
    {
        var lan = ++_lanTai;
        var boLoc = new BoLocDon(_tuNgay.Value, _denNgay.Value,
            _cboTrangThai.SelectedIndex <= 0 || LocGiao is not null ? null : (TrangThaiDon)(_cboTrangThai.SelectedIndex - 1),
            _cboLoai.SelectedIndex <= 0 ? null : (LoaiDon)(_cboLoai.SelectedIndex - 1), _txtTim.Text, LocGiao);
        try
        {
            var danhSach = await Task.Run(() => _service.Tim(boLoc, _nguoiDung.MaNguoiDung));
            // Bộ lọc đã đổi trong lúc chờ thì kết quả này cũ rồi.
            if (IsDisposed || lan != _lanTai)
                return;
            _lblThongBao.ForeColor = GiaoDien.Mau.ChuPhu;
            _lblThongBao.Text = danhSach.Count >= DonHangService.SoDonToiDa
                ? $"Chỉ hiện {DonHangService.SoDonToiDa} đơn mới nhất. Hãy thu hẹp khoảng ngày để xem đơn cũ hơn."
                : $"{danhSach.Count} đơn{(danhSach.Count(d => d.LaDonCu) is > 0 and var cu ? $", có {cu} đơn cũ chưa thu tiền từ ngày trước" : "")}{(danhSach.Count(d => d.DangGiao) is > 0 and var giao ? $", {giao} đơn đang giao" : "")}. Tự cập nhật mỗi {GiayLamMoi} giây.";
            if (danhSach.SequenceEqual(_danhSach) && _bang.Rows.Count > 0)
                return;
            _danhSach = danhSach;
            VeBang();
            await XemAsync();
        }
        catch (Exception ex) when (HopThoai.LaLoiDaBiet(ex))
        {
            if (IsDisposed || lan != _lanTai)
                return;
            _lblThongBao.ForeColor = GiaoDien.Mau.Loi;
            _lblThongBao.Text = ex.Message;
        }
    }

    private void VeBang()
    {
        var mau = GiaoDien.Mau;
        var chuaThu = _danhSach.Where(d => d.TrangThai == TrangThaiDon.Nhap).ToList();
        _lblChuaThu.Visible = chuaThu.Count > 0;
        _lblChuaThu.Text = $"Chưa thu: {chuaThu.Count} đơn, {TienTe.Tien(chuaThu.Sum(d => d.TongTien))}";
        var maDangChon = MaDangChon;
        var cacDong = new List<DataGridViewRow>(_danhSach.Count);
        DataGridViewRow? dongChon = null;
        foreach (var don in _danhSach)
        {
            var dong = _bang.TaoDong(don.SoThuTu, don.SoDon, don.NgayDat.ToString("dd'/'MM'/'yyyy HH':'mm"), don.LoaiDon.TenHienThi(),
                don.TenKhach ?? don.BanHoacDiaChi ?? "", TienTe.So(don.TongTien), don is { LaDonCu: true, DangGiao: false } ? "Đơn cũ" : don.TinhTrang, don.PhieuBep.TenHienThi(), don.TenNguoiLap);
            dong.Tag = don;
            if (don.TrangThai == TrangThaiDon.Nhap)
                dong.Cells[6].Style.Font = _fontDam;
            if (don.PhieuBep is TrangThaiInBep.LoiIn or TrangThaiInBep.KhongRo)
                dong.Cells[7].Style.ForeColor = GiaoDien.Mau.Loi;
            if (don.TrangThai == TrangThaiDon.DaHuy)
                dong.DefaultCellStyle.ForeColor = mau.ChuPhu;
            if (NenDong(don, mau) is { } nen)
            {
                dong.DefaultCellStyle.BackColor = nen;
                dong.DefaultCellStyle.SelectionBackColor = NutBo.Pha(nen, mau.Chu, 0.09F);
            }
            if (don.MaDonHang == maDangChon)
                dongChon = dong;
            cacDong.Add(dong);
        }
        _dangVe = true;
        _bang.ThayCacDong(cacDong);
        if (dongChon is not null)
            _bang.CurrentCell = dongChon.Cells[0];
        _dangVe = false;
    }

    /// <summary>Null là nền thường: đơn đã thu hoặc đã hủy. Chữ ở cột Trạng thái vẫn nói đủ, màu chỉ giúp nhìn nhanh.</summary>
    private static Color? NenDong(DonTomTat don, BangMau mau) =>
        don.DangGiao ? mau.NenDangGiao
        : don.LaDonCu ? mau.NenDonCu
        : don.TrangThai == TrangThaiDon.Nhap ? mau.NenChuaThu
        : null;

    // ----- Xem một đơn -----

    private async Task XemAsync()
    {
        var ma = MaDangChon;
        DonHang? don = null;
        if (ma is not null)
        {
            try
            {
                (don, _mauPhieu) = await Task.Run(() =>
                    (_service.Xem(ma.Value, _nguoiDung.MaNguoiDung), _mauPhieu ?? _service.LayMauPhieu()));
            }
            catch (Exception ex) when (HopThoai.LaLoiDaBiet(ex))
            {
                if (IsDisposed)
                    return;
                _lblThongBao.ForeColor = GiaoDien.Mau.Loi;
                _lblThongBao.Text = ex.Message;
            }
            if (IsDisposed || ma != MaDangChon)
                return;
        }

        _don = don;
        var anhCu = _anhHoaDon.Image;
        _anhHoaDon.Image = don is null ? null : VeHoaDon(don);
        anhCu?.Dispose();
        _lblTomTat.Text = don is null ? "Chọn một đơn để xem." : TomTat(don);
        CapNhatNut();
    }

    private Bitmap VeHoaDon(DonHang don) =>
        // Chừa chỗ thanh cuộn dọc để không phải cuộn ngang.
        PhieuNhiet.VeAnh(_pnlCuon.Width - SystemInformation.VerticalScrollBarWidth - 1,
            doChu => new HoaDonNhiet(NoiDungPhieu.Tao(don, _mauPhieu!.Quan, DateTime.Now), _mauPhieu.Logo, doChu));

    private static string TomTat(DonHang don)
    {
        var dong = new List<string> { $"Đơn {don.SoThuTu}, {DonHang.TenTinhTrang(don.TrangThai, don.LoaiDon, don.TrangThaiGiao).ToLower()}", $"Lập lúc {Luc(don.NgayDat)}, {don.TenNguoiLap}" };
        if (don.LaDonCu)
            dong.Add(don.DangGiao
                ? "Đơn đi giao từ ngày trước. Hãy bấm Đã giao, thu tiền, hoặc Giao không được."
                : "Đơn cũ từ ngày trước. Hãy mở ra thu tiền, hoặc hủy đơn.");
        if (don.NgayDiGiao is { } diGiao)
            dong.Add($"Đi giao lúc {Luc(diGiao)}");
        if (don.NgayGiao is { } ngayGiao)
            dong.Add($"Khách nhận lúc {Luc(ngayGiao)}");
        if (don.ThanhToan is { } tt)
            dong.Add($"Thu tiền lúc {Luc(tt.Ngay)}{(tt.TenNguoiThu is null ? "" : ", " + tt.TenNguoiThu)}");
        if (don is { TrangThai: TrangThaiDon.DaHuy, NgayHuy: { } ngayHuy })
            dong.Add($"Hủy lúc {Luc(ngayHuy)}, {don.TenNguoiHuy}\nLý do: {don.LyDoHuy}");
        if (don.Hoan is { } hoan)
            dong.Add($"Đã trả lại {TienTe.Tien(hoan.SoTien)} bằng {hoan.HinhThuc.TenHienThi().ToLower()}");
        return string.Join("\n", dong);

        static string Luc(DateTime luc) => luc.ToString("HH':'mm dd'/'MM'/'yyyy");
    }

    private void CapNhatNut()
    {
        var trangThai = _don?.TrangThai;
        var dangGiao = _don?.DangGiao == true;
        _btnMo.Enabled = !_dangXuLy && trangThai == TrangThaiDon.Nhap && !dangGiao;
        _btnGiao.Text = !dangGiao ? "Giao đi" : trangThai == TrangThaiDon.Nhap ? "Đã giao, thu tiền" : "Đã giao";
        // Đơn chưa gửi bếp vẫn bấm được, để app nói rõ còn thiếu bước nào.
        _btnGiao.Enabled = !_dangXuLy && (dangGiao || _don is { LoaiDon: LoaiDon.GiaoHang, TrangThai: not TrangThaiDon.DaHuy, TrangThaiGiao: TrangThaiGiao.ChoGiao });
        _btnGiaoLoi.Enabled = !_dangXuLy && dangGiao;
        _btnHuy.Enabled = !_dangXuLy && _don is not null && DonHangService.DuocHuy(_don, _nguoiDung);
        _btnNhanBan.Enabled = !_dangXuLy && _don is not null;
        // Đơn đã hủy không in ra, tránh đưa nhầm cho khách như hóa đơn hợp lệ.
        _btnIn.Enabled = _btnWord.Enabled = !_dangXuLy && trangThai is TrangThaiDon.Nhap or TrangThaiDon.DaThanhToan;
    }

    // ----- Thao tác -----

    private async Task DuaVaoLenDonAsync(Func<int, int, DonMoRa> mo)
    {
        if (_don is not { } don || !_phien.DongYBo(this))
            return;
        await VoiDonAsync(async _ =>
        {
            DonMoRa ketQua;
            try
            {
                ketQua = await Task.Run(() => mo(don.MaDonHang, _nguoiDung.MaNguoiDung));
            }
            catch (Exception ex) when (HopThoai.LaLoiDaBiet(ex))
            {
                HopThoai.BaoLoi(this, ex.Message);
                await TaiAsync();
                return;
            }
            if (IsDisposed)
                return;
            _phien.Mo(ketQua.Don, chuaLuu: ketQua.Don.MaDonHang == 0);
            if (ketQua.ThayDoi.Count > 0)
                MessageBox.Show(this, "So với đơn cũ có thay đổi:\n\n" + string.Join("\n", ketQua.ThayDoi), "Ordlist",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            // Chuyển trang sẽ hủy trang này, nên chờ sự kiện hiện tại xong.
            BeginInvoke(_moManHinhLenDon);
        });
    }

    private Task GiaoAsync() => VoiDonAsync(async don =>
    {
        await _giaoHang.BuocTiepAsync(this, don);
        if (!IsDisposed)
            await TaiAsync();
    });

    private Task GiaoKhongDuocAsync() => VoiDonAsync(async don =>
    {
        await _giaoHang.KhongDuocAsync(this, don);
        if (!IsDisposed)
            await TaiAsync();
    });

#if BAN_DEMO
    private async Task MoPhongGiaoAsync()
    {
        using (var form = new Demo.frmMoPhongGiaoHang(_service, _giaoHang, _nguoiDung, MaDangChon))
            form.ShowDialog(this);
        await TaiAsync();
    }
#endif

    private async Task HuyAsync()
    {
        if (_don is not { } don)
            return;
        using (var form = new frmHuyDon(_service, _caLam, don, _nguoiDung))
            if (form.ShowDialog(this) != DialogResult.OK)
                return;
        // Đơn nháp đang mở dở ở màn hình lên đơn cũng không còn dùng được.
        if (_phien.Don?.MaDonHang == don.MaDonHang)
            _phien.Mo(null);
        await TaiAsync();
    }

    private async Task VoiDonAsync(Func<DonHang, Task> thaoTac)
    {
        if (_don is not { } don || _dangXuLy)
            return;
        _dangXuLy = true;
        CapNhatNut();
        await thaoTac(don);
        _dangXuLy = false;
        if (!IsDisposed)
            CapNhatNut();
    }
}
