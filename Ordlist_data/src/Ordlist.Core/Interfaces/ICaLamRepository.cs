using Ordlist.Core.Entities;
using Ordlist.Core.Enums;

namespace Ordlist.Core.Interfaces;

public interface ICaLamRepository
{
    /// <summary>Ca của một Thu ngân, mới nhất trước.</summary>
    IReadOnlyList<CaLam> LayCaCuaNguoi(int maThuNgan, int soCa);

    IReadOnlyList<CaLam> LayTheoNgay(DateOnly tuNgay, DateOnly denNgay);

    /// <param name="maNguoiThu">null là tính mọi người.</param>
    ThuNgoaiCa LayThuNgoaiCa(DateOnly tuNgay, DateOnly denNgay, int? maNguoiThu = null);

    /// <summary>Tính cho hôm nay theo giờ máy chủ CSDL.</summary>
    ThuNgoaiCa LayThuNgoaiCaHomNay(int maNguoiThu);

    /// <summary>Mọi đơn còn là nháp: đơn từ ngày trước lên đầu, rồi tới đơn mới nhất. DanhSach chỉ gồm vài đơn đầu.</summary>
    DonChuaThu LayDonChuaThu(int toiDa);

    /// <summary>False nếu người này đang có ca mở.</summary>
    bool MoCa(int maThuNgan, decimal tienDauCa);

    /// <summary>TienDuKien là tiền mặt phải có, tính lại ngay lúc chốt.</summary>
    (KetQuaChotCa KetQua, decimal TienDuKien) ChotCa(int maCa, int maThuNgan, decimal tienDem, string lyDoLech);

    /// <summary>
    /// Chủ quán chốt ca thay rồi khóa tài khoản, trong cùng một giao dịch. Tiền lệch vẫn tính vào ca của Thu ngân.
    /// </summary>
    /// <param name="tienDuKienDaXem">Số Chủ quán đang thấy. Khác số tính lại lúc chốt thì không làm gì, trả về SoLieuDaDoi.</param>
    (KetQuaChotCa KetQua, decimal TienDuKien) ChotCaThayVaKhoa(CaLam ca, decimal tienDem, decimal tienDuKienDaXem, string lyDo, int maChuQuan);
}
