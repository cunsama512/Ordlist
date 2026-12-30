using Ordlist.Business;
using Ordlist.Business.Services;
using Ordlist.Core.Entities;
using Ordlist.UI.Controls;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Customers;

/// <summary>Mục Khách hàng: danh sách, tìm, thêm, sửa, ẩn và hiện lại.</summary>
public class ucKhachHang : TrangCoSo
{
    private readonly KhachHangService _service;
    private readonly int _maNguoiDung;
    private IReadOnlyList<KhachHang> _tatCa = [];

    private readonly TextBox _txtTim = new();
    private readonly ComboBox _cboLoc = new();
    private readonly Button _btnSua;
    private readonly Button _btnAn;
    private readonly Button _btnLichSu;
    private readonly KhungDanhSach<KhachHang> _khung = new("Khách hàng", k => k.TrangThai,
        new("Tên khách", 200, k => k.HoTen),
        new("Điện thoại", 110, k => k.DienThoai),
        new("Địa chỉ giao hàng", 340, k => k.DiaChi),
        new("Trạng thái", 90, k => k.TrangThai ? "Đang dùng" : "Đã ẩn"));

    public ucKhachHang(KhachHangService service, NguoiDung nguoiDung)
    {
        _service = service;
        _maNguoiDung = nguoiDung.MaNguoiDung;

        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1100, 600);
        Padding = new Padding(20, 12, 20, 12);

        _txtTim.Width = 280;
        _txtTim.BorderStyle = BorderStyle.FixedSingle;
        _txtTim.PlaceholderText = "Tìm theo tên, điện thoại, địa chỉ";
        _txtTim.TextChanged += (_, _) => HienDanhSach();
        _cboLoc.Width = 150;
        _cboLoc.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboLoc.Items.AddRange(["Đang dùng", "Đã ẩn", "Tất cả"]);
        _cboLoc.SelectedIndex = 0;
        _cboLoc.SelectedIndexChanged += (_, _) => HienDanhSach();
        _khung.ThemOLoc(_txtTim);
        _khung.ThemOLoc(_cboLoc);
        _khung.ThemNut("Thêm khách hàng", 160, () => MoFormAsync(null), laChinh: true);
        _btnSua = _khung.ThemNut("Sửa", 90, () => MoFormAsync(_khung.DangChon));
        _btnAn = _khung.ThemNut("Ẩn", 100, DoiTrangThaiAsync);
        _btnLichSu = _khung.ThemNut("Lịch sử mua", 120, XemLichSuAsync);
        _khung.ThemNut("Tải lại", 90, () => TaiLaiAsync());
        _khung.DoiDongChon += CapNhatNut;
        _khung.BamDup += async () => await MoFormAsync(_khung.DangChon);

        _khung.Dock = DockStyle.Fill;
        Controls.Add(_khung);
        ResumeLayout(false);
        PerformLayout();
        CapNhatNut();
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        await TaiLaiAsync();
    }

    protected override void ApDungMau(BangMau mau) => _khung.ApDungMau(mau);

    private async Task TaiLaiAsync(string? thongBao = null)
    {
        if (await _khung.ChayAsync(() => _service.LayDanhSach(_maNguoiDung)) is not { } danhSach)
            return;
        _tatCa = danhSach;
        HienDanhSach();
        if (thongBao is not null)
            _khung.Bao(thongBao);
    }

    private void HienDanhSach()
    {
        var chonMa = _khung.DangChon?.MaKhachHang;
        var tuKhoa = _txtTim.Text.Trim();
        var loc = _tatCa
            .Where(k => _cboLoc.SelectedIndex == 2 || k.TrangThai == (_cboLoc.SelectedIndex == 0))
            .Where(k => TimKiem.Chua(k.HoTen, tuKhoa) || TimKiem.Chua(k.DienThoai, tuKhoa) || TimKiem.Chua(k.DiaChi, tuKhoa))
            .ToList();
        _khung.Hien(loc, k => k.MaKhachHang == chonMa);
        _khung.Bao($"{loc.Count} khách hàng");
    }

    private void CapNhatNut()
    {
        _btnSua.Enabled = _btnAn.Enabled = _btnLichSu.Enabled = _khung.DangChon is not null;
        _btnAn.Text = _khung.DangChon is { TrangThai: false } ? "Hiện lại" : "Ẩn";
    }

    private async Task MoFormAsync(KhachHang? khach)
    {
        using var form = new frmKhachHang(_service, _maNguoiDung, khach);
        if (form.ShowDialog(this) == DialogResult.OK)
            await TaiLaiAsync(khach is null ? "Đã thêm khách hàng." : "Đã lưu khách hàng.");
    }

    private Task XemLichSuAsync()
    {
        if (_khung.DangChon is { } khach)
        {
            using var form = new frmLichSuMua(_service, _maNguoiDung, khach);
            form.ShowDialog(this);
        }
        return Task.CompletedTask;
    }

    // Không hỏi xác nhận: bấm nhầm thì bấm Hiện lại là như cũ.
    private async Task DoiTrangThaiAsync()
    {
        if (_khung.DangChon is not { } khach)
            return;
        var hien = !khach.TrangThai;
        var xong = await _khung.ChayAsync(() =>
        {
            _service.DatTrangThai(_maNguoiDung, khach.MaKhachHang, hien);
            return khach;
        });
        if (xong is not null)
            await TaiLaiAsync(hien
                ? $"Đã hiện lại {khach.HoTen}."
                : $"Đã ẩn {khach.HoTen}. Chọn \"Đã ẩn\" ở ô lọc để hiện lại.");
    }
}
