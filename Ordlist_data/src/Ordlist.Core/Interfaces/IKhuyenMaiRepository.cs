using Ordlist.Core.Entities;
using Ordlist.Core.Enums;

namespace Ordlist.Core.Interfaces;

/// <summary>Các hàm ghi đều ghi nhật ký theo maNguoi.</summary>
public interface IKhuyenMaiRepository
{
    IReadOnlyList<GiamGia> LayGiamGia();

    KetQuaGhi ThemGiamGia(GiamGia giamGia, int maNguoi);

    /// <summary>Sửa mọi thông tin trừ MaCode, vì phiếu cũ xuất lại vẫn cần đúng mã đã in.</summary>
    KetQuaGhi SuaGiamGia(GiamGia giamGia, int maNguoi);

    IReadOnlyList<PhuPhi> LayPhuPhi();
    void ThemPhuPhi(PhuPhi phuPhi, int maNguoi);
    KetQuaGhi SuaPhuPhi(PhuPhi phuPhi, int maNguoi);
}
