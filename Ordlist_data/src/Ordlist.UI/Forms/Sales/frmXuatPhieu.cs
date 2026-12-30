using Ordlist.Business;
using Ordlist.Core.BanHang;
using Ordlist.Core.Enums;
using Ordlist.UI.Controls;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Sales;

public enum CachXuat
{
    Khong,
    In,
    Word
}

/// <summary>Hiện ngay sau khi thanh toán: tóm tắt tiền đã thu và hỏi có đưa hóa đơn cho khách không.</summary>
public sealed class frmXuatPhieu : HopThoai
{
    private const int Rong = 430;

    private readonly KhungThe _the = new()
    {
        AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Padding = new Padding(18, 14, 18, 14)
    };
    private readonly PictureBox _dauXong = new() { Size = new Size(52, 52), Margin = new Padding(0, 0, 14, 0) };
    private readonly List<Label> _nhanPhu = [];
    private readonly Label _lblTien;
    private readonly Button _btnWord = new();

    /// <summary>Đóng form bằng Esc hay dấu X cũng là không xuất.</summary>
    public CachXuat Chon { get; private set; } = CachXuat.Khong;

    public frmXuatPhieu(DonHang don) : base("Ordlist - Xuất hóa đơn", "In hóa đơn", Rong)
    {
        var dauForm = Them(new TableLayoutPanel { AutoSize = true, ColumnCount = 2 }, 14);
        dauForm.ColumnStyles.Add(new ColumnStyle());
        dauForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        _dauXong.Paint += VeDauXong;
        dauForm.Controls.Add(_dauXong, 0, 0);
        dauForm.SetRowSpan(_dauXong, 2);
        dauForm.Controls.Add(TaoNhan("Thanh toán xong", new Font("Segoe UI", 15F, FontStyle.Bold)), 1, 0);
        dauForm.Controls.Add(TaoNhan($"Đơn {don.SoThuTu}, {don.LoaiDon.TenHienThi().ToLower()}", laPhu: true), 1, 1);

        var bang = new TableLayoutPanel { AutoSize = true, ColumnCount = 2, Dock = DockStyle.Top };
        bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        var thu = don.ThanhToan?.Thu;
        _lblTien = ThemDong("Đã thu", TienTe.Tien(thu?.CanThu ?? don.TongTien), new Font("Segoe UI", 18F, FontStyle.Bold));
        if (thu is not null)
        {
            ThemDong("Hình thức", thu.HinhThuc.TenHienThi());
            if (thu.HinhThuc == HinhThucThanhToan.TienMat)
            {
                ThemDong("Khách đưa", TienTe.Tien(thu.TienKhachDua));
                ThemDong("Tiền thừa", TienTe.Tien(thu.TienThua), new Font("Segoe UI", 12F, FontStyle.Bold));
            }
        }
        _the.Controls.Add(bang);
        Them(_the, 16);

        // Hai cách xuất nằm cạnh nhau, đủ lớn để bấm bằng ngón tay.
        var hangNut = Them(new TableLayoutPanel { ColumnCount = 2, Height = 60 }, 8);
        hangNut.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        hangNut.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        DatNut(NutChinh, "In hóa đơn", BieuTuong.MayIn, CachXuat.In);
        DatNut(_btnWord, "Xuất Word", BieuTuong.TaiLieu, CachXuat.Word);
        NutChinh.Margin = new Padding(0, 0, 5, 0);
        _btnWord.Margin = new Padding(5, 0, 0, 0);
        hangNut.Controls.Add(NutChinh, 0, 0);
        hangNut.Controls.Add(_btnWord, 1, 0);

        NutHuy.AutoSize = false;
        NutHuy.Height = 48;
        NutHuy.Text = "Không xuất";
        Them(NutHuy, 10);
        var goiY = Them(TaoNhan("Xuất lại được bất cứ lúc nào ở mục Đơn hàng.", laPhu: true), 0);
        goiY.TextAlign = ContentAlignment.MiddleCenter;
        ActiveControl = NutChinh;

        Label ThemDong(string ten, string giaTri, Font? phong = null)
        {
            var nhan = TaoNhan(ten, laPhu: true);
            var so = TaoNhan(giaTri, phong);
            nhan.Anchor = AnchorStyles.Left;
            so.Anchor = AnchorStyles.Right;
            nhan.Margin = so.Margin = new Padding(0, 3, 0, 3);
            bang.Controls.Add(nhan);
            bang.Controls.Add(so);
            return so;
        }
    }

    protected override void ApDungMau(BangMau mau)
    {
        base.ApDungMau(mau);
        ToMau.NutChinh(NutChinh, mau);
        _the.ApDungMau(mau);
        foreach (var nhan in _nhanPhu)
            nhan.ForeColor = mau.ChuPhu;
        _lblTien.ForeColor = mau.ChuNhanManh;
        _dauXong.Invalidate();
    }

    private Label TaoNhan(string chu, Font? phong = null, bool laPhu = false)
    {
        var nhan = new Label { AutoSize = true, Margin = Padding.Empty, Text = chu, UseMnemonic = false };
        if (phong is not null)
            nhan.Font = phong;
        if (laPhu)
            _nhanPhu.Add(nhan);
        return nhan;
    }

    private void DatNut(Button nut, string chu, BieuTuong hinh, CachXuat cach)
    {
        nut.AutoSize = false;
        nut.Dock = DockStyle.Fill;
        nut.FlatStyle = FlatStyle.Flat;
        nut.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        nut.Text = chu;
        NutBo.DatHinh(nut, hinh);
        nut.Click += (_, _) =>
        {
            Chon = cach;
            DialogResult = DialogResult.OK;
        };
    }

    private void VeDauXong(object? nguon, PaintEventArgs e)
    {
        var (g, mau) = (e.Graphics, GiaoDien.Mau);
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        var o = new RectangleF(0.5F, 0.5F, _dauXong.Width - 1.5F, _dauXong.Height - 1.5F);
        using var nen = new SolidBrush(mau.NhanManh);
        g.FillEllipse(nen, o);
        HinhVe.Ve(g, BieuTuong.Dung, RectangleF.Inflate(o, -o.Width / 4, -o.Height / 4), mau.ChuTrenNhanManh, 2.6F);
    }
}
