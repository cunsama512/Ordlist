using Ordlist.UI.Settings;

namespace Ordlist.UI.Theme;

/// <summary>
/// Chế độ sáng/tối đang dùng cho toàn ứng dụng, mặc định là sáng. Mỗi tài khoản nhớ lựa chọn riêng trên máy này;
/// màn hình đăng nhập có lựa chọn của nó vì lúc đó chưa biết ai đang dùng.
/// </summary>
public static class GiaoDien
{
    private static string? _taiKhoan;

    public static bool LaToi { get; private set; } = CaiDatNguoiDung.HienTai.GiaoDienToi;

    public static BangMau Mau => LaToi ? BangMau.Toi : BangMau.Sang;

    public static event Action? DaDoi;

    public static void ChuyenSangToi()
    {
        var caiDat = CaiDatNguoiDung.HienTai;
        if (_taiKhoan is null)
            caiDat.GiaoDienToi = !LaToi;
        else
            caiDat.GiaoDienToiTheoTaiKhoan[_taiKhoan] = !LaToi;
        caiDat.Luu();
        Dat(!LaToi);
    }

    /// <summary>Gọi khi vào cửa sổ chính. Tài khoản chưa từng chọn thì giữ kiểu đang thấy ở màn hình đăng nhập.</summary>
    public static void VaoTaiKhoan(string tenDangNhap)
    {
        _taiKhoan = tenDangNhap.ToLowerInvariant();
        Dat(CaiDatNguoiDung.HienTai.GiaoDienToiTheoTaiKhoan.GetValueOrDefault(_taiKhoan, LaToi));
    }

    public static void RaTaiKhoan()
    {
        _taiKhoan = null;
        Dat(CaiDatNguoiDung.HienTai.GiaoDienToi);
    }

    private static void Dat(bool laToi)
    {
        if (laToi == LaToi)
            return;
        LaToi = laToi;
        DaDoi?.Invoke();
    }
}
