using Ordlist.Core.Enums;

namespace Ordlist.Core.Entities;

/// <summary>Một ca của một Thu ngân. DoanhThu không gồm đơn đã hủy; TienMatThu gồm cả đơn trả tiền mặt rồi mới bị hủy.</summary>
public sealed record CaLam(
    int MaCa, int MaThuNgan, string TenThuNgan, DateTime MoLuc, DateTime? DongLuc, decimal TienDauCa,
    int SoDon, decimal DoanhThu, decimal ChuyenKhoan, decimal The, decimal TienMatThu, decimal TienMatHoan,
    decimal TienDuKien, decimal? TienDem, decimal? ChenhLech, string LyDoLech)
{
    public bool DangMo => DongLuc is null;
}

/// <summary>Các đơn chưa thu tiền, để nhắc trước khi chốt ca. SoDon và TongTien tính trên mọi đơn, DanhSach chỉ gồm vài đơn đầu.</summary>
public sealed record DonChuaThu(int SoDon, decimal TongTien, IReadOnlyList<DonNhapGon> DanhSach, int SoDangGiao = 0);

public sealed record DonNhapGon(string SoDon, DateTime NgayDat, LoaiDon LoaiDon, string? Ban, decimal TongTien, bool DangGiao = false);

/// <summary>Trang ca làm của Thu ngân.</summary>
public sealed record TinhHinhCa(CaLam? DangMo, IReadOnlyList<CaLam> DaChot, ThuNgoaiCa NgoaiCaHomNay);
