using Ordlist.Core.Enums;

namespace Ordlist.Core.Entities;

public class NguoiDung
{
    public int MaNguoiDung { get; set; }
    public string HoTen { get; set; } = string.Empty;
    public DateOnly? NgaySinh { get; set; }
    public string DiaChi { get; set; } = string.Empty;
    public string DienThoai { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Cccd { get; set; } = string.Empty;
    public DateOnly? NgayVaoLam { get; set; }
    public string TenDangNhap { get; set; } = string.Empty;
    public string MatKhauHash { get; set; } = string.Empty;
    public string MatKhauSalt { get; set; } = string.Empty;
    public VaiTro VaiTro { get; set; }
    public bool TrangThai { get; set; } = true;

    /// <summary>True khi đang dùng mật khẩu tạm do chủ quán đặt.</summary>
    public bool PhaiDoiMatKhau { get; set; }

    public string TenVaiTro => VaiTro.TenHienThi();
}
