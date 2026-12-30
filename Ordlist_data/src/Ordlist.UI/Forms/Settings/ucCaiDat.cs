using Ordlist.Business;
using Ordlist.Business.Services;
using Ordlist.Core.Entities;
using Ordlist.Core.Exceptions;
using Ordlist.UI.Controls;
using Ordlist.UI.Forms.Setup;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Settings;

/// <summary>Mục Cài đặt: thông tin quán, VAT, logo, ảnh QR, mẫu hóa đơn, sao lưu và phục hồi.</summary>
public class ucCaiDat : TrangCoSo
{
    private readonly CauHinhService _service;
    private readonly int _maNguoiDung;
    private readonly Action _dangXuat;
    private CauHinhQuan? _cauHinh;
    private byte[]? _mauHoaDon;

    private readonly Panel _pnlThongTin = new();
    private readonly Label _lblTieuDe = new();
    private readonly TextBox _txtTenQuan = new() { MaxLength = 150 };
    private readonly TextBox _txtSlogan = new() { MaxLength = 100 };
    private readonly TextBox _txtDiaChi = new() { MaxLength = 250 };
    private readonly TextBox _txtDienThoai = new() { MaxLength = 20 };
    private readonly TextBox _txtVat = new() { MaxLength = 6 };
    private readonly TextBox _txtMau = new() { ReadOnly = true };
    private readonly TextBox _txtGhiChu = new() { MaxLength = 500, Multiline = true, AcceptsReturn = true, ScrollBars = ScrollBars.Vertical };
    private readonly Button _btnChonMau = new();
    private readonly Button _btnLayMau = new();
    private readonly OChonAnh _logo = new("Logo quán");
    private readonly OChonAnh _qr = new("Ảnh QR chuyển khoản");
    private readonly CheckBox _chkAmBao = new();
    private readonly Button _btnLuu = new();
    private readonly Button _btnChoMayKhac = new();
    private readonly Button _btnMaKhoiPhuc = new();
    private readonly Label _lblThongBao = new();

    private readonly Button _btnPhucHoi;
    private readonly KhungDanhSach<BanSaoLuu> _khungSaoLuu = new("Sao lưu dữ liệu", _ => true,
        new("Thời gian", 130, b => b.ThoiGian?.ToString("dd/MM/yyyy HH:mm:ss") ?? "Không rõ"),
        new("Loại", 150, b => b.LaTuDong ? "Tự động khi chốt ca" : b.TenTep.Contains("_truoc-phuc-hoi") ? "Tự lưu trước khi phục hồi" : "Sao lưu"),
        new("Tên tệp", 320, b => b.TenTep));

    /// <param name="dangXuat">Gọi sau khi phục hồi, vì tài khoản trong dữ liệu cũ có thể khác.</param>
    /// <param name="ketNoiMang">Có giá trị khi máy này giữ dữ liệu cho các máy khác trong quán.</param>
    public ucCaiDat(CauHinhService service, MaKhoiPhucService maKhoiPhuc, NguoiDung nguoiDung, Action dangXuat, KetNoiMangService? ketNoiMang = null)
    {
        _service = service;
        _maNguoiDung = nguoiDung.MaNguoiDung;
        _dangXuat = dangXuat;

        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1100, 600);
        Padding = new Padding(20, 12, 20, 8);
        AutoScroll = true;
        AutoScrollMinSize = new Size(1020, 634); // Cửa sổ thấp thì cuộn, không ép bảng sao lưu mất hết dòng.

        _pnlThongTin.Dock = DockStyle.Top;
        _pnlThongTin.Height = 396;
        _lblTieuDe.SetBounds(0, 0, 500, 32);
        _lblTieuDe.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _lblTieuDe.Text = "Thông tin quán";
        DatO("Tên quán", _txtTenQuan, 0, 40, 240);
        DatO("Slogan (có thể để trống)", _txtSlogan, 260, 40, 240);
        DatO("Địa chỉ", _txtDiaChi, 0, 100, 500);
        DatO("Điện thoại", _txtDienThoai, 0, 160, 300);
        DatO("VAT mặc định (%)", _txtVat, 320, 160, 180);
        DatO("Mẫu hóa đơn Word", _txtMau, 0, 220, 270);
        DatNut(_btnChonMau, "Chọn tệp...", 280, 242, 104, 30);
        _btnChonMau.Click += (_, _) => ChonMau();
        DatNut(_btnLayMau, "Lấy tệp về", 394, 242, 106, 30);
        _btnLayMau.Click += (_, _) => LayMauVe();
        DatO("Lời nhắn cuối hóa đơn (có thể để trống)", _txtGhiChu, 540, 280, 440);
        _txtGhiChu.Height = 50;
        _chkAmBao.SetBounds(0, 282, 500, 28);
        _chkAmBao.Font = new Font("Segoe UI", 9.5F);
        _chkAmBao.Text = "Máy Thu ngân kêu khi Phục vụ lưu đơn mới";
        DatNut(_btnLuu, "Lưu thông tin quán", 0, 320, 180, 38);
        _btnLuu.Click += async (_, _) => await LuuAsync();
        _lblThongBao.SetBounds(192, 318, 326, 60);
        _lblThongBao.Font = new Font("Segoe UI", 9.5F);
        _lblThongBao.UseMnemonic = false;
        DatNut(_btnChoMayKhac, "Cho máy khác kết nối", 770, 0, 210, 32);
        _btnChoMayKhac.Visible = ketNoiMang is not null;
        _btnChoMayKhac.Click += (_, _) =>
        {
            using var form = new frmChoMayKhac(ketNoiMang!, _maNguoiDung);
            form.ShowDialog(this);
        };
        DatNut(_btnMaKhoiPhuc, "Tạo mã khôi phục", 540, 0, 210, 32);
        _btnMaKhoiPhuc.Click += (_, _) =>
        {
            using var form = new frmTaoMaKhoiPhuc(maKhoiPhuc, nguoiDung.TenDangNhap);
            form.ShowDialog(this);
        };
        _logo.Location = new Point(540, 40);
        _qr.Location = new Point(770, 40);
        _pnlThongTin.Controls.AddRange([_lblTieuDe, _chkAmBao, _btnChonMau, _btnLayMau, _btnLuu, _btnChoMayKhac, _btnMaKhoiPhuc, _lblThongBao, _logo, _qr]);

        _khungSaoLuu.ThemNut("Sao lưu ngay", 130, SaoLuuAsync, laChinh: true);
        _btnPhucHoi = _khungSaoLuu.ThemNut("Phục hồi bản đang chọn", 200, PhucHoiAsync);
        _khungSaoLuu.ThemNut("Tải lại", 90, () => TaiSaoLuuAsync());
        _khungSaoLuu.DoiDongChon += () => _btnPhucHoi.Enabled = _khungSaoLuu.DangChon is not null;
        _btnPhucHoi.Enabled = false;
        _khungSaoLuu.Dock = DockStyle.Fill;

        Controls.AddRange([_khungSaoLuu, _pnlThongTin]);
        ResumeLayout(false);
        PerformLayout();
        _btnLuu.Enabled = false;
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        await Task.WhenAll(TaiThongTinAsync(), TaiSaoLuuAsync());
    }

    protected override void ApDungMau(BangMau mau)
    {
        foreach (Control o in _pnlThongTin.Controls)
        {
            if (o is TextBox)
                ToMau.ONhap(o, mau);
        }
        ToMau.NutPhu(_btnChonMau, mau);
        ToMau.NutPhu(_btnLayMau, mau);
        ToMau.NutPhu(_btnChoMayKhac, mau);
        ToMau.NutPhu(_btnMaKhoiPhuc, mau);
        ToMau.NutChinh(_btnLuu, mau);
        _logo.ApDungMau(mau);
        _qr.ApDungMau(mau);
        _khungSaoLuu.ApDungMau(mau);
        _lblThongBao.ForeColor = mau.ChuPhu;
    }

    private async Task<bool> TaiThongTinAsync()
    {
        try
        {
            var cauHinh = await Task.Run(_service.Lay);
            if (IsDisposed)
                return false;
            _cauHinh = cauHinh;
            _txtTenQuan.Text = cauHinh.TenQuan;
            _txtSlogan.Text = cauHinh.Slogan;
            _txtDiaChi.Text = cauHinh.DiaChi;
            _txtDienThoai.Text = cauHinh.DienThoai;
            _txtVat.Text = DinhDangSo.PhanTram(cauHinh.VatMacDinh);
            _txtGhiChu.Text = cauHinh.GhiChuCuoi;
            _chkAmBao.Checked = cauHinh.AmBaoDonMoi;
            _logo.Hien(cauHinh.LogoAnh);
            _qr.Hien(cauHinh.AnhQR);
            HienMau(cauHinh.MauHoaDon, "Mẫu riêng của quán");
            _btnLuu.Enabled = true;
            if (cauHinh.ConThongTinMau)
                Bao("Đang là thông tin mẫu. Hãy nhập thông tin thật của quán.");
            return true;
        }
        catch (LoiCsdlException ex)
        {
            if (!IsDisposed)
                Bao(ex.Message, laLoi: true);
            return false;
        }
    }

    private void HienMau(byte[]? mau, string ten)
    {
        _mauHoaDon = mau;
        _txtMau.Text = mau is null ? "Mẫu có sẵn của app" : ten;
        _btnLayMau.Enabled = mau is not null;
    }

    private void ChonMau()
    {
        using var hopThoai = new OpenFileDialog { Title = "Chọn mẫu hóa đơn", Filter = "Word (*.docx)|*.docx" };
        if (hopThoai.ShowDialog(this) != DialogResult.OK)
            return;
        try
        {
            HienMau(File.ReadAllBytes(hopThoai.FileName), Path.GetFileName(hopThoai.FileName));
            Bao("Bấm Lưu thông tin quán để dùng mẫu này.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Bao("Không đọc được tệp. Nếu đang mở trong Word, hãy đóng lại rồi chọn lại.", laLoi: true);
        }
    }

    /// <summary>Mẫu nằm trong CSDL, nên muốn sửa trong Word thì phải lấy về máy trước.</summary>
    private void LayMauVe()
    {
        using var hopThoai = new SaveFileDialog { FileName = "MauHoaDon.docx", Filter = "Word (*.docx)|*.docx" };
        if (hopThoai.ShowDialog(this) != DialogResult.OK)
            return;
        try
        {
            File.WriteAllBytes(hopThoai.FileName, _mauHoaDon!);
            Bao("Đã lấy mẫu về. Sửa trong Word xong thì chọn lại tệp và bấm Lưu.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Bao("Không ghi được tệp vào chỗ này. Hãy chọn thư mục khác.", laLoi: true);
        }
    }

    private async Task LuuAsync()
    {
        if (_cauHinh is not { } cu)
            return;
        var moi = new CauHinhQuan
        {
            TenQuan = _txtTenQuan.Text,
            Slogan = _txtSlogan.Text,
            DiaChi = _txtDiaChi.Text,
            DienThoai = _txtDienThoai.Text,
            VatMacDinh = DinhDangSo.DocPhanTram(_txtVat.Text) ?? -1,
            LogoAnh = _logo.DuLieu,
            AnhQR = _qr.DuLieu,
            MauHoaDon = _mauHoaDon,
            GhiChuCuoi = _txtGhiChu.Text,
            AmBaoDonMoi = _chkAmBao.Checked,
            PhienBan = cu.PhienBan
        };

        _btnLuu.Enabled = false;
        try
        {
            var loi = await Task.Run(() => _service.Luu(_maNguoiDung, moi));
            if (IsDisposed)
                return;
            if (loi is not null)
            {
                Bao(loi.ThongBao, laLoi: true);
                OCuaTruong(loi.Truong)?.Focus();
                return;
            }
            // Đọc lại để có phiên bản mới, nếu không lần lưu sau sẽ bị coi là máy khác vừa sửa.
            if (await TaiThongTinAsync())
                Bao("Đã lưu cho mọi máy trong quán.");
        }
        catch (Exception ex) when (ex is LoiCsdlException or KhongDuQuyenException)
        {
            if (!IsDisposed)
                Bao(ex.Message, laLoi: true);
        }
        finally
        {
            if (!IsDisposed)
                _btnLuu.Enabled = true;
        }
    }

    private Control? OCuaTruong(string? truong) => truong switch
    {
        nameof(CauHinhQuan.TenQuan) => _txtTenQuan,
        nameof(CauHinhQuan.Slogan) => _txtSlogan,
        nameof(CauHinhQuan.DiaChi) => _txtDiaChi,
        nameof(CauHinhQuan.DienThoai) => _txtDienThoai,
        nameof(CauHinhQuan.VatMacDinh) => _txtVat,
        nameof(CauHinhQuan.GhiChuCuoi) => _txtGhiChu,
        _ => null
    };

    private async Task TaiSaoLuuAsync(string? thongBao = null)
    {
        // Gói vào Tuple vì ChayAsync dùng null để báo "không chạy được".
        if (await _khungSaoLuu.ChayAsync(() => Tuple.Create(_service.LayBanSaoLuu(_maNguoiDung))) is not { Item1: var ketQua })
            return;
        _khungSaoLuu.Hien(ketQua.DanhSach ?? []);
        var tuDong = ketQua.LanTuDong is { } lan ? $"Tự sao lưu gần nhất: {lan:dd/MM/yyyy HH:mm}." : "Chưa có lần tự sao lưu nào khi chốt ca.";
        _khungSaoLuu.Bao(thongBao ?? tuDong + " " + (ketQua.DanhSach is null
            ? $"Sao lưu được ghi trên máy chủ dữ liệu {ketQua.May}. Muốn xem các bản và phục hồi, hãy mở app trên máy đó."
            : $"Tệp nằm trên máy chủ dữ liệu {ketQua.May}, trong {ketQua.ThuMuc}. Nên chép thêm một bản ra USB."));
    }

    private async Task SaoLuuAsync()
    {
        _khungSaoLuu.Bao("Đang sao lưu...");
        if (await _khungSaoLuu.ChayAsync(() => _service.SaoLuu(_maNguoiDung)) is { } tenTep)
            await TaiSaoLuuAsync($"Đã sao lưu vào tệp {tenTep} trên máy chủ dữ liệu.");
    }

    private async Task PhucHoiAsync()
    {
        if (_khungSaoLuu.DangChon is not { } ban
            || await _khungSaoLuu.ChayAsync(() => _service.LayMayDangNoi(_maNguoiDung)) is not { } mayKhac
            || !DaXacNhan(ban, mayKhac))
            return;

        // Khóa cả cửa sổ: CSDL tạm ngắt trong lúc phục hồi nên mục nào cũng không dùng được.
        var cuaSo = FindForm()!;
        cuaSo.Enabled = false;
        _khungSaoLuu.Bao("Đang phục hồi, xin đừng tắt máy...");
        string? banTruocDo;
        try
        {
            banTruocDo = await _khungSaoLuu.ChayAsync(() => _service.PhucHoi(_maNguoiDung, ban.TenTep));
        }
        finally
        {
            cuaSo.Enabled = true;
        }
        if (banTruocDo is null)
            return;
        MessageBox.Show(this,
            $"Đã phục hồi dữ liệu.\n\nDữ liệu ngay trước đó được giữ trong tệp {banTruocDo}.\nBạn cần đăng nhập lại.",
            "Ordlist", MessageBoxButtons.OK, MessageBoxIcon.Information);
        _dangXuat();
    }

    private bool DaXacNhan(BanSaoLuu ban, IReadOnlyList<string> mayKhac)
    {
        var phucHoi = new TaskDialogButton("Phục hồi");
        var huy = new TaskDialogButton("Hủy");
        return TaskDialog.ShowDialog(this, new TaskDialogPage
        {
            Caption = "Ordlist",
            Heading = "Thay toàn bộ dữ liệu hiện tại?",
            Text = $"Dữ liệu sẽ trở về bản {ban.ThoiGian?.ToString("HH:mm:ss dd/MM/yyyy") ?? ban.TenTep}. "
                   + "Đơn hàng, món, khách và tài khoản thêm hoặc sửa sau lúc đó sẽ mất.\n\n"
                   + "App tự sao lưu dữ liệu hiện tại trước khi thay.\n\n"
                   + (mayKhac.Count == 0
                       ? "Không thấy máy nào khác đang kết nối."
                       : $"Máy đang kết nối: {string.Join(", ", mayKhac)}. Hãy báo mọi người lưu đơn đang lập và đóng app, vì các máy này sẽ bị ngắt."),
            Icon = TaskDialogIcon.Warning,
            Buttons = { phucHoi, huy },
            DefaultButton = huy,
            AllowCancel = true
        }) == phucHoi;
    }

    private void Bao(string thongBao, bool laLoi = false)
    {
        _lblThongBao.ForeColor = laLoi ? GiaoDien.Mau.Loi : GiaoDien.Mau.ChuPhu;
        _lblThongBao.Text = thongBao;
    }

    private void DatO(string chu, TextBox o, int x, int y, int rong)
    {
        var nhan = new Label { Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Text = chu };
        nhan.SetBounds(x, y, rong, 22);
        o.SetBounds(x, y + 24, rong, 27);
        o.Font = new Font("Segoe UI", 10.5F);
        o.BorderStyle = BorderStyle.FixedSingle;
        _pnlThongTin.Controls.AddRange([nhan, o]);
    }

    private static void DatNut(Button nut, string chu, int x, int y, int rong, int cao)
    {
        nut.SetBounds(x, y, rong, cao);
        nut.FlatStyle = FlatStyle.Flat;
        nut.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        nut.Text = chu;
    }
}
