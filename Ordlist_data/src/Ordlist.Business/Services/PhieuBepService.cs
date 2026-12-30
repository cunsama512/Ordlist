using Ordlist.Core.BanHang;
using Ordlist.Core.Exceptions;
using Ordlist.Core.Interfaces;

namespace Ordlist.Business.Services;

/// <summary>Hàng chờ in phiếu bếp. Phiếu do <see cref="DonHangService"/> xếp vào cùng lúc lưu đơn.</summary>
public class PhieuBepService
{
    private readonly IPhieuBepRepository _repository;
    private readonly INguoiDungRepository _nguoiDungRepository;

    public PhieuBepService(IPhieuBepRepository repository, INguoiDungRepository nguoiDungRepository)
    {
        _repository = repository;
        _nguoiDungRepository = nguoiDungRepository;
    }

    public PhieuBep? NhanPhieuCho(string tenMay) => _repository.NhanPhieuCho(tenMay);
    public void BaoDaIn(int maPhieuBep) => _repository.BaoDaIn(maPhieuBep);
    public void BaoLoi(int maPhieuBep, string loi) => _repository.BaoLoi(maPhieuBep, loi);
    public IReadOnlyList<PhieuBep> DanhSach() => _repository.DanhSach();

    public PhieuBep NhanDeInLai(int maPhieuBep, string tenMay, int maNguoi)
    {
        if (_nguoiDungRepository.LayTheoMa(maNguoi) is not { TrangThai: true } nguoi || !DonHangService.DuocThuTien(nguoi.VaiTro))
            throw new KhongDuQuyenException("Chỉ Chủ quán và Thu ngân được in lại phiếu bếp.");
        return _repository.Nhan(maPhieuBep, tenMay)
               ?? throw new LoiNghiepVuException("Phiếu này đang được in ở một máy khác. Hãy chờ một chút rồi xem lại.");
    }
}
