using System.Drawing.Drawing2D;
using Ordlist.Business;
using Ordlist.Business.Services;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Controls;

/// <summary>Một dòng trong đơn đang lập: nút bớt, ô số lượng, nút thêm, tên và trạng thái món, thành tiền, nút xóa.</summary>
public sealed class DongDonControl : UserControl
{
    private readonly TextBox _txtSo = new();
    private readonly Label _lblTien;
    private readonly Func<decimal> _thanhTien;
    private int _soLuong;

    public event Action? Bot;
    public event Action? Them;
    public event Action? Xoa;
    public event Action? Sua;

    /// <summary>Người dùng vừa gõ một số lượng hợp lệ. Số tiền của dòng được đọc lại ngay sau sự kiện này.</summary>
    public event Action<int>? DoiSo;

    public DongDonControl(string ten, string? moTa, string goiY, int soLuong, Func<decimal> thanhTien)
    {
        (_soLuong, _thanhTien) = (soLuong, thanhTien);
        var mau = GiaoDien.Mau;
        BackColor = mau.NenThe;
        Dock = DockStyle.Top;
        Padding = new Padding(0, 5, 0, 5);

        var bang = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 6, RowCount = 1 };
        foreach (var rong in new[] { 44, 36, 44 })
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, LogicalToDeviceUnits(rong)));
        bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        foreach (var rong in new[] { 72, 38 })
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, LogicalToDeviceUnits(rong)));

        var chu = new FlowLayoutPanel
        {
            AutoSize = true, Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false,
            Margin = new Padding(4, 0, 0, 0), Cursor = Cursors.Hand
        };
        var lblTen = new Label
        {
            AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = mau.Chu,
            Text = ten, UseMnemonic = false, Margin = Padding.Empty
        };
        var lblMoTa = new LinkLabel
        {
            AutoSize = true, Font = new Font("Segoe UI", 9F), UseMnemonic = false, Margin = Padding.Empty,
            LinkColor = moTa is null ? mau.ChuPhu : mau.ChuNhanManh, ActiveLinkColor = mau.ChuNhanManh,
            LinkBehavior = LinkBehavior.HoverUnderline, Text = moTa is null ? goiY : "/ " + moTa
        };
        chu.Controls.AddRange([lblTen, lblMoTa]);
        foreach (Control c in new Control[] { chu, lblTen, lblMoTa })
            c.Click += (_, _) => Sua?.Invoke();

        DatOSo(ten);
        _lblTien = new Label
        {
            Dock = DockStyle.Top, Height = LogicalToDeviceUnits(44), Margin = Padding.Empty, TextAlign = ContentAlignment.MiddleRight,
            Font = new Font("Segoe UI", 10F), ForeColor = mau.Chu, Text = TienTe.So(thanhTien())
        };
        bang.Controls.Add(new NutTron("−", "Bớt " + ten, true, () => Bot?.Invoke()), 0, 0);
        bang.Controls.Add(_txtSo, 1, 0);
        bang.Controls.Add(new NutTron("+", "Thêm " + ten, true, () => Them?.Invoke()), 2, 0);
        bang.Controls.Add(chu, 3, 0);
        bang.Controls.Add(_lblTien, 4, 0);
        bang.Controls.Add(new NutTron("×", "Xóa " + ten, false, () => Xoa?.Invoke()), 5, 0);
        Controls.Add(bang);

        SizeChanged += (_, _) => GioiHanChu();
        GioiHanChu();
        Height = Math.Max(bang.PreferredSize.Height, LogicalToDeviceUnits(44)) + Padding.Vertical + 1;
        bang.SizeChanged += (_, _) => Height = bang.Height + Padding.Vertical + 1;

        void GioiHanChu()
        {
            var toiDa = new Size(Math.Max(LogicalToDeviceUnits(90), Width - LogicalToDeviceUnits(44 + 36 + 44 + 72 + 38 + 8)), 0);
            lblTen.MaximumSize = lblMoTa.MaximumSize = toiDa;
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var but = new Pen(GiaoDien.Mau.Vien);
        e.Graphics.DrawLine(but, 0, Height - 1, Width, Height - 1);
    }

    /// <summary>Bấm vào số là gõ được ngay. Để trống hoặc gõ 0 thì trở lại số cũ khi rời ô; muốn bỏ món thì dùng nút xóa.</summary>
    private void DatOSo(string ten)
    {
        var mau = GiaoDien.Mau;
        _txtSo.AccessibleName = "Số lượng " + ten;
        _txtSo.BackColor = mau.NenThe;
        _txtSo.ForeColor = mau.Chu;
        _txtSo.BorderStyle = BorderStyle.None;
        _txtSo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _txtSo.MaxLength = DonHangService.SoLuongToiDa.ToString().Length;
        _txtSo.TextAlign = HorizontalAlignment.Center;
        _txtSo.Text = _soLuong.ToString();
        _txtSo.Dock = DockStyle.Top;
        _txtSo.Margin = new Padding(0, (LogicalToDeviceUnits(44) - _txtSo.PreferredHeight) / 2, 0, 0);
        _txtSo.KeyPress += (_, e) => e.Handled = !char.IsControl(e.KeyChar) && !char.IsAsciiDigit(e.KeyChar);
        _txtSo.Enter += (_, _) =>
        {
            _txtSo.BackColor = GiaoDien.Mau.NenNhat;
            BeginInvoke(_txtSo.SelectAll); // Chờ cú bấm chuột đặt xong con trỏ.
        };
        _txtSo.Leave += (_, _) =>
        {
            _txtSo.BackColor = GiaoDien.Mau.NenThe;
            _txtSo.Text = _soLuong.ToString();
        };
        _txtSo.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Enter)
                return;
            e.SuppressKeyPress = true;
            _txtSo.Text = _soLuong.ToString();
            _txtSo.SelectAll();
        };
        _txtSo.TextChanged += (_, _) =>
        {
            if (!int.TryParse(_txtSo.Text, out var so) || so < 1 || so == _soLuong)
                return;
            _soLuong = so;
            DoiSo?.Invoke(so);
            _lblTien.Text = TienTe.So(_thanhTien());
        };
    }

    /// <summary>Nút tròn nhạt cho bớt, thêm; nút trơn cho xóa. Ô bấm đủ 44 px cho ngón tay.</summary>
    private sealed class NutTron : Button
    {
        private readonly bool _coNen;
        private bool _dangTro;

        public NutTron(string chu, string tenDoc, bool coNen, Action thaoTac)
        {
            _coNen = coNen;
            Text = chu;
            AccessibleName = tenDoc;
            TabStop = false;
            Size = LogicalToDeviceUnits(new Size(coNen ? 44 : 38, 44));
            Margin = Padding.Empty;
            FlatStyle = FlatStyle.Flat;
            Click += (_, _) => thaoTac();
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _dangTro = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _dangTro = false; Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var (g, mau) = (e.Graphics, GiaoDien.Mau);
            g.Clear(mau.NenThe);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var le = LogicalToDeviceUnits(3);
            if (_coNen || _dangTro)
            {
                using var nen = new SolidBrush(_dangTro ? NutBo.Pha(mau.NenNhat, mau.ChuNhanManh, 0.18F) : mau.NenNhat);
                var duongKinh = Math.Min(Width, Height) - 2 * le - 1;
                g.FillEllipse(nen, (Width - duongKinh) / 2F, (Height - duongKinh) / 2F, duongKinh, duongKinh);
            }
            float x = Width / 2F, y = Height / 2F, d = LogicalToDeviceUnits(6);
            using var but = new Pen(_coNen ? mau.ChuNhanManh : mau.ChuPhu, LogicalToDeviceUnits(2)) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            if (Text == "×")
            {
                d *= 0.8F;
                g.DrawLine(but, x - d, y - d, x + d, y + d);
                g.DrawLine(but, x - d, y + d, x + d, y - d);
                return;
            }
            g.DrawLine(but, x - d, y, x + d, y);
            if (Text == "+")
                g.DrawLine(but, x, y - d, x, y + d);
        }
    }
}
