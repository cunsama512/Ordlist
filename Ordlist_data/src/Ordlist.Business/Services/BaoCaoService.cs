using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.Core.Interfaces;

namespace Ordlist.Business.Services;

/// <summary>Trang chủ và báo cáo, chỉ dành cho Chủ quán. Mọi hàm đều đọc lại người thực hiện từ CSDL.</summary>
public class BaoCaoService
{
    public const int SoMonTrangChu = 6;
    public const int SoNgayToiDa = 1100; // khoảng 3 năm

    private readonly IBaoCaoRepository _baoCao;
    private readonly ICaLamRepository _caLam;
    private readonly INguoiDungRepository _nguoiDung;

    public BaoCaoService(IBaoCaoRepository baoCao, ICaLamRepository caLam, INguoiDungRepository nguoiDung)
    {
        _baoCao = baoCao;
        _caLam = caLam;
        _nguoiDung = nguoiDung;
    }

    /// <summary>Hôm nay theo giờ máy chủ CSDL, để mọi máy trong quán thấy cùng một ngày.</summary>
    public HomNay LayHomNay(int maNguoiThucHien)
    {
        YeuCauChuQuan(maNguoiThucHien);
        return _baoCao.LayHomNay();
    }

    /// <summary>Số liệu biểu đồ của trang chủ, <paramref name="soNgay"/> ngày gần nhất tính cả hôm nay.</summary>
    public (HomNay HomNay, SoLieuTongQuan SoLieu) LayTrangChu(int maNguoiThucHien, int soNgay)
    {
        var homNay = LayHomNay(maNguoiThucHien);
        return (homNay, _baoCao.LayTongQuan(homNay.Nay.Ngay.AddDays(1 - soNgay), homNay.Nay.Ngay, SoMonTrangChu));
    }

    /// <summary>Tên quán để ghi ở đầu file Excel.</summary>
    public string LayTenQuan(int maNguoiThucHien)
    {
        YeuCauChuQuan(maNguoiThucHien);
        return _baoCao.LayTenQuan();
    }

    public IReadOnlyList<DoanhThuNgay> LayDoanhThuNgay(int maNguoiThucHien, DateOnly tuNgay, DateOnly denNgay)
    {
        KiemTra(maNguoiThucHien, tuNgay, denNgay);
        return _baoCao.LayDoanhThuNgay(tuNgay, denNgay);
    }

    public IReadOnlyList<MonBanChay> LayMonBanChay(int maNguoiThucHien, DateOnly tuNgay, DateOnly denNgay)
    {
        KiemTra(maNguoiThucHien, tuNgay, denNgay);
        return _baoCao.LayMonBanChay(tuNgay, denNgay);
    }

    public IReadOnlyList<DoanhThuNhanVien> LayDoanhThuNhanVien(int maNguoiThucHien, DateOnly tuNgay, DateOnly denNgay)
    {
        KiemTra(maNguoiThucHien, tuNgay, denNgay);
        return _baoCao.LayDoanhThuNhanVien(tuNgay, denNgay);
    }

    public IReadOnlyList<DonHuy> LayDonHuy(int maNguoiThucHien, DateOnly tuNgay, DateOnly denNgay)
    {
        KiemTra(maNguoiThucHien, tuNgay, denNgay);
        return _baoCao.LayDonHuy(tuNgay, denNgay);
    }

    public (IReadOnlyList<CaLam> Ca, ThuNgoaiCa NgoaiCa) LayCaLam(int maNguoiThucHien, DateOnly tuNgay, DateOnly denNgay)
    {
        KiemTra(maNguoiThucHien, tuNgay, denNgay);
        return (_caLam.LayTheoNgay(tuNgay, denNgay), _caLam.LayThuNgoaiCa(tuNgay, denNgay));
    }

    /// <summary>Câu báo lỗi nếu khoảng ngày không dùng được, null nếu hợp lệ.</summary>
    public static string? KiemTraKhoangNgay(DateOnly tuNgay, DateOnly denNgay)
    {
        if (tuNgay > denNgay)
            return "Từ ngày phải trước hoặc trùng Đến ngày.";
        return denNgay.DayNumber - tuNgay.DayNumber >= SoNgayToiDa ? "Mỗi lần chỉ xem được tối đa khoảng 3 năm." : null;
    }

    private void KiemTra(int maNguoiThucHien, DateOnly tuNgay, DateOnly denNgay)
    {
        YeuCauChuQuan(maNguoiThucHien);
        if (KiemTraKhoangNgay(tuNgay, denNgay) is { } loi)
            throw new ArgumentException(loi);
    }

    private void YeuCauChuQuan(int maNguoiThucHien)
    {
        if (_nguoiDung.LayTheoMa(maNguoiThucHien) is not { VaiTro: VaiTro.ChuQuan, TrangThai: true })
            throw new KhongDuQuyenException("Chỉ chủ quán đang hoạt động mới xem được trang chủ và báo cáo.");
    }
}
