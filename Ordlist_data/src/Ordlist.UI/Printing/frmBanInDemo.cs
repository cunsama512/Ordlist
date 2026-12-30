using Ordlist.UI.Forms.Main;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Printing;

/// <summary>Bản demo không có máy in: báo đã in và hiện hình tờ giấy. Không chặn cửa sổ chính, không giành con trỏ khi đang gõ.</summary>
public sealed class frmBanInDemo : FormCoSo
{
    private const int RongGiay = 380;
    private static int _soThuTu;

    private readonly Label _lblTieuDe = new();
    private readonly Label _lblGiaiThich = new();

    protected override bool ShowWithoutActivation => true;

    private frmBanInDemo(string tenTaiLieu, Bitmap anh)
    {
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = $"{tenTaiLieu} (bản demo)";
        FormBorderStyle = FormBorderStyle.SizableToolWindow;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        ClientSize = new Size(RongGiay + 24, 560);

        _lblTieuDe.Dock = DockStyle.Top;
        _lblTieuDe.Height = 40;
        _lblTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        _lblTieuDe.Text = "Đã in thành công";
        _lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
        _lblGiaiThich.Dock = DockStyle.Top;
        _lblGiaiThich.Height = 26;
        _lblGiaiThich.Font = new Font("Segoe UI", 9F);
        _lblGiaiThich.Text = "Bản demo không dùng máy in. Đây là hình tờ giấy.";
        _lblGiaiThich.TextAlign = ContentAlignment.TopCenter;

        var giay = new PictureBox { Image = anh, SizeMode = PictureBoxSizeMode.AutoSize };
        var cuon = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        cuon.Controls.Add(giay);
        Controls.AddRange([cuon, _lblGiaiThich, _lblTieuDe]);
        Disposed += (_, _) => anh.Dispose();
    }

    protected override void ApDungMau(BangMau mau)
    {
        _lblTieuDe.ForeColor = mau.Chu;
        _lblGiaiThich.ForeColor = mau.ChuPhu;
    }

    /// <summary>Cửa sổ chính đang dùng. Hình phiếu đóng theo nó khi đăng xuất.</summary>
    public static Form? CuaSoChinh { get; set; }

    /// <summary>Gọi được từ luồng nền. Màn hình đang khóa thì đợi mở khóa mới hiện, để không lộ đơn hàng ra ngoài.</summary>
    public static void Hien(string tenTaiLieu, Func<Graphics, PhieuNhiet> taoPhieu)
    {
        if (CuaSoChinh is not { IsHandleCreated: true, IsDisposed: false } chinh)
            return;
        var anh = PhieuNhiet.VeAnh(RongGiay, taoPhieu);
        try
        {
            chinh.BeginInvoke(() => HienHoacDoi(chinh, tenTaiLieu, anh));
        }
        catch (InvalidOperationException)
        {
            anh.Dispose(); // Vừa đăng xuất.
        }
    }

    private static void HienHoacDoi(Form chinh, string tenTaiLieu, Bitmap anh)
    {
        if (Application.OpenForms.OfType<frmKhoaManHinh>().FirstOrDefault() is { } khoa)
        {
            khoa.FormClosed += (_, _) =>
            {
                if (khoa.DialogResult == DialogResult.OK)
                    chinh.BeginInvoke(() => HienHoacDoi(chinh, tenTaiLieu, anh));
                else
                    anh.Dispose();
            };
            return;
        }
        var form = new frmBanInDemo(tenTaiLieu, anh);
        // Xếp lệch nhau để in nhiều phiếu liền thì vẫn thấy từng cửa sổ.
        var lech = _soThuTu++ % 6 * 28;
        var vung = Screen.FromControl(chinh).WorkingArea;
        form.Location = new Point(vung.Left + 40 + lech, vung.Top + 60 + lech);
        form.Show(chinh);
        form.BringToFront();
    }
}
