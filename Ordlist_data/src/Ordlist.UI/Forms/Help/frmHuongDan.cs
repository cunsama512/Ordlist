using Ordlist.Core.Entities;
using Ordlist.UI.Forms.Sales;
using Ordlist.UI.Settings;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Help;

/// <summary>
/// Việc cần làm theo vai trò, hiện ngay sau khi đăng nhập. Mỗi tài khoản tự tắt được trên máy của mình
/// và mở lại từ menu ở tên người dùng.
/// </summary>
public class frmHuongDan : HopThoai
{
    private const int Rong = 660;

    private readonly string _tenDangNhap;
    private readonly List<Label> _chuPhu = [];
    private readonly List<Label> _so = [];
    private readonly CheckBox _chkHien = new();

    /// <summary>Mục người dùng muốn mở; null khi chỉ đóng màn hình này.</summary>
    public string? MucCanMo { get; private set; }

    /// <param name="moTep">Mở file hướng dẫn ở trang được đưa vào.</param>
    public frmHuongDan(NguoiDung nguoiDung, Action<string> moTep) : base("Ordlist - Việc cần làm", "Bắt đầu", Rong)
    {
        _tenDangNhap = nguoiDung.TenDangNhap;

        ThemNhan($"Chào {nguoiDung.HoTen}", 2).Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _chuPhu.Add(ThemDoan(NoiDungHuongDan.LoiDan(nguoiDung.VaiTro), 12));

        var cacViec = NoiDungHuongDan.CacViec(nguoiDung.VaiTro);
        for (var i = 0; i < cacViec.Count; i++)
            ThemViec(i + 1, cacViec[i]);

        _chuPhu.Add(ThemDoan(nguoiDung.VaiTro == Core.Enums.VaiTro.PhucVu
            ? "Phím tắt: F1 hướng dẫn, F2 đơn mới, Esc quay lại, Ctrl+L khóa màn hình"
            : "Phím tắt: F1 hướng dẫn, F2 đơn mới, F9 thanh toán, Esc quay lại, Ctrl+L khóa màn hình", 10));

        _chkHien.AutoSize = true;
        _chkHien.Text = "Hiện màn hình này mỗi khi đăng nhập";
        _chkHien.Checked = CaiDatNguoiDung.HienTai.HienHuongDan(_tenDangNhap);
        Them(_chkHien, 0);

        NutChinh.DialogResult = DialogResult.OK;
        NutHuy.DialogResult = DialogResult.None;
        NutHuy.Text = "Xem hướng dẫn đầy đủ";
        NutHuy.Click += (_, _) => moTep(NoiDungHuongDan.TrangCuaVaiTro(nguoiDung.VaiTro));
        CancelButton = NutChinh; // Esc cũng chỉ là đóng lại để làm việc.
        ActiveControl = NutChinh;
    }

    private Label ThemDoan(string chu, int leDuoi)
    {
        var nhan = ThemNhan(chu, leDuoi);
        nhan.MaximumSize = new Size(Rong, 0);
        return nhan;
    }

    private void ThemViec(int so, ViecCanLam viec)
    {
        var hang = new TableLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 3, RowCount = 2 };
        hang.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40));
        hang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        hang.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88));

        var lblSo = new Label
        {
            Text = so.ToString(), Font = new Font("Segoe UI", 15F, FontStyle.Bold), Dock = DockStyle.Fill, Margin = Padding.Empty,
            TextAlign = ContentAlignment.MiddleLeft
        };
        var lblTen = new Label
        {
            AutoSize = true, Text = viec.Ten, Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), UseMnemonic = false, Margin = Padding.Empty
        };
        var lblCach = new Label
        {
            AutoSize = true, Text = viec.CachLam, MaximumSize = new Size(Rong - 40 - 88 - 12, 0), UseMnemonic = false, Margin = new Padding(0, 1, 12, 0)
        };
        hang.Controls.Add(lblSo, 0, 0);
        hang.SetRowSpan(lblSo, 2);
        hang.Controls.Add(lblTen, 1, 0);
        hang.Controls.Add(lblCach, 1, 1);
        if (viec.Muc is not null)
        {
            var nutMo = TaoNutMo(viec.Muc);
            hang.Controls.Add(nutMo, 2, 0);
            hang.SetRowSpan(nutMo, 2);
        }
        _so.Add(lblSo);
        _chuPhu.Add(lblCach);
        Them(hang, 12);
    }

    private Button TaoNutMo(string muc)
    {
        var nutMo = new Button
        {
            Text = "Mở", AccessibleName = $"Mở mục {muc}", FlatStyle = FlatStyle.Flat, Size = new Size(88, 44),
            Anchor = AnchorStyles.Right, Margin = Padding.Empty
        };
        nutMo.Click += (_, _) =>
        {
            MucCanMo = muc;
            DialogResult = DialogResult.OK;
        };
        return nutMo;
    }

    protected override void ApDungMau(BangMau mau)
    {
        base.ApDungMau(mau);
        foreach (var nhan in _so)
            nhan.ForeColor = mau.ChuNhanManh;
        foreach (var nhan in _chuPhu)
            nhan.ForeColor = mau.ChuPhu;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        CaiDatNguoiDung.HienTai.DatHienHuongDan(_tenDangNhap, _chkHien.Checked);
        base.OnFormClosed(e);
    }
}
