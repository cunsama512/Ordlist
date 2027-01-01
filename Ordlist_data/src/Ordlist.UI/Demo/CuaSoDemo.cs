using Ordlist.Core.Exceptions;
using Ordlist.UI.Forms.Main;
using Ordlist.UI.Settings;

namespace Ordlist.UI.Demo;

/// <summary>Chạy ứng dụng trong bản demo: bảng điều khiển demo, hoặc một cửa sổ đóng sẵn một vai trò.</summary>
internal static class CuaSoDemo
{
    public const string ThamSoVai = "--vai";
    public const string ThamSoDangNhap = "--dang-nhap";
    public const string MatKhauMau = "123456";

    /// <summary>Tên đăng nhập mẫu và tên hiển thị, theo thứ tự đơn đi qua.</summary>
    public static readonly (string TenDangNhap, string Ten)[] CacVai =
        [("phucvu", "Phục vụ"), ("thungan", "Thu ngân"), ("admin", "Chủ quán")];

    /// <summary>Vai trò trong tham số dòng lệnh; null nếu không có hoặc không phải tài khoản mẫu.</summary>
    public static string? DocVai(string[] thamSo) =>
        thamSo is [ThamSoVai, var vai, ..] && CacVai.Any(v => v.TenDangNhap == vai) ? vai : null;

    public static void Chay(string? vai, bool moDangNhap, DichVu dichVu, string chuoiKetNoi)
    {
        string? lyDoBiRa = null;
        if (vai is not null)
        {
            if (!ChayVai(vai, dichVu, out lyDoBiRa))
                return;
        }
        else if (!moDangNhap && DuLieuDemo.LaCsdlDemo(chuoiKetNoi))
        {
            Application.Run(new frmBanDemo(chuoiKetNoi));
            return;
        }

        var dangNhap = new frmLogin(dichVu, lyDoBiRa);
        dangNhap.Text += " (bản demo)";
        Application.Run(dangNhap);
    }

    /// <summary>Trả về true khi cần mở màn hình đăng nhập: người dùng đăng xuất, hoặc mật khẩu mẫu đã bị đổi.</summary>
    private static bool ChayVai(string vai, DichVu dichVu, out string? lyDoBiRa)
    {
        lyDoBiRa = null;
        CaiDatNguoiDung.HienTai.TenDangNhap ??= vai;
        try
        {
            if (dichVu.Auth.DangNhap(vai, MatKhauMau).NguoiDung is not { } nguoiDung)
                return true;

            var viTri = Array.FindIndex(CacVai, v => v.TenDangNhap == vai);
            var form = new frmMain(nguoiDung, dichVu) { Text = $"{CacVai[viTri].Ten} - Ordlist (bản demo)" };
            // Xếp bậc thang để thanh tiêu đề của cả ba cửa sổ đều nhìn thấy.
            form.Load += (_, _) =>
            {
                var vung = Screen.PrimaryScreen?.WorkingArea ?? Screen.GetWorkingArea(form);
                form.Size = new Size(Math.Min(form.Width, vung.Width), Math.Min(form.Height, vung.Height));
                form.Location = new Point(vung.X + (vung.Width - form.Width) * viTri / (CacVai.Length - 1),
                    vung.Y + (vung.Height - form.Height) * viTri / (CacVai.Length - 1));
            };
            Application.Run(form);
            lyDoBiRa = form.LyDoBiRa;
            return form.DaDangXuat;
        }
        catch (LoiCsdlException)
        {
            return true; // Màn hình đăng nhập sẽ báo lỗi này khi người dùng thử lại.
        }
    }
}
