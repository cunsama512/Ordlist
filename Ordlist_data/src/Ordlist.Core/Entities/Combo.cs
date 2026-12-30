using Ordlist.Core.Enums;

namespace Ordlist.Core.Entities;

public class Combo
{
    public int MaCombo { get; set; }
    public string KyHieu { get; set; } = string.Empty;
    public string TenCombo { get; set; } = string.Empty;
    public string? MoTa { get; set; }
    public string? GhiChuMacDinh { get; set; }

    /// <summary>Giá riêng của combo. Null (combo cũ chưa đặt giá) thì bán theo tổng giá lẻ.</summary>
    public decimal? GiaCombo { get; set; }

    public bool TrangThai { get; set; } = true;

    /// <summary>Tăng mỗi lần sửa nội dung, để phát hiện hai máy cùng sửa. Đổi Còn/Hết hoặc ẩn/hiện thì không tăng.</summary>
    public int PhienBan { get; set; } = 1;
    public List<ChiTietCombo> ChiTiet { get; set; } = [];

    public decimal TongGiaLe => ChiTiet.Sum(ct => ct.DonGia * ct.SoLuong);
    public decimal GiaBan => GiaCombo ?? TongGiaLe;

    /// <summary>Combo chỉ bán được khi mọi món bên trong đều đang bán và còn hàng.</summary>
    public bool ConHang => ChiTiet.Count > 0 && ChiTiet.All(ct => ct.DangBan && ct.ConHang);

    public TinhTrangMon TinhTrang =>
        !TrangThai ? TinhTrangMon.DangAn : ConHang ? TinhTrangMon.Con : TinhTrangMon.Het;
}
