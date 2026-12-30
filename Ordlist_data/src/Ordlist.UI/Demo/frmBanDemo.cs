using System.ComponentModel;
using System.Diagnostics;
using Microsoft.VisualBasic;
using Ordlist.Core.Exceptions;
using Ordlist.UI.Forms.Setup;

namespace Ordlist.UI.Demo;

/// <summary>Bảng điều khiển của bản demo: mở ba vai trò trên một máy và đặt lại dữ liệu mẫu.</summary>
public class frmBanDemo : FormThietLap
{
    private readonly string _chuoiKetNoi;
    private readonly Label _lblDuLieu;
    private readonly Dictionary<string, Process> _dangMo = [];
    private readonly Button _btnDangNhap = new();
    private readonly Button _btnDatLai = new();

    public frmBanDemo(string chuoiKetNoi) : base("Ordlist (bản demo)", 420)
    {
        _chuoiKetNoi = chuoiKetNoi;
        MinimizeBox = true;

        DatChu("Demo trên một máy", Le, 20, RongNoiDung, 28, dam: true);
        DatChu("Mỗi cửa sổ là một người trong quán. Phục vụ gửi đơn thì Thu ngân thấy sau vài giây, " +
               "thu tiền xong thì Chủ quán thấy trong báo cáo.", Le, 52, RongNoiDung, 44, phu: true);

        BtnChinh.Text = "Mở cả ba cửa sổ";
        BtnChinh.SetBounds(Le, 108, RongNoiDung, 46);
        BtnChinh.Click += (_, _) =>
        {
            foreach (var (tenDangNhap, _) in CuaSoDemo.CacVai)
                MoVai(tenDangNhap);
        };

        const int cach = 8;
        var rong = (RongNoiDung - 2 * cach) / 3;
        for (var i = 0; i < CuaSoDemo.CacVai.Length; i++)
        {
            var (tenDangNhap, ten) = CuaSoDemo.CacVai[i];
            var nut = new Button { Text = ten };
            DatNut(nut, Le + i * (rong + cach), 164, rong);
            nut.Click += (_, _) => MoVai(tenDangNhap);
            Controls.Add(nut);
        }

        _lblDuLieu = DatChu(string.Empty, Le, 220, RongNoiDung, 66, phu: true);
        LblThongBao.SetBounds(Le, 288, RongNoiDung, 66);

        DatNut(_btnDatLai, Le, 362, 210);
        _btnDatLai.Text = "Đặt lại dữ liệu demo";
        _btnDatLai.Click += async (_, _) => await DatLaiAsync();
        DatNut(_btnDangNhap, Le + 218, 362, 190);
        _btnDangNhap.Text = "Màn hình đăng nhập";
        _btnDangNhap.Click += (_, _) => Mo(CuaSoDemo.ThamSoDangNhap)?.Dispose();
        BtnPhu.Text = "Đóng";
        BtnPhu.SetBounds(Le + 416, 362, 120, 40);
        BtnPhu.Click += (_, _) => Close();
        Controls.AddRange([_btnDatLai, _btnDangNhap]);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        HienNgayDuLieu();
    }

    private void HienNgayDuLieu()
    {
        try
        {
            var luc = DuLieuDemo.LucTao(_chuoiKetNoi);
            _lblDuLieu.Text = $"Tài khoản mẫu: phucvu, thungan, admin. Mật khẩu: {CuaSoDemo.MatKhauMau}.\n" +
                              $"Có đơn mẫu của {DuLieuDemo.SoNgay} ngày gần nhất, gồm cả hôm nay. Dữ liệu tạo lúc {luc:HH:mm dd/MM/yyyy}.";
        }
        catch (LoiCsdlException ex)
        {
            LblThongBao.Text = ex.Message;
        }
    }

    private void MoVai(string tenDangNhap)
    {
        if (_dangMo.TryGetValue(tenDangNhap, out var dangMo))
        {
            if (!dangMo.HasExited)
            {
                DuaLenTruoc(dangMo);
                return;
            }
            dangMo.Dispose();
            _dangMo.Remove(tenDangNhap);
        }
        if (Mo($"{CuaSoDemo.ThamSoVai} {tenDangNhap}") is { } moi)
            _dangMo[tenDangNhap] = moi;
    }

    private Process? Mo(string thamSo)
    {
        LblThongBao.Text = string.Empty;
        try
        {
            return Process.Start(new ProcessStartInfo(Environment.ProcessPath!, thamSo) { UseShellExecute = false });
        }
        catch (Win32Exception ex)
        {
            LblThongBao.Text = $"Không mở được cửa sổ mới: {ex.Message}";
            return null;
        }
    }

    private static void DuaLenTruoc(Process tienTrinh)
    {
        try
        {
            Interaction.AppActivate(tienTrinh.Id);
        }
        catch (ArgumentException)
        {
            // Cửa sổ còn đang mở lên, chưa có gì để đưa ra trước.
        }
    }

    private async Task DatLaiAsync()
    {
        var hoi = MessageBox.Show(this,
            "Đặt lại dữ liệu demo về ban đầu?\n\n" +
            "Mọi đơn, món và cài đặt bạn đã thử trong bản demo sẽ bị xóa, thay bằng dữ liệu mẫu tính đến lúc này. " +
            "Các cửa sổ Ordlist khác sẽ đóng lại.",
            "Ordlist", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        if (hoi != DialogResult.Yes)
            return;

        LblThongBao.Text = LblTinhTrang.Text = string.Empty;
        _lblDuLieu.Text = "Đang đặt lại dữ liệu...";
        DatBat(false);
        try
        {
            DongCuaSoKhac();
            await Task.Run(() => DuLieuDemo.DatLai(_chuoiKetNoi));
            LblTinhTrang.Text = $"Đã đặt lại dữ liệu demo lúc {DateTime.Now:HH:mm}.";
        }
        catch (LoiCsdlException ex)
        {
            // Dữ liệu demo có thể đã bị xóa một phần: đặt lại lần nữa hoặc mở lại ứng dụng đều tạo lại từ đầu.
            LblThongBao.Text = ex.Message;
        }
        if (IsDisposed)
            return;
        DatBat(true);
        HienNgayDuLieu();
    }

    private void DatBat(bool bat)
    {
        foreach (var nut in Controls.OfType<Button>())
            nut.Enabled = bat;
        ControlBox = bat;
    }

    private void DongCuaSoKhac()
    {
        foreach (var tienTrinh in SqlServerDemo.LayTienTrinhOrdlist())
        {
            using (tienTrinh)
            {
                // Tiến trình ngầm giữ SQL Server không có cửa sổ: không được đóng.
                if (tienTrinh.MainWindowHandle == IntPtr.Zero && _dangMo.Values.All(p => p.Id != tienTrinh.Id))
                    continue;
                try
                {
                    tienTrinh.Kill();
                    tienTrinh.WaitForExit(5000);
                }
                catch (Exception ex) when (ex is Win32Exception or InvalidOperationException)
                {
                    // Vừa tự đóng xong.
                }
            }
        }
    }
}
