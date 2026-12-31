using Ordlist.Business.Services;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.Data;
using Ordlist.Data.Repositories;
using Ordlist.UI.Forms.Main;
using Ordlist.UI.Settings;

namespace Ordlist.UI.Forms.Setup;

/// <summary>
/// Chạy trước màn hình đăng nhập: đọc cấu hình, chuẩn bị CSDL, và mở các form thiết lập ở lần đầu.
/// Trả về DialogResult.OK khi đã sẵn sàng đăng nhập.
/// </summary>
public class frmKhoiDong : FormThietLap
{
    private readonly Label _lblTrangThai;
    private readonly Button _btnDoiKetNoi = new();
    private CauHinhUngDung? _cauHinh;
#if BAN_DEMO
    private readonly Button _btnCaiLocalDb = new();
#endif

    /// <summary>Chuỗi kết nối đã kiểm tra, có giá trị khi form trả về OK.</summary>
    public string ChuoiKetNoi { get; private set; } = string.Empty;

    public bool LaBanDemo => _cauHinh?.Ban == BanCaiDat.Demo;

    /// <summary>File .exe của bản nhà hàng luôn cần mã, kể cả khi appsettings.json bị sửa thành Demo.</summary>
    private bool CanMaKichHoat =>
#if BAN_DEMO
        !LaBanDemo;
#else
        true;
#endif

    /// <summary>True khi máy này giữ dữ liệu của bản nhà hàng.</summary>
    public bool LaMayGiuDuLieu { get; private set; }

    public frmKhoiDong() : base("Ordlist", 262)
    {
        _lblTrangThai = DatChu("Đang chuẩn bị dữ liệu...", Le, 20, RongNoiDung, 28, dam: true);
        LblThongBao.SetBounds(Le, 54, RongNoiDung, 140);
        BtnChinh.Text = "Thử lại";
        BtnChinh.Click += async (_, _) => await ChayAsync();
        BtnPhu.Text = "Thoát";
        BtnPhu.DialogResult = DialogResult.Cancel;
        DatNut(_btnDoiKetNoi, Le, 204, 150);
        _btnDoiKetNoi.Text = "Đổi kết nối";
        _btnDoiKetNoi.Click += async (_, _) =>
        {
            if (ChonKetNoi())
                await ChayAsync();
        };
        Controls.Add(_btnDoiKetNoi);
#if BAN_DEMO
        DatNut(_btnCaiLocalDb, Le, 204, 190);
        _btnCaiLocalDb.Text = "Cách cài LocalDB";
        _btnCaiLocalDb.Click += (_, _) =>
        {
            using var _ = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(
                "https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb") { UseShellExecute = true });
        };
        Controls.Add(_btnCaiLocalDb);
#endif
        HienNut(false);
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        await ChayAsync();
    }

    private async Task ChayAsync()
    {
        _lblTrangThai.Text = "Đang chuẩn bị dữ liệu...";
        LblThongBao.Text = string.Empty;
        HienNut(false);
        try
        {
            // Đọc lại mỗi lần, để sửa file xong chỉ cần bấm Thử lại.
            _cauHinh = CauHinhUngDung.Doc();
            var ketNoiMay = LaBanDemo ? null : KetNoiMay.Doc();
            if (!LaBanDemo && ketNoiMay is null)
            {
                if (!ChonKetNoi())
                {
                    DialogResult = DialogResult.Cancel;
                    return;
                }
                ketNoiMay = KetNoiMay.Doc();
            }

            var giuDuLieu = ketNoiMay?.GiuDuLieu ?? true;
            LaMayGiuDuLieu = !LaBanDemo && giuDuLieu;
            ChuoiKetNoi = ketNoiMay?.TaoChuoiKetNoi() ?? _cauHinh.ChuoiKetNoi;
            var (chuoi, ban) = (ChuoiKetNoi, _cauHinh.Ban);
#if BAN_DEMO
            if (LaBanDemo)
                await Demo.SqlServerDemo.BaoDamDangChayAsync(this, chuoi, chu => _lblTrangThai.Text = chu);
            if (IsDisposed)
                return;
            _lblTrangThai.Text = "Đang chuẩn bị dữ liệu...";
#endif
            var thietLap = new ThietLapService(new ThietLapRepository(new DbHelper(chuoi)));
            var kichHoat = new KichHoatService(new KichHoatRepository(new DbHelper(chuoi)));
            var maMay = CanMaKichHoat && giuDuLieu ? MaMay.Lay() : null;
            var kiemTraMa = CanMaKichHoat;
            var (canKichHoat, canThietLap) = await Task.Run(() =>
            {
                var csdl = new KhoiTaoCsdl(chuoi);
                if (giuDuLieu)
                    csdl.ChuanBi(ban);
                else
                    csdl.KiemTra();
#if BAN_DEMO
                if (ban == BanCaiDat.Demo && Demo.DuLieuDemo.LaCsdlDemo(chuoi))
                    Demo.DuLieuDemo.ThemDonMau(chuoi);
#endif
                if (kiemTraMa && maMay is null && !kichHoat.QuanDaKichHoat())
                    throw new LoiCsdlException("Quán chưa được kích hoạt. Hãy mở Ordlist ở máy giữ dữ liệu và nhập mã kích hoạt trước, rồi bấm Thử lại.");
                return (maMay is not null && !kichHoat.DaKichHoat(maMay), giuDuLieu && thietLap.CanThietLap());
            });
            if (IsDisposed)
                return;
            if (canKichHoat && !NhapMaKichHoat(kichHoat, maMay!))
            {
                DialogResult = DialogResult.Cancel;
                return;
            }
            DialogResult = !canThietLap || ThietLapQuan(thietLap) ? DialogResult.OK : DialogResult.Cancel;
        }
        catch (LoiCsdlException ex)
        {
            if (IsDisposed)
                return;
            _lblTrangThai.Text = "Ordlist chưa mở được dữ liệu";
            LblThongBao.Text = ex.Message;
            HienNut(true);
        }
    }

    private bool NhapMaKichHoat(KichHoatService kichHoat, string maMay)
    {
        using var form = new frmKichHoat(kichHoat, maMay);
        return form.ShowDialog(this) == DialogResult.OK;
    }

    private bool ThietLapQuan(ThietLapService thietLap)
    {
        using var form = new frmThietLapQuan(thietLap);
        if (form.ShowDialog(this) != DialogResult.OK)
            return false;

        LblTinhTrang.Text = "Đã thiết lập xong quán.";
        PhatMaKhoiPhuc(form.TenDangNhap, form.MatKhau);
        var hoi = MessageBox.Show(this,
            $"Đã lưu thông tin quán và tạo tài khoản Chủ quán \"{form.TenDangNhap}\".\n\nQuán có máy khác dùng chung dữ liệu với máy này không?\n\n" +
            "Chọn Có để xem cách nối. Chọn Không thì vẫn mở lại được trong mục Cài đặt.",
            "Ordlist", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (hoi == DialogResult.Yes)
        {
            var kho = new NguoiDungRepository(new DbHelper(ChuoiKetNoi));
            using var choMayKhac = new frmChoMayKhac(new KetNoiMangService(new KiemTraQuyen(kho), new QuanLyCsdl(ChuoiKetNoi)),
                kho.LayTheoTenDangNhap(form.TenDangNhap)!.MaNguoiDung);
            choMayKhac.ShowDialog(this);
        }
        return true;
    }

    /// <summary>Phát mã khôi phục lần đầu. Không tạo được thì vẫn vào app, vì tài khoản đã lưu và mã tạo lại được trong Cài đặt.</summary>
    private void PhatMaKhoiPhuc(string tenDangNhap, string matKhau)
    {
        var db = new DbHelper(ChuoiKetNoi);
        var service = new MaKhoiPhucService(new MaKhoiPhucRepository(db), new AuthService(new NguoiDungRepository(db)));
        string loi;
        try
        {
            var ketQua = service.TaoMa(tenDangNhap, matKhau);
            if (ketQua.MaMoi is { } ma)
            {
                using var form = new frmMaKhoiPhuc(ma);
                form.ShowDialog(this);
                return;
            }
            loi = ketQua.Loi;
        }
        catch (LoiCsdlException ex)
        {
            loi = ex.Message;
        }
        MessageBox.Show(this, $"Chưa tạo được mã khôi phục. Sau khi đăng nhập, hãy vào Cài đặt và bấm Tạo mã khôi phục.\n\n{loi}",
            "Ordlist", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private bool ChonKetNoi()
    {
        KetNoiMay? hienTai = null;
        try
        {
            hienTai = KetNoiMay.Doc();
        }
        catch (LoiCsdlException)
        {
            // File hỏng thì cho chọn lại từ đầu.
        }
        using var form = new frmKetNoi(hienTai);
        return form.ShowDialog(this) == DialogResult.OK;
    }

    private void HienNut(bool hien)
    {
#if BAN_DEMO
        _btnCaiLocalDb.Visible = hien && LaBanDemo && !SqlServerTrenMay.CoLocalDb();
#endif
        BtnChinh.Visible = BtnPhu.Visible = hien;
        _btnDoiKetNoi.Visible = hien && _cauHinh?.Ban == BanCaiDat.NhaHang;
    }
}
