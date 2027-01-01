using Ordlist.Business.Services;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.Core.Interfaces;
using Ordlist.UI.Controls;
using Ordlist.UI.Forms.Customers;
using Ordlist.UI.Forms.Help;
using Ordlist.UI.Forms.Promotions;
using Ordlist.UI.Forms.Settings;
using Ordlist.UI.Forms.Menu;
using Ordlist.UI.Forms.Reports;
using Ordlist.UI.Forms.Shifts;
using Ordlist.UI.Forms.Sales;
using Ordlist.UI.Forms.Staff;
using Ordlist.UI.Printing;
using Ordlist.UI.Settings;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Main;

/// <summary>Khung cửa sổ chính: thông tin người dùng, cột menu bên trái và vùng chứa trang đang mở.</summary>
public class frmMain : FormCoSo
{
    private readonly NguoiDung _nguoiDung;
    private readonly DichVu _dichVu;
    private readonly PhienBanHang _phienBanHang = new();

    private readonly Panel _pnlDau = new();
    private const int CaoTenApp = 48;
    private readonly Label _lblTenApp = new();
    private readonly Font _phongTen = new("Segoe UI", 13F, FontStyle.Bold);
    private readonly Font _phongTenNho = new("Segoe UI", 9.5F, FontStyle.Bold);
    private readonly FlowLayoutPanel _pnlNutPhai = new();
    private readonly Button _btnPhieuBep = new();
    private readonly Button _btnNguoiDung = new();
    private readonly Button _btnKhoa = new();
    private readonly Panel _pnlMenu = new();
    private readonly FlowLayoutPanel _pnlMuc = new();
    private readonly NutMenu _btnThuNgan;
    private readonly Panel _pnlNoiDung = new();
    private readonly ToolTip _toolTip = new();

    private Button? _nutDangChon;
    private MayInBep? _mayInBep;
    private ChuongDonMoi? _chuongDonMoi;
    private readonly TheoDoiThayDoi _theoDoi;
    private readonly Stack<Button> _mucDaQua = new();
    private (FormBorderStyle Vien, FormWindowState TinhTrang, Rectangle Khung)? _truocToanManHinh;
    private bool _phieuBepCanXem;
    private bool _dangXepMenu;
    private TuDongKhoa? _tuDongKhoa;

    /// <summary>True khi người dùng chọn Đăng xuất, false khi chọn Thoát.</summary>
    public bool DaDangXuat { get; private set; }

    /// <summary>Vì sao bị đưa ra màn hình đăng nhập; null khi người dùng tự đăng xuất.</summary>
    public string? LyDoBiRa { get; private set; }

    public frmMain(NguoiDung nguoiDung, DichVu dichVu)
    {
        _nguoiDung = nguoiDung;
        _dichVu = dichVu;
        GiaoDien.VaoTaiKhoan(nguoiDung.TenDangNhap);

        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Ordlist - Quản lý bán hàng";
        ClientSize = new Size(1180, 720);
        MinimumSize = new Size(900, 480);
        StartPosition = FormStartPosition.CenterScreen;

        TaoThanhDau();
        _btnThuNgan = TaoNutMenu(new MucMenu(_nguoiDung.VaiTro == VaiTro.PhucVu ? "Lên đơn" : "Thu ngân",
            () => new ucBanHang(_dichVu.DonHang, _dichVu.ThucDon, _dichVu.CaLam, _nguoiDung, _phienBanHang), Hinh: BieuTuong.LenDon));
        TaoThanhMenu();

        _pnlNoiDung.Dock = DockStyle.Fill;
        // Thứ tự thêm quyết định thứ tự dock: vùng nội dung phải thêm trước.
        Controls.AddRange([_pnlNoiDung, _pnlDau, _pnlMenu]);
        ResumeLayout(false);
        PerformLayout();

        HienThiNguoiDung();
        if (DonHangService.DuocThuTien(_nguoiDung.VaiTro))
        {
            _mayInBep = new MayInBep(_dichVu.PhieuBep, _nguoiDung);
            _mayInBep.TinhTrangDoi += HienPhieuBep;
        }
        if (_nguoiDung.VaiTro == VaiTro.ThuNgan)
            _chuongDonMoi = new ChuongDonMoi(_dichVu.DonHang);
        _theoDoi = new TheoDoiThayDoi(_dichVu.ThayDoi, _nguoiDung.MaNguoiDung);
        _theoDoi.DaHoi += coDoi => TrangDangMo?.DaHoi(coDoi);
        _theoDoi.MatKetNoi += loi => TrangDangMo?.MatKetNoi(loi);
        _theoDoi.CoTin += HienThayDoi;
        _theoDoi.BiKhoa += async () => await RaVaLuuNhapAsync();
        frmBanInDemo.CuaSoChinh = this;
        Shown += async (_, _) =>
        {
            _tuDongKhoa = new TuDongKhoa(this, HoiMatKhau, DangXuat);
            _theoDoi.BatDau();
            await MoTrangDauTienAsync();
            if (!IsDisposed && CaiDatNguoiDung.HienTai.HienHuongDan(_nguoiDung.TenDangNhap))
                MoViecCanLam();
        };
    }

    /// <summary>Danh sách mục trên menu. Làm xong mục nào thì điền TaoTrang cho mục đó.</summary>
    private MucMenu[] TaoDanhSachMuc() =>
    [
        new("Tổng quan", () => new ucTongQuan(_dichVu.BaoCao, _nguoiDung), LaChuQuan, BieuTuong.TongQuan),
        new("Thực đơn", () => new ucThucDon(_dichVu.ThucDon, _nguoiDung),
            nguoiDung => nguoiDung.VaiTro is VaiTro.ChuQuan or VaiTro.ThuNgan, BieuTuong.ThucDon),
        new("Combo", () => new ucCombo(_dichVu.ThucDon, _nguoiDung),
            nguoiDung => nguoiDung.VaiTro is VaiTro.ChuQuan or VaiTro.ThuNgan, BieuTuong.Combo),
        new("Đơn hàng", () => new ucLichSuDon(_dichVu.DonHang, _dichVu.CaLam, _nguoiDung, _phienBanHang, () => _btnThuNgan.PerformClick()),
            Hinh: BieuTuong.DonHang),
        new("Khách hàng", () => new ucKhachHang(_dichVu.KhachHang, _nguoiDung),
            nguoiDung => nguoiDung.VaiTro is VaiTro.ChuQuan or VaiTro.ThuNgan, BieuTuong.KhachHang),
        new("Khuyến mãi và phụ phí", () => new ucKhuyenMai(_dichVu.KhuyenMai, _nguoiDung),
            nguoiDung => nguoiDung.VaiTro == VaiTro.ChuQuan, BieuTuong.KhuyenMai, TenGon: "Khuyến mãi"),
        new("Nhân viên", () => new ucNhanVien(_dichVu.NhanVien, _dichVu.CauHinh, _nguoiDung, HienThiNguoiDung),
            nguoiDung => nguoiDung.VaiTro == VaiTro.ChuQuan, BieuTuong.NhanVien),
        new("Ca làm", () => new ucCaLam(_dichVu.CaLam, _dichVu.CauHinh, _nguoiDung, _btnThuNgan.PerformClick),
            nguoiDung => nguoiDung.VaiTro == VaiTro.ThuNgan, BieuTuong.CaLam),
        new("Báo cáo", () => new ucBaoCao(_dichVu.BaoCao, _dichVu.NhatKy, _nguoiDung), LaChuQuan, BieuTuong.BaoCao),
        new("Cài đặt", () => new ucCaiDat(_dichVu.CauHinh, _dichVu.MaKhoiPhuc, _nguoiDung, DangXuat, _dichVu.KetNoiMang),
            nguoiDung => nguoiDung.VaiTro == VaiTro.ChuQuan, BieuTuong.CaiDat)
    ];

    private static bool LaChuQuan(NguoiDung nguoiDung) => nguoiDung.VaiTro == VaiTro.ChuQuan;

    /// <summary>
    /// Chủ quán vào Tổng quan, Phục vụ vào thẳng màn hình lên đơn. Thu ngân cũng vậy,
    /// trừ khi chưa mở ca hoặc còn ca của hôm trước chưa chốt thì vào Ca làm.
    /// </summary>
    private async Task MoTrangDauTienAsync()
    {
        if (LaChuQuan(_nguoiDung))
        {
            NutMuc("Tổng quan").PerformClick();
            return;
        }

        var canMoCaLam = false;
        if (_nguoiDung.VaiTro == VaiTro.ThuNgan)
        {
            try
            {
                var ca = await Task.Run(() => _dichVu.CaLam.LayCaCuaToi(_nguoiDung.MaNguoiDung).DangMo);
                canMoCaLam = ca is null || ca.MoLuc.Date < DateTime.Today;
            }
            catch (Exception ex) when (ex is LoiCsdlException or KhongDuQuyenException)
            {
                canMoCaLam = true; // Trang Ca làm sẽ hiện câu báo lỗi.
            }
        }
        // Người dùng có thể đã tự bấm một mục trong lúc chờ.
        if (!IsDisposed && _nutDangChon is null)
            (canMoCaLam ? NutMuc("Ca làm") : _btnThuNgan).PerformClick();
    }

    private Button NutMuc(string ten) => _pnlMuc.Controls.OfType<Button>().Single(nut => nut.Text == ten);

    protected override void ApDungMau(BangMau mau)
    {
        _pnlDau.BackColor = mau.Nen;
        _lblTenApp.ForeColor = mau.ChuNhanManh;
        ToMauPhieuBep();
        ToMau.NutPhu(_btnKhoa, mau);
        ToMau.NutChim(_btnNguoiDung, mau.Nen, mau);
        _btnNguoiDung.ForeColor = mau.Chu;
        _pnlMenu.BackColor = mau.NenMenu;
        foreach (Button nut in _pnlMuc.Controls)
            ToMauNutMenu(nut);
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Control | Keys.L:
                _tuDongKhoa?.Khoa();
                return true;
            case Keys.F1:
                TepHuongDan.Mo(this, NoiDungHuongDan.TrangCuaMuc(_nutDangChon?.Text));
                return true;
            case Keys.F11:
                DoiToanManHinh();
                return true;
            case Keys.F2:
                TaoDonMoi();
                return true;
            case Keys.F9:
                TrangBanHang?.BamThanhToan();
                return true;
            default:
                return base.ProcessCmdKey(ref msg, keyData);
        }
    }

    /// <summary>
    /// Esc quay lại mục vừa xem. Xử lý ở đây chứ không ở ProcessCmdKey, để danh sách đang xổ xuống và ô đang sửa
    /// trong bảng nhận Esc trước. Đang gõ trong ô nhập thì lần Esc đầu chỉ rời ô, để lỡ tay không mất chữ.
    /// </summary>
    protected override bool ProcessDialogKey(Keys keyData)
    {
        if (keyData != Keys.Escape)
            return base.ProcessDialogKey(keyData);
        if (TrangBanHang is null && OdangGo() is not null)
            ActiveControl = null;
        else if (_mucDaQua.TryPop(out var truoc))
        {
            var hienTai = _nutDangChon;
            _nutDangChon = null; // Đang lùi nên MoMuc không được nhớ mục hiện tại.
            truoc.PerformClick();
            if (hienTai is not null)
                ToMauNutMenu(hienTai);
        }
        return true;
    }

    private ucBanHang? TrangBanHang => _pnlNoiDung.Controls.OfType<ucBanHang>().FirstOrDefault();

    private Control? OdangGo()
    {
        Control? o = ActiveControl;
        while (o is ContainerControl { ActiveControl: { } con })
            o = con;
        return o is TextBoxBase ? o : null;
    }

    private void TaoDonMoi()
    {
        if (TrangBanHang is { } trang)
            trang.BamDonMoi();
        else if (_phienBanHang.DongYBo(this))
        {
            _phienBanHang.Mo(null);
            _btnThuNgan.PerformClick();
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        // Chỉ hỏi khi người dùng bấm X, không cản Windows lúc tắt máy.
        if (DaDangXuat || e.CloseReason != CloseReason.UserClosing)
            return;

        var dangXuat = new TaskDialogButton("Đăng xuất");
        var thoat = new TaskDialogButton("Thoát");
        var huy = new TaskDialogButton("Hủy");
        var chon = TaskDialog.ShowDialog(this, new TaskDialogPage
        {
            Caption = "Ordlist",
            Heading = "Đăng xuất hay Thoát?",
            Text = "Đăng xuất: quay lại màn hình đăng nhập.\nThoát: đóng hẳn ứng dụng."
                   + (_phienBanHang.CoDonChuaLuu ? "\n\nĐơn đang lập chưa lưu sẽ bị mất." : string.Empty),
            Icon = TaskDialogIcon.Information,
            Buttons = { dangXuat, thoat, huy },
            DefaultButton = dangXuat,
            AllowCancel = true
        });

        DaDangXuat = chon == dangXuat;
        e.Cancel = chon != dangXuat && chon != thoat;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        GiaoDien.RaTaiKhoan();
        base.OnFormClosed(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _toolTip.Dispose();
            _mayInBep?.Dispose();
            _chuongDonMoi?.Dispose();
            _theoDoi.Dispose();
            _tuDongKhoa?.Dispose();
        }
        base.Dispose(disposing);
    }

    private void TaoThanhDau()
    {
        _pnlDau.Dock = DockStyle.Top;
        _pnlDau.Height = 52;

        _lblTenApp.Dock = DockStyle.Top;
        _lblTenApp.Height = CaoTenApp;
        _lblTenApp.Font = _phongTen;
        _lblTenApp.Text = "Ordlist";
        _lblTenApp.TextAlign = ContentAlignment.MiddleCenter;

        _pnlNutPhai.Dock = DockStyle.Right;
        _pnlNutPhai.AutoSize = true;
        _pnlNutPhai.WrapContents = false;
        _pnlNutPhai.Padding = new Padding(8, 6, 12, 0);
        DatNutDau(_btnPhieuBep, "Phiếu bếp", MoPhieuBep, BieuTuong.PhieuBep, rong: 142);
        _btnPhieuBep.Visible = DonHangService.DuocThuTien(_nguoiDung.VaiTro);
        DatNutDau(_btnKhoa, "Khóa", () => _tuDongKhoa?.Khoa(), BieuTuong.Khoa, rong: 96);
        _toolTip.SetToolTip(_btnKhoa, "Khóa màn hình (Ctrl+L)");
        DatNutDau(_btnNguoiDung, "Tài khoản", MoMenuNguoiDung, BieuTuong.NhanVien, rong: 200);
        _btnNguoiDung.UseMnemonic = false;
        _btnNguoiDung.Paint += (_, e) =>
        {
            var canh = LogicalToDeviceUnits(16);
            HinhVe.Ve(e.Graphics, BieuTuong.MuiTenXuong,
                new Rectangle(_btnNguoiDung.Width - canh - LogicalToDeviceUnits(8), (_btnNguoiDung.Height - canh) / 2, canh, canh), GiaoDien.Mau.ChuPhu);
        };
        _pnlNutPhai.Controls.AddRange([_btnPhieuBep, _btnKhoa, _btnNguoiDung]);

        _pnlDau.Controls.Add(_pnlNutPhai);
    }

    private void TaoThanhMenu()
    {
        _pnlMenu.Dock = DockStyle.Left;
        _pnlMenu.Width = NutMenu.RongXepDoc;

        _pnlMuc.Dock = DockStyle.Fill;
        _pnlMuc.FlowDirection = FlowDirection.TopDown;
        _pnlMuc.WrapContents = false;
        _pnlMuc.AutoScroll = true;
        _pnlMuc.Controls.AddRange(TaoDanhSachMuc()
            .Where(muc => muc.DuocXem?.Invoke(_nguoiDung) ?? true)
            .Select(TaoNutMenu)
            .ToArray<Control>());
        _pnlMuc.Controls.Add(_btnThuNgan);
        // Màn hình lên đơn dùng nhiều nhất nên nằm trên cùng, chỉ sau Tổng quan của Chủ quán.
        _pnlMuc.Controls.SetChildIndex(_btnThuNgan, LaChuQuan(_nguoiDung) ? 1 : 0);
        _pnlMenu.SizeChanged += (_, _) => XepMenu();
        _pnlMenu.Controls.AddRange([_pnlMuc, _lblTenApp]);
    }

    /// <summary>
    /// Đủ cao thì hình nằm trên chữ. Cửa sổ thấp thì hình và chữ chung một dòng; vừa thấp vừa hẹp thì chỉ còn hình,
    /// tên mục hiện khi trỏ chuột.
    /// </summary>
    private void XepMenu()
    {
        var soMuc = _pnlMuc.Controls.Count;
        if (soMuc == 0 || _dangXepMenu)
            return;
        _dangXepMenu = true;
        var phong = DeviceDpi / 96F;
        var (cao, rong) = (_pnlMenu.Height / phong - CaoTenApp - 4, ClientSize.Width / phong);
        var kieu = cao >= soMuc * NutMenu.CaoXepDocItNhat ? KieuNutMenu.XepDoc
            : rong >= 1100 ? KieuNutMenu.MotDong : KieuNutMenu.ChiHinh;
        var (rongMenu, caoNut) = kieu switch
        {
            KieuNutMenu.XepDoc => (NutMenu.RongXepDoc, Math.Min(60, cao / soMuc)),
            KieuNutMenu.MotDong => (NutMenu.RongMotDong, Math.Clamp(cao / soMuc, 36, 46)),
            _ => (NutMenu.RongChiHinh, Math.Clamp(cao / soMuc, 36, 44))
        };
        _pnlMenu.Width = LogicalToDeviceUnits(rongMenu);
        _lblTenApp.Font = kieu == KieuNutMenu.ChiHinh ? _phongTenNho : _phongTen;
        // Quá thấp thì cột menu cuộn; chừa chỗ thanh cuộn để không bị cuộn ngang.
        var rongNut = _pnlMenu.Width - (caoNut * soMuc > cao ? SystemInformation.VerticalScrollBarWidth : 0);
        _pnlMuc.SuspendLayout();
        foreach (NutMenu nut in _pnlMuc.Controls)
        {
            nut.Kieu = kieu;
            nut.Size = new Size(rongNut, (int)(caoNut * phong));
            _toolTip.SetToolTip(nut, kieu == KieuNutMenu.ChiHinh || nut.TenGon != nut.Text ? nut.Text : null);
        }
        _pnlMuc.ResumeLayout();
        _dangXepMenu = false;
    }

    /// <summary>
    /// Toàn màn hình là cửa sổ không viền phủ kín màn hình, không chiếm quyền điều khiển màn hình,
    /// nên chuyển sang ứng dụng khác không bị chớp đen.
    /// </summary>
    private void DoiToanManHinh()
    {
        SuspendLayout();
        if (_truocToanManHinh is { } truoc)
        {
            _truocToanManHinh = null;
            FormBorderStyle = truoc.Vien;
            Bounds = truoc.Khung;
            WindowState = truoc.TinhTrang;
        }
        else
        {
            var tinhTrang = WindowState == FormWindowState.Maximized ? FormWindowState.Maximized : FormWindowState.Normal;
            _truocToanManHinh = (FormBorderStyle, tinhTrang, tinhTrang == FormWindowState.Maximized ? RestoreBounds : Bounds);
            var manHinh = Screen.FromControl(this).Bounds;
            WindowState = FormWindowState.Normal;
            FormBorderStyle = FormBorderStyle.None;
            Bounds = manHinh;
        }
        ResumeLayout();
        Invalidate(true);
    }

    /// <summary>Màn hình nhỏ hoặc phóng to chữ thì cửa sổ không được lớn hơn chỗ trống trên màn hình.</summary>
    protected override void OnLoad(EventArgs e)
    {
        var vung = Screen.FromControl(this).WorkingArea;
        MinimumSize = new Size(Math.Min(MinimumSize.Width, vung.Width), Math.Min(MinimumSize.Height, vung.Height));
        Size = new Size(Math.Min(Width, vung.Width), Math.Min(Height, vung.Height));
        Location = new Point(vung.X + (vung.Width - Width) / 2, vung.Y + (vung.Height - Height) / 2);
        base.OnLoad(e);
        HienThiNguoiDung(); // Đo lại chữ sau khi cửa sổ đã phóng theo màn hình.
        XepMenu();
    }

    private NutMenu TaoNutMenu(MucMenu muc)
    {
        var nut = new NutMenu(muc.Hinh, muc.TenGon ?? muc.Ten) { Text = muc.Ten };
        nut.Click += (_, _) => MoMuc(muc, nut);
        return nut;
    }

    private void MoMuc(MucMenu muc, Button nut)
    {
        var nutCu = _nutDangChon;
        if (nutCu is not null && nutCu != nut)
            _mucDaQua.Push(nutCu);
        _nutDangChon = nut;
        if (nutCu is not null)
            ToMauNutMenu(nutCu);
        ToMauNutMenu(nut);

        // Mỗi lần mở là một trang mới, nên dữ liệu luôn được đọc lại từ CSDL.
        TrangCoSo trang = muc.TaoTrang?.Invoke() ?? new ucChuaLam(muc.Ten);
        trang.Dock = DockStyle.Fill;
        var trangCu = _pnlNoiDung.Controls.Count > 0 ? _pnlNoiDung.Controls[0] : null;
        _pnlNoiDung.Controls.Add(trang);
        trang.BringToFront();
        trangCu?.Dispose();
        (trang as ucBanHang)?.VaoOTim();
    }

    private void ToMauNutMenu(Button nut)
    {
        var mau = GiaoDien.Mau;
        var dangChon = nut == _nutDangChon;
        nut.BackColor = dangChon ? mau.MenuDangChon : mau.NenMenu;
        nut.ForeColor = dangChon ? mau.ChuNhanManh : mau.ChuMenu;
        ((NutMenu)nut).DangChon = dangChon;
    }

    private void MoMenuNguoiDung() => MenuXo.Mo(_btnNguoiDung,
    [
        new("Việc cần làm", BieuTuong.Dung, MoViecCanLam),
        new("Hướng dẫn sử dụng", BieuTuong.TaiLieu, () => TepHuongDan.Mo(this, NoiDungHuongDan.TrangDau), "F1"),
        new("Đổi mật khẩu", BieuTuong.MatKhau, DoiMatKhau),
        GiaoDien.LaToi
            ? new("Giao diện sáng", BieuTuong.MatTroi, GiaoDien.ChuyenSangToi)
            : new("Giao diện tối", BieuTuong.MatTrang, GiaoDien.ChuyenSangToi),
        _truocToanManHinh is null
            ? new("Toàn màn hình", BieuTuong.PhongTo, DoiToanManHinh, "F11")
            : new("Thoát toàn màn hình", BieuTuong.ThuNho, DoiToanManHinh, "F11"),
        new("Đăng xuất", BieuTuong.DangXuat, HoiRoiDangXuat)
    ], 264);

    /// <summary>Nút tên người dùng rộng vừa chữ; tên quá dài thì cắt bớt, tên đầy đủ hiện khi trỏ chuột.</summary>
    private void HienThiNguoiDung()
    {
        var dayDu = $"{_nguoiDung.HoTen}  •  {_nguoiDung.TenVaiTro}";
        var (ten, chu) = (_nguoiDung.HoTen, dayDu);
        while (RongChu(chu) > LogicalToDeviceUnits(260) && ten.Length > 1)
        {
            ten = ten[..^1];
            chu = $"{ten.TrimEnd()}…  •  {_nguoiDung.TenVaiTro}";
        }
        _btnNguoiDung.Text = chu;
        _btnNguoiDung.Width = RongChu(chu) + LogicalToDeviceUnits(18 + 7 + 56); // Hình, khoảng cách, hai lề và mũi tên.
        _toolTip.SetToolTip(_btnNguoiDung, dayDu);

        int RongChu(string s) => TextRenderer.MeasureText(s, _btnNguoiDung.Font, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix).Width;
    }

    private void HienPhieuBep(int soChuaIn, bool canXem)
    {
        _btnPhieuBep.Text = soChuaIn == 0 ? "Phiếu bếp" : $"Phiếu bếp ({soChuaIn})";
        _phieuBepCanXem = canXem;
        ToMauPhieuBep();
    }

    /// <summary>Nổi màu khi có phiếu không ra giấy được, để thu ngân thấy dù đang ở mục nào.</summary>
    private void ToMauPhieuBep()
    {
        if (_phieuBepCanXem)
            ToMau.NutChinh(_btnPhieuBep, GiaoDien.Mau);
        else
            ToMau.NutPhu(_btnPhieuBep, GiaoDien.Mau);
    }

    private void MoPhieuBep()
    {
        using var form = new frmPhieuBep(_dichVu.PhieuBep, _mayInBep!, _nguoiDung.VaiTro);
        form.ShowDialog(this);
    }

    private void MoViecCanLam()
    {
        using var form = new frmHuongDan(_nguoiDung, trang => TepHuongDan.Mo(this, trang));
        form.ShowDialog(this);
        if (form.MucCanMo is { } muc && !IsDisposed)
            NutMuc(muc).PerformClick();
    }

    private void DoiMatKhau()
    {
        using var form = new frmDoiMatKhau(_dichVu.Auth, _nguoiDung.TenDangNhap);
        if (form.ShowDialog(this) == DialogResult.OK)
            MessageBox.Show(this, "Đã đổi mật khẩu.", "Ordlist", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void HoiRoiDangXuat()
    {
        if (_phienBanHang.DongYBo(this))
            DangXuat();
    }

    private DialogResult HoiMatKhau()
    {
        using var form = new frmKhoaManHinh(_dichVu.Auth, _nguoiDung, _phienBanHang.CoDonChuaLuu);
        return form.ShowDialog(this);
    }

    private INhanThayDoi? TrangDangMo => _pnlNoiDung.Controls.OfType<INhanThayDoi>().FirstOrDefault();

    /// <summary>Người vừa đổi không cần đọc lại việc mình làm. Riêng Chủ quán thì được báo là các máy khác đã có thể thấy.</summary>
    private void HienThayDoi(IReadOnlyList<DongThayDoi> tin)
    {
        var cuaNguoiKhac = tin.Where(t => t.MaNguoi != _nguoiDung.MaNguoiDung).ToList();
        if (cuaNguoiKhac.Count > 0)
            ThongBaoGoc.Hien(_pnlNoiDung, "Vừa có thay đổi", cuaNguoiKhac.Select(t => t.NoiDung));
        else if (LaChuQuan(_nguoiDung))
            ThongBaoGoc.Hien(_pnlNoiDung, "Đã gửi tới các máy đang mở", tin.Select(t => t.NoiDung));
    }

    /// <summary>Tài khoản vừa bị khóa: đóng hộp thoại đang mở, giữ đơn đang lập thành đơn nháp rồi về màn hình đăng nhập.</summary>
    private async Task RaVaLuuNhapAsync()
    {
        Enabled = false;
        await DongCuaSoCon.DongHetAsync(this);
        if (IsDisposed)
            return;
        LyDoBiRa = "Chủ quán vừa khóa tài khoản này.";
        if (_phienBanHang.CoDonChuaLuu && _phienBanHang.Don is { } don)
        {
            var ten = don.MaDonHang == 0 ? "Đơn đang lập" : $"Đơn {don.SoThuTu}";
            try
            {
                var daLuu = await Task.Run(() => _dichVu.DonHang.LuuNhapTruocKhiRoi(don, _nguoiDung.MaNguoiDung));
                LyDoBiRa += $"\n{ten} đã được lưu nháp, số {daLuu.SoThuTu}. Người khác mở tiếp được ở mục Đơn hàng.";
            }
            catch (Exception ex) when (HopThoai.LaLoiDaBiet(ex))
            {
                LyDoBiRa += $"\n{ten} chưa lưu được phần vừa sửa. {ex.Message}";
            }
        }
        if (!IsDisposed)
            DangXuat();
    }

    private void DangXuat()
    {
        if (IsDisposed)
            return;
        DaDangXuat = true;
        Close();
    }

    /// <param name="rong">0 thì nút chỉ có hình, chữ hiện khi trỏ chuột.</param>
    private void DatNutDau(Button nut, string chu, Action thaoTac, BieuTuong hinh, int rong = 0)
    {
        nut.FlatStyle = FlatStyle.Flat;
        nut.Font = new Font("Segoe UI", 9.5F);
        nut.Margin = new Padding(2, 0, 2, 0);
        nut.Size = new Size(rong == 0 ? 42 : rong, 40);
        nut.Text = chu;
        NutBo.DatHinh(nut, hinh, chiHinh: rong == 0);
        if (rong == 0)
            _toolTip.SetToolTip(nut, chu);
        nut.Click += (_, _) => thaoTac();
    }
}
