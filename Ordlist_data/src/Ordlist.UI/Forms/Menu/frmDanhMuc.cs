using System.Globalization;
using Ordlist.Business.Services;
using Ordlist.Core.Entities;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Menu;

/// <summary>Chủ quán thêm, sửa, ẩn và xếp thứ tự danh mục. Mỗi thao tác lưu ngay.</summary>
public class frmDanhMuc : FormNhap
{
    private readonly ThucDonService _service;
    private readonly int _maNguoiDung;

    private readonly DataGridView _bang = new();
    private readonly TextBox _txtTen = new() { MaxLength = 100 };
    private readonly TextBox _txtThuTu = new() { MaxLength = 4 };
    private readonly TextBox _txtGoiY = new() { MaxLength = 500, PlaceholderText = "Cách nhau bằng dấu phẩy, ví dụ: Ướp đá, Ít đá, Không đá" };
    private readonly Button _btnLuu;
    private readonly Button _btnMoi;
    private readonly Button _btnAnHien;

    private IReadOnlyList<DanhMuc> _danhSach = [];
    private DanhMuc? _dangSua;
    private bool _dangDoiDong;

    public frmDanhMuc(ThucDonService service, int maNguoiDung) : base("Danh mục món", 600, 560)
    {
        _service = service;
        _maNguoiDung = maNguoiDung;

        SuspendLayout();
        KieuBang.Dat(_bang);
        _bang.ReadOnly = true;
        _bang.SetBounds(24, 20, 552, 268);
        _bang.RowTemplate.Height = LogicalToDeviceUnits(34);
        KieuBang.ThemCot(_bang, "Thứ tự", 60);
        KieuBang.ThemCot(_bang, "Tên danh mục", 240);
        KieuBang.ThemCot(_bang, "Số món", 60);
        KieuBang.ThemCot(_bang, "Trạng thái", 80);
        Controls.Add(_bang);

        DatO("Tên danh mục", _txtTen, 24, 300, 412);
        DatO("Thứ tự hiện", _txtThuTu, 452, 300, 124);
        _txtThuTu.KeyPress += (_, e) => e.Handled = !char.IsControl(e.KeyChar) && !char.IsAsciiDigit(e.KeyChar);
        DatO("Trạng thái món bấm nhanh khi lên đơn", _txtGoiY, 24, 360, 552);
        LblThongBao.SetBounds(24, 420, 552, 60);

        _btnLuu = ThemNut("Thêm danh mục", 24, 496, 150);
        _btnLuu.Click += async (_, _) => await LuuAsync();
        _btnMoi = ThemNut("Nhập mới", 184, 496, 110);
        _btnMoi.Click += (_, _) => ChonDong(null);
        _btnAnHien = ThemNut("Ẩn", 304, 496, 110);
        _btnAnHien.Click += async (_, _) => await AnHienAsync();
        var btnDong = ThemNut("Đóng", 466, 496, 110);
        btnDong.DialogResult = DialogResult.Cancel;
        AcceptButton = _btnLuu;
        CancelButton = btnDong;
        ResumeLayout(false);
        PerformLayout();

        // Chuột và phím mũi tên đều đi qua đây. Khi chính ChonDong đổi dòng thì bỏ qua, nếu không sẽ gọi vòng mãi.
        _bang.SelectionChanged += (_, _) =>
        {
            if (!_dangDoiDong && _bang.SelectedRows.Count > 0)
                ChonDong(_bang.SelectedRows[0].Tag as DanhMuc);
        };
        Shown += async (_, _) => await TaiLaiAsync(null);
    }

    protected override void ApDungMau(BangMau mau)
    {
        base.ApDungMau(mau);
        ToMauDongAn();
    }

    private async Task TaiLaiAsync(int? chonMa)
    {
        IReadOnlyList<MonAn> mon = [];
        if (!await ChayAsync(() =>
            {
                (_danhSach, mon) = (_service.LayDanhMuc(), _service.LayMon());
                return null;
            }))
            return;

        _dangDoiDong = true;
        _bang.Rows.Clear();
        foreach (var d in _danhSach)
        {
            var dong = _bang.Rows[_bang.Rows.Add(d.ThuTu, d.TenDanhMuc, mon.Count(m => m.MaDanhMuc == d.MaDanhMuc),
                d.TrangThai ? "Đang hiện" : "Đang ẩn")];
            dong.Tag = d;
        }
        _dangDoiDong = false;
        ToMauDongAn();
        ChonDong(_danhSach.FirstOrDefault(d => d.MaDanhMuc == chonMa));
    }

    private void ToMauDongAn()
    {
        foreach (DataGridViewRow dong in _bang.Rows)
        {
            if (dong.Tag is DanhMuc { TrangThai: false })
                dong.DefaultCellStyle.ForeColor = GiaoDien.Mau.ChuPhu;
        }
    }

    /// <summary>Null là đang nhập danh mục mới.</summary>
    private void ChonDong(DanhMuc? danhMuc)
    {
        _dangSua = danhMuc;
        _txtTen.Text = danhMuc?.TenDanhMuc;
        _txtThuTu.Text = (danhMuc?.ThuTu ?? _danhSach.Select(d => d.ThuTu).DefaultIfEmpty(0).Max() + 1)
            .ToString(CultureInfo.InvariantCulture);
        _txtGoiY.Text = danhMuc?.TrangThaiGoiY;
        _btnLuu.Text = danhMuc is null ? "Thêm danh mục" : "Lưu thay đổi";
        _btnMoi.Enabled = _btnAnHien.Enabled = danhMuc is not null;
        _btnAnHien.Text = danhMuc is { TrangThai: false } ? "Hiện" : "Ẩn";
        LblThongBao.Text = string.Empty;

        _dangDoiDong = true;
        var dongChon = danhMuc is null ? null
            : _bang.Rows.Cast<DataGridViewRow>().FirstOrDefault(dong => dong.Tag == danhMuc);
        if (dongChon is null)
            _bang.ClearSelection();
        else if (!dongChon.Selected)
            _bang.CurrentCell = dongChon.Cells[0];
        _dangDoiDong = false;
        if (danhMuc is null)
            _txtTen.Focus();
    }

    private async Task LuuAsync()
    {
        var danhMuc = new DanhMuc
        {
            MaDanhMuc = _dangSua?.MaDanhMuc ?? 0,
            KyHieu = _dangSua?.KyHieu ?? string.Empty,
            TenDanhMuc = _txtTen.Text,
            ThuTu = int.TryParse(_txtThuTu.Text, out var thuTu) ? thuTu : 0,
            TrangThaiGoiY = _txtGoiY.Text,
            PhienBan = _dangSua?.PhienBan ?? 1
        };
        if (await ChayAsync(() => _service.LuuDanhMuc(_maNguoiDung, danhMuc),
                truong => truong == nameof(DanhMuc.TrangThaiGoiY) ? _txtGoiY : _txtTen))
            await TaiLaiAsync(_dangSua?.MaDanhMuc);
    }

    private async Task AnHienAsync()
    {
        if (_dangSua is not { } danhMuc)
            return;
        var hien = !danhMuc.TrangThai;
        if (!hien && MessageBox.Show(this,
                $"Ẩn danh mục {danhMuc.TenDanhMuc}?\n\nMọi món trong danh mục sẽ không hiện khi lên đơn, combo có các món này sẽ báo hết. Có thể hiện lại bất cứ lúc nào.",
                "Ordlist", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return;
        if (await ChayAsync(() =>
            {
                _service.AnHienDanhMuc(_maNguoiDung, danhMuc.MaDanhMuc, hien);
                return null;
            }))
            await TaiLaiAsync(danhMuc.MaDanhMuc);
    }
}
