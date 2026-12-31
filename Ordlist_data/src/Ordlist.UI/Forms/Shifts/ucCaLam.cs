using Ordlist.Business.Reports;
using Ordlist.Business.Services;
using Ordlist.Core.BanHang;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.UI.Controls;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Shifts;

/// <summary>Ca làm của Thu ngân: mở ca, xem doanh thu ca của mình, đếm tiền và chốt ca.</summary>
public class ucCaLam : TrangCoSo
{
    private readonly CaLamService _service;
    private readonly CauHinhService _cauHinh;
    private readonly NguoiDung _nguoiDung;
    private CaLam? _ca;
    private bool _dangBaoLoiNhap;

    private readonly Label _lblTieuDe = new();
    private readonly TableLayoutPanel _pnlTren = new();
    private readonly KhungThe _theSoLieu = new();
    private readonly KhungThe _theThaoTac = new();
    private readonly TableLayoutPanel _bangSo = new();
    private readonly Label _lblHuongDan = new();
    private readonly Label _lblTien = new();
    private readonly OTien _txtTien = new();
    private readonly Label _lblChenhLech = new();
    private readonly Label _lblLyDo = new();
    private readonly TextBox _txtLyDo = new() { MaxLength = CaLamService.DoDaiLyDo };
    private readonly Button _btnChinh = new();
    private readonly Button _btnLenDon = new();
    private readonly Label _lblLichSu = new();
    private readonly BangSoLieu _bangCa = new();
    private readonly Label _lblThongBao = new();

    /// <param name="moLenDon">Chuyển sang màn hình lên đơn.</param>
    public ucCaLam(CaLamService service, CauHinhService cauHinh, NguoiDung nguoiDung, Action moLenDon)
    {
        _cauHinh = cauHinh;
        _service = service;
        _nguoiDung = nguoiDung;

        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1100, 600);
        Padding = new Padding(20, 12, 20, 12);

        _lblTieuDe.Dock = DockStyle.Top;
        _lblTieuDe.Height = 40;
        _lblTieuDe.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _lblTieuDe.Text = "Ca làm";

        _bangSo.Dock = DockStyle.Fill;
        _bangSo.ColumnCount = 2;
        _bangSo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        _bangSo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        _theSoLieu.Controls.Add(_bangSo);

        DatNhan(_lblHuongDan, 0, 44, 9.5F);
        DatNhan(_lblTien, 48, 22, 10F, FontStyle.Bold);
        _txtTien.SetBounds(14, 82, 240, 30);
        _txtTien.BorderStyle = BorderStyle.FixedSingle;
        _txtTien.Font = new Font("Segoe UI", 13F);
        _txtTien.TextChanged += (_, _) =>
        {
            HienChenhLech();
            if (_dangBaoLoiNhap)
                Bao(string.Empty, laLoi: false); // Đang sửa rồi thì câu nhắc cũ không còn đúng.
        };
        DatNhan(_lblChenhLech, 112, 24, 10F, FontStyle.Bold);
        DatNhan(_lblLyDo, 138, 22, 10F, FontStyle.Bold);
        _lblLyDo.Text = "Lý do lệch (bắt buộc, Chủ quán xem được)";
        _txtLyDo.SetBounds(14, 172, 400, 27);
        _txtLyDo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _txtLyDo.BorderStyle = BorderStyle.FixedSingle;
        _txtLyDo.Font = new Font("Segoe UI", 10.5F);
        DatNut(_btnChinh, 14, 150);
        _btnChinh.Click += async (_, _) => await (_ca is null ? MoCaAsync() : ChotCaAsync());
        DatNut(_btnLenDon, 176, 130);
        _btnLenDon.Text = "Vào lên đơn";
        _btnLenDon.Click += (_, _) => moLenDon();
        _theThaoTac.Size = new Size(428, 270);
        _theThaoTac.Controls.AddRange([_lblHuongDan, _lblTien, _txtTien, _lblChenhLech, _lblLyDo, _txtLyDo, _btnChinh, _btnLenDon]);

        _pnlTren.Dock = DockStyle.Top;
        _pnlTren.Height = 284;
        _pnlTren.ColumnCount = 2;
        _pnlTren.RowCount = 1;
        _pnlTren.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        _pnlTren.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        _pnlTren.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        _pnlTren.Controls.Add(_theSoLieu, 0, 0);
        _pnlTren.Controls.Add(_theThaoTac, 1, 0);

        _lblLichSu.Dock = DockStyle.Top;
        _lblLichSu.Height = 34;
        _lblLichSu.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        _lblLichSu.Text = "Các ca đã chốt của tôi";
        _lblLichSu.TextAlign = ContentAlignment.MiddleLeft;

        _lblThongBao.Dock = DockStyle.Bottom;
        _lblThongBao.Height = 30;
        _lblThongBao.Font = new Font("Segoe UI", 9.5F);
        _lblThongBao.TextAlign = ContentAlignment.MiddleLeft;

        _pnlTren.Visible = false;
        Controls.AddRange([_bangCa, _lblLichSu, _pnlTren, _lblTieuDe, _lblThongBao]);
        ResumeLayout(false);
        PerformLayout();
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        await TaiLaiAsync();
    }

    protected override void ApDungMau(BangMau mau)
    {
        _theSoLieu.ApDungMau(mau);
        _theThaoTac.ApDungMau(mau);
        _lblHuongDan.ForeColor = mau.ChuPhu;
        ToMau.ONhap(_txtTien, mau);
        ToMau.ONhap(_txtLyDo, mau);
        ToMau.NutChinh(_btnChinh, mau);
        ToMau.NutPhu(_btnLenDon, mau);
        _bangCa.ApDungMau(mau);
        _lblThongBao.ForeColor = mau.ChuPhu;
        HienChenhLech();
    }

    private decimal? ChenhLech => _ca is null ? null : _txtTien.GiaTri - _ca.TienDuKien;

    private async Task TaiLaiAsync(string? thongBao = null)
    {
        var tinhHinh = await ChayAsync(() => _service.LayCaCuaToi(_nguoiDung.MaNguoiDung));
        if (tinhHinh is null || IsDisposed)
            return;

        _ca = tinhHinh.DangMo;
        HienSoLieu();
        HienThaoTac();
        _bangCa.Dat(BangBaoCao.CaLam(tinhHinh.DaChot, tinhHinh.NgoaiCaHomNay));
        _bangCa.Columns[0].Visible = false; // Toàn ca của chính mình nên không cần cột tên.
        _pnlTren.Visible = true;
        _txtTien.Focus();

        var ngoaiCa = tinhHinh.NgoaiCaHomNay;
        if (thongBao is not null)
            Bao(thongBao, laLoi: false);
        else if (ngoaiCa.SoDon > 0)
            Bao($"Hôm nay bạn đã thu {ngoaiCa.SoDon} đơn khi chưa mở ca, tổng {DinhDang.Tien(ngoaiCa.DoanhThu)}. Số này không nằm trong ca nào.", laLoi: true);
        else
            Bao(string.Empty, laLoi: false);
    }

    private void HienSoLieu()
    {
        _bangSo.SuspendLayout();
        while (_bangSo.Controls.Count > 0)
            _bangSo.Controls[0].Dispose();
        _bangSo.RowStyles.Clear();
        _bangSo.RowCount = 0;

        if (_ca is null)
        {
            ThemDong("Chưa mở ca", "", true);
        }
        else
        {
            ThemDong("Mở ca lúc", _ca.MoLuc.ToString("HH':'mm dd'/'MM'/'yyyy"));
            ThemDong($"Doanh thu ca ({_ca.SoDon} đơn)", DinhDang.Tien(_ca.DoanhThu), true);
            ThemDong("Trong đó chuyển khoản", DinhDang.Tien(_ca.ChuyenKhoan));
            ThemDong("Trong đó thẻ", DinhDang.Tien(_ca.The));
            ThemDong("Tiền đầu ca", DinhDang.Tien(_ca.TienDauCa));
            ThemDong("+ Tiền mặt đã thu", DinhDang.Tien(_ca.TienMatThu));
            ThemDong("- Trả lại khách do hủy đơn", DinhDang.Tien(_ca.TienMatHoan));
            ThemDong("= Tiền mặt phải có trong két", DinhDang.Tien(_ca.TienDuKien), true);
        }
        _bangSo.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        _bangSo.RowCount++;
        _bangSo.ResumeLayout();
    }

    private void ThemDong(string ten, string giaTri, bool dam = false)
    {
        var hang = _bangSo.RowCount++;
        _bangSo.RowStyles.Add(new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(30)));
        var kieu = dam ? FontStyle.Bold : FontStyle.Regular;
        _bangSo.Controls.Add(new Label
        {
            AutoEllipsis = true, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10F, kieu), Margin = Padding.Empty,
            Text = ten, TextAlign = ContentAlignment.MiddleLeft
        }, 0, hang);
        _bangSo.Controls.Add(new Label
        {
            Dock = DockStyle.Fill, Font = new Font("Segoe UI", dam ? 11F : 10F, kieu), Margin = Padding.Empty,
            Text = giaTri, TextAlign = ContentAlignment.MiddleRight
        }, 1, hang);
    }

    private void HienThaoTac()
    {
        var dangMo = _ca is not null;
        _lblHuongDan.Text = _ca switch
        {
            null => "Đếm tiền có sẵn trong két rồi mở ca. Két trống thì nhập 0.",
            { } ca when ca.MoLuc.Date < DateTime.Today => "Ca này mở từ hôm trước mà chưa chốt. Hãy đếm tiền và chốt trước khi mở ca mới.",
            _ => "Cuối ca, đếm toàn bộ tiền mặt trong két, gồm cả tiền đầu ca."
        };
        _lblTien.Text = dangMo ? "Tiền mặt đếm được" : "Tiền đầu ca";
        _btnChinh.Text = dangMo ? "Chốt ca" : "Mở ca";
        _btnLenDon.Visible = dangMo;
        _txtTien.GiaTri = null;
        _txtLyDo.Clear();
        HienChenhLech();
    }

    private void HienChenhLech()
    {
        var lech = ChenhLech;
        _lblLyDo.Visible = _txtLyDo.Visible = lech is not null and not 0;
        _lblChenhLech.Text = lech switch
        {
            null => string.Empty,
            0 => "Khớp",
            > 0 => $"Thừa {DinhDang.Tien(lech.Value)}",
            _ => $"Thiếu {DinhDang.Tien(-lech.Value)}"
        };
        _lblChenhLech.ForeColor = lech is null or 0 ? GiaoDien.Mau.Chu : GiaoDien.Mau.Loi;
    }

    private async Task MoCaAsync()
    {
        var tien = _txtTien.GiaTri;
        // Bọc trong mảng để phân biệt "thành công, không có lỗi" với "không chạy được".
        var ketQua = await ChayAsync(() => new[] { _service.MoCa(_nguoiDung.MaNguoiDung, tien) });
        if (ketQua is null || IsDisposed)
            return;
        if (ketQua[0] is { } loi)
            BaoLoiNhap(loi, _txtTien);
        else
            await TaiLaiAsync("Đã mở ca.");
    }

    private async Task ChotCaAsync()
    {
        var (ca, tien, lyDo) = (_ca!, _txtTien.GiaTri, _txtLyDo.Text);
        if (tien is null)
        {
            BaoLoiNhap("Vui lòng đếm và nhập số tiền mặt trong két.", _txtTien);
            return;
        }
        if (ChenhLech != 0 && string.IsNullOrWhiteSpace(lyDo))
        {
            BaoLoiNhap("Tiền đếm được đang lệch. Vui lòng ghi lý do để Chủ quán xem.", _txtLyDo);
            return;
        }
        var chuaThu = await ChayAsync(() => _service.LayDonChuaThu(_nguoiDung.MaNguoiDung));
        if (chuaThu is null || IsDisposed)
            return;
        if (MessageBox.Show(this, NhacDonChuaThu(chuaThu) + $"Chốt ca với {DinhDang.Tien(tien.Value)} trong két ({_lblChenhLech.Text.ToLowerInvariant()})?\n\nChốt rồi thì không sửa được.",
                "Ordlist", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return;

        var ketQua = await ChayAsync(() => _service.ChotCa(_nguoiDung.MaNguoiDung, ca.MaCa, tien, lyDo));
        if (ketQua is null || IsDisposed)
            return;
        if (ketQua.ThongBao is null)
        {
            var saoLuu = await SaoLuuAsync();
            if (IsDisposed)
                return;
            await TaiLaiAsync("Đã chốt ca." + (saoLuu.ThanhCong ? " Dữ liệu đã được sao lưu." : string.Empty));
            if (!saoLuu.ThanhCong)
                Bao(saoLuu.ThongBao, laLoi: true);
            return;
        }
        if (ketQua.CanLyDo)
        {
            // Có đơn mới thu hoặc hủy sau lúc mở trang, nên số phải có đã đổi.
            _ca = ca with { TienDuKien = ketQua.TienDuKien };
            HienChenhLech();
        }
        Bao(ketQua.ThongBao, laLoi: true);
    }

    /// <summary>Đơn nháp không tính vào ca, nên chỉ nhắc để Thu ngân thu nốt hoặc báo lại người ca sau.</summary>
    private static string NhacDonChuaThu(DonChuaThu chuaThu)
    {
        if (chuaThu.SoDon == 0)
            return string.Empty;
        var dong = chuaThu.DanhSach.Select(d =>
            $"• Đơn {DonHang.RutGonSoDon(d.SoDon)}{(d.NgayDat.Date == DateTime.Today ? "" : $" (đơn cũ, {d.NgayDat:dd'/'MM})")}"
            + $", {(string.IsNullOrWhiteSpace(d.Ban) ? d.LoaiDon.TenHienThi() : d.Ban.All(char.IsAsciiDigit) ? "bàn " + d.Ban : d.Ban)}{(d.DangGiao ? ", đang giao" : "")}: {DinhDang.Tien(d.TongTien)}").ToList();
        if (chuaThu.SoDon > dong.Count)
            dong.Add($"• và {chuaThu.SoDon - dong.Count} đơn khác");
        if (chuaThu.SoDangGiao > 0)
            dong.Add($"\n{chuaThu.SoDangGiao} đơn đang giao: tiền người giao mang về sẽ tính vào ca của người nhận tiền.");
        return $"Còn {chuaThu.SoDon} đơn chưa thu tiền, tổng {DinhDang.Tien(chuaThu.TongTien)}:\n{string.Join("\n", dong)}\n\n";
    }

    /// <summary>Ca đã chốt xong mới sao lưu, nên sao lưu hỏng cũng không ảnh hưởng tới ca.</summary>
    private async Task<KetQuaSaoLuu> SaoLuuAsync()
    {
        Bao("Đã chốt ca. Đang sao lưu dữ liệu, vui lòng chờ…", laLoi: false);
        var cuaSo = FindForm();
        // Khóa cửa sổ để không đóng ứng dụng khi bản sao lưu đang ghi dở.
        if (cuaSo is not null)
            cuaSo.Enabled = false;
        try
        {
            return await Task.Run(() => _cauHinh.SaoLuuKhiChotCa(_nguoiDung.MaNguoiDung));
        }
        finally
        {
            if (cuaSo is { IsDisposed: false })
                cuaSo.Enabled = true;
        }
    }

    /// <summary>Chạy nền để cửa sổ không đơ. Có lỗi thì hiện câu báo và trả về default.</summary>
    private async Task<T?> ChayAsync<T>(Func<T> thaoTac) where T : class
    {
        _btnChinh.Enabled = false;
        try
        {
            return await Task.Run(thaoTac);
        }
        catch (Exception ex) when (ex is LoiCsdlException or KhongDuQuyenException)
        {
            if (!IsDisposed)
                Bao(ex.Message, laLoi: true);
            return null;
        }
        finally
        {
            if (!IsDisposed)
                _btnChinh.Enabled = true;
        }
    }

    private static void DatNhan(Label nhan, int y, int cao, float co, FontStyle kieu = FontStyle.Regular)
    {
        nhan.SetBounds(14, y + 10, 400, cao);
        nhan.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        nhan.Font = new Font("Segoe UI", co, kieu);
    }

    private static void DatNut(Button nut, int x, int rong)
    {
        nut.SetBounds(x, 214, rong, 40);
        nut.FlatStyle = FlatStyle.Flat;
        nut.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
    }

    private void BaoLoiNhap(string thongBao, TextBox o)
    {
        Bao(thongBao, laLoi: true);
        _dangBaoLoiNhap = true;
        o.Focus();
    }

    private void Bao(string thongBao, bool laLoi)
    {
        _dangBaoLoiNhap = false;
        _lblThongBao.ForeColor = laLoi ? GiaoDien.Mau.Loi : GiaoDien.Mau.ChuPhu;
        _lblThongBao.Text = thongBao;
    }
}
