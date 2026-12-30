using System.Text.Json;
using Ordlist.Business;
using Ordlist.Business.Services;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Menu;

/// <summary>Mục Combo. Chủ quán tạo, sửa, nhân bản, ngừng bán; Thu ngân chỉ xem.</summary>
public class ucCombo : TrangDanhSach
{
    private readonly ThucDonService _service;
    private readonly int _maNguoiDung;
    private readonly bool _laChuQuan;
    private IReadOnlyList<Combo> _tatCa = [];
    private string _dauVet = string.Empty;
    private string? _chonKyHieu;

    private readonly ComboBox _cboTinhTrang;
    private readonly Button? _btnTao;
    private readonly Button? _btnSua;
    private readonly Button? _btnNhanBan;
    private readonly Button? _btnAnHien;

    public ucCombo(ThucDonService service, NguoiDung nguoiDung) : base("Combo", "Tìm theo tên, mã hoặc món trong combo")
    {
        _service = service;
        _maNguoiDung = nguoiDung.MaNguoiDung;
        _laChuQuan = nguoiDung.VaiTro == VaiTro.ChuQuan;

        _cboTinhTrang = ThemOLoc(170,
            ["Tất cả trạng thái", .. Enum.GetValues<TinhTrangMon>().Select(t => t.TenHienThi())]);
        if (_laChuQuan)
        {
            _btnTao = ThemNut("Tạo combo", 120, () => MoFormAsync(null));
            _btnSua = ThemNut("Sửa", 90, () => MoFormAsync(DangChon));
            _btnNhanBan = ThemNut("Nhân bản", 110, NhanBanAsync);
            _btnAnHien = ThemNut("Ngừng bán", 120, AnHienAsync);
        }
        ThemNut("Tải lại", 90, () => TaiLaiAsync());

        Bang.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        Bang.DefaultCellStyle.Padding = new Padding(0, 6, 0, 6);
        Bang.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
        KieuBang.ThemCot(Bang, "Mã", 90);
        KieuBang.ThemCot(Bang, "Tên combo", 190);
        KieuBang.ThemCot(Bang, "Gồm các món", 300);
        KieuBang.ThemCot(Bang, "Mua lẻ", 95, laSo: true);
        KieuBang.ThemCot(Bang, "Giá combo", 95, laSo: true);
        KieuBang.ThemCot(Bang, "Khách lợi", 90, laSo: true);
        KieuBang.ThemCot(Bang, "Trạng thái", 130);
        Bang.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex >= 0 && _laChuQuan)
                await MoFormAsync(DangChon);
        };
        CapNhatNut();
    }

    private Combo? DangChon => Bang.CurrentRow?.Tag as Combo;

    protected override void ApDungMau(BangMau mau)
    {
        base.ApDungMau(mau);
        if (_btnTao is not null)
            ToMau.NutChinh(_btnTao, mau);
    }

    protected override Action? DocDuLieu()
    {
        var combo = _service.LayCombo();
        var dauVet = JsonSerializer.Serialize(combo);
        return dauVet == _dauVet ? null : () =>
        {
            (_tatCa, _dauVet) = (combo, dauVet);
            HienDanhSach();
        };
    }

    protected override void HienDanhSach()
    {
        var chon = _chonKyHieu ?? DangChon?.KyHieu;
        _chonKyHieu = null;
        GiuViTriCuon(() => HienDanhSach(chon));
    }

    private void HienDanhSach(string? chonKyHieu)
    {
        var loc = _tatCa
            .Where(c => _cboTinhTrang.SelectedIndex <= 0 || (int)c.TinhTrang == _cboTinhTrang.SelectedIndex - 1)
            .Where(c => ChuViet.Chua(c.TenCombo, TxtTim.Text) || ChuViet.Chua(c.KyHieu, TxtTim.Text)
                        || c.ChiTiet.Any(ct => ChuViet.Chua(ct.TenMonAn, TxtTim.Text)))
            .ToList();

        var mau = GiaoDien.Mau;
        Bang.Rows.Clear();
        foreach (var combo in loc)
        {
            var loi = combo.TongGiaLe - combo.GiaBan;
            var dong = Bang.Rows[Bang.Rows.Add(
                combo.KyHieu, combo.TenCombo,
                string.Join(", ", combo.ChiTiet.Select(ct => $"{ct.SoLuong} {ct.TenMonAn}")),
                DinhDang.Tien(combo.TongGiaLe), DinhDang.Tien(combo.GiaBan),
                loi > 0 ? DinhDang.Tien(loi) : "", MoTaTinhTrang(combo))];
            dong.Tag = combo;
            if (combo.TinhTrang == TinhTrangMon.DangAn)
                dong.DefaultCellStyle.ForeColor = mau.ChuPhu;
            else if (combo.TinhTrang == TinhTrangMon.Het)
                dong.Cells[^1].Style.ForeColor = mau.Loi;
            if (combo.KyHieu == chonKyHieu)
                Bang.CurrentCell = dong.Cells[0];
        }
        CapNhatNut();
        Bao(loc.Count == _tatCa.Count ? $"{loc.Count} combo" : $"{loc.Count} trong {_tatCa.Count} combo");
    }

    /// <summary>Combo hết thì nói rõ vì món nào, để biết cần làm gì.</summary>
    private static string MoTaTinhTrang(Combo combo)
    {
        if (combo.TinhTrang != TinhTrangMon.Het)
            return combo.TinhTrang.TenHienThi();
        var thieu = combo.ChiTiet.Where(ct => !ct.ConHang || !ct.DangBan).Select(ct => ct.TenMonAn).ToList();
        return thieu.Count == 0 ? "Chưa có món" : "Hết: " + string.Join(", ", thieu);
    }

    protected override void CapNhatNut()
    {
        if (_btnSua is null || _btnNhanBan is null || _btnAnHien is null)
            return;
        var combo = DangChon;
        _btnSua.Enabled = _btnNhanBan.Enabled = _btnAnHien.Enabled = combo is not null;
        _btnAnHien.Text = combo is { TrangThai: false } ? "Bán lại" : "Ngừng bán";
    }

    private async Task MoFormAsync(Combo? combo)
    {
        IReadOnlyList<MonAn> mon = [];
        if (!await ChayAsync(() =>
            {
                mon = _service.LayThucDonBan().Mon;
                combo ??= new Combo { KyHieu = _service.GoiYKyHieuCombo() };
            }))
            return;
        using var form = new frmCombo(_service, _maNguoiDung, combo!, mon);
        var daLuu = form.ShowDialog(this) == DialogResult.OK;
        _chonKyHieu = form.KyHieuDaLuu;
        // Bấm Hủy cũng đọc lại, vì có thể vừa được báo là máy khác đã sửa.
        await TaiLaiAsync(daLuu ? "Đã lưu combo." : null);
    }

    private async Task NhanBanAsync()
    {
        if (DangChon is not { } goc)
            return;
        Combo? banSao = null;
        if (await ChayAsync(() => banSao = _service.NhanBanCombo(goc)))
            await MoFormAsync(banSao);
    }

    private async Task AnHienAsync()
    {
        if (DangChon is not { } combo)
            return;
        var hien = !combo.TrangThai;
        if (!hien && !Hoi($"Ngừng bán {combo.TenCombo}?\n\nCombo sẽ không hiện khi lên đơn. Hóa đơn và báo cáo cũ vẫn giữ nguyên, có thể bán lại bất cứ lúc nào."))
            return;
        if (await ChayAsync(() => _service.AnHienCombo(_maNguoiDung, combo.MaCombo, hien)))
            await TaiLaiAsync($"Đã {(hien ? "bán lại" : "ngừng bán")} {combo.TenCombo}.");
    }
}
