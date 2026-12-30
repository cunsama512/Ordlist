using Ordlist.Core.Enums;

namespace Ordlist.Core.Entities;

/// <summary>Một dòng nhật ký. TenNguoi là tên lúc ghi, không đổi theo khi nhân viên đổi tên.</summary>
public sealed record DongNhatKy(DateTime Luc, string TenNguoi, LoaiNhatKy Loai, string DoiTuong,
    string? GiaTriCu, string? GiaTriMoi, string? LyDo);
