namespace Ordlist.Core.Interfaces;

/// <param name="NoiDung">Câu hiện cho người dùng.</param>
public sealed record DongThayDoi(int? MaNguoi, string NoiDung);

/// <param name="So">Số phiên bản hiện tại. Khác số đã biết thì dữ liệu đã đổi, kể cả khi nhỏ hơn vì vừa phục hồi bản sao lưu.</param>
/// <param name="TaiKhoanHoatDong">False khi tài khoản đang hỏi đã bị khóa.</param>
/// <param name="Moi">Các thay đổi cần báo kể từ số đã biết.</param>
public sealed record TinThayDoi(int So, bool TaiKhoanHoatDong, IReadOnlyList<DongThayDoi> Moi);

public interface IThayDoiRepository
{
    /// <summary>Câu hỏi nhẹ, các máy gọi vài giây một lần. <paramref name="daBiet"/> null thì chỉ lấy số hiện tại.</summary>
    TinThayDoi Hoi(int maNguoi, int? daBiet);
}
