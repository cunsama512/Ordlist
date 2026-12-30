using Ordlist.Core.Entities;
using Ordlist.Core.Enums;

namespace Ordlist.Business.Reports;

public enum KieuCot
{
    Chu,
    So,
    Tien,
    Ngay,
    NgayGio
}

/// <param name="Rong">Độ rộng tính theo ký tự, dùng cho cả bảng trên màn hình và cột Excel.</param>
public sealed record CotBaoCao(string Ten, KieuCot Kieu, int Rong);

/// <summary>
/// Một báo cáo dạng bảng. Màn hình và file Excel cùng lấy từ đây nên luôn giống nhau.
/// Tong là dòng cộng cuối bảng, null thì không có.
/// </summary>
public sealed record BangBaoCao(
    string Ten, IReadOnlyList<CotBaoCao> Cot, IReadOnlyList<object?[]> Dong, object?[]? Tong, string GhiChu)
{
    public static BangBaoCao DoanhThuNgay(IReadOnlyList<DoanhThuNgay> ds) => new(
        "Doanh thu theo ngày",
        [
            new("Ngày", KieuCot.Ngay, 13), new("Số đơn", KieuCot.So, 9), new("Tiền món", KieuCot.Tien, 15),
            new("Giảm giá", KieuCot.Tien, 13), new("Phụ phí", KieuCot.Tien, 13), new("Làm tròn", KieuCot.Tien, 11),
            new("Doanh thu trước VAT", KieuCot.Tien, 20), new("VAT", KieuCot.Tien, 13), new("Doanh thu gồm VAT", KieuCot.Tien, 19)
        ],
        ds.Select(d => new object?[] { d.Ngay, d.SoDon, d.TienMon, d.TienGiam, d.PhuPhi, d.LamTron, d.DoanhThuTruocVat, d.TienVat, d.DoanhThu }).ToList(),
        ["Tổng cộng", ds.Sum(d => d.SoDon), ds.Sum(d => d.TienMon), ds.Sum(d => d.TienGiam), ds.Sum(d => d.PhuPhi),
            ds.Sum(d => d.LamTron), ds.Sum(d => d.DoanhThuTruocVat), ds.Sum(d => d.TienVat), ds.Sum(d => d.DoanhThu)],
        "Doanh thu trước VAT = tiền món - giảm giá + phụ phí + làm tròn. VAT là tiền thu hộ để nộp thuế. Tính theo ngày thanh toán, không gồm đơn đã hủy.");

    public static BangBaoCao MonBanChay(IReadOnlyList<MonBanChay> ds) => new(
        "Món bán chạy",
        [
            new("Hạng", KieuCot.So, 7), new("Mã món", KieuCot.Chu, 10), new("Tên món", KieuCot.Chu, 32),
            new("Nhóm món", KieuCot.Chu, 22), new("Đơn vị", KieuCot.Chu, 9), new("Số lượng", KieuCot.So, 11),
            new("Trong combo", KieuCot.So, 13), new("Tiền món", KieuCot.Tien, 16)
        ],
        ds.Select((d, i) => new object?[] { i + 1, d.KyHieu, d.TenMonAn, d.TenDanhMuc, d.DonViTinh, d.SoLuong, d.SoLuongTrongCombo, d.TienMon }).ToList(),
        [null, null, "Tổng cộng", null, null, ds.Sum(d => d.SoLuong), ds.Sum(d => d.SoLuongTrongCombo), ds.Sum(d => d.TienMon)],
        "Tiền món chưa trừ giảm giá, chưa gồm phụ phí và VAT. Món bán trong combo tính theo giá combo đã chia cho từng món.");

    public static BangBaoCao DoanhThuNhanVien(IReadOnlyList<DoanhThuNhanVien> ds) => new(
        "Doanh thu theo nhân viên",
        [
            new("Nhân viên", KieuCot.Chu, 24), new("Vai trò", KieuCot.Chu, 11), new("Đơn đã lập", KieuCot.So, 11),
            new("Doanh thu đơn đã lập", KieuCot.Tien, 21), new("Đơn đã thu", KieuCot.So, 11), new("Tiền đã thu", KieuCot.Tien, 15),
            new("Tiền mặt", KieuCot.Tien, 14), new("Chuyển khoản", KieuCot.Tien, 14), new("Thẻ", KieuCot.Tien, 13),
            new("Đơn đã hủy", KieuCot.So, 11)
        ],
        ds.Select(d => new object?[] { d.HoTen, d.VaiTro, d.SoDonLap, d.DoanhThuLap, d.SoDonThu, d.DoanhThuThu, d.TienMat, d.ChuyenKhoan, d.The, d.SoDonHuy }).ToList(),
        ["Tổng cộng", null, ds.Sum(d => d.SoDonLap), ds.Sum(d => d.DoanhThuLap), ds.Sum(d => d.SoDonThu), ds.Sum(d => d.DoanhThuThu),
            ds.Sum(d => d.TienMat), ds.Sum(d => d.ChuyenKhoan), ds.Sum(d => d.The), ds.Sum(d => d.SoDonHuy)],
        "Người lập đơn và người thu tiền có thể khác nhau, nên mỗi đơn được tính một lần ở mỗi nhóm cột. Đừng cộng hai nhóm lại.");

    public static BangBaoCao DonHuy(IReadOnlyList<DonHuy> ds) => new(
        "Đơn bị hủy",
        [
            new("Số đơn", KieuCot.Chu, 16), new("Loại đơn", KieuCot.Chu, 11), new("Lập lúc", KieuCot.NgayGio, 17),
            new("Hủy lúc", KieuCot.NgayGio, 17), new("Người lập", KieuCot.Chu, 20), new("Người hủy", KieuCot.Chu, 20),
            new("Lý do", KieuCot.Chu, 30), new("Giá trị đơn", KieuCot.Tien, 14), new("Đã trả bằng", KieuCot.Chu, 15),
            new("Tiền trả lại khách", KieuCot.Tien, 18), new("Trả lại bằng", KieuCot.Chu, 15)
        ],
        ds.Select(d => new object?[] { d.SoDon, TenLoaiDon(d.LoaiDon), d.NgayDat, d.NgayHuy, d.NguoiLap, d.NguoiHuy, d.LyDoHuy,
            d.GiaTriDon, d.HinhThuc.Length == 0 ? "Chưa thanh toán" : TenHinhThuc(d.HinhThuc), d.TienHoan, TenHinhThuc(d.HinhThucHoan) }).ToList(),
        [$"{ds.Count} đơn", null, null, null, null, null, null, ds.Sum(d => d.GiaTriDon), null, ds.Sum(d => d.TienHoan), null],
        "Lọc theo ngày hủy. Các đơn này đã được trừ khỏi doanh thu.");

    public static BangBaoCao CaLam(IReadOnlyList<CaLam> ds, ThuNgoaiCa ngoaiCa) => new(
        "Ca làm",
        [
            new("Thu ngân", KieuCot.Chu, 22), new("Mở ca", KieuCot.NgayGio, 17), new("Chốt ca", KieuCot.NgayGio, 17),
            new("Số đơn", KieuCot.So, 8), new("Doanh thu", KieuCot.Tien, 14), new("Tiền đầu ca", KieuCot.Tien, 13),
            new("Tiền mặt thu", KieuCot.Tien, 13), new("Trả lại khách", KieuCot.Tien, 13), new("Phải có", KieuCot.Tien, 13),
            new("Đếm được", KieuCot.Tien, 13), new("Chênh lệch", KieuCot.Tien, 12), new("Lý do lệch", KieuCot.Chu, 28)
        ],
        ds.Select(c => new object?[] { c.TenThuNgan, c.MoLuc, (object?)c.DongLuc ?? "Đang mở", c.SoDon, c.DoanhThu, c.TienDauCa,
            c.TienMatThu, c.TienMatHoan, c.TienDuKien, c.TienDem, c.ChenhLech, c.LyDoLech }).ToList(),
        null,
        ngoaiCa.SoDon == 0
            ? "Lọc theo ngày mở ca. Phải có = tiền đầu ca + tiền mặt thu - tiền mặt trả lại khách vì hủy đơn (trả bằng chuyển khoản thì không trừ)."
            : $"Có {ngoaiCa.SoDon} đơn được thu khi chưa mở ca, tổng {SoViet(ngoaiCa.DoanhThu)} đ (tiền mặt {SoViet(ngoaiCa.TienMat)} đ), không nằm trong ca nào.");

    /// <param name="toiDa">Số dòng nhiều nhất mỗi lần xem, để báo khi danh sách bị cắt.</param>
    public static BangBaoCao NhatKy(IReadOnlyList<DongNhatKy> ds, int toiDa) => new(
        "Nhật ký",
        [
            new("Lúc", KieuCot.NgayGio, 17), new("Người làm", KieuCot.Chu, 20), new("Thao tác", KieuCot.Chu, 20),
            new("Đối tượng", KieuCot.Chu, 30), new("Trước", KieuCot.Chu, 28), new("Sau", KieuCot.Chu, 28), new("Lý do, ghi chú", KieuCot.Chu, 30)
        ],
        ds.Select(d => new object?[] { d.Luc, d.TenNguoi, d.Loai.TenHienThi(), d.DoiTuong, d.GiaTriCu, d.GiaTriMoi, d.LyDo }).ToList(),
        null,
        ds.Count < toiDa
            ? $"{ds.Count} dòng, mới nhất ở trên. Rê chuột vào ô bị cắt để xem đủ chữ. Nhật ký không sửa hay xóa được."
            : $"Chỉ hiện {toiDa} dòng mới nhất. Hãy chọn khoảng ngày ngắn hơn để xem các dòng cũ.");

    public static string TenLoaiDon(string ma) => ma switch
    {
        "TaiCho" => "Tại chỗ",
        "MangDi" => "Mang đi",
        "GiaoHang" => "Giao hàng",
        _ => ma
    };

    public static string TenHinhThuc(string ma) => ma switch
    {
        "TienMat" => "Tiền mặt",
        "ChuyenKhoan" => "Chuyển khoản",
        "The" => "Thẻ",
        _ => ma
    };

    private static string SoViet(decimal so) =>
        so.ToString("N0", new System.Globalization.NumberFormatInfo { NumberGroupSeparator = "." });
}
