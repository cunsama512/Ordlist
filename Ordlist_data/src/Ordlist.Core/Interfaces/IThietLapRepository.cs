using Ordlist.Core.Entities;

namespace Ordlist.Core.Interfaces;

public interface IThietLapRepository
{
    /// <summary>True khi CSDL chưa có tài khoản nào.</summary>
    bool CanThietLap();

    /// <summary>Lưu thông tin quán và Chủ quán đầu tiên cùng lúc. False nếu đã có người thiết lập trước.</summary>
    bool Luu(ThongTinQuan quan, NguoiDung chuQuan);
}
