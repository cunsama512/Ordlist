using Ordlist.Business.Services;
using Ordlist.Core.Entities;
using Ordlist.Core.Exceptions;
using Ordlist.UI.Controls;
using Ordlist.UI.Settings;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Main;

/// <summary>
/// Form chính của ứng dụng. Đăng nhập xong form này chỉ ẩn đi, đăng xuất thì hiện lại.
/// </summary>
public partial class frmLogin : FormCoSo
{
    private readonly AuthService _authService;
    private readonly DichVu _dichVu;
    private readonly KhungO _khungTaiKhoan;
    private readonly KhungO _khungMatKhau;
    private readonly Font _phongTenApp = new("Segoe UI", 12F, FontStyle.Bold);

    private string? _lyDoBiRa;

    /// <param name="lyDoBiRa">Khác null thì hiện thông báo vì sao người dùng bị đưa về đây.</param>
    public frmLogin(DichVu dichVu, string? lyDoBiRa = null)
    {
        _lyDoBiRa = lyDoBiRa;
        _dichVu = dichVu;
        _authService = dichVu.Auth;
        InitializeComponent();
        NutHienMatKhau.Gan(txtMatKhau);
        _khungTaiKhoan = new KhungO(txtTaiKhoan) { TabIndex = txtTaiKhoan.TabIndex };
        _khungMatKhau = new KhungO(txtMatKhau) { TabIndex = txtMatKhau.TabIndex };
        pnlRightLogin.Controls.AddRange([_khungTaiKhoan, _khungMatKhau]);
        pnlRightLogin.Paint += VeLogo;
        pnlRightLogin.Resize += (_, _) => XepBenPhai();
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);

        var caiDat = CaiDatNguoiDung.HienTai;
        txtTaiKhoan.Text = caiDat.TenDangNhap ?? string.Empty;
        chkGhiNho.Checked = caiDat.TenDangNhap is not null;
        DatConTro();
        BaoLyDoBiRa();
    }

    protected override async void OnLoad(EventArgs e)
    {
        // Màn hình nhỏ hoặc phóng to chữ thì cửa sổ không được lớn hơn chỗ trống trên màn hình.
        var vung = Screen.FromControl(this).WorkingArea;
        MinimumSize = new Size(Math.Min(MinimumSize.Width, vung.Width), Math.Min(MinimumSize.Height, vung.Height));
        Size = new Size(Math.Min(Width, vung.Width), Math.Min(Height, vung.Height));
        Location = new Point(vung.X + (vung.Width - Width) / 2, vung.Y + (vung.Height - Height) / 2);
        base.OnLoad(e);
        XepHaiBen();
        await TaiThongTinQuanAsync();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        XepHaiBen();
    }

    /// <summary>Tên quán và slogan do Chủ quán nhập trong Cài đặt. Không đọc được thì để tên Ordlist, không chặn đăng nhập.</summary>
    private async Task TaiThongTinQuanAsync()
    {
        try
        {
            var quan = await Task.Run(_dichVu.CauHinh.Lay);
            var ten = quan.TenQuan.Replace(CauHinhQuan.DauMau, "").Trim();
            if (!IsDisposed)
                pnlLeftBanner.Dat(ten.Length == 0 ? "Ordlist" : ten, quan.Slogan.Trim());
        }
        catch (LoiCsdlException)
        {
            // Bấm Đăng nhập sẽ báo lỗi kết nối.
        }
    }

    private int Px(int giaTri) => LogicalToDeviceUnits(giaTri);

    /// <summary>Hai bên chia theo bề ngang cửa sổ; cửa sổ quá hẹp thì chỉ còn phần đăng nhập.</summary>
    private void XepHaiBen()
    {
        if (pnlLeftBanner is null || WindowState == FormWindowState.Minimized)
            return;
        pnlLeftBanner.Visible = ClientSize.Width >= Px(700);
        pnlLeftBanner.Width = Math.Min(Px(640), ClientSize.Width * 41 / 88);
        XepBenPhai();
    }

    /// <summary>Logo và tên app ở góc trên, ngang hàng với nút sáng/tối.</summary>
    private void VeLogo(object? nguon, PaintEventArgs e)
    {
        var canh = Px(32);
        var o = new Rectangle(Px(20), btnSangToi.Top + (btnSangToi.Height - canh) / 2, canh, canh);
        e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
        e.Graphics.DrawImage(HinhAnhApp.Logo, o);
        TextRenderer.DrawText(e.Graphics, "Ordlist", _phongTenApp, new Rectangle(o.Right + Px(8), o.Top, Px(120), o.Height),
            GiaoDien.Mau.Chu, TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }

    private void XepBenPhai()
    {
        if (_khungMatKhau is null || pnlRightLogin.Height == 0)
            return;
        var thap = pnlRightLogin.Height < Px(480);
        var rong = Math.Min(Px(362), pnlRightLogin.Width - Px(48));
        var x = (pnlRightLogin.Width - rong) / 2;
        var caoKhoi = Px(thap ? 316 : 372);
        var y = Math.Max(Px(thap ? 40 : 52), (pnlRightLogin.Height - caoKhoi) / 2 - Px(8));

        btnSangToi.SetBounds(pnlRightLogin.Width - Px(166), Px(thap ? 4 : 12), Px(150), Px(36));
        Dat(lblBrandName, thap ? 40 : 46, 0);
        lblBrandName.Left -= Px(4); // Chữ lớn bị thụt vào nhiều hơn chữ nhỏ.
        Dat(lblLoginSub, 24, thap ? 6 : 18);
        Dat(lblTaiKhoan, 24, 0);
        Dat(_khungTaiKhoan, thap ? 38 : 44, thap ? 4 : 12);
        Dat(lblMatKhau, 24, 0);
        Dat(_khungMatKhau, thap ? 38 : 44, thap ? 2 : 8);
        chkGhiNho.Location = new Point(x, y + (Px(30) - chkGhiNho.Height) / 2);
        lnkQuenMatKhau.Location = new Point(x + rong - lnkQuenMatKhau.Width, y + (Px(30) - lnkQuenMatKhau.Height) / 2);
        y += Px(thap ? 32 : 40);
        Dat(btnDangNhap, thap ? 44 : 48, 6);
        var chan = pnlRightLogin.Height - Px(thap ? 24 : 34);
        lblThongBao.SetBounds(x, y, rong, Math.Max(Px(20), chan - y));
        lblFooterInfo.SetBounds(x, chan, rong, Px(20));

        void Dat(Control o, int cao, int cachDuoi)
        {
            o.SetBounds(x, y, rong, Px(cao));
            y += Px(cao + cachDuoi);
        }
    }

    protected override void ApDungMau(BangMau mau)
    {
        pnlLeftBanner.BackColor = mau.NenGioiThieu;
        pnlLeftBanner.Invalidate();
        pnlRightLogin.BackColor = mau.NenThe;
        lblBrandName.ForeColor = mau.ChuNhanManh;
        lblLoginSub.ForeColor = lblFooterInfo.ForeColor = mau.ChuPhu;
        lblTaiKhoan.ForeColor = lblMatKhau.ForeColor = mau.Chu;
        chkGhiNho.ForeColor = mau.Chu;
        _khungTaiKhoan.ApDungMau(mau);
        _khungMatKhau.ApDungMau(mau);
        lnkQuenMatKhau.LinkColor = lnkQuenMatKhau.ActiveLinkColor = mau.ChuNhanManh;
        ToMau.NutChinh(btnDangNhap, mau);
        lblThongBao.ForeColor = mau.Loi;
        ToMau.NutChim(btnSangToi, mau.NenThe, mau);
        btnSangToi.Text = GiaoDien.LaToi ? "Giao diện sáng" : "Giao diện tối";
        NutBo.DatHinh(btnSangToi, GiaoDien.LaToi ? BieuTuong.MatTroi : BieuTuong.MatTrang);
    }

    private async void btnDangNhap_Click(object? sender, EventArgs e) => await DangNhapAsync();

    private async Task DangNhapAsync()
    {
        var ten = txtTaiKhoan.Text.Trim();
        var matKhau = txtMatKhau.Text;

        DatDangXuLy(true);
        try
        {
            // Chạy nền để cửa sổ không bị đơ khi SQL Server trả lời chậm.
            var ketQua = await Task.Run(() => _authService.DangNhap(ten, matKhau));
            if (IsDisposed)
                return;

            if (ketQua.NguoiDung is { } nguoiDung)
            {
                if (nguoiDung.PhaiDoiMatKhau && !DaDoiMatKhauTam(ten, matKhau))
                {
                    txtMatKhau.Clear();
                    lblThongBao.Text = "Bạn cần đổi mật khẩu tạm trước khi sử dụng.";
                    return;
                }
                LuuTenDangNhap(ten);
                MoManHinhChinh(nguoiDung);
                return;
            }

            lblThongBao.Text = ketQua.ThongBao;
            txtMatKhau.Clear();
        }
        catch (LoiCsdlException ex)
        {
            if (IsDisposed)
                return;
            lblThongBao.Text = ex.Message;
        }
        finally
        {
            if (!IsDisposed)
                DatDangXuLy(false);
        }
        DatConTro();
    }

    private bool DaDoiMatKhauTam(string ten, string matKhauTam)
    {
        using var form = new frmDoiMatKhau(_authService, ten, matKhauTam);
        return form.ShowDialog(this) == DialogResult.OK;
    }

    private void MoManHinhChinh(NguoiDung nguoiDung)
    {
        var manHinhChinh = new frmMain(nguoiDung, _dichVu);
        manHinhChinh.FormClosed += (_, _) =>
        {
            if (manHinhChinh.DaDangXuat)
            {
                _lyDoBiRa = manHinhChinh.LyDoBiRa;
                HienLaiSauDangXuat();
            }
            else
                Close(); // Người dùng chọn Thoát: đóng luôn ứng dụng.
        };
        Hide();
        txtMatKhau.Clear();
        manHinhChinh.Show();
    }

    private void HienLaiSauDangXuat()
    {
        if (!chkGhiNho.Checked)
            txtTaiKhoan.Clear();
        Show();
        Activate();
        DatConTro();
        BaoLyDoBiRa();
        _ = TaiThongTinQuanAsync(); // Chủ quán có thể vừa đổi tên quán hay slogan.
    }

    /// <summary>Giữ tới khi người dùng bấm vào, vì họ có thể đang không nhìn màn hình lúc bị đưa ra.</summary>
    private void BaoLyDoBiRa()
    {
        if (_lyDoBiRa is not { } lyDo)
            return;
        _lyDoBiRa = null;
        ThongBaoGoc.Hien(this, "Đã đăng xuất khỏi máy này", [lyDo], tuTat: false);
    }

    private void LuuTenDangNhap(string ten)
    {
        CaiDatNguoiDung.HienTai.TenDangNhap = chkGhiNho.Checked ? ten : null;
        CaiDatNguoiDung.HienTai.Luu();
    }

    private void DatDangXuLy(bool dangXuLy)
    {
        if (dangXuLy)
            lblThongBao.Text = string.Empty;
        txtTaiKhoan.Enabled = txtMatKhau.Enabled = !dangXuLy;
        btnDangNhap.Enabled = chkGhiNho.Enabled = !dangXuLy;
        btnDangNhap.Text = dangXuLy ? "Đang kiểm tra..." : "Đăng nhập";
    }

    private void DatConTro() => (txtTaiKhoan.TextLength == 0 ? txtTaiKhoan : txtMatKhau).Focus();

    private void btnSangToi_Click(object? sender, EventArgs e) => GiaoDien.ChuyenSangToi();

    private void lnkQuenMatKhau_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        using var form = new frmQuenMatKhau(_dichVu.MaKhoiPhuc, txtTaiKhoan.Text.Trim());
        if (form.ShowDialog(this) != DialogResult.OK)
            return;
        txtTaiKhoan.Text = form.TenDangNhap;
        txtMatKhau.Clear();
        lblThongBao.Text = "Đã đặt mật khẩu mới. Hãy đăng nhập bằng mật khẩu này.";
        DatConTro();
    }
}
