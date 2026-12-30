namespace Ordlist.Core.Entities;

// Mỗi record khớp một thủ tục trong database/cap_nhat/05_bao_cao_ca.sql và 06_doanh_thu_truoc_vat.sql, công thức tính nằm cả ở đó.

public sealed record DoanhThuNgay(
    DateOnly Ngay, int SoDon, decimal TienMon, decimal TienGiam, decimal PhuPhi, decimal TienVat, decimal LamTron, decimal DoanhThu,
    decimal DoanhThuTruocVat);

/// <summary>TienMon chưa trừ giảm giá và chưa có VAT. Món bán trong combo tính theo phần tiền combo chia cho món đó.</summary>
public sealed record MonBanChay(
    string KyHieu, string TenMonAn, string TenDanhMuc, string DonViTinh, int SoLuong, int SoLuongTrongCombo, decimal TienMon);

public sealed record DoanhThuNhanVien(
    string HoTen, string VaiTro, int SoDonLap, decimal DoanhThuLap, int SoDonThu, decimal DoanhThuThu,
    decimal TienMat, decimal ChuyenKhoan, decimal The, int SoDonHuy);

/// <summary>TienHoan lớn hơn 0 khi khách đã trả tiền trước lúc hủy.</summary>
public sealed record DonHuy(
    string SoDon, string LoaiDon, DateTime NgayDat, DateTime NgayHuy, string NguoiLap, string NguoiHuy, string LyDoHuy,
    decimal GiaTriDon, string HinhThuc, decimal TienHoan, string HinhThucHoan);

public sealed record TongNgay(DateOnly Ngay, int SoDon, decimal DoanhThu, int SoDonHuy, decimal TienHoan, decimal TienVat)
{
    public decimal DoanhThuTruocVat => DoanhThu - TienVat;

    public decimal TrungBinhDon => SoDon == 0 ? 0 : Math.Round(DoanhThu / SoDon, MidpointRounding.AwayFromZero);
}

public sealed record HomNay(TongNgay Nay, TongNgay HomQua);

/// <summary>Một cột hoặc thanh trên biểu đồ. SoLuong là số đơn, riêng nhóm món là số phần món.</summary>
public sealed record MucDoanhThu(string Ten, int SoLuong, decimal Tien);

/// <summary>TheoGio có đủ 24 mục, TheoThu có đủ 7 mục bắt đầu từ Thứ hai.</summary>
public sealed record SoLieuTongQuan(
    IReadOnlyList<MucDoanhThu> TheoGio,
    IReadOnlyList<DoanhThuNgay> TheoNgay,
    IReadOnlyList<MucDoanhThu> TheoThu,
    IReadOnlyList<MucDoanhThu> TheoLoaiDon,
    IReadOnlyList<MucDoanhThu> TheoNhomMon,
    IReadOnlyList<MonBanChay> MonBanChay);

/// <summary>Tiền đã thu khi người thu chưa mở ca.</summary>
public sealed record ThuNgoaiCa(int SoDon, decimal DoanhThu, decimal TienMat);
