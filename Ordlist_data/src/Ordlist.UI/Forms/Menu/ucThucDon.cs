using System.Text.Json;
using Ordlist.Business;
using Ordlist.Business.Services;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.UI.Controls;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Menu;

/// <summary>Mục Thực đơn. Chủ quán thêm, sửa, ngừng bán món; Thu ngân chỉ đổi Còn/Hết.</summary>
public class ucThucDon : TrangDanhSach
{
    private const string TatCaDanhMuc = "Tất cả danh mục";
    private static readonly Size KhungAnh = new(52, 40);

    private readonly ThucDonService _service;
    private readonly int _maNguoiDung;
    private readonly bool _laChuQuan;
    private IReadOnlyList<DanhMuc> _danhMuc = [];
    private IReadOnlyList<MonAn> _tatCa = [];
    private IReadOnlyDictionary<int, byte[]> _anh = new Dictionary<int, byte[]>();
    private readonly Dictionary<(int Ma, int PhienBan), Bitmap> _anhNho = [];
    private string _dauVet = string.Empty;
    private string? _chonKyHieu;
    private bool _dangNapDuLieu;

    private readonly ComboBox _cboDanhMuc;
    private readonly ComboBox _cboTinhTrang;
    private readonly Button? _btnThem;
    private readonly Button? _btnSua;
    private readonly Button? _btnAnHien;
    private readonly Button _btnConHet;

    public ucThucDon(ThucDonService service, NguoiDung nguoiDung) : base("Thực đơn", "Tìm theo tên hoặc mã món")
    {
        _service = service;
        _maNguoiDung = nguoiDung.MaNguoiDung;
        _laChuQuan = nguoiDung.VaiTro == VaiTro.ChuQuan;

        _cboDanhMuc = ThemOLoc(210, TatCaDanhMuc);
        _cboTinhTrang = ThemOLoc(170,
            ["Tất cả trạng thái", .. Enum.GetValues<TinhTrangMon>().Select(t => t.TenHienThi())]);

        if (_laChuQuan)
        {
            _btnThem = ThemNut("Thêm món", 120, () => MoFormMonAsync(null));
            _btnSua = ThemNut("Sửa", 90, () => MoFormMonAsync(DangChon));
        }
        _btnConHet = ThemNut("Đổi sang Hết", 140, DoiConHetAsync);
        if (_laChuQuan)
        {
            _btnAnHien = ThemNut("Ngừng bán", 110, AnHienAsync);
            ThemNut("Danh mục", 110, MoFormDanhMucAsync);
        }
        ThemNut("Tải lại", 90, () => TaiLaiAsync());

        Bang.RowTemplate.Height = LogicalToDeviceUnits(48);
        Bang.Columns.Add(new DataGridViewImageColumn { HeaderText = "Ảnh", FillWeight = 60 });
        KieuBang.ThemCot(Bang, "Mã", 80);
        KieuBang.ThemCot(Bang, "Tên món", 260);
        KieuBang.ThemCot(Bang, "Danh mục", 150);
        KieuBang.ThemCot(Bang, "Đơn vị", 80);
        KieuBang.ThemCot(Bang, "Giá", 100, laSo: true);
        KieuBang.ThemCot(Bang, "Trạng thái", 90);
        Bang.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex >= 0 && _laChuQuan)
                await MoFormMonAsync(DangChon);
        };
        CapNhatNut();
    }

    private MonAn? DangChon => Bang.CurrentRow?.Tag as MonAn;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            XoaAnhNho();
        base.Dispose(disposing);
    }

    protected override void ApDungMau(BangMau mau)
    {
        XoaAnhNho(); // Ô chữ của món chưa có ảnh vẽ theo màu nền cũ.
        base.ApDungMau(mau);
        if (_btnThem is not null)
            ToMau.NutChinh(_btnThem, mau);
        else
            ToMau.NutChinhCoKhoa(_btnConHet); // Việc duy nhất Thu ngân làm được ở trang này.
    }

    protected override Action? DocDuLieu()
    {
        var danhMuc = _service.LayDanhMuc();
        var mon = _service.LayMon();
        var dauVet = JsonSerializer.Serialize(new { danhMuc, mon });
        if (dauVet == _dauVet)
            return null;
        var anh = _service.LayAnh(mon);
        return () =>
        {
            (_danhMuc, _tatCa, _anh, _dauVet) = (danhMuc, mon, anh, dauVet);
            NapODanhMuc();
            HienDanhSach();
        };
    }

    /// <summary>Nạp lại ô lọc danh mục, giữ danh mục đang chọn.</summary>
    private void NapODanhMuc()
    {
        var dangLoc = (_cboDanhMuc.SelectedItem as MucDanhMuc)?.DanhMuc.MaDanhMuc;
        _dangNapDuLieu = true;
        _cboDanhMuc.Items.Clear();
        _cboDanhMuc.Items.Add(TatCaDanhMuc);
        _cboDanhMuc.Items.AddRange(_danhMuc.Select(d => new MucDanhMuc(d)).ToArray<object>());
        _cboDanhMuc.SelectedIndex = 1 + _danhMuc.ToList().FindIndex(d => d.MaDanhMuc == dangLoc);
        _dangNapDuLieu = false;
    }

    protected override void HienDanhSach()
    {
        if (_dangNapDuLieu)
            return;
        var chon = _chonKyHieu ?? DangChon?.KyHieu;
        _chonKyHieu = null;
        GiuViTriCuon(() => HienDanhSach(chon));
    }

    private void HienDanhSach(string? chonKyHieu)
    {
        var maDanhMuc = (_cboDanhMuc.SelectedItem as MucDanhMuc)?.DanhMuc.MaDanhMuc;
        var loc = _tatCa
            .Where(m => maDanhMuc is null || m.MaDanhMuc == maDanhMuc)
            .Where(m => _cboTinhTrang.SelectedIndex <= 0 || (int)m.TinhTrang == _cboTinhTrang.SelectedIndex - 1)
            .Where(m => ChuViet.Chua(m.TenMonAn, TxtTim.Text) || ChuViet.Chua(m.KyHieu, TxtTim.Text))
            .ToList();

        var mau = GiaoDien.Mau;
        Bang.Rows.Clear();
        foreach (var mon in loc)
        {
            var dong = Bang.Rows[Bang.Rows.Add(
                LayAnhNho(mon, mau),
                mon.KyHieu, mon.TenMonAn, mon.TenDanhMuc, mon.DonViTinh, DinhDang.Tien(mon.DonGia),
                mon.TinhTrang.TenHienThi())];
            dong.Tag = mon;
            if (mon.TinhTrang == TinhTrangMon.DangAn)
                dong.DefaultCellStyle.ForeColor = mau.ChuPhu;
            else if (mon.TinhTrang == TinhTrangMon.Het)
                dong.Cells[^1].Style.ForeColor = mau.Loi;
            if (mon.KyHieu == chonKyHieu)
                Bang.CurrentCell = dong.Cells[1];
        }
        CapNhatNut();
        Bao(loc.Count == _tatCa.Count ? $"{loc.Count} món" : $"{loc.Count} trong {_tatCa.Count} món");
    }

    /// <summary>Giữ lại ảnh đã thu nhỏ, để gõ tìm kiếm không phải giải nén ảnh lại từng lần.</summary>
    private Bitmap LayAnhNho(MonAn mon, BangMau mau)
    {
        var khoa = (mon.MaMonAn, mon.PhienBan);
        if (!_anhNho.TryGetValue(khoa, out var anh))
            _anhNho[khoa] = anh = AnhMon.TaoAnhNho(_anh.GetValueOrDefault(mon.MaMonAn), mon.TenMonAn, LogicalToDeviceUnits(KhungAnh), mau.Vien, mau.Chu);
        return anh;
    }

    private void XoaAnhNho()
    {
        Bang.Rows.Clear();
        foreach (var anh in _anhNho.Values)
            anh.Dispose();
        _anhNho.Clear();
    }

    protected override void CapNhatNut()
    {
        var mon = DangChon;
        _btnConHet.Enabled = mon is { TrangThai: true };
        _btnConHet.Text = mon is { ConHang: false } ? "Đổi sang Còn" : "Đổi sang Hết";
        if (_btnSua is null || _btnAnHien is null)
            return;
        _btnSua.Enabled = _btnAnHien.Enabled = mon is not null;
        _btnAnHien.Text = mon is { TrangThai: false } ? "Bán lại" : "Ngừng bán";
    }

    private async Task MoFormMonAsync(MonAn? mon)
    {
        using var form = new frmMonAn(_service, _maNguoiDung, mon,
            mon is null ? null : _anh.GetValueOrDefault(mon.MaMonAn), _danhMuc,
            _tatCa.Select(m => m.DonViTinh).Distinct().Order().ToArray(),
            (_cboDanhMuc.SelectedItem as MucDanhMuc)?.DanhMuc.MaDanhMuc);
        var daLuu = form.ShowDialog(this) == DialogResult.OK;
        _chonKyHieu = form.KyHieuDaLuu;
        // Bấm Hủy cũng đọc lại, vì có thể vừa được báo là máy khác đã sửa.
        await TaiLaiAsync(!daLuu ? null : mon is null ? "Đã thêm món." : "Đã lưu món.");
    }

    private async Task DoiConHetAsync()
    {
        if (DangChon is not { } mon)
            return;
        var conHang = !mon.ConHang;
        if (await ChayAsync(() => _service.DoiConHang(_maNguoiDung, mon.MaMonAn, conHang)))
            await TaiLaiAsync(conHang
                ? $"{mon.TenMonAn} đã còn hàng."
                : $"{mon.TenMonAn} đã hết hàng. Món và các combo có món này sẽ không chọn được khi lên đơn.");
    }

    private async Task AnHienAsync()
    {
        if (DangChon is not { } mon)
            return;
        var hien = !mon.TrangThai;
        if (!hien && !Hoi($"Ngừng bán {mon.TenMonAn}?\n\nMón sẽ không hiện khi lên đơn và các combo có món này sẽ báo hết. Hóa đơn và báo cáo cũ vẫn giữ nguyên, có thể bán lại bất cứ lúc nào."))
            return;
        if (await ChayAsync(() => _service.AnHienMon(_maNguoiDung, mon.MaMonAn, hien)))
            await TaiLaiAsync($"Đã {(hien ? "bán lại" : "ngừng bán")} {mon.TenMonAn}.");
    }

    private async Task MoFormDanhMucAsync()
    {
        using var form = new frmDanhMuc(_service, _maNguoiDung);
        form.ShowDialog(this);
        await TaiLaiAsync();
    }
}
