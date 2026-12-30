using System.Diagnostics;
using Ordlist.Business.Reports;
using Ordlist.Business.Services;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.UI.Controls;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Reports;

/// <summary>Mục Báo cáo của Chủ quán: chọn báo cáo, chọn khoảng ngày, xem và xuất Excel.</summary>
public class ucBaoCao : TrangCoSo
{
    private const string TuChon = "Tự chọn ngày";
    private const string TenNhatKy = "Nhật ký";

    private readonly BaoCaoService _service;
    private readonly NhatKyService _nhatKy;
    private readonly NguoiDung _nguoiDung;
    private readonly (string Ten, Func<DateOnly, DateOnly, BangBaoCao> Lay)[] _baoCao;
    private readonly Button[] _nutBaoCao;
    private DateOnly _homNay = DateOnly.FromDateTime(DateTime.Today);
    private (BangBaoCao Bang, DateOnly Tu, DateOnly Den)? _dangHien;
    private int _dangChon;
    private int _lanTai;
    private bool _dangDatNgay;

    private readonly Label _lblTieuDe = new();
    private readonly FlowLayoutPanel _pnlBaoCao = new();
    private readonly FlowLayoutPanel _pnlLoc = new();
    private readonly FlowLayoutPanel _pnlLocNhatKy = new();
    private readonly ComboBox _cboNguoi = new();
    private readonly ComboBox _cboThaoTac = new();
    private int? _locNguoi;
    private LoaiNhatKy? _locThaoTac;
    private readonly ComboBox _cboKhoang = new();
    private readonly DateTimePicker _dtpTu = new();
    private readonly DateTimePicker _dtpDen = new();
    private readonly Button _btnTaiLai = new();
    private readonly Button _btnExcel = new();
    private readonly BangSoLieu _bang = new();
    private readonly Label _lblThongBao = new();

    public ucBaoCao(BaoCaoService service, NhatKyService nhatKy, NguoiDung nguoiDung)
    {
        _service = service;
        _nhatKy = nhatKy;
        _nguoiDung = nguoiDung;
        var ma = nguoiDung.MaNguoiDung;
        _baoCao =
        [
            ("Doanh thu theo ngày", (tu, den) => BangBaoCao.DoanhThuNgay(service.LayDoanhThuNgay(ma, tu, den))),
            ("Món bán chạy", (tu, den) => BangBaoCao.MonBanChay(service.LayMonBanChay(ma, tu, den))),
            ("Doanh thu theo nhân viên", (tu, den) => BangBaoCao.DoanhThuNhanVien(service.LayDoanhThuNhanVien(ma, tu, den))),
            ("Đơn bị hủy", (tu, den) => BangBaoCao.DonHuy(service.LayDonHuy(ma, tu, den))),
            ("Ca làm", (tu, den) =>
            {
                var (ca, ngoaiCa) = service.LayCaLam(ma, tu, den);
                return BangBaoCao.CaLam(ca, ngoaiCa);
            }),
            (TenNhatKy, (tu, den) => BangBaoCao.NhatKy(nhatKy.Tim(ma, tu, den, _locNguoi, _locThaoTac), NhatKyService.SoDongToiDa))
        ];
        _nutBaoCao = _baoCao.Select((b, i) => TaoNut(new Button(), b.Ten, 0, async () =>
        {
            _dangChon = i;
            ToMauNutBaoCao();
            _pnlLocNhatKy.Visible = b.Ten == TenNhatKy;
            if (_pnlLocNhatKy.Visible && _cboNguoi.Items.Count == 1)
                await TaiNguoiAsync();
            await TaiLaiAsync();
        })).ToArray();

        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1100, 600);
        Padding = new Padding(20, 12, 20, 12);

        _lblTieuDe.Dock = DockStyle.Top;
        _lblTieuDe.Height = 40;
        _lblTieuDe.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _lblTieuDe.Text = "Báo cáo";

        _pnlBaoCao.Dock = DockStyle.Top;
        _pnlBaoCao.AutoSize = true; // Cửa sổ hẹp thì xuống dòng, không cắt mất nút.
        _pnlBaoCao.Controls.AddRange(_nutBaoCao);
        TaoThanhLoc();
        TaoThanhLocNhatKy();

        _lblThongBao.Dock = DockStyle.Bottom;
        _lblThongBao.Height = 42;
        _lblThongBao.Font = new Font("Segoe UI", 9.5F);
        _lblThongBao.TextAlign = ContentAlignment.MiddleLeft;

        Controls.AddRange([_bang, _pnlLocNhatKy, _pnlLoc, _pnlBaoCao, _lblTieuDe, _lblThongBao]);
        ResumeLayout(false);
        PerformLayout();
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        try
        {
            _homNay = await Task.Run(() => _service.LayHomNay(_nguoiDung.MaNguoiDung).Nay.Ngay);
        }
        catch (Exception ex) when (ex is LoiCsdlException or KhongDuQuyenException)
        {
            if (!IsDisposed)
                Bao(ex.Message, laLoi: true);
            return;
        }
        if (IsDisposed)
            return;
        DatKhoang();
        await TaiLaiAsync();
    }

    protected override void ApDungMau(BangMau mau)
    {
        ToMauNutBaoCao();
        ToMau.ONhap(_cboKhoang, mau);
        ToMau.ONhap(_cboNguoi, mau);
        ToMau.ONhap(_cboThaoTac, mau);
        ToMau.NutPhu(_btnTaiLai, mau);
        ToMau.NutChinh(_btnExcel, mau);
        _bang.ApDungMau(mau);
        _lblThongBao.ForeColor = mau.ChuPhu;
    }

    private void TaoThanhLoc()
    {
        _pnlLoc.Dock = DockStyle.Top;
        _pnlLoc.AutoSize = true;

        _cboKhoang.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboKhoang.Font = new Font("Segoe UI", 10F);
        _cboKhoang.Margin = new Padding(0, 7, 14, 0);
        _cboKhoang.Width = 150;
        _cboKhoang.Items.AddRange(["Hôm nay", "Hôm qua", "7 ngày qua", "Tháng này", "Tháng trước", TuChon]);
        _cboKhoang.SelectedIndex = 2;
        _cboKhoang.SelectedIndexChanged += async (_, _) =>
        {
            if (_dangDatNgay || (string)_cboKhoang.SelectedItem! == TuChon)
                return;
            DatKhoang();
            await TaiLaiAsync();
        };

        foreach (var dtp in new[] { _dtpTu, _dtpDen })
        {
            dtp.CustomFormat = "dd/MM/yyyy";
            dtp.Format = DateTimePickerFormat.Custom;
            dtp.Font = new Font("Segoe UI", 10F);
            dtp.Margin = new Padding(0, 7, 14, 0);
            dtp.Width = 125;
            dtp.ValueChanged += async (_, _) =>
            {
                if (_dangDatNgay)
                    return;
                _dangDatNgay = true;
                _cboKhoang.SelectedItem = TuChon;
                _dangDatNgay = false;
                await TaiLaiAsync();
            };
        }
        TaoNut(_btnTaiLai, "Tải lại", 90, async () => await TaiLaiAsync());
        TaoNut(_btnExcel, "Xuất Excel", 120, async () => await XuatExcelAsync());
        _pnlLoc.Controls.AddRange([_cboKhoang, TaoNhan("Từ ngày"), _dtpTu, TaoNhan("Đến ngày"), _dtpDen, _btnTaiLai, _btnExcel]);
    }

    private void TaoThanhLocNhatKy()
    {
        _pnlLocNhatKy.Dock = DockStyle.Top;
        _pnlLocNhatKy.AutoSize = true;
        _pnlLocNhatKy.Visible = false;
        foreach (var (cbo, rong) in new[] { (_cboNguoi, 260), (_cboThaoTac, 210) })
        {
            cbo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbo.Font = new Font("Segoe UI", 10F);
            cbo.Margin = new Padding(0, 7, 14, 0);
            cbo.Width = rong;
        }
        _cboNguoi.Items.Add(new MucLoc<int?>("Mọi người", null));
        _cboThaoTac.Items.Add(new MucLoc<LoaiNhatKy?>("Mọi thao tác", null));
        foreach (var loai in Enum.GetValues<LoaiNhatKy>())
            _cboThaoTac.Items.Add(new MucLoc<LoaiNhatKy?>(loai.TenHienThi(), loai));
        _cboNguoi.SelectedIndex = _cboThaoTac.SelectedIndex = 0;
        // Giá trị lọc chép ra biến riêng, vì báo cáo được đọc trên luồng nền.
        _cboNguoi.SelectedIndexChanged += async (_, _) =>
        {
            _locNguoi = ((MucLoc<int?>)_cboNguoi.SelectedItem!).GiaTri;
            await TaiLaiAsync();
        };
        _cboThaoTac.SelectedIndexChanged += async (_, _) =>
        {
            _locThaoTac = ((MucLoc<LoaiNhatKy?>)_cboThaoTac.SelectedItem!).GiaTri;
            await TaiLaiAsync();
        };
        _pnlLocNhatKy.Controls.AddRange([TaoNhan("Người làm"), _cboNguoi, TaoNhan("Thao tác"), _cboThaoTac]);
    }

    private sealed record MucLoc<T>(string Ten, T GiaTri)
    {
        public override string ToString() => Ten;
    }

    private async Task TaiNguoiAsync()
    {
        try
        {
            var nguoi = await Task.Run(() => _nhatKy.LayNguoi(_nguoiDung.MaNguoiDung));
            if (!IsDisposed && _cboNguoi.Items.Count == 1)
                _cboNguoi.Items.AddRange(nguoi.Select(n => new MucLoc<int?>($"{n.HoTen} ({n.TenVaiTro})", n.MaNguoiDung)).ToArray<object>());
        }
        catch (Exception ex) when (ex is LoiCsdlException or KhongDuQuyenException)
        {
            // Vẫn xem được nhật ký của mọi người; lỗi kết nối sẽ hiện khi tải bảng.
        }
    }

    private static Label TaoNhan(string chu) => new()
    {
        AutoSize = true,
        Font = new Font("Segoe UI", 10F),
        Margin = new Padding(0, 10, 6, 0),
        Text = chu
    };

    /// <summary>Rộng 0 là tự co theo chữ.</summary>
    private static Button TaoNut(Button nut, string chu, int rong, Action thaoTac)
    {
        nut.AutoSize = rong == 0;
        nut.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        nut.FlatStyle = FlatStyle.Flat;
        nut.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        nut.Margin = new Padding(0, 4, 8, 4);
        nut.MinimumSize = new Size(rong, 38);
        nut.Padding = new Padding(4, 0, 4, 0);
        nut.Text = chu;
        nut.Click += (_, _) => thaoTac();
        return nut;
    }

    private void DatKhoang()
    {
        var dauThang = new DateOnly(_homNay.Year, _homNay.Month, 1);
        var (tu, den) = _cboKhoang.SelectedIndex switch
        {
            0 => (_homNay, _homNay),
            1 => (_homNay.AddDays(-1), _homNay.AddDays(-1)),
            3 => (dauThang, _homNay),
            4 => (dauThang.AddMonths(-1), dauThang.AddDays(-1)),
            _ => (_homNay.AddDays(-6), _homNay)
        };
        _dangDatNgay = true;
        _dtpTu.Value = tu.ToDateTime(TimeOnly.MinValue);
        _dtpDen.Value = den.ToDateTime(TimeOnly.MinValue);
        _dangDatNgay = false;
    }

    private async Task TaiLaiAsync()
    {
        // Bấm nhiều lần thì chỉ kết quả của lần cuối được hiện.
        var lan = ++_lanTai;
        var (tu, den) = (DateOnly.FromDateTime(_dtpTu.Value), DateOnly.FromDateTime(_dtpDen.Value));
        _dangHien = null;
        _btnExcel.Enabled = false;
        if (BaoCaoService.KiemTraKhoangNgay(tu, den) is { } loi)
        {
            Bao(loi, laLoi: true);
            return;
        }
        try
        {
            var lay = _baoCao[_dangChon].Lay;
            var bang = await Task.Run(() => lay(tu, den));
            if (IsDisposed || lan != _lanTai)
                return;
            _bang.Dat(bang);
            _dangHien = (bang, tu, den);
            _btnExcel.Enabled = true;
            Bao(bang.GhiChu, laLoi: false);
        }
        catch (Exception ex) when (ex is LoiCsdlException or KhongDuQuyenException)
        {
            if (!IsDisposed && lan == _lanTai)
                Bao(ex.Message, laLoi: true);
        }
    }

    private async Task XuatExcelAsync()
    {
        if (_dangHien is not var (bang, tu, den))
            return;
        using var hop = new SaveFileDialog
        {
            Title = "Xuất Excel",
            Filter = "Excel (*.xlsx)|*.xlsx",
            FileName = $"{bang.Ten} {tu:yyyyMMdd}-{den:yyyyMMdd}.xlsx",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        };
        if (hop.ShowDialog(this) != DialogResult.OK)
            return;

        var file = hop.FileName;
        _btnExcel.Enabled = false;
        try
        {
            await Task.Run(() => XuatExcel.Ghi(bang, _service.LayTenQuan(_nguoiDung.MaNguoiDung), tu, den, DateTime.Now, file));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            if (!IsDisposed)
                MessageBox.Show(this, "Không ghi được file. Nếu file này đang mở trong Excel thì hãy đóng lại, hoặc chọn thư mục khác.",
                    "Ordlist", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        catch (Exception ex) when (ex is LoiCsdlException or KhongDuQuyenException)
        {
            if (!IsDisposed)
                Bao(ex.Message, laLoi: true);
            return;
        }
        finally
        {
            if (!IsDisposed)
                _btnExcel.Enabled = _dangHien is not null;
        }

        if (IsDisposed || MessageBox.Show(this, $"Đã lưu {Path.GetFileName(file)}. Mở file ngay?", "Ordlist",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        try
        {
            Process.Start(new ProcessStartInfo(file) { UseShellExecute = true });
        }
        catch (System.ComponentModel.Win32Exception)
        {
            Bao($"Máy này chưa có chương trình mở file Excel. File nằm ở {file}", laLoi: true);
        }
    }

    private void ToMauNutBaoCao()
    {
        for (var i = 0; i < _nutBaoCao.Length; i++)
        {
            if (i == _dangChon)
                ToMau.NutChinh(_nutBaoCao[i], GiaoDien.Mau);
            else
                ToMau.NutPhu(_nutBaoCao[i], GiaoDien.Mau);
        }
    }

    private void Bao(string thongBao, bool laLoi)
    {
        _lblThongBao.ForeColor = laLoi ? GiaoDien.Mau.Loi : GiaoDien.Mau.ChuPhu;
        _lblThongBao.Text = thongBao;
    }
}
