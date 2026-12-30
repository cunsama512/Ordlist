namespace Ordlist.Core.Interfaces;

/// <summary>Mã khôi phục đang lưu của một Chủ quán.</summary>
public record MaKhoiPhucDaLuu(int MaNguoiDung, string Hash, string Salt);

public interface IMaKhoiPhucRepository
{
    /// <summary>Thay mã khôi phục của Chủ quán đang hoạt động; mã cũ hết tác dụng. False nếu không phải Chủ quán.</summary>
    bool LuuMa(int maNguoiDung, string hash, string salt);

    /// <summary>
    /// Tính trước một lần nhập mã rồi mới trả về mã đã băm để so, nên nhiều máy thử cùng lúc cũng không vượt giới hạn.
    /// Null nếu tên này không khôi phục được (không phải Chủ quán, đã khóa, chưa có mã) hoặc đang phải chờ.
    /// </summary>
    MaKhoiPhucDaLuu? TinhMotLanThu(string tenDangNhap, int soLanToiDa, int soPhutKhoa);

    /// <summary>Số phút còn phải chờ mới được nhập mã tiếp, 0 nếu không phải chờ.</summary>
    int SoPhutConKhoa(string tenDangNhap);

    /// <summary>Đặt mật khẩu mới và thay mã cũ bằng mã mới. False nếu mã cũ vừa được dùng hoặc thay ở máy khác.</summary>
    bool DatMatKhau(MaKhoiPhucDaLuu maCu, string matKhauHash, string matKhauSalt, string maMoiHash, string maMoiSalt);
}
