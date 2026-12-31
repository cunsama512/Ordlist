using Ordlist.Core.Entities;
using Ordlist.Core.Enums;

namespace Ordlist.Core.Interfaces;

public interface INguoiDungRepository
{
    NguoiDung? LayTheoTenDangNhap(string tenDangNhap);
    NguoiDung? LayTheoMa(int maNguoiDung);
    IReadOnlyList<NguoiDung> LayTatCa();

    /// <param name="maNguoiDatLai">Người đặt lại mật khẩu cho người khác, để ghi nhật ký. Null là tự đổi mật khẩu của mình.</param>
    void CapNhatMatKhau(int maNguoiDung, string hash, string salt, bool phaiDoiMatKhau, int? maNguoiDatLai);

    /// <summary>Thêm tài khoản mới kèm mật khẩu đã băm, ghi nhật ký theo <paramref name="maNguoiThucHien"/>.</summary>
    KetQuaLuu Them(NguoiDung nguoiDung, int maNguoiThucHien);

    /// <summary>
    /// Sửa thông tin và vai trò, không đụng tới mật khẩu và trạng thái. Đổi tên đăng nhập hoặc vai trò thì ghi nhật ký.
    /// </summary>
    /// <param name="cu">Thông tin lúc mở ra sửa. Khác với CSDL nghĩa là máy khác vừa sửa, khi đó không ghi đè.</param>
    /// <returns>DangMoCa nếu đổi vai trò trong lúc nhân viên này đang mở ca.</returns>
    KetQuaLuu CapNhatThongTin(NguoiDung nguoiDung, NguoiDung cu, int maNguoiThucHien);

    /// <summary>Khóa hoặc mở khóa, ghi nhật ký theo <paramref name="maNguoiThucHien"/>. Đang mở ca thì không khóa, trả về DangMoCa.</summary>
    KetQuaLuu DatTrangThai(int maNguoiDung, bool hoatDong, int maNguoiThucHien);
}
