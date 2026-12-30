using Ordlist.Core.BanHang;

namespace Ordlist.UI.Forms.Sales;

/// <summary>
/// Đơn đang lập của lần đăng nhập này. Nằm ngoài trang, nên chuyển sang mục khác
/// hoặc mất kết nối rồi quay lại thì đơn vẫn còn.
/// </summary>
public sealed class PhienBanHang
{
    public DonHang? Don { get; private set; }

    /// <summary>Đơn có thay đổi chưa lưu vào CSDL.</summary>
    public bool ChuaLuu { get; set; }

    public void Mo(DonHang? don, bool chuaLuu = false)
    {
        Don = don;
        ChuaLuu = chuaLuu;
    }

    public bool CoDonChuaLuu => ChuaLuu && Don is { Trong: false };

    /// <summary>True nếu không có gì để mất hoặc người dùng đồng ý bỏ đơn đang lập.</summary>
    public bool DongYBo(IWin32Window chuSoHuu) =>
        !CoDonChuaLuu
        || MessageBox.Show(chuSoHuu, "Đơn đang lập chưa được lưu. Bỏ đơn này?", "Ordlist",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
}
