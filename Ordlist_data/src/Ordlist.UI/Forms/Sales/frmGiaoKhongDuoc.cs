using Ordlist.Core.BanHang;
using Ordlist.Core.Enums;
using Ordlist.UI.Theme;

namespace Ordlist.UI.Forms.Sales;

/// <summary>Hỏi lý do khi hàng phải quay về quán. Lý do được ghi vào nhật ký cho Chủ quán xem.</summary>
public sealed class frmGiaoKhongDuoc : HopThoai
{
    private readonly TextBox _lyDo;

    public string LyDo => _lyDo.Text;

    public frmGiaoKhongDuoc(DonHang don) : base("Ordlist - Giao không được", "Đưa về chờ giao", 420)
    {
        ThemNhan($"Đơn {don.SoThuTu}, {don.TenKhach}", 4).Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        ThemNhan(don.TrangThai == TrangThaiDon.Nhap
                ? "Đơn trở lại chờ giao. Sau đó bạn có thể giao lại, sửa đơn hoặc hủy đơn."
                : "Đơn trở lại chờ giao. Sau đó bạn có thể giao lại, hoặc hủy đơn và trả tiền cho khách.", 10)
            .MaximumSize = new Size(420, 0);
        ThemNhan("Lý do (bắt buộc)");
        _lyDo = Them(new TextBox { MaxLength = 300, Multiline = true, Height = 70, PlaceholderText = "Ví dụ: khách không nghe máy, sai địa chỉ" }, 0);
        _lyDo.TextChanged += (_, _) => CapNhat();
        NutChinh.DialogResult = DialogResult.OK;
        ActiveControl = _lyDo;
        CapNhat();
    }

    protected override void ApDungMau(BangMau mau)
    {
        base.ApDungMau(mau);
        CapNhat();
    }

    private void CapNhat() => NutChinh.Enabled = !string.IsNullOrWhiteSpace(_lyDo.Text);
}
