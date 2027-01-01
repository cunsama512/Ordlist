using Ordlist.Business.Services;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.UI.Controls;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Staff;

/// <summary>Mục Nhân viên: danh sách tài khoản, thêm, sửa, đặt lại mật khẩu, khóa và mở khóa.</summary>
public class ucNhanVien : TrangCoSo
{
    private const string TatCaVaiTro = "Tất cả vai trò";

    private readonly NhanVienService _service;
    private readonly CauHinhService _cauHinh;
    private readonly NguoiDung _nguoiDung;
    private readonly Action _thongTinCuaToiDaDoi;
    private IReadOnlyList<NguoiDung> _tatCa = [];

    private readonly Label _lblTieuDe = new();
    private readonly TextBox _txtTim = new();
    private readonly ComboBox _cboVaiTro = new();
    private readonly ComboBox _cboTrangThai = new();
    private readonly FlowLayoutPanel _pnlLoc = new();
    private readonly FlowLayoutPanel _pnlNut = new();
    private readonly Button _btnThem = new();
    private readonly Button _btnSua = new();
    private readonly Button _btnDatLai = new();
    private readonly Button _btnKhoa = new();
    private readonly Button _btnTaiLai = new();
    private readonly DataGridView _bang = new();
    private readonly Label _lblThongBao = new();

    /// <param name="thongTinCuaToiDaDoi">Gọi khi họ tên hoặc tên đăng nhập của chính người đang dùng vừa được sửa.</param>
    public ucNhanVien(NhanVienService service, CauHinhService cauHinh, NguoiDung nguoiDung, Action thongTinCuaToiDaDoi)
    {
        _service = service;
        _cauHinh = cauHinh;
        _nguoiDung = nguoiDung;
        _thongTinCuaToiDaDoi = thongTinCuaToiDaDoi;

        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1100, 600);
        Padding = new Padding(20, 12, 20, 12);

        _lblTieuDe.Dock = DockStyle.Top;
        _lblTieuDe.Height = 40;
        _lblTieuDe.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _lblTieuDe.Text = "Nhân viên";

        TaoThanhLoc();
        TaoThanhNut();
        TaoBang();

        _lblThongBao.Dock = DockStyle.Bottom;
        _lblThongBao.Height = 30;
        _lblThongBao.Font = new Font("Segoe UI", 9.5F);
        _lblThongBao.TextAlign = ContentAlignment.MiddleLeft;

        Controls.AddRange([_bang, _pnlNut, _pnlLoc, _lblTieuDe, _lblThongBao]);
        ResumeLayout(false);
        PerformLayout();
        CapNhatNut();
    }

    private NguoiDung? DangChon => _bang.CurrentRow?.Tag as NguoiDung;

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        await TaiLaiAsync();
    }

    protected override void ApDungMau(BangMau mau)
    {
        ToMau.ONhap(_txtTim, mau);
        ToMau.ONhap(_cboVaiTro, mau);
        ToMau.ONhap(_cboTrangThai, mau);
        ToMau.NutChinh(_btnThem, mau);
        foreach (var nut in new[] { _btnSua, _btnDatLai, _btnKhoa, _btnTaiLai })
            ToMau.NutPhu(nut, mau);
        ToMau.Bang(_bang, mau);
        HienDanhSach(DangChon?.MaNguoiDung);
    }

    private void TaoThanhLoc()
    {
        _pnlLoc.Dock = DockStyle.Top;
        _pnlLoc.AutoSize = true;

        _txtTim.Width = 300;
        _txtTim.BorderStyle = BorderStyle.FixedSingle;
        _txtTim.PlaceholderText = "Tìm theo tên, tài khoản, điện thoại";
        _txtTim.TextChanged += (_, _) => HienDanhSach(DangChon?.MaNguoiDung);

        DatOChon(_cboVaiTro, [TatCaVaiTro, .. Enum.GetValues<VaiTro>().Select(v => v.TenHienThi())]);
        DatOChon(_cboTrangThai, ["Tất cả trạng thái", "Đang hoạt động", "Đã khóa"]);

        foreach (Control o in new Control[] { _txtTim, _cboVaiTro, _cboTrangThai })
        {
            o.Font = new Font("Segoe UI", 10F);
            o.Margin = new Padding(0, 4, 10, 4);
        }
        _pnlLoc.Controls.AddRange([_txtTim, _cboVaiTro, _cboTrangThai]);
    }

    private void DatOChon(ComboBox o, string[] giaTri)
    {
        o.Width = 170;
        o.DropDownStyle = ComboBoxStyle.DropDownList;
        o.Items.AddRange(giaTri);
        o.SelectedIndex = 0;
        o.SelectedIndexChanged += (_, _) => HienDanhSach(DangChon?.MaNguoiDung);
    }

    private void TaoThanhNut()
    {
        _pnlNut.Dock = DockStyle.Top;
        _pnlNut.AutoSize = true;
        DatNut(_btnThem, "Thêm nhân viên", 150, async () => await MoFormThongTinAsync(null));
        DatNut(_btnSua, "Sửa", 90, async () => await MoFormThongTinAsync(DangChon));
        DatNut(_btnDatLai, "Đặt lại mật khẩu", 150, async () => await DatLaiMatKhauAsync());
        DatNut(_btnKhoa, "Khóa", 110, async () => await KhoaHoacMoKhoaAsync());
        DatNut(_btnTaiLai, "Tải lại", 90, async () => await TaiLaiAsync());
        _pnlNut.Controls.AddRange([_btnThem, _btnSua, _btnDatLai, _btnKhoa, _btnTaiLai]);
    }

    private static void DatNut(Button nut, string chu, int rong, Action thaoTac)
    {
        nut.Size = new Size(rong, 38);
        nut.Margin = new Padding(0, 4, 10, 4);
        nut.FlatStyle = FlatStyle.Flat;
        nut.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        nut.Text = chu;
        nut.Click += (_, _) => thaoTac();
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
        _bang.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
        _bang.DefaultCellStyle.Padding = new Padding(0, 6, 0, 6);
        _bang.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
        _bang.EnableHeadersVisualStyles = false;
        _bang.MultiSelect = false;
        _bang.ReadOnly = true;
        _bang.RowHeadersVisible = false;
        _bang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        ThemCot("Họ tên", 190);
        ThemCot("Tên đăng nhập", 130);
        ThemCot("Vai trò", 90);
        ThemCot("Điện thoại", 110);
        ThemCot("Email", 190);
        ThemCot("Ngày vào làm", 110);
        ThemCot("Trạng thái", 130);

        _bang.SelectionChanged += (_, _) => CapNhatNut();
        _bang.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex >= 0)
                await MoFormThongTinAsync(DangChon);
        };
    }

    private void ThemCot(string ten, float tyLe) =>
        _bang.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = ten,
            FillWeight = tyLe,
            SortMode = DataGridViewColumnSortMode.NotSortable
        });

    private async Task TaiLaiAsync(int? chonMa = null, string? thongBao = null)
    {
        chonMa ??= DangChon?.MaNguoiDung;
        var danhSach = await ChayAsync(() => _service.LayDanhSach(_nguoiDung.MaNguoiDung));
        if (danhSach is null || IsDisposed)
            return;

        _tatCa = danhSach;
        CapNhatThongTinCuaToi();
        HienDanhSach(chonMa);
        if (thongBao is not null)
            Bao(thongBao, laLoi: false);
    }

    /// <summary>Chạy nền để cửa sổ không đơ. Có lỗi thì hiện câu báo và trả về default.</summary>
    private async Task<T?> ChayAsync<T>(Func<T> thaoTac)
    {
        _pnlNut.Enabled = false;
        try
        {
            return await Task.Run(thaoTac);
        }
        catch (Exception ex) when (ex is LoiCsdlException or KhongDuQuyenException)
        {
            if (!IsDisposed)
                Bao(ex.Message, laLoi: true);
            return default;
        }
        finally
        {
            if (!IsDisposed)
                _pnlNut.Enabled = true;
        }
    }

    private void HienDanhSach(int? chonMa)
    {
        var tuKhoa = _txtTim.Text.Trim();
        var loc = _tatCa
            .Where(nv => _cboVaiTro.SelectedIndex <= 0 || nv.TenVaiTro == (string?)_cboVaiTro.SelectedItem)
            .Where(nv => _cboTrangThai.SelectedIndex <= 0 || nv.TrangThai == (_cboTrangThai.SelectedIndex == 1))
            .Where(nv => Chua(nv.HoTen, tuKhoa) || Chua(nv.TenDangNhap, tuKhoa) || Chua(nv.DienThoai, tuKhoa))
            .ToList();

        _bang.Rows.Clear();
        foreach (var nv in loc)
        {
            var dong = _bang.Rows[_bang.Rows.Add(nv.HoTen, nv.TenDangNhap, nv.TenVaiTro, nv.DienThoai, nv.Email,
                nv.NgayVaoLam?.ToString("dd/MM/yyyy") ?? "", MoTaTrangThai(nv))];
            dong.Tag = nv;
            if (!nv.TrangThai)
                dong.DefaultCellStyle.ForeColor = GiaoDien.Mau.ChuPhu;
            if (nv.MaNguoiDung == chonMa)
                _bang.CurrentCell = dong.Cells[0];
        }
        CapNhatNut();
        Bao(loc.Count == _tatCa.Count ? $"{loc.Count} tài khoản" : $"{loc.Count} trong {_tatCa.Count} tài khoản", laLoi: false);
    }

    /// <summary>So sánh không phân biệt hoa thường và dấu, để gõ "ngan" vẫn tìm ra "Ngân".</summary>
    private static bool Chua(string giaTri, string tuKhoa) =>
        tuKhoa.Length == 0 || BoDau(giaTri).Contains(BoDau(tuKhoa), StringComparison.OrdinalIgnoreCase);

    private static string BoDau(string chu) =>
        string.Concat(chu.Normalize(System.Text.NormalizationForm.FormD)
                .Where(c => char.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark))
            .Replace('đ', 'd').Replace('Đ', 'D');

    private static string MoTaTrangThai(NguoiDung nv) =>
        !nv.TrangThai ? "Đã khóa" : nv.PhaiDoiMatKhau ? "Chờ đổi mật khẩu" : "Đang hoạt động";

    private void CapNhatNut()
    {
        var nv = DangChon;
        var laToi = nv?.MaNguoiDung == _nguoiDung.MaNguoiDung;
        _btnSua.Enabled = nv is not null;
        _btnDatLai.Enabled = _btnKhoa.Enabled = nv is not null && !laToi;
        _btnKhoa.Text = nv is { TrangThai: false } ? "Mở khóa" : "Khóa";
    }

    private void CapNhatThongTinCuaToi()
    {
        if (_tatCa.FirstOrDefault(nv => nv.MaNguoiDung == _nguoiDung.MaNguoiDung) is not { } toi)
            return;
        _nguoiDung.HoTen = toi.HoTen;
        _nguoiDung.TenDangNhap = toi.TenDangNhap;
        _thongTinCuaToiDaDoi();
    }

    private async Task MoFormThongTinAsync(NguoiDung? nhanVien)
    {
        using var form = new frmNhanVien(_service, _nguoiDung.MaNguoiDung, nhanVien);
        if (form.ShowDialog(this) == DialogResult.OK)
            await TaiLaiAsync(nhanVien?.MaNguoiDung, nhanVien is null
                ? "Đã thêm nhân viên. Hãy đưa mật khẩu tạm cho nhân viên, lần đăng nhập đầu sẽ phải đổi."
                : "Đã lưu thông tin nhân viên.");
    }

    private async Task DatLaiMatKhauAsync()
    {
        if (DangChon is not { } nv)
            return;
        using var form = new frmDatLaiMatKhau(_service, _nguoiDung.MaNguoiDung, nv);
        if (form.ShowDialog(this) == DialogResult.OK)
            await TaiLaiAsync(nv.MaNguoiDung, $"Đã đặt mật khẩu tạm cho {nv.HoTen}. Lần đăng nhập tới sẽ phải đổi.");
    }

    private async Task KhoaHoacMoKhoaAsync()
    {
        if (DangChon is not { } nv)
            return;

        var moKhoa = !nv.TrangThai;
        if (!moKhoa)
        {
            // Bọc trong mảng để phân biệt "không có ca đang mở" với "không chạy được".
            var ca = await ChayAsync(() => new[] { _service.LayCaDangMo(_nguoiDung.MaNguoiDung, nv.MaNguoiDung) });
            if (ca is null || IsDisposed)
                return;
            if (ca[0] is { } dangMo)
            {
                await KhoaKhiDangMoCaAsync(nv, dangMo);
                return;
            }
        }
        var cauHoi = moKhoa
            ? $"Mở khóa tài khoản của {nv.HoTen}?"
            : $"Khóa tài khoản của {nv.HoTen}?\n\nNhân viên sẽ không đăng nhập được nữa. Dữ liệu cũ vẫn giữ nguyên và có thể mở khóa lại.";
        if (MessageBox.Show(this, cauHoi, "Ordlist", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return;

        // Bọc trong mảng để phân biệt "lưu thành công, không có lỗi" với "không chạy được".
        var ketQua = await ChayAsync(() => new[] { _service.DatTrangThai(_nguoiDung.MaNguoiDung, nv.MaNguoiDung, moKhoa) });
        if (ketQua is null || IsDisposed)
            return;
        if (ketQua[0] is { } loi)
            Bao(loi.ThongBao, laLoi: true);
        else
            await TaiLaiAsync(nv.MaNguoiDung, $"Đã {(moKhoa ? "mở khóa" : "khóa")} tài khoản của {nv.HoTen}.");
        if (ketQua[0] is null && !moKhoa)
            BaoDaKhoa(nv);
    }

    private async Task KhoaKhiDangMoCaAsync(NguoiDung nv, CaLam ca)
    {
        using (var form = new frmKhoaKhiDangMoCa(_service, _nguoiDung.MaNguoiDung, ca))
        {
            if (form.ShowDialog(this) != DialogResult.OK)
            {
                await TaiLaiAsync(nv.MaNguoiDung);
                return;
            }
        }
        // Chốt ca nào cũng tự sao lưu. Khóa cửa sổ để không đóng ứng dụng khi bản sao lưu đang ghi dở.
        Bao("Đã chốt ca và khóa tài khoản. Đang sao lưu dữ liệu, vui lòng chờ…", laLoi: false);
        var cuaSo = FindForm();
        if (cuaSo is not null)
            cuaSo.Enabled = false;
        var saoLuu = await Task.Run(() => _cauHinh.SaoLuuKhiChotCa(_nguoiDung.MaNguoiDung));
        if (cuaSo is { IsDisposed: false })
            cuaSo.Enabled = true;
        if (IsDisposed)
            return;
        await TaiLaiAsync(nv.MaNguoiDung, $"Đã chốt ca thay và khóa tài khoản của {nv.HoTen}. Xem lại ở Báo cáo, mục Ca làm và Nhật ký.");
        BaoDaKhoa(nv);
        if (!saoLuu.ThanhCong && !IsDisposed)
            Bao(saoLuu.ThongBao, laLoi: true);
    }

    private void BaoDaKhoa(NguoiDung nv) => ThongBaoGoc.Hien(this, "Đã khóa tài khoản",
        [$"{nv.HoTen} không đăng nhập được nữa. Máy nào đang mở tài khoản này sẽ tự đăng xuất trong vài giây."]);

    private void Bao(string thongBao, bool laLoi)
    {
        _lblThongBao.ForeColor = laLoi ? GiaoDien.Mau.Loi : GiaoDien.Mau.ChuPhu;
        _lblThongBao.Text = thongBao;
    }
}
