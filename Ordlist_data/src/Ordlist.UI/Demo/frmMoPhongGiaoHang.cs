using System.Drawing.Drawing2D;
using Ordlist.Business;
using Ordlist.Business.Services;
using Ordlist.Core.BanHang;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.UI.Forms.Sales;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Demo;

/// <summary>
/// Chỉ có trong bản demo: đóng vai người giao hàng để trình bày trọn đường đi của một đơn. Chỉ quãng đường là giả;
/// mỗi bước đổi trạng thái và thu tiền đều gọi đúng nghiệp vụ như nút trên trang Đơn hàng.
/// </summary>
public sealed class frmMoPhongGiaoHang : FormCoSo
{
    private const int NhipMs = 40;
    private const float GiayToiKhach = 6, GiayQuayVe = 3;

    private enum Chang { ToiKhach, GapKhach, QuayVe, VeToiQuan }

    private sealed class HanhTrinh
    {
        public Chang Chang;
        /// <summary>0 là ở quán, 1 là ở nhà khách.</summary>
        public float ViTri;
    }

    private sealed record MucDon(DonTomTat Don)
    {
        public override string ToString() => $"Đơn {Don.SoThuTu}  {(Don.DangGiao ? "đang giao" : "chờ giao")}  {Don.TenKhach}";
    }

    private readonly DonHangService _service;
    private readonly ThaoTacGiaoHang _giaoHang;
    private readonly NguoiDung _nguoi;
    private readonly Dictionary<int, HanhTrinh> _hanhTrinh = [];
    private readonly ListBox _danhSach = new() { Dock = DockStyle.Fill, IntegralHeight = false, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10F), DrawMode = DrawMode.OwnerDrawFixed };
    private readonly Label _lblDon = new() { AutoSize = false, Dock = DockStyle.Fill, UseMnemonic = false, Font = new Font("Segoe UI", 10.5F) };
    private readonly Label _lblBuoc = new() { AutoSize = false, Dock = DockStyle.Fill, UseMnemonic = false, Font = new Font("Segoe UI", 12F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft };
    private readonly DuongDi _duong = new() { Dock = DockStyle.Fill };
    private readonly Button _btnTiep = new();
    private readonly Button _btnKhongNhan = new();
    private readonly System.Windows.Forms.Timer _dongHo = new() { Interval = NhipMs };
    private int? _canChon;
    private bool _dangXuLy;

    /// <param name="maDangChon">Đơn đang chọn ở trang Đơn hàng, được chọn sẵn nếu đang chờ giao hoặc đang giao.</param>
    public frmMoPhongGiaoHang(DonHangService service, ThaoTacGiaoHang giaoHang, NguoiDung nguoi, int? maDangChon)
    {
        (_service, _giaoHang, _nguoi, _canChon) = (service, giaoHang, nguoi, maDangChon);
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Ordlist - Mô phỏng người giao hàng (bản demo)";
        ClientSize = new Size(820, 440);
        MinimumSize = new Size(720, 420);
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = MinimizeBox = ShowInTaskbar = false;

        var khung = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(16) };
        khung.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 280));
        khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        khung.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        khung.Controls.Add(_danhSach, 0, 0);
        _danhSach.Margin = new Padding(0, 0, 16, 0);

        var phai = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Margin = Padding.Empty };
        foreach (var kieu in new[] { new RowStyle(SizeType.Absolute, 118), new RowStyle(SizeType.Percent, 100), new RowStyle(SizeType.Absolute, 40), new RowStyle(SizeType.Absolute, 60), new RowStyle(SizeType.Absolute, 24) })
            phai.RowStyles.Add(kieu);
        var nut = new FlowLayoutPanel { Dock = DockStyle.Fill, Margin = Padding.Empty, WrapContents = false };
        foreach (var (o, rong) in new[] { (_btnTiep, 250), (_btnKhongNhan, 190) })
        {
            o.Size = new Size(rong, 48);
            o.Margin = new Padding(0, 4, 8, 4);
            o.FlatStyle = FlatStyle.Flat;
            o.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            nut.Controls.Add(o);
        }
        _btnKhongNhan.Text = "Khách không nhận";
        phai.Controls.Add(_lblDon, 0, 0);
        phai.Controls.Add(_duong, 0, 1);
        phai.Controls.Add(_lblBuoc, 0, 2);
        phai.Controls.Add(nut, 0, 3);
        phai.Controls.Add(new Label { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F), Text = "Quãng đường chỉ là mô phỏng. Trạng thái và tiền của đơn được ghi thật." }, 0, 4);
        khung.Controls.Add(phai, 1, 0);
        Controls.Add(khung);
        ResumeLayout(false);
        PerformLayout();

        _danhSach.DrawItem += VeDong;
        _danhSach.SelectedIndexChanged += (_, _) => Hien();
        _btnTiep.Click += async (_, _) => await TiepAsync();
        _btnKhongNhan.Click += async (_, _) => await LamAsync(_giaoHang.KhongDuocAsync);
        _dongHo.Tick += (_, _) => Chay();
        Hien();
    }

    private DonTomTat? DangChon => (_danhSach.SelectedItem as MucDon)?.Don;

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        _danhSach.ItemHeight = LogicalToDeviceUnits(40);
        await TaiAsync();
        _dongHo.Start();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _dongHo.Dispose();
        base.Dispose(disposing);
    }

    protected override void ApDungMau(BangMau mau)
    {
        ToMau.NutChinhCoKhoa(_btnTiep);
        ToMau.NutPhu(_btnKhongNhan, mau);
        (_danhSach.BackColor, _danhSach.ForeColor) = (mau.NenThe, mau.Chu);
        _lblBuoc.ForeColor = mau.ChuNhanManh;
        _duong.Invalidate();
    }

    private void VeDong(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0)
            return;
        var (mau, chon) = (GiaoDien.Mau, e.State.HasFlag(DrawItemState.Selected));
        using (var nen = new SolidBrush(chon ? mau.NenNhat : mau.NenThe))
            e.Graphics.FillRectangle(nen, e.Bounds);
        var o = Rectangle.Inflate(e.Bounds, -LogicalToDeviceUnits(8), 0);
        TextRenderer.DrawText(e.Graphics, _danhSach.Items[e.Index].ToString(), _danhSach.Font, o, mau.Chu,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }

    private async Task TaiAsync()
    {
        List<DonTomTat> don;
        try
        {
            don = await Task.Run(() => new[] { TrangThaiGiao.DangGiao, TrangThaiGiao.ChoGiao }
                .SelectMany(g => _service.Tim(new BoLocDon(DateTime.Today.AddDays(-7), DateTime.Today, Giao: g), _nguoi.MaNguoiDung))
                // Đơn bếp chưa nhận thì chưa có gì để giao.
                .Where(d => d.TrangThai == TrangThaiDon.DaThanhToan || d.DangGiao || d.PhieuBep != TrangThaiInBep.ChuaGui).ToList());
        }
        catch (Exception ex) when (HopThoai.LaLoiDaBiet(ex))
        {
            if (!IsDisposed)
                HopThoai.BaoLoi(this, ex.Message);
            return;
        }
        if (IsDisposed)
            return;
        var chon = _canChon ?? DangChon?.MaDonHang;
        _canChon = null;
        foreach (var d in don)
        {
            if (!d.DangGiao)
                _hanhTrinh.Remove(d.MaDonHang);
            else
                _hanhTrinh.TryAdd(d.MaDonHang, new HanhTrinh());
        }
        _danhSach.BeginUpdate();
        _danhSach.Items.Clear();
        _danhSach.Items.AddRange(don.Select(d => (object)new MucDon(d)).ToArray());
        _danhSach.EndUpdate();
        if (don.Count > 0)
            _danhSach.SelectedIndex = Math.Max(0, don.FindIndex(d => d.MaDonHang == chon));
        Hien();
    }

    private void Chay()
    {
        foreach (var h in _hanhTrinh.Values)
        {
            if (h.Chang == Chang.ToiKhach && (h.ViTri += NhipMs / 1000F / GiayToiKhach) >= 1)
                (h.ViTri, h.Chang) = (1, Chang.GapKhach);
            else if (h.Chang == Chang.QuayVe && (h.ViTri -= NhipMs / 1000F / GiayQuayVe) <= 0)
                (h.ViTri, h.Chang) = (0, Chang.VeToiQuan);
        }
        Hien();
    }

    private void Hien()
    {
        var don = DangChon;
        var h = don is null ? null : _hanhTrinh.GetValueOrDefault(don.MaDonHang);
        var daThu = don?.TrangThai == TrangThaiDon.DaThanhToan;
        _duong.Dat(h?.ViTri ?? 0, coXe: don is not null);
        DatChu(_lblDon, don is null
            ? "Chưa có đơn giao hàng nào. Hãy lên một đơn giao hàng và bấm Lưu đơn, rồi mở lại cửa sổ này."
            : $"Đơn {don.SoThuTu}, {don.TenKhach}\n{don.SoDienThoai}\n{don.BanHoacDiaChi}\n"
              + (daThu ? "Khách đã trả tiền trước, không thu thêm" : $"Cần thu của khách: {TienTe.Tien(don.TongTien)}"));
        var (buoc, nut) = h?.Chang switch
        {
            null when don is null => ("", "Nhận hàng, đi giao"),
            null => ("Hàng đang ở quán", "Nhận hàng, đi giao"),
            Chang.ToiKhach => ("Đang trên đường tới khách...", "Khách nhận hàng"),
            Chang.GapKhach => ("Đã tới nơi", "Khách nhận hàng"),
            Chang.QuayVe => ("Khách đã nhận, đang mang tiền về quán...", "Đưa tiền cho Thu ngân"),
            _ => ("Đã về quán, chờ Thu ngân nhận tiền", "Đưa tiền cho Thu ngân")
        };
        DatChu(_lblBuoc, buoc);
        DatChu(_btnTiep, nut);
        _btnTiep.Enabled = !_dangXuLy && don is not null && h?.Chang is null or Chang.GapKhach or Chang.VeToiQuan;
        _btnKhongNhan.Enabled = !_dangXuLy && h?.Chang == Chang.GapKhach;
    }

    // Đồng hồ gọi liên tục, chỉ đặt khi khác để chữ không nhấp nháy.
    private static void DatChu(Control o, string chu)
    {
        if (o.Text != chu)
            o.Text = chu;
    }

    private async Task TiepAsync()
    {
        if (DangChon is not { } don)
            return;
        // Khách trả tiền lúc nhận: người giao còn phải mang tiền về, lúc đó Thu ngân mới thu và đơn mới xong.
        if (don.TrangThai == TrangThaiDon.Nhap && _hanhTrinh.GetValueOrDefault(don.MaDonHang) is { Chang: Chang.GapKhach } h)
        {
            h.Chang = Chang.QuayVe;
            Hien();
            return;
        }
        await LamAsync(_giaoHang.BuocTiepAsync);
    }

    private async Task LamAsync(Func<Control, DonHang, Task<bool>> buoc)
    {
        if (_dangXuLy || DangChon is not { } tomTat)
            return;
        _dangXuLy = true;
        Hien();
        try
        {
            var don = await Task.Run(() => _service.Xem(tomTat.MaDonHang, _nguoi.MaNguoiDung));
            if (!IsDisposed)
                await buoc(this, don);
        }
        catch (Exception ex) when (HopThoai.LaLoiDaBiet(ex))
        {
            if (!IsDisposed)
                HopThoai.BaoLoi(this, ex.Message);
        }
        _dangXuLy = false;
        if (!IsDisposed)
            await TaiAsync();
    }

    /// <summary>Đoạn đường từ quán tới nhà khách, chấm tròn là người giao.</summary>
    private sealed class DuongDi : Control
    {
        private float _viTri;
        private bool _coXe;

        public DuongDi() => SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                                     | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);

        public void Dat(float viTri, bool coXe)
        {
            if (viTri == _viTri && coXe == _coXe)
                return;
            (_viTri, _coXe) = (viTri, coXe);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var (g, mau) = (e.Graphics, GiaoDien.Mau);
            g.Clear(mau.Nen);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int Px(int so) => LogicalToDeviceUnits(so);
            float trai = Px(30), phai = Width - Px(40), y = Height / 2F, xe = trai + (phai - trai) * _viTri;
            using (var nen = new Pen(mau.VienO, Px(6)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                g.DrawLine(nen, trai, y, phai, y);
            using var co = new SolidBrush(mau.NhanManh);
            if (_viTri > 0)
                using (var daDi = new Pen(mau.NhanManh, Px(6)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                    g.DrawLine(daDi, trai, y, xe, y);
            foreach (var (x, ten) in new[] { (trai, "Quán"), (phai, "Khách") })
            {
                g.FillEllipse(co, x - Px(8), y - Px(8), Px(16), Px(16));
                TextRenderer.DrawText(g, ten, Font, new Rectangle((int)x - Px(40), (int)y + Px(18), Px(80), Px(22)), mau.Chu, TextFormatFlags.HorizontalCenter);
            }
            if (!_coXe)
                return;
            var r = Px(15);
            using var trong = new SolidBrush(mau.NenThe);
            using var vien = new Pen(mau.NhanManh, Px(4));
            g.FillEllipse(trong, xe - r, y - r, 2 * r, 2 * r);
            g.DrawEllipse(vien, xe - r, y - r, 2 * r, 2 * r);
        }
    }
}
