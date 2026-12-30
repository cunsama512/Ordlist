namespace Ordlist.Core.Entities;

/// <summary>Một món trong combo. Tên, giá và tình trạng lấy từ bảng MonAn lúc đọc.</summary>
public record ChiTietCombo
{
    public int MaMonAn { get; set; }
    public string KyHieu { get; set; } = string.Empty;
    public string TenMonAn { get; set; } = string.Empty;
    public string DonViTinh { get; set; } = string.Empty;
    public decimal DonGia { get; set; }
    public bool ConHang { get; set; } = true;

    /// <summary>False khi món hoặc danh mục của món đang ẩn.</summary>
    public bool DangBan { get; set; } = true;

    public int SoLuong { get; set; } = 1;
    public string? GhiChu { get; set; }
}
