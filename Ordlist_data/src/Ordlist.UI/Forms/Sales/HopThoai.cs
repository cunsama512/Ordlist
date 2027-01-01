using Ordlist.Business;
using Ordlist.Business.Services;
using Ordlist.Core.BanHang;
using Ordlist.Core.Exceptions;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Sales;

public enum ChonDonTrung { QuayLai, MoDonDo, VanTaoMoi }

/// <summary>Khung chung của các hộp thoại bán hàng: nội dung ở trên, hai nút ở dưới.</summary>
public class HopThoai : FormCoSo
{
    protected readonly TableLayoutPanel NoiDung = new();
    protected readonly Button NutChinh = new();
    protected readonly Button NutHuy = new();
    private readonly FlowLayoutPanel _pnlNut = new();

    protected HopThoai(string tieuDe, string chuNutChinh, int rong)
    {
        SuspendLayout(); // Mở lại ở CreateHandle, khi form con đã thêm đủ, để phóng theo màn hình một lần cho tất cả.
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = tieuDe;
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Padding = new Padding(0, 0, 20, 16);

        NoiDung.AutoSize = true;
        NoiDung.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        NoiDung.ColumnCount = 1;
        NoiDung.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, rong));

        _pnlNut.AutoSize = true;
        _pnlNut.Anchor = AnchorStyles.Right;
        _pnlNut.WrapContents = false;
        _pnlNut.FlowDirection = FlowDirection.RightToLeft;
        _pnlNut.Padding = new Padding(0, 14, 0, 0);
        foreach (var (nut, chu) in new[] { (NutChinh, chuNutChinh), (NutHuy, "Đóng") })
        {
            nut.AutoSize = true;
            nut.MinimumSize = new Size(120, 48);
            nut.FlatStyle = FlatStyle.Flat;
            nut.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            nut.Text = chu;
            _pnlNut.Controls.Add(nut);
        }
        NutHuy.DialogResult = DialogResult.Cancel;
        AcceptButton = NutChinh;
        CancelButton = NutHuy;
        // Khung ngoài không dock, để form co giãn theo nội dung chứ không ngược lại.
        var khung = new TableLayoutPanel
        {
            AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 1, Location = new Point(20, 16)
        };
        khung.Controls.Add(NoiDung);
        khung.Controls.Add(_pnlNut);
        Controls.Add(khung);
    }

    protected T Them<T>(T o, int leDuoi = 8) where T : Control
    {
        o.Dock = DockStyle.Fill;
        o.Margin = new Padding(0, 0, 0, leDuoi);
        NoiDung.Controls.Add(o);
        return o;
    }

    protected Label ThemNhan(string chu, int leDuoi = 3) =>
        Them(new Label { AutoSize = true, Text = chu, UseMnemonic = false }, leDuoi);

    protected override void CreateHandle()
    {
        ResumeLayout(false);
        PerformLayout();
        base.CreateHandle();
    }

    protected override void ApDungMau(BangMau mau)
    {
        ToMau.NutChinhCoKhoa(NutChinh);
        ToMau.NutPhu(NutHuy, mau);
        ToMauCon(NoiDung, mau);
    }

    private static void ToMauCon(Control cha, BangMau mau)
    {
        foreach (Control c in cha.Controls)
        {
            if (c is TextBoxBase or ComboBox or CheckedListBox or NumericUpDown)
                ToMau.ONhap(c, mau);
            else if (c is Button nut)
                ToMau.NutPhu(nut, mau);
            else
                ToMauCon(c, mau);
        }
    }

    protected void BaoLoi(string loi) => BaoLoi(this, loi);

    public static void BaoLoi(IWin32Window chuSoHuu, string loi) =>
        MessageBox.Show(chuSoHuu, loi, "Ordlist", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    /// <summary>Món đã hết mà vẫn nằm trong đơn: để nhân viên quyết định. Đồng ý thì ghi vào đơn để không hỏi lại.</summary>
    public static bool VanBanMonHet(IWin32Window chuSoHuu, DonHang don, MonHetException ex, string viecDangLam)
    {
        var ten = string.Join("\n", ex.Ten.Select(t => "• " + t));
        if (MessageBox.Show(chuSoHuu, $"Món đã hết hoặc ngừng bán:\n{ten}\n\nVẫn {viecDangLam}?", "Ordlist",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return false;
        don.VanBanDuHet.UnionWith(ex.Ten);
        return true;
    }

    /// <summary>Không chặn hẳn, vì một bàn có lúc tách hai hóa đơn. Nút mặc định là mở đơn đã có.</summary>
    public static ChonDonTrung HoiDonTrung(IWin32Window chuSoHuu, DonHang dangLap, DonTrung trung)
    {
        var don = trung.Don;
        var noi = !trung.TheoBan ? $"Số {don.SoDienThoai}"
            : int.TryParse(don.BanHoacDiaChi, out _) ? $"Bàn {don.BanHoacDiaChi}" : don.BanHoacDiaChi;
        var daGui = don.PhieuBep != Core.Enums.TrangThaiInBep.ChuaGui;
        var moDon = new TaskDialogCommandLinkButton($"Mở đơn {don.SoThuTu}",
            dangLap.MaDonHang == 0 ? "Đơn đang lập sẽ bỏ, app nhắc lại các món vừa bấm." : $"Đơn {dangLap.SoThuTu} vẫn còn trong mục Đơn hàng.");
        var taoMoi = new TaskDialogCommandLinkButton("Vẫn tiếp tục với đơn này", "Chọn khi khách tách hóa đơn. Bếp sẽ nhận thêm các món trong đơn này.");
        var chon = TaskDialog.ShowDialog(chuSoHuu, new TaskDialogPage
        {
            Caption = "Ordlist",
            Heading = $"{noi} đã có đơn {don.SoThuTu} chưa thu tiền",
            Text = $"{don.TenNguoiLap} lập lúc {don.NgayDat:HH':'mm}, {TienTe.Tien(don.TongTien)}, {(daGui ? "đã gửi bếp" : "chưa gửi bếp")}.",
            Icon = TaskDialogIcon.Warning,
            Buttons = { moDon, taoMoi, TaskDialogButton.Cancel },
            DefaultButton = moDon,
            AllowCancel = true
        });
        return chon == moDon ? ChonDonTrung.MoDonDo : chon == taoMoi ? ChonDonTrung.VanTaoMoi : ChonDonTrung.QuayLai;
    }

    /// <summary>Lỗi có câu tiếng Việt hiện thẳng được cho người dùng.</summary>
    public static bool LaLoiDaBiet(Exception ex) => ex is LoiCsdlException or LoiNghiepVuException or KhongDuQuyenException;
}
