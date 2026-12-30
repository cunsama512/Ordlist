using Ordlist.Core.BanHang;

namespace Ordlist.Core.Interfaces;

public interface IPhieuBepRepository
{
    /// <summary>Nhận phiếu cũ nhất đang chờ để in ở máy này. Mỗi phiếu chỉ một máy nhận được. Null nếu không có.</summary>
    PhieuBep? NhanPhieuCho(string tenMay);

    /// <summary>Nhận đích danh một phiếu để in lại. Null nếu máy khác đang in phiếu đó.</summary>
    PhieuBep? Nhan(int maPhieuBep, string tenMay);

    void BaoDaIn(int maPhieuBep);

    /// <summary>In không được: trả phiếu về hàng chờ kèm lý do.</summary>
    void BaoLoi(int maPhieuBep, string loi);

    /// <summary>Các phiếu gần đây, mới nhất trước.</summary>
    IReadOnlyList<PhieuBep> DanhSach();
}
