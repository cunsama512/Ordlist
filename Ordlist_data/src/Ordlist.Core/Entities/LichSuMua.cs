namespace Ordlist.Core.Entities;

public record MonDaMua(string TenMon, string DonViTinh, int SoLuong, decimal ThanhTien);

/// <summary>LoaiDon giữ nguyên giá trị trong CSDL: TaiCho, MangDi hoặc GiaoHang.</summary>
public record DonDaMua(string SoDon, DateTime NgayDat, string LoaiDon, decimal TongTien, IReadOnlyList<MonDaMua> CacMon);

/// <summary>Chỉ gồm đơn đã thanh toán. SoDon và TongChi tính trên mọi đơn, còn DonGanDay chỉ có những đơn mới nhất.</summary>
public record LichSuMua(int SoDon, decimal TongChi, IReadOnlyList<DonDaMua> DonGanDay);
