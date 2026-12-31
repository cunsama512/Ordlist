using Ordlist.Business.Services;
using Ordlist.Core.Exceptions;
using Ordlist.UI.Forms.Help;
using Ordlist.UI.Settings;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Setup;

/// <summary>
/// Gỡ cài đặt trên máy này. Mặc định giữ dữ liệu; xóa dữ liệu cần Chủ quán đăng nhập và gõ xác nhận.
/// goCaiDat là null khi máy này chỉ nối tới máy khác: khi đó không có lựa chọn xóa dữ liệu.
/// </summary>
public class frmGoCaiDat : FormThietLap
{
    private const string ChuXacNhan = "XOA DU LIEU";

    private readonly GoCaiDatService? _goCaiDat;
    private readonly RadioButton _radGiu = new() { Text = "Giữ lại dữ liệu của quán (nên chọn)", Checked = true };
    private readonly RadioButton _radXoa = new() { Text = "Xóa hẳn dữ liệu của quán" };
    private readonly CheckBox _chkSaoLuu = new() { Text = "Sao lưu ra file trước khi xóa", Checked = true };
    private readonly TextBox _txtTen = new() { MaxLength = 50 };
    private readonly TextBox _txtMatKhau = new() { UseSystemPasswordChar = true };
    private readonly TextBox _txtXacNhan = new() { MaxLength = 20 };
    private readonly Label _lblTieuDe;
    private readonly Label _lblKetQua;
    private readonly bool _tuBoCai;
    private bool _dangXuLy;

    /// <summary>True khi mọi bước đã chọn đều xong.</summary>
    public bool DaGoXong { get; private set; }

    /// <param name="tuBoCai">True khi trình gỡ của Setup.exe mở cửa sổ này: file chương trình do trình gỡ xóa.</param>
    public frmGoCaiDat(GoCaiDatService? goCaiDat, bool tuBoCai = false) : base("Ordlist - Gỡ cài đặt", goCaiDat is null ? 290 : 556)
    {
        _goCaiDat = goCaiDat;
        _tuBoCai = tuBoCai;
        _lblTieuDe = DatChu("Gỡ Ordlist khỏi máy này", Le, 20, RongNoiDung, 26, dam: true);
        _lblKetQua = DatChu(string.Empty, Le, 58, RongNoiDung, goCaiDat is null ? 150 : 400);
        _lblKetQua.Visible = false;
        BtnChinh.Text = "Gỡ cài đặt";
        BtnChinh.Click += GoCaiDat_Click;
        BtnPhu.Text = "Hủy";
        // Form này chạy bằng Application.Run nên DialogResult không tự đóng cửa sổ, phải gọi Close.
        BtnPhu.Click += Dong_Click;
        CancelButton = BtnPhu;
        // Bấm nhầm Enter không được gỡ.
        AcceptButton = null;
        ActiveControl = BtnPhu;

        if (goCaiDat is null)
        {
            DatChu("Chỉ xóa cài đặt và mật khẩu kết nối lưu trên máy này. Dữ liệu của quán nằm ở máy khác và không bị ảnh hưởng.",
                Le, 54, RongNoiDung, 44);
            return;
        }

        DatLuaChon(_radGiu, 58);
        DatChu("Món ăn, đơn hàng, khách và nhân viên vẫn nằm trong SQL Server. Cài lại Ordlist là dùng tiếp được.",
            Le + 22, 86, RongNoiDung - 22, 40, phu: true);
        DatLuaChon(_radXoa, 134);
        DatChu("Mọi máy trong quán đều mất dữ liệu này. Không hoàn tác được nếu không có bản sao lưu.",
            Le + 22, 162, RongNoiDung - 22, 40, phu: true);
        _chkSaoLuu.SetBounds(Le + 22, 206, RongNoiDung - 22, 26);
        _chkSaoLuu.Font = new Font("Segoe UI", 10F);
        Controls.Add(_chkSaoLuu);
        const int rongNua = 246;
        Control[] phanXoa =
        [
            _chkSaoLuu, _txtTen, _txtMatKhau, _txtXacNhan,
            DatO("Tên đăng nhập Chủ quán", _txtTen, Le + 22, 244, rongNua),
            DatO("Mật khẩu", _txtMatKhau, Le + RongNoiDung - rongNua, 244, rongNua),
            DatO($"Gõ {ChuXacNhan} để xác nhận", _txtXacNhan, Le + 22, 308, rongNua)
        ];
        void HienPhanXoa()
        {
            foreach (var o in phanXoa)
                o.Visible = _radXoa.Checked;
        }
        _radXoa.CheckedChanged += (_, _) => HienPhanXoa();
        HienPhanXoa();
    }

    protected override void ApDungMau(BangMau mau)
    {
        base.ApDungMau(mau);
        _radGiu.ForeColor = _radXoa.ForeColor = _chkSaoLuu.ForeColor = mau.Chu;
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        // Đóng giữa lúc đang xóa thì không biết đã xóa tới đâu.
        e.Cancel = _dangXuLy && e.CloseReason == CloseReason.UserClosing;
        base.OnFormClosing(e);
    }

    private async void GoCaiDat_Click(object? sender, EventArgs e) => await GoAsync();

    private async Task GoAsync()
    {
        LblThongBao.Text = LblTinhTrang.Text = string.Empty;
        var xoaDuLieu = _radXoa.Checked;
        if (xoaDuLieu && _txtXacNhan.Text.Trim() != ChuXacNhan)
        {
            LblThongBao.Text = $"Chưa xóa gì. Hãy gõ đúng {ChuXacNhan} để xác nhận.";
            _txtXacNhan.Focus();
            return;
        }

        var (ten, matKhau, saoLuu) = (_txtTen.Text, _txtMatKhau.Text, _chkSaoLuu.Checked);
        var daXong = new List<string>();
        DatDangXuLy(true);
        try
        {
            if (xoaDuLieu)
            {
                LblTinhTrang.Text = saoLuu ? "Đang sao lưu rồi xóa dữ liệu..." : "Đang xóa dữ liệu...";
                var ketQua = await Task.Run(() => _goCaiDat!.XoaDuLieu(ten, matKhau, saoLuu));
                if (ketQua.Loi is not null)
                {
                    BaoLoi(ketQua.Loi, daXong);
                    return;
                }
                if (ketQua.FileSaoLuu is not null)
                    daXong.Add($"Đã sao lưu, hãy chép file này ra USB:\n{ketQua.FileSaoLuu}");
                daXong.Add("Đã xóa dữ liệu của quán.");
            }
            LblTinhTrang.Text = "Đang xóa cài đặt trên máy này...";
            KetNoiMay.Xoa();
            CaiDatNguoiDung.Xoa();
            TepHuongDan.Xoa();
            daXong.Add("Đã xóa cài đặt trên máy này.");
        }
        catch (Exception ex) when (ex is LoiCsdlException or IOException or UnauthorizedAccessException)
        {
            BaoLoi(ex.Message, daXong);
            return;
        }
        finally
        {
            DatDangXuLy(false);
        }

        if (_goCaiDat is null)
            daXong.Add("Dữ liệu của quán nằm ở máy khác và không bị ảnh hưởng.");
        else if (!xoaDuLieu)
            daXong.Add("Dữ liệu của quán vẫn còn, cài lại Ordlist là dùng tiếp được.");
        BaoXong(string.Join("\n\n", daXong));
    }

    /// <summary>Nói rõ phần nào đã xong, phần nào chưa, vì có thể dữ liệu đã xóa mà cài đặt thì chưa.</summary>
    private void BaoLoi(string loi, List<string> daXong)
    {
        LblTinhTrang.Text = string.Empty;
        LblThongBao.Text = daXong.Count == 0
            ? $"Chưa gỡ được, dữ liệu và cài đặt vẫn còn nguyên.\n{loi}"
            : $"Đã xóa dữ liệu của quán, nhưng CHƯA xóa được cài đặt trên máy này. Hãy chọn \"Giữ lại dữ liệu\" rồi bấm Gỡ cài đặt lần nữa.\n{loi}";
        MessageBox.Show(this, daXong.Count == 0 ? LblThongBao.Text : $"{string.Join("\n\n", daXong)}\n\n{LblThongBao.Text}",
            "Ordlist - Chưa gỡ xong", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void BaoXong(string noiDung)
    {
        foreach (Control o in Controls)
            o.Visible = o == _lblTieuDe || o == _lblKetQua || o == LblTinhTrang || o == BtnChinh || o == BtnPhu;
        DaGoXong = true;
        _lblTieuDe.Text = _tuBoCai ? "Đã xử lý xong dữ liệu và cài đặt" : "Đã gỡ Ordlist khỏi máy này";
        _lblKetQua.Text = noiDung + (_tuBoCai
            ? "\n\nBước cuối: bấm Tiếp tục để Windows xóa chương trình."
            : $"\n\nBước cuối: đóng cửa sổ này rồi xóa thư mục chứa Ordlist:\n{AppContext.BaseDirectory}");
        LblTinhTrang.Text = $"Đã xong lúc {DateTime.Now:HH:mm dd/MM/yyyy}.";

        BtnChinh.Click -= GoCaiDat_Click;
        BtnChinh.Text = _tuBoCai ? "Tiếp tục" : "Đóng";
        BtnChinh.Click += (_, _) => Close();
        CancelButton = AcceptButton = BtnChinh;
        if (_tuBoCai)
        {
            BtnPhu.Visible = false;
            return;
        }
        BtnPhu.Text = "Mở thư mục";
        BtnPhu.Click -= Dong_Click;
        BtnPhu.Click += (_, _) =>
        {
            using var _ = System.Diagnostics.Process.Start("explorer.exe", $"/select,\"{Environment.ProcessPath}\"");
        };
        MessageBox.Show(this, noiDung, "Ordlist - Đã gỡ xong", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void Dong_Click(object? sender, EventArgs e) => Close();

    private void DatDangXuLy(bool dangXuLy)
    {
        _dangXuLy = dangXuLy;
        foreach (Control o in Controls)
            if (o is not Label)
                o.Enabled = !dangXuLy;
        BtnChinh.Text = dangXuLy ? "Đang xử lý..." : "Gỡ cài đặt";
    }

    private void DatLuaChon(RadioButton rad, int y)
    {
        rad.SetBounds(Le, y, RongNoiDung, 26);
        rad.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        Controls.Add(rad);
    }
}
