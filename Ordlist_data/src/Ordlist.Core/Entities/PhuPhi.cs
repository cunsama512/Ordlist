using Ordlist.Core.Enums;

namespace Ordlist.Core.Entities;

public class PhuPhi
{
    public int MaPhuPhi { get; set; }
    public string TenPhuPhi { get; set; } = string.Empty;
    public NhomPhuPhi Nhom { get; set; }
    public LoaiGiaTri Loai { get; set; }
    public decimal GiaTri { get; set; }
    /// <summary>Các loại đơn được thu khoản này. Nhóm phí giao hàng luôn chỉ thu ở đơn giao hàng.</summary>
    public LoaiDonApDung ApDung { get; set; }
    public bool TrangThai { get; set; } = true;

    /// <summary>Phiên bản lúc đọc từ CSDL, dùng để phát hiện máy khác đã sửa.</summary>
    public byte[] PhienBan { get; set; } = [];
}
