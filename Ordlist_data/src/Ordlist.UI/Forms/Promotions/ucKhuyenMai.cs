using Ordlist.Business;
using Ordlist.Business.Services;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.UI.Controls;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Promotions;

/// <summary>Mục Khuyến mãi và phụ phí: mã giảm giá ở nửa trên, phụ phí ở nửa dưới. Không xóa, chỉ tắt.</summary>
public class ucKhuyenMai : TrangCoSo
{
    private readonly KhuyenMaiService _service;
    private readonly int _maNguoiDung;
    private readonly Button _btnSuaMa;
    private readonly Button _btnTatMa;
    private readonly Button _btnSuaPhi;
    private readonly Button _btnTatPhi;

    private readonly KhungDanhSach<GiamGia> _khungMa = new("Mã giảm giá", g => g is { TrangThai: true, DaHetHan: false },
        new("Mã", 120, g => g.MaCode),
        new("Tên khuyến mãi", 220, g => g.TenGiamGia),
        new("Giảm vào", 140, g => TenKhuyenMai.PhamVi[(int)g.PhamVi]),
        new("Mức giảm", 100, g => TenKhuyenMai.GiaTri(g.Loai, g.GiaTri)),
        new("Nhiều nhất", 100, g => g.GiamToiDa is { } toiDa ? DinhDangSo.Tien(toiDa) + " đ" : ""),
        new("Đơn từ", 90, g => g.DonToiThieu > 0 ? DinhDangSo.Tien(g.DonToiThieu) + " đ" : ""),
        new("Dùng đến", 90, g => g.NgayHetHan?.ToString("dd/MM/yyyy") ?? ""),
        new("Trạng thái", 90, g => g is { TrangThai: true, DaHetHan: true } ? "Hết hạn" : MoTa(g.TrangThai)));

    private readonly KhungDanhSach<PhuPhi> _khungPhi = new("Phụ phí", p => p.TrangThai,
        new("Tên phụ phí", 300, p => p.TenPhuPhi),
        new("Nhóm", 120, p => TenKhuyenMai.Nhom[(int)p.Nhom]),
        new("Thu ở loại đơn", 200, p => p.ApDung.TenHienThi()),
        new("Mức thu", 110, p => TenKhuyenMai.GiaTri(p.Loai, p.GiaTri)),
        new("Trạng thái", 90, p => MoTa(p.TrangThai)));

    public ucKhuyenMai(KhuyenMaiService service, NguoiDung nguoiDung)
    {
        _service = service;
        _maNguoiDung = nguoiDung.MaNguoiDung;

        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1100, 600);
        Padding = new Padding(20, 12, 20, 8);

        _khungMa.ThemNut("Thêm mã", 110, () => MoFormMaAsync(null), laChinh: true);
        _btnSuaMa = _khungMa.ThemNut("Sửa", 90, () => MoFormMaAsync(_khungMa.DangChon));
        _btnTatMa = _khungMa.ThemNut("Tắt", 100, BatTatMaAsync);
        _khungMa.ThemNut("Tải lại", 90, () => TaiMaAsync());
        _khungMa.DoiDongChon += CapNhatNut;
        _khungMa.BamDup += async () => await MoFormMaAsync(_khungMa.DangChon);

        _khungPhi.ThemNut("Thêm phụ phí", 140, () => MoFormPhiAsync(null), laChinh: true);
        _btnSuaPhi = _khungPhi.ThemNut("Sửa", 90, () => MoFormPhiAsync(_khungPhi.DangChon));
        _btnTatPhi = _khungPhi.ThemNut("Tắt", 100, BatTatPhiAsync);
        _khungPhi.ThemNut("Tải lại", 90, () => TaiPhiAsync());
        _khungPhi.DoiDongChon += CapNhatNut;
        _khungPhi.BamDup += async () => await MoFormPhiAsync(_khungPhi.DangChon);

        var haiNua = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        haiNua.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        haiNua.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        haiNua.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        foreach (var khung in new Control[] { _khungMa, _khungPhi })
        {
            khung.Dock = DockStyle.Fill;
            khung.Margin = Padding.Empty;
            haiNua.Controls.Add(khung);
        }
        Controls.Add(haiNua);
        ResumeLayout(false);
        PerformLayout();
        CapNhatNut();
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        await Task.WhenAll(TaiMaAsync(), TaiPhiAsync());
    }

    protected override void ApDungMau(BangMau mau)
    {
        _khungMa.ApDungMau(mau);
        _khungPhi.ApDungMau(mau);
    }

    private static string MoTa(bool dangDung) => dangDung ? "Đang dùng" : "Đã tắt";

    private void CapNhatNut()
    {
        _btnSuaMa.Enabled = _btnTatMa.Enabled = _khungMa.DangChon is not null;
        _btnTatMa.Text = _khungMa.DangChon is { TrangThai: false } ? "Bật lại" : "Tắt";
        _btnSuaPhi.Enabled = _btnTatPhi.Enabled = _khungPhi.DangChon is not null;
        _btnTatPhi.Text = _khungPhi.DangChon is { TrangThai: false } ? "Bật lại" : "Tắt";
    }

    private async Task TaiMaAsync(string? thongBao = null)
    {
        if (await _khungMa.ChayAsync(() => _service.LayTatCaMa(_maNguoiDung)) is not { } danhSach)
            return;
        var chonMa = _khungMa.DangChon?.MaGiamGia;
        _khungMa.Hien(danhSach, g => g.MaGiamGia == chonMa);
        _khungMa.Bao(thongBao ?? $"{danhSach.Count} mã. Mỗi đơn dùng tối đa 1 mã.");
    }

    private async Task TaiPhiAsync(string? thongBao = null)
    {
        if (await _khungPhi.ChayAsync(() => _service.LayTatCaPhuPhi(_maNguoiDung)) is not { } danhSach)
            return;
        var chonMa = _khungPhi.DangChon?.MaPhuPhi;
        _khungPhi.Hien(danhSach, p => p.MaPhuPhi == chonMa);
        _khungPhi.Bao(thongBao ?? $"{danhSach.Count} phụ phí. Khi lên đơn chỉ hiện khoản hợp với loại đơn đang lập.");
    }

    private async Task MoFormMaAsync(GiamGia? giamGia)
    {
        using var form = new frmGiamGia(_service, _maNguoiDung, giamGia);
        if (form.ShowDialog(this) == DialogResult.OK)
            await TaiMaAsync(giamGia is null ? "Đã thêm mã giảm giá." : "Đã lưu mã giảm giá.");
    }

    private async Task MoFormPhiAsync(PhuPhi? phuPhi)
    {
        using var form = new frmPhuPhi(_service, _maNguoiDung, phuPhi);
        if (form.ShowDialog(this) == DialogResult.OK)
            await TaiPhiAsync(phuPhi is null ? "Đã thêm phụ phí." : "Đã lưu phụ phí.");
    }

    private async Task BatTatMaAsync()
    {
        if (_khungMa.DangChon is not { } g)
            return;
        g.TrangThai = !g.TrangThai;
        // Bọc trong mảng để phân biệt "lưu thành công, không có lỗi" với "không chạy được".
        var ketQua = await _khungMa.ChayAsync(() => new[] { _service.LuuGiamGia(_maNguoiDung, g) });
        if (ketQua is [null])
            await TaiMaAsync($"Đã {(g.TrangThai ? "bật lại" : "tắt")} mã {g.MaCode}.");
        else
        {
            g.TrangThai = !g.TrangThai;
            if (ketQua is [{ } loi])
                _khungMa.Bao(loi.ThongBao, laLoi: true);
        }
    }

    private async Task BatTatPhiAsync()
    {
        if (_khungPhi.DangChon is not { } p)
            return;
        p.TrangThai = !p.TrangThai;
        var ketQua = await _khungPhi.ChayAsync(() => new[] { _service.LuuPhuPhi(_maNguoiDung, p) });
        if (ketQua is [null])
            await TaiPhiAsync($"Đã {(p.TrangThai ? "bật lại" : "tắt")} {p.TenPhuPhi}.");
        else
        {
            p.TrangThai = !p.TrangThai;
            if (ketQua is [{ } loi])
                _khungPhi.Bao(loi.ThongBao, laLoi: true);
        }
    }
}
