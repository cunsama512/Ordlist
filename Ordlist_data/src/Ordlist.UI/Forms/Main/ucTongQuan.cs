using Ordlist.Business.Reports;
using Ordlist.Business.Services;
using Ordlist.Core.Entities;
using Ordlist.Core.Exceptions;
using Ordlist.UI.Controls;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Main;

/// <summary>Trang chủ của Chủ quán. Hàng ô số luôn là hôm nay, các biểu đồ theo khoảng ngày đang chọn.</summary>
public class ucTongQuan : TrangCoSo
{
    private static readonly (string Ten, int SoNgay)[] KhoangNgay = [("Hôm nay", 1), ("7 ngày qua", 7), ("30 ngày qua", 30)];

    private const int SoNhomMon = 6;

    private readonly BaoCaoService _service;
    private readonly NguoiDung _nguoiDung;
    private readonly System.Windows.Forms.Timer _tuTaiLai = new() { Interval = 60_000 };
    private SoLieuTongQuan? _soLieu;
    private int _lanTai;

    private readonly Panel _pnlDau = new();
    private readonly Label _lblTieuDe = new();
    private readonly Label _lblThongBao = new();
    private readonly ComboBox _cboKhoang = new();
    private readonly Button _btnTaiLai = new();
    private readonly TableLayoutPanel _luoi = new();
    private readonly TheSoLieu _theDoanhThu = new("Doanh thu hôm nay (gồm VAT)", BieuTuong.Tien);
    private readonly TheSoLieu _theSoDon = new("Số đơn hôm nay", BieuTuong.LenDon);
    private readonly TheSoLieu _theTrungBinh = new("Trung bình mỗi đơn", BieuTuong.TrungBinh);
    private readonly TheSoLieu _theDonHuy = new("Đơn hủy hôm nay", BieuTuong.Huy);
    private readonly BieuDoCot _bdDoanhThu = new("đơn");
    private readonly BieuDoThanh _bdLoaiDon = new("đơn", 3);
    private readonly BieuDoThanh _bdMon = new("phần", BaoCaoService.SoMonTrangChu, theoSoLuong: true);
    private readonly BieuDoThanh _bdNhomMon = new("phần", SoNhomMon);
    private readonly Button[] _nutKieu = [new() { Text = "Theo giờ" }, new() { Text = "Theo ngày" }, new() { Text = "Theo thứ" }];
    private readonly List<Label> _tieuDeThe = [];
    private int _kieu;

    public ucTongQuan(BaoCaoService service, NguoiDung nguoiDung)
    {
        _service = service;
        _nguoiDung = nguoiDung;

        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1100, 600);
        Padding = new Padding(14, 12, 14, 8);

        TaoDau();
        TaoLuoi();
        // Màn hình thấp thì cuộn, thay vì ép biểu đồ nhỏ tới mức không đọc được.
        var cuon = new Panel { AutoScroll = true, Dock = DockStyle.Fill };
        cuon.Controls.Add(_luoi);
        cuon.Resize += (_, _) =>
        {
            // Ô số hẹp thì dòng phụ xuống hàng nên cần cao hơn.
            var hep = cuon.ClientSize.Width < LogicalToDeviceUnits(1060);
            _luoi.RowStyles[0].Height = LogicalToDeviceUnits(hep ? 146 : 132);
            _luoi.Height = Math.Max(LogicalToDeviceUnits(hep ? 566 : 552), cuon.ClientSize.Height);
        };
        Controls.AddRange([cuon, _pnlDau]);
        ResumeLayout(false);
        PerformLayout();

        _tuTaiLai.Tick += async (_, _) => await TaiLaiAsync();
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        _tuTaiLai.Start();
        await TaiLaiAsync();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _tuTaiLai.Dispose();
        base.Dispose(disposing);
    }

    protected override void ApDungMau(BangMau mau)
    {
        ToMau.ONhap(_cboKhoang, mau);
        ToMau.NutPhu(_btnTaiLai, mau);
        foreach (var the in _luoi.Controls.OfType<KhungThe>())
            the.ApDungMau(mau);
        foreach (var nhan in _tieuDeThe)
            nhan.ForeColor = mau.Chu;
        ToMauNutKieu();
        _lblThongBao.ForeColor = mau.ChuPhu;
    }

    private void TaoDau()
    {
        _pnlDau.Dock = DockStyle.Top;
        _pnlDau.Height = 44;
        _lblTieuDe.Dock = DockStyle.Left;
        _lblTieuDe.Width = 170;
        _lblTieuDe.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _lblTieuDe.Text = "Tổng quan";
        _lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;

        _lblThongBao.Dock = DockStyle.Fill;
        _lblThongBao.AutoEllipsis = true;
        _lblThongBao.Font = new Font("Segoe UI", 9.5F);
        _lblThongBao.TextAlign = ContentAlignment.MiddleRight;

        var phai = new FlowLayoutPanel { Dock = DockStyle.Right, Width = 280, WrapContents = false, Padding = new Padding(8, 4, 0, 0) };
        _cboKhoang.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboKhoang.Font = new Font("Segoe UI", 10F);
        _cboKhoang.Margin = new Padding(0, 4, 10, 0);
        _cboKhoang.Width = 145;
        _cboKhoang.Items.AddRange(KhoangNgay.Select(k => (object)k.Ten).ToArray());
        _cboKhoang.SelectedIndex = 1;
        _cboKhoang.SelectedIndexChanged += async (_, _) => await TaiLaiAsync();
        _btnTaiLai.FlatStyle = FlatStyle.Flat;
        _btnTaiLai.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _btnTaiLai.Margin = new Padding(0, 2, 0, 0);
        _btnTaiLai.Size = new Size(100, 34);
        _btnTaiLai.Text = "Tải lại";
        NutBo.DatHinh(_btnTaiLai, BieuTuong.TaiLai);
        _btnTaiLai.Click += async (_, _) => await TaiLaiAsync();
        phai.Controls.AddRange([_cboKhoang, _btnTaiLai]);
        _pnlDau.Controls.AddRange([_lblThongBao, phai, _lblTieuDe]);
    }

    private void TaoLuoi()
    {
        _luoi.Dock = DockStyle.Top;
        _luoi.ColumnCount = 4;
        _luoi.RowCount = 3;
        for (var i = 0; i < 4; i++)
            _luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        _luoi.RowStyles.Add(new RowStyle(SizeType.Absolute, 132));
        _luoi.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
        _luoi.RowStyles.Add(new RowStyle(SizeType.Percent, 55));

        var the = new[] { _theDoanhThu, _theSoDon, _theTrungBinh, _theDonHuy };
        for (var i = 0; i < the.Length; i++)
            _luoi.Controls.Add(the[i], i, 0);

        var chonKieu = new FlowLayoutPanel { Dock = DockStyle.Right, Width = 270, WrapContents = false };
        for (var i = 0; i < _nutKieu.Length; i++)
        {
            var (nut, kieu) = (_nutKieu[i], i);
            nut.FlatStyle = FlatStyle.Flat;
            nut.Font = new Font("Segoe UI", 9F);
            nut.Margin = new Padding(2, 0, 2, 0);
            nut.Size = new Size(86, 30);
            nut.Click += (_, _) =>
            {
                _kieu = kieu;
                ToMauNutKieu();
                HienDoanhThu();
            };
            chonKieu.Controls.Add(nut);
        }
        ThemThe("Doanh thu (gồm VAT)", _bdDoanhThu, 0, 1, 3, chonKieu);
        ThemThe("Loại đơn", _bdLoaiDon, 3, 1, 1);
        ThemThe("Món bán chạy (theo số phần)", _bdMon, 0, 2, 2);
        ThemThe("Nhóm món (tiền món, chưa giảm giá và VAT)", _bdNhomMon, 2, 2, 2);
    }

    private void ThemThe(string ten, BieuDo bieuDo, int cot, int hang, int soCot, Control? benPhai = null)
    {
        var tieuDe = new Label
        {
            AutoEllipsis = true, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
            Text = ten, TextAlign = ContentAlignment.MiddleLeft
        };
        _tieuDeThe.Add(tieuDe);
        var dau = new Panel { Dock = DockStyle.Top, Height = 34 };
        dau.Controls.Add(tieuDe);
        if (benPhai is not null)
            dau.Controls.Add(benPhai);
        var the = new KhungThe();
        the.Controls.AddRange([bieuDo, dau]);
        _luoi.Controls.Add(the, cot, hang);
        _luoi.SetColumnSpan(the, soCot);
    }

    private async Task TaiLaiAsync()
    {
        // Đổi khoảng ngày liên tục thì chỉ kết quả của lần cuối được hiện.
        var lan = ++_lanTai;
        var soNgay = KhoangNgay[_cboKhoang.SelectedIndex].SoNgay;
        try
        {
            var (homNay, soLieu) = await Task.Run(() => _service.LayTrangChu(_nguoiDung.MaNguoiDung, soNgay));
            if (IsDisposed || lan != _lanTai)
                return;
            _soLieu = soLieu;
            HienHomNay(homNay);
            HienDoanhThu();
            _bdLoaiDon.Dat(soLieu.TheoLoaiDon.Select(m => m with { Ten = BangBaoCao.TenLoaiDon(m.Ten) }).ToList());
            _bdMon.Dat(soLieu.MonBanChay.Select(m => new MucDoanhThu(m.TenMonAn, m.SoLuong, m.TienMon)).ToList());
            _bdNhomMon.Dat(GomNhomMon(soLieu.TheoNhomMon));
            _lblThongBao.ForeColor = GiaoDien.Mau.ChuPhu;
            _lblThongBao.Text = $"Cập nhật lúc {DateTime.Now:HH:mm}, tự tải lại mỗi phút";
        }
        catch (Exception ex) when (ex is LoiCsdlException or KhongDuQuyenException)
        {
            if (IsDisposed || lan != _lanTai)
                return;
            _lblThongBao.ForeColor = GiaoDien.Mau.Loi;
            _lblThongBao.Text = ex.Message;
        }
    }

    /// <summary>Quán có nhiều nhóm thì các nhóm ít tiền nhất gộp vào một thanh, để tổng vẫn đủ.</summary>
    private static IReadOnlyList<MucDoanhThu> GomNhomMon(IReadOnlyList<MucDoanhThu> nhom)
    {
        if (nhom.Count <= SoNhomMon)
            return nhom;
        var conLai = nhom.Skip(SoNhomMon - 1).ToList();
        return [.. nhom.Take(SoNhomMon - 1), new($"{conLai.Count} nhóm khác", conLai.Sum(m => m.SoLuong), conLai.Sum(m => m.Tien))];
    }

    private void HienHomNay(HomNay homNay)
    {
        var (nay, qua) = (homNay.Nay, homNay.HomQua);
        _theDoanhThu.Dat(DinhDang.Tien(nay.DoanhThu), $"Trước VAT: {DinhDang.Tien(nay.DoanhThuTruocVat)}, VAT: {DinhDang.Tien(nay.TienVat)}\nHôm qua: {DinhDang.Tien(qua.DoanhThu)}");
        _theSoDon.Dat(DinhDang.So(nay.SoDon), $"Hôm qua: {DinhDang.So(qua.SoDon)}");
        _theTrungBinh.Dat(DinhDang.Tien(nay.TrungBinhDon), $"Hôm qua: {DinhDang.Tien(qua.TrungBinhDon)}");
        _theDonHuy.Dat(DinhDang.So(nay.SoDonHuy), $"Tiền trả lại khách: {DinhDang.Tien(nay.TienHoan)}");
    }

    private void HienDoanhThu()
    {
        if (_soLieu is null)
            return;
        _bdDoanhThu.Dat(_kieu switch
        {
            0 => _soLieu.TheoGio,
            1 => _soLieu.TheoNgay.Select(n => new MucDoanhThu($"{n.Ngay:dd'/'MM}", n.SoDon, n.DoanhThu)).ToList(),
            _ => _soLieu.TheoThu
        });
    }

    private void ToMauNutKieu()
    {
        for (var i = 0; i < _nutKieu.Length; i++)
        {
            if (i == _kieu)
                ToMau.NutChinh(_nutKieu[i], GiaoDien.Mau);
            else
                ToMau.NutPhu(_nutKieu[i], GiaoDien.Mau);
        }
    }
}
