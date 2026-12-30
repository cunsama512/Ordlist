namespace Ordlist.Core.Entities;

/// <summary>Một tệp sao lưu trong thư mục của SQL Server. ThoiGian null nếu không đọc được.</summary>
public record BanSaoLuu(string TenTep, DateTime? ThoiGian, bool LaTuDong = false);

/// <summary>Kết quả tự sao lưu. ThongBao luôn hiện được cho người dùng, kể cả khi lỗi.</summary>
public record KetQuaSaoLuu(bool ThanhCong, string ThongBao);
