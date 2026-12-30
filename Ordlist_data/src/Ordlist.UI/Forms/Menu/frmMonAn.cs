using Ordlist.Business.Services;
using Ordlist.Core.Entities;
using Ordlist.UI.Controls;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Menu;

/// <summary>Thêm hoặc sửa một món. Trả về DialogResult.OK khi đã lưu.</summary>
public class frmMonAn : FormNhap
{
    private const int CotNhap = 264;
    private const int RongNhap = 344;

    private readonly ThucDonService _service;
    private readonly int _maNguoiDung;
    private readonly MonAn? _mon;

    private readonly PictureBox _picAnh = new();
    private readonly TextBox _txtTen = new() { MaxLength = 150 };
    private readonly ComboBox _cboDanhMuc = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _txtKyHieu = new() { MaxLength = 30, CharacterCasing = CharacterCasing.Upper };
    private readonly ComboBox _cboDonVi = new() { MaxLength = 30 };
    private readonly OTien _txtGia = new();
    private readonly Button _btnChonAnh;
    private readonly Button _btnBoAnh;
    private readonly ToolTip _goiY = new();

    private readonly Label _lblGoiYAnh = new();
    private byte[]? _anh;
    private bool _daDoiAnh;
    private string _kyHieuGoiY = string.Empty;

    /// <summary>Mã của món vừa lưu, để trang danh sách chọn đúng dòng.</summary>
    public string? KyHieuDaLuu { get; private set; }

    public frmMonAn(ThucDonService service, int maNguoiDung, MonAn? mon, byte[]? anh, IReadOnlyList<DanhMuc> danhMuc,
        string[] donViDaDung, int? maDanhMucMacDinh)
        : base(mon is null ? "Thêm món" : "Sửa món", 640, 440)
    {
        _service = service;
        _maNguoiDung = maNguoiDung;
        _mon = mon;
        _anh = anh;

        SuspendLayout();
        _picAnh.SetBounds(32, 20, 200, 200);
        _picAnh.Cursor = Cursors.Hand;
        _picAnh.Click += async (_, _) => await ChonAnhAsync();
        _goiY.SetToolTip(_picAnh, "Bấm để chọn ảnh món");
        _picAnh.SizeMode = PictureBoxSizeMode.StretchImage;
        Controls.Add(_picAnh);
        _btnChonAnh = ThemNut("Thêm ảnh món", 32, 228, 200, 44);
        _btnChonAnh.Click += async (_, _) => await ChonAnhAsync();
        _btnBoAnh = ThemNut("Bỏ ảnh", 144, 228, 88, 44);
        _btnBoAnh.Click += (_, _) => DatAnh(null);

        DatO("Tên món", _txtTen, CotNhap, 16, RongNhap);
        DatO("Danh mục", _cboDanhMuc, CotNhap, 82, RongNhap);
        DatO("Mã món", _txtKyHieu, CotNhap, 148, 164);
        DatO("Đơn vị", _cboDonVi, CotNhap + 180, 148, 164);
        DatO("Giá bán (đồng)", _txtGia, CotNhap, 214, 164);
        _lblGoiYAnh.Font = new Font("Segoe UI", 9F);
        _lblGoiYAnh.Text = "Ảnh JPG hoặc PNG. Ảnh lớn tự thu nhỏ.";
        _lblGoiYAnh.SetBounds(32, 278, 230, 36);
        Controls.Add(_lblGoiYAnh);
        LblThongBao.SetBounds(32, 320, 576, 44);

        var btnLuu = ThemNut(mon is null ? "Thêm món" : "Lưu", 332, 376, 160);
        btnLuu.Click += async (_, _) => await LuuAsync();
        var btnHuy = ThemNut("Hủy", 500, 376, 108);
        btnHuy.DialogResult = DialogResult.Cancel;
        AcceptButton = btnLuu;
        CancelButton = btnHuy;

        // Thứ tự nhấn Tab bắt đầu từ tên món, không phải từ nút chọn ảnh.
        var thuTu = 0;
        foreach (var o in new Control[] { _txtTen, _cboDanhMuc, _txtKyHieu, _cboDonVi, _txtGia, btnLuu, btnHuy })
            o.TabIndex = thuTu++;

        _cboDonVi.Items.AddRange(donViDaDung);
        _cboDanhMuc.Items.AddRange(danhMuc
            .Where(d => d.TrangThai || d.MaDanhMuc == mon?.MaDanhMuc)
            .Select(d => new MucDanhMuc(d)).ToArray<object>());
        ChonDanhMuc(mon?.MaDanhMuc ?? maDanhMucMacDinh);
        if (mon is not null)
        {
            _txtTen.Text = mon.TenMonAn;
            _txtKyHieu.Text = mon.KyHieu;
            _cboDonVi.Text = mon.DonViTinh;
            _txtGia.GiaTri = mon.DonGia;
        }
        ResumeLayout(false);
        PerformLayout();

        _txtTen.TextChanged += (_, _) => VeAnh();
        if (mon is null)
        {
            _cboDanhMuc.SelectedIndexChanged += async (_, _) => await GoiYKyHieuAsync();
            Shown += async (_, _) => await GoiYKyHieuAsync();
        }
    }

    protected override void ApDungMau(BangMau mau)
    {
        base.ApDungMau(mau);
        ToMau.NutChinh(_btnChonAnh, mau);
        _lblGoiYAnh.ForeColor = mau.ChuPhu;
        VeAnh();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _picAnh.Image?.Dispose();
            _goiY.Dispose();
        }
        base.Dispose(disposing);
    }

    private void ChonDanhMuc(int? maDanhMuc) =>
        _cboDanhMuc.SelectedItem = _cboDanhMuc.Items.Cast<MucDanhMuc>()
            .FirstOrDefault(m => m.DanhMuc.MaDanhMuc == maDanhMuc);

    /// <summary>Gợi ý mã kế tiếp theo danh mục, trừ khi Chủ quán đã tự gõ mã khác.</summary>
    private async Task GoiYKyHieuAsync()
    {
        if (_cboDanhMuc.SelectedItem is not MucDanhMuc muc || _txtKyHieu.Text != _kyHieuGoiY)
            return;
        try
        {
            var goiY = await Task.Run(() => _service.GoiYKyHieuMon(muc.DanhMuc));
            if (IsDisposed || _txtKyHieu.Text != _kyHieuGoiY || !muc.Equals(_cboDanhMuc.SelectedItem))
                return;
            _txtKyHieu.Text = _kyHieuGoiY = goiY;
        }
        catch (Core.Exceptions.LoiCsdlException ex)
        {
            if (!IsDisposed)
                LblThongBao.Text = ex.Message;
        }
    }

    private async Task ChonAnhAsync()
    {
        using var hopThoai = new OpenFileDialog
        {
            Title = "Chọn ảnh món",
            // Có cả HEIC và WEBP để người chọn thấy file và được báo lý do, thay vì tưởng ảnh bị mất.
            Filter = "Ảnh|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.heic;*.heif;*.webp"
        };
        if (hopThoai.ShowDialog(this) != DialogResult.OK)
            return;
        // Ảnh điện thoại vài chục triệu điểm ảnh mất một lúc mới thu nhỏ xong nên làm ở luồng nền.
        byte[]? anh = null;
        LblThongBao.Text = string.Empty;
        _btnChonAnh.Text = "Đang thu nhỏ...";
        UseWaitCursor = true;
        Enabled = false;
        try
        {
            anh = await Task.Run(() => AnhMon.ThuNhoTuFile(hopThoai.FileName));
        }
        catch (Exception ex) when (AnhMon.LaLoiAnh(ex))
        {
            LblThongBao.Text = Path.GetExtension(hopThoai.FileName).ToLowerInvariant() is ".heic" or ".heif" or ".webp"
                ? "Ordlist chưa đọc được ảnh HEIC (iPhone) và WEBP. Hãy lưu ảnh thành JPG rồi chọn lại."
                : "Không đọc được ảnh này. Hãy chọn file JPG hoặc PNG khác.";
        }
        if (IsDisposed)
            return;
        Enabled = true;
        UseWaitCursor = false;
        Activate();
        if (anh is null)
            VeAnh();
        else
            DatAnh(anh);
    }

    private void DatAnh(byte[]? anh)
    {
        _anh = anh;
        _daDoiAnh = true;
        VeAnh();
    }

    private void VeAnh()
    {
        var mau = GiaoDien.Mau;
        var cu = _picAnh.Image;
        _picAnh.Image = AnhMon.TaoAnhNho(_anh, _txtTen.Text.Trim(), _picAnh.Size, mau.Vien, mau.Chu);
        cu?.Dispose();
        // Chưa có ảnh thì một nút lớn; có rồi thì chia chỗ cho nút Bỏ ảnh.
        _btnBoAnh.Visible = _anh is not null;
        _btnChonAnh.Width = _btnBoAnh.Visible ? _btnBoAnh.Left - _btnChonAnh.Left - LogicalToDeviceUnits(8) : _picAnh.Width;
        _btnChonAnh.Text = _anh is null ? "Thêm ảnh món" : "Đổi ảnh";
    }

    private async Task LuuAsync()
    {
        if (_txtGia.GiaTri is not { } gia)
        {
            LblThongBao.Text = "Vui lòng nhập giá bán.";
            _txtGia.Focus();
            return;
        }

        var mon = new MonAn
        {
            MaMonAn = _mon?.MaMonAn ?? 0,
            KyHieu = _txtKyHieu.Text,
            TenMonAn = _txtTen.Text,
            MaDanhMuc = (_cboDanhMuc.SelectedItem as MucDanhMuc)?.DanhMuc.MaDanhMuc ?? 0,
            DonViTinh = _cboDonVi.Text,
            DonGia = gia,
            AnhMon = _anh,
            PhienBan = _mon?.PhienBan ?? 1
        };
        if (!await ChayAsync(() => _service.LuuMon(_maNguoiDung, mon, _daDoiAnh), OCuaTruong))
            return;
        KyHieuDaLuu = mon.KyHieu;
        DialogResult = DialogResult.OK;
    }

    private Control? OCuaTruong(string? truong) => truong switch
    {
        nameof(MonAn.TenMonAn) => _txtTen,
        nameof(MonAn.MaDanhMuc) => _cboDanhMuc,
        nameof(MonAn.KyHieu) => _txtKyHieu,
        nameof(MonAn.DonViTinh) => _cboDonVi,
        nameof(MonAn.DonGia) => _txtGia,
        _ => null
    };
}
