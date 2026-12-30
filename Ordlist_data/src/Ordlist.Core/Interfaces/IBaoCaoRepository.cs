using Ordlist.Core.Entities;

namespace Ordlist.Core.Interfaces;

/// <summary>Số liệu báo cáo. Ngày đầu và ngày cuối đều được tính vào.</summary>
public interface IBaoCaoRepository
{
    string LayTenQuan();
    HomNay LayHomNay();
    SoLieuTongQuan LayTongQuan(DateOnly tuNgay, DateOnly denNgay, int soMonBanChay);
    IReadOnlyList<DoanhThuNgay> LayDoanhThuNgay(DateOnly tuNgay, DateOnly denNgay);
    IReadOnlyList<MonBanChay> LayMonBanChay(DateOnly tuNgay, DateOnly denNgay, int? soDong = null);
    IReadOnlyList<DoanhThuNhanVien> LayDoanhThuNhanVien(DateOnly tuNgay, DateOnly denNgay);
    IReadOnlyList<DonHuy> LayDonHuy(DateOnly tuNgay, DateOnly denNgay);
}
