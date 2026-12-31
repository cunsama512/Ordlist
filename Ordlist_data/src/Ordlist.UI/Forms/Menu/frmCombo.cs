using Ordlist.Business;
using Ordlist.Business.Services;
using Ordlist.Core.Entities;
using Ordlist.UI.Controls;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Menu;

/// <summary>Tạo hoặc sửa combo: chọn món bên trái, combo đang tạo bên phải. Trả về DialogResult.OK khi đã lưu.</summary>
public class frmCombo : FormNhap
{
    private const int Phai = 340;
    private const int RongPhai = 596;

    private readonly ThucDonService _service;
    private readonly int _maNguoiDung;
    private readonly Combo _combo;
    private readonly IReadOnlyList<MonAn> _mon;
    private readonly List<ChiTietCombo> _chiTiet;

    private readonly TextBox _txtTim = new() { PlaceholderText = "Gõ tên món, không cần dấu" };
    private readonly ListBox _lstMon = new();
    private readonly TextBox _txtTen = new() { MaxLength = 150 };
    private readonly TextBox _txtKyHieu = new() { MaxLength = 30, CharacterCasing = CharacterCasing.Upper };
    private readonly TextBox _txtMoTa = new() { MaxLength = 300 };
    private readonly TextBox _txtGhiChu = new() { MaxLength = 250 };
    private readonly DataGridView _bang = new();
    private readonly DataGridViewColumn _cotSoLuong;
    private readonly DataGridViewColumn _cotGhiChu;
    private readonly Label _lblGiaLe = new();
    private readonly Label _lblTietKiem = new();
    private readonly OTien _txtGia = new();
    private readonly Button _btnThem;
    private readonly Button _btnGiam;
    private readonly Button _btnTang;
    private readonly Button _btnXoa;

    /// <summary>Mã của combo vừa lưu, để trang danh sách chọn đúng dòng.</summary>
    public string? KyHieuDaLuu { get; private set; }

    /// <param name="mon">Các món đang bán, để chọn vào combo.</param>
    public frmCombo(ThucDonService service, int maNguoiDung, Combo combo, IReadOnlyList<MonAn> mon)
        : base(combo.MaCombo == 0 ? "Tạo combo" : "Sửa combo", 960, 600)
    {
        _service = service;
        _maNguoiDung = maNguoiDung;
        _combo = combo;
        _mon = mon;
        // Bản sao, để bấm Hủy thì trang danh sách không bị đổi theo.
        _chiTiet = combo.ChiTiet.Select(ct => ct with { }).ToList();

        SuspendLayout();
        DatO("Chọn món vào combo", _txtTim, 24, 16, 292);
        _txtTim.TextChanged += (_, _) => LocMon();
        _lstMon.SetBounds(24, 76, 292, 420);
        _lstMon.BorderStyle = BorderStyle.FixedSingle;
        _lstMon.Font = new Font("Segoe UI", 10F);
        _lstMon.IntegralHeight = false;
        _lstMon.DoubleClick += (_, _) => ThemMon();
        Controls.Add(_lstMon);
        _btnThem = ThemNut("Thêm vào combo", 24, 508, 292, 36);
        _btnThem.Click += (_, _) => ThemMon();

        DatO("Tên combo", _txtTen, Phai, 16, 440);
        DatO("Mã combo", _txtKyHieu, Phai + 456, 16, 140);
        DatO("Mô tả", _txtMoTa, Phai, 78, 290);
        DatO("Ghi chú mặc định", _txtGhiChu, Phai + 306, 78, 290);

        KieuBang.Dat(_bang);
        _bang.SetBounds(Phai, 146, RongPhai, 254);
        _bang.RowTemplate.Height = LogicalToDeviceUnits(34);
        _bang.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2;
        KieuBang.ThemCot(_bang, "Món", 210).ReadOnly = true;
        KieuBang.ThemCot(_bang, "Giá lẻ", 85, laSo: true).ReadOnly = true;
        _cotSoLuong = KieuBang.ThemCot(_bang, "SL", 45, laSo: true);
        KieuBang.ThemCot(_bang, "Thành tiền", 95, laSo: true).ReadOnly = true;
        _cotGhiChu = KieuBang.ThemCot(_bang, "Ghi chú (gõ để sửa)", 150);
        ((DataGridViewTextBoxColumn)_cotGhiChu).MaxInputLength = 200;
        ((DataGridViewTextBoxColumn)_cotSoLuong).MaxInputLength = 2;
        _bang.CellEndEdit += (_, e) => GhiOVuaSua(e.RowIndex, e.ColumnIndex);
        _bang.SelectionChanged += (_, _) => CapNhatNut();
        Controls.Add(_bang);

        _btnGiam = ThemNut("−", Phai, 410, 40, 34);
        _btnGiam.Click += (_, _) => DoiSoLuong(-1);
        _btnTang = ThemNut("+", Phai + 46, 410, 40, 34);
        _btnTang.Click += (_, _) => DoiSoLuong(1);
        _btnXoa = ThemNut("Bỏ món", Phai + 92, 410, 90, 34);
        _btnXoa.Click += (_, _) => XoaMon();

        _lblGiaLe.SetBounds(Phai + 200, 412, RongPhai - 200, 28);
        _lblGiaLe.Font = new Font("Segoe UI", 10.5F);
        _lblGiaLe.TextAlign = ContentAlignment.MiddleRight;
        Controls.Add(_lblGiaLe);
        DatO("Giá combo (đồng)", _txtGia, Phai, 452, 180);
        _txtGia.TextChanged += (_, _) => TinhTien();
        _lblTietKiem.SetBounds(Phai + 196, 476, RongPhai - 196, 27);
        _lblTietKiem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblTietKiem.TextAlign = ContentAlignment.MiddleLeft;
        Controls.Add(_lblTietKiem);

        LblThongBao.SetBounds(Phai, 512, RongPhai, 26);
        var btnLuu = ThemNut(combo.MaCombo == 0 ? "Tạo combo" : "Lưu", 660, 544, 160);
        btnLuu.Click += async (_, _) => await LuuAsync();
        var btnHuy = ThemNut("Hủy", 828, 544, 108);
        btnHuy.DialogResult = DialogResult.Cancel;
        AcceptButton = btnLuu;
        CancelButton = btnHuy;

        _txtTen.Text = combo.TenCombo;
        _txtKyHieu.Text = combo.KyHieu;
        _txtMoTa.Text = combo.MoTa;
        _txtGhiChu.Text = combo.GhiChuMacDinh;
        _txtGia.GiaTri = combo.GiaCombo;
        ResumeLayout(false);
        PerformLayout();

        LocMon();
        HienChiTiet(0);
        Shown += (_, _) => _txtTen.Focus();
    }

    protected override void ApDungMau(BangMau mau)
    {
        base.ApDungMau(mau);
        _lblGiaLe.ForeColor = mau.ChuPhu;
        TinhTien();
    }

    /// <summary>Enter ở ô tìm hoặc danh sách món là thêm món, không phải lưu combo.</summary>
    protected override bool ProcessDialogKey(Keys keyData)
    {
        if (keyData != Keys.Enter || !(_txtTim.Focused || _lstMon.Focused))
            return base.ProcessDialogKey(keyData);
        ThemMon();
        if (_txtTim.Focused)
            _txtTim.SelectAll();
        return true;
    }

    private void LocMon()
    {
        _lstMon.BeginUpdate();
        _lstMon.Items.Clear();
        _lstMon.Items.AddRange(_mon
            .Where(m => ChuViet.Chua(m.TenMonAn, _txtTim.Text) || ChuViet.Chua(m.KyHieu, _txtTim.Text))
            .Select(m => new DongMon(m)).ToArray<object>());
        if (_lstMon.Items.Count > 0)
            _lstMon.SelectedIndex = 0;
        _lstMon.EndUpdate();
        _btnThem.Enabled = _lstMon.Items.Count > 0;
    }

    private void ThemMon()
    {
        if (_lstMon.SelectedItem is not DongMon { Mon: var mon })
            return;
        var viTri = _chiTiet.FindIndex(ct => ct.MaMonAn == mon.MaMonAn);
        if (viTri >= 0)
        {
            _chiTiet[viTri].SoLuong = Math.Min(_chiTiet[viTri].SoLuong + 1, ThucDonService.SoLuongToiDa);
        }
        else
        {
            _chiTiet.Add(new ChiTietCombo
            {
                MaMonAn = mon.MaMonAn, KyHieu = mon.KyHieu, TenMonAn = mon.TenMonAn,
                DonViTinh = mon.DonViTinh, DonGia = mon.DonGia, ConHang = mon.ConHang
            });
            viTri = _chiTiet.Count - 1;
        }
        HienChiTiet(viTri);
    }

    private void DoiSoLuong(int them)
    {
        if (_bang.CurrentRow is not { Index: var viTri })
            return;
        _chiTiet[viTri].SoLuong = Math.Clamp(_chiTiet[viTri].SoLuong + them, 1, ThucDonService.SoLuongToiDa);
        HienDong(viTri);
    }

    private void XoaMon()
    {
        if (_bang.CurrentRow is not { Index: var viTri })
            return;
        _chiTiet.RemoveAt(viTri);
        HienChiTiet(Math.Min(viTri, _chiTiet.Count - 1));
    }

    private void GhiOVuaSua(int viTri, int cot)
    {
        var chu = _bang[cot, viTri].Value?.ToString()?.Trim();
        if (cot == _cotSoLuong.Index && int.TryParse(chu, out var soLuong) && soLuong is >= 1 and <= ThucDonService.SoLuongToiDa)
            _chiTiet[viTri].SoLuong = soLuong;
        else if (cot == _cotGhiChu.Index)
            _chiTiet[viTri].GhiChu = string.IsNullOrEmpty(chu) ? null : chu;
        // Số lượng gõ sai thì hiện lại số cũ.
        HienDong(viTri);
    }

    private void HienChiTiet(int chon)
    {
        _bang.Rows.Clear();
        foreach (var ct in _chiTiet)
            _bang.Rows.Add(ct.TenMonAn);
        for (var i = 0; i < _chiTiet.Count; i++)
            HienDong(i);
        if (chon >= 0 && chon < _bang.Rows.Count)
            _bang.CurrentCell = _bang[0, chon];
        CapNhatNut();
        TinhTien();
    }

    private void HienDong(int viTri)
    {
        var ct = _chiTiet[viTri];
        _bang.Rows[viTri].SetValues(ct.DangBan ? ct.TenMonAn : ct.TenMonAn + " (ngừng bán)", DinhDang.Tien(ct.DonGia),
            ct.SoLuong, DinhDang.Tien(ct.DonGia * ct.SoLuong), ct.GhiChu ?? "");
        TinhTien();
    }

    private void CapNhatNut() =>
        _btnGiam.Enabled = _btnTang.Enabled = _btnXoa.Enabled = _bang.CurrentRow is not null;

    private void TinhTien()
    {
        var giaLe = _chiTiet.Sum(ct => ct.DonGia * ct.SoLuong);
        _lblGiaLe.Text = $"Mua lẻ hết {DinhDang.Tien(giaLe)}";

        var mau = GiaoDien.Mau;
        var chenh = giaLe - _txtGia.GiaTri;
        _lblTietKiem.ForeColor = chenh < 0 ? mau.Loi : mau.Chu;
        _lblTietKiem.Text = giaLe == 0 || chenh is null ? string.Empty
            : chenh > 0 ? $"Khách lợi {DinhDang.Tien(chenh.Value)} ({chenh.Value / giaLe:0%})"
            : chenh < 0 ? $"Đắt hơn mua lẻ {DinhDang.Tien(-chenh.Value)}"
            : "Bằng giá mua lẻ";
    }

    private async Task LuuAsync()
    {
        // Ghi nốt ô đang gõ dở trong bảng trước khi lưu.
        _bang.EndEdit();
        var combo = new Combo
        {
            MaCombo = _combo.MaCombo,
            KyHieu = _txtKyHieu.Text,
            TenCombo = _txtTen.Text,
            MoTa = _txtMoTa.Text,
            GhiChuMacDinh = _txtGhiChu.Text,
            GiaCombo = _txtGia.GiaTri,
            ChiTiet = _chiTiet,
            PhienBan = _combo.PhienBan
        };
        if (!await ChayAsync(() => _service.LuuCombo(_maNguoiDung, combo), OCuaTruong))
            return;
        KyHieuDaLuu = combo.KyHieu;
        DialogResult = DialogResult.OK;
    }

    private Control? OCuaTruong(string? truong) => truong switch
    {
        nameof(Combo.TenCombo) => _txtTen,
        nameof(Combo.KyHieu) => _txtKyHieu,
        nameof(Combo.MoTa) => _txtMoTa,
        nameof(Combo.GhiChuMacDinh) => _txtGhiChu,
        nameof(Combo.ChiTiet) => _txtTim,
        nameof(Combo.GiaCombo) => _txtGia,
        _ => null
    };

    private sealed record DongMon(MonAn Mon)
    {
        public override string ToString() =>
            $"{Mon.TenMonAn}  -  {DinhDang.Tien(Mon.DonGia)}{(Mon.ConHang ? "" : "  (hết)")}";
    }
}
