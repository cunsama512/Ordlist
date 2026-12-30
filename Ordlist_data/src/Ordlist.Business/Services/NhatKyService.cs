using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Interfaces;

namespace Ordlist.Business.Services;

/// <summary>Xem nhật ký thao tác, chỉ dành cho Chủ quán. Không có hàm nào sửa hoặc xóa.</summary>
public class NhatKyService(INhatKyRepository repository, INguoiDungRepository nguoiDung, KiemTraQuyen quyen)
{
    public const int SoDongToiDa = 2000;

    /// <summary>Mới nhất trước, tối đa <see cref="SoDongToiDa"/> dòng. Người và loại null là không lọc.</summary>
    public IReadOnlyList<DongNhatKy> Tim(int maNguoiThucHien, DateOnly tuNgay, DateOnly denNgay, int? maNguoi, LoaiNhatKy? loai)
    {
        YeuCauChuQuan(maNguoiThucHien);
        if (BaoCaoService.KiemTraKhoangNgay(tuNgay, denNgay) is { } loi)
            throw new ArgumentException(loi);
        return repository.Tim(tuNgay, denNgay, maNguoi, loai, SoDongToiDa);
    }

    /// <summary>Mọi tài khoản để chọn trong ô lọc, kể cả đã khóa.</summary>
    public IReadOnlyList<NguoiDung> LayNguoi(int maNguoiThucHien)
    {
        YeuCauChuQuan(maNguoiThucHien);
        return nguoiDung.LayTatCa();
    }

    private void YeuCauChuQuan(int ma) => quyen.YeuCau(ma, "nhật ký", VaiTro.ChuQuan);
}
