using Ordlist.Core.Entities;
using Ordlist.Core.Enums;

namespace Ordlist.Core.Interfaces;

public interface IKhachHangRepository
{
    IReadOnlyList<KhachHang> LayTatCa();

    /// <summary>Khách có đúng số này, kể cả đã ẩn. Nếu dữ liệu cũ bị trùng số thì ưu tiên khách đang hiện, mới nhất.</summary>
    KhachHang? LayTheoDienThoai(string dienThoai);

    /// <summary>Thêm và gán MaKhachHang.</summary>
    KetQuaGhi Them(KhachHang khachHang);

    KetQuaGhi Sua(KhachHang khachHang);

    /// <summary>Đơn đã thanh toán của khách, gồm cả đơn chỉ ghi số điện thoại mà chưa gắn khách.</summary>
    LichSuMua LayLichSuMua(KhachHang khachHang, int soDonToiDa);

    void DatTrangThai(int maKhachHang, bool dangHien);
}
