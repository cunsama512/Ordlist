using Ordlist.Core.Entities;
using Ordlist.Core.Enums;

namespace Ordlist.Core.Interfaces;

public interface ICauHinhRepository
{
    CauHinhQuan Lay();

    /// <summary>Lưu mọi thông tin trừ ThuMucXuat, ghi nhật ký từng mục đã đổi.</summary>
    KetQuaGhi Luu(CauHinhQuan cauHinh, int maNguoi);
}
