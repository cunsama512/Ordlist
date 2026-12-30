using Ordlist.Business;
using Ordlist.Business.Services;
using Ordlist.Core.BanHang;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.UI.Controls;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Sales;

/// <summary>Thu tiền một lần cho cả đơn. Thành công thì trả DialogResult.OK và <see cref="KetQua"/>.</summary>
public sealed class frmThanhToan : HopThoai
{
    private static readonly decimal[] MenhGia = [10_000, 50_000, 100_000, 200_000, 500_000];

    private readonly DonHangService _service;
    private readonly DonHang _don;
    private readonly int _maNguoi;
    private readonly Func<IWin32Window, bool> _moCa;
    private readonly Label _lblTong;
    private readonly RadioButton[] _nutHinhThuc;
    private readonly TableLayoutPanel _pnlTienMat = new() { AutoSize = true, ColumnCount = 1 };
    private readonly TableLayoutPanel _pnlChuyenKhoan = new() { AutoSize = true, ColumnCount = 1, Visible = false };
    private readonly Label _lblThe = new() { AutoSize = true, Visible = false, Text = "Quẹt thẻ trên máy của ngân hàng, xong thì bấm Đã nhận đủ tiền." };
    private readonly OTien _khachDua = new() { Font = new Font("Segoe UI", 16F), Dock = DockStyle.Top };
    private readonly Label _lblThua = new() { AutoSize = true, Font = new Font("Segoe UI", 13F, FontStyle.Bold), Margin = new Padding(0, 8, 0, 0) };
    private readonly PictureBox _anhQr = new() { Size = new Size(300, 300), SizeMode = PictureBoxSizeMode.Zoom, Anchor = AnchorStyles.None };
    private readonly Label _lblQr = new() { AutoSize = true, MaximumSize = new Size(420, 0), Text = "Đang tải ảnh QR..." };
    private readonly Label _lblLamTron;
    private bool _dangXuLy;

    public DonHang? KetQua { get; private set; }

    /// <summary>Đơn vừa được lưu ở máy khác, màn hình lên đơn cần tải lại.</summary>
    public bool DonDaDoi { get; private set; }

    /// <param name="moCa">Hỏi tiền đầu ca và mở ca, trả true khi ca đã mở. Chỉ cần khi ca vừa bị chốt ở máy khác.</param>
    public frmThanhToan(DonHangService service, DonHang don, int maNguoi, Func<IWin32Window, bool> moCa) : base("Ordlist - Thanh toán", "Đã nhận đủ tiền", 430)
    {
        _service = service;
        _don = don;
        _maNguoi = maNguoi;
        _moCa = moCa;

        ThemNhan("Khách cần trả", 0);
        _lblTong = ThemNhan(TienTe.Tien(don.TongTien), 0);
        _lblTong.Font = new Font("Segoe UI", 24F, FontStyle.Bold);

        _lblLamTron = ThemNhan(" ", 10);
        var pnlHinhThuc = Them(new TableLayoutPanel { ColumnCount = 3, Height = 50 }, 12);
        _nutHinhThuc = Enum.GetValues<HinhThucThanhToan>().Select(TaoNutHinhThuc).ToArray();
        foreach (var nut in _nutHinhThuc)
        {
            pnlHinhThuc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            pnlHinhThuc.Controls.Add(nut);
        }

        _pnlTienMat.Controls.Add(new Label { AutoSize = true, Text = "Tiền khách đưa", Margin = new Padding(0, 0, 0, 3) });
        _pnlTienMat.Controls.Add(_khachDua);
        _pnlTienMat.Controls.Add(TaoGoiYTien());
        _pnlTienMat.Controls.Add(_lblThua);
        // Màn hình thấp thì ảnh QR nhỏ lại, để hai nút ở dưới không bị đẩy ra ngoài màn hình.
        var caoManHinh = (Screen.PrimaryScreen?.WorkingArea.Height ?? 1080) * 96 / DeviceDpi;
        _anhQr.Size = new Size(Math.Clamp(caoManHinh - 330, 150, 300), Math.Clamp(caoManHinh - 330, 150, 300));
        _pnlChuyenKhoan.Controls.Add(_anhQr);
        _pnlChuyenKhoan.Controls.Add(_lblQr);
        Them(_pnlTienMat, 0);
        Them(_pnlChuyenKhoan, 0);
        Them(_lblThe, 0);

        _khachDua.TextChanged += (_, _) => CapNhat();
        NutChinh.Click += async (_, _) => await ThanhToanAsync();
        _nutHinhThuc[0].Checked = true;
        ActiveControl = _khachDua;
        CapNhat();
    }

    private decimal CanThu => TinhTienService.TinhCanThu(_don.TongTien, HinhThuc);
    private HinhThucThanhToan HinhThuc => (HinhThucThanhToan)Array.FindIndex(_nutHinhThuc, n => n.Checked);

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        try
        {
            var duLieu = await Task.Run(_service.LayAnhQr);
            if (IsDisposed)
                return;
            _anhQr.Image = AnhTuDuLieu.Doc(duLieu);
            _lblQr.Text = _anhQr.Image is null
                ? "Quán chưa có ảnh QR. Chủ quán tải ảnh lên trong mục Cài đặt."
                : "Kiểm tra tiền đã vào tài khoản rồi mới bấm Đã nhận đủ tiền.";
        }
        catch (LoiCsdlException ex)
        {
            if (!IsDisposed)
                _lblQr.Text = ex.Message;
        }
        _anhQr.Visible = _anhQr.Image is not null;
    }

    protected override void ApDungMau(BangMau mau)
    {
        base.ApDungMau(mau);
        _lblTong.ForeColor = mau.ChuNhanManh;
        _lblLamTron.ForeColor = mau.ChuPhu;
        CapNhat();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        // Đang ghi vào CSDL thì chưa đóng, để thu ngân biết chắc đơn đã thu tiền hay chưa.
        e.Cancel = _dangXuLy && e.CloseReason == CloseReason.UserClosing;
        base.OnFormClosing(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _anhQr.Image?.Dispose();
        base.Dispose(disposing);
    }

    private RadioButton TaoNutHinhThuc(HinhThucThanhToan hinhThuc)
    {
        var nut = new RadioButton
        {
            Appearance = Appearance.Button, Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold), Margin = new Padding(0, 0, 8, 0),
            Text = hinhThuc.TenHienThi(), TextAlign = ContentAlignment.MiddleCenter
        };
        nut.CheckedChanged += (_, _) => CapNhat();
        return nut;
    }

    private FlowLayoutPanel TaoGoiYTien()
    {
        var pnl = new FlowLayoutPanel { AutoSize = true, MaximumSize = new Size(430, 0), Margin = new Padding(0, 6, 0, 0) };
        var canThu = TinhTienService.TinhCanThu(_don.TongTien, HinhThucThanhToan.TienMat);
        var goiY = MenhGia.Select(m => Math.Ceiling(canThu / m) * m).Prepend(canThu).Distinct().Order();
        foreach (var soTien in goiY)
        {
            var nut = new Button { Size = new Size(100, 48), FlatStyle = FlatStyle.Flat, Text = TienTe.So(soTien), Margin = new Padding(0, 0, 7, 8) };
            nut.Click += (_, _) => _khachDua.GiaTri = soTien;
            pnl.Controls.Add(nut);
        }
        return pnl;
    }

    private void CapNhat()
    {
        var mau = GiaoDien.Mau;
        foreach (var nut in _nutHinhThuc)
            ToMau.NutChon(nut, mau);
        _pnlTienMat.Visible = HinhThuc == HinhThucThanhToan.TienMat;
        _pnlChuyenKhoan.Visible = HinhThuc == HinhThucThanhToan.ChuyenKhoan;
        _lblThe.Visible = HinhThuc == HinhThucThanhToan.The;

        var lamTron = CanThu - _don.TongTien;
        _lblTong.Text = TienTe.Tien(CanThu);
        _lblLamTron.Text = lamTron == 0 ? "Không làm tròn"
            : $"Tổng đơn {TienTe.Tien(_don.TongTien)}, làm tròn {(lamTron > 0 ? "+" : "-")}{TienTe.Tien(Math.Abs(lamTron))} vì trả tiền mặt";
        var thua = (_khachDua.GiaTri ?? 0) - CanThu;
        _lblThua.Text = _khachDua.TextLength == 0 ? "Tiền thừa: 0 đ" : thua >= 0 ? $"Tiền thừa: {TienTe.Tien(thua)}" : $"Còn thiếu: {TienTe.Tien(-thua)}";
        _lblThua.ForeColor = thua < 0 && _khachDua.TextLength > 0 ? mau.Loi : mau.Chu;
        NutChinh.Enabled = !_dangXuLy && (HinhThuc != HinhThucThanhToan.TienMat || (_khachDua.TextLength > 0 && thua >= 0));
    }

    private async Task ThanhToanAsync()
    {
        if (_dangXuLy)
            return;
        var (hinhThuc, tienDua) = (HinhThuc, _khachDua.GiaTri ?? 0);
        DatXuLy(true);
        try
        {
            KetQua = await Task.Run(() => _service.ThanhToan(_don, hinhThuc, tienDua, _maNguoi));
            _dangXuLy = false;
            DialogResult = DialogResult.OK;
        }
        catch (ChuaMoCaException)
        {
            // Chưa ghi gì. Mở ca xong thì thu tiếp với đúng hình thức và số tiền đang nhập.
            DatXuLy(false);
            if (_moCa(this))
                await ThanhToanAsync();
        }
        catch (MonHetException ex)
        {
            // Món vừa hết trong lúc đang tính tiền. Không bán tiếp thì quay về đơn để sửa.
            DatXuLy(false);
            if (VanBanMonHet(this, _don, ex, "thanh toán"))
                await ThanhToanAsync();
            else
                DialogResult = DialogResult.Abort;
        }
        catch (LoiCsdlException ex)
        {
            // Mất kết nối: giữ nguyên số đã nhập để thử lại. KhoaLuu bảo đảm không ghi thành hai đơn.
            DatXuLy(false);
            if (frmThuLai.Hoi(this, ex.Message))
                await ThanhToanAsync();
        }
        catch (DonDaDoiException)
        {
            DatXuLy(false);
            DonDaDoi = true;
            DialogResult = DialogResult.Abort;
        }
        catch (Exception ex) when (LaLoiDaBiet(ex))
        {
            DatXuLy(false);
            BaoLoi(ex.Message);
            DialogResult = DialogResult.Abort; // Đơn cần xem lại, quay về màn hình lên đơn.
        }
    }

    private void DatXuLy(bool dangXuLy)
    {
        _dangXuLy = dangXuLy;
        NoiDung.Enabled = NutHuy.Enabled = !dangXuLy;
        NutChinh.Text = dangXuLy ? "Đang lưu..." : "Đã nhận đủ tiền";
        CapNhat();
    }
}
