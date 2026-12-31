using System.Text.RegularExpressions;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Interfaces;

namespace Ordlist.Business.Services;

/// <summary>Mã giảm giá và phụ phí. Chỉ Chủ quán quản lý; màn hình lên đơn chỉ đọc những khoản đang dùng.</summary>
public partial class KhuyenMaiService(IKhuyenMaiRepository repository, KiemTraQuyen quyen)
{
    private const string TenMuc = "mục Khuyến mãi và phụ phí";

    public IReadOnlyList<GiamGia> LayMaDangDung() => 
        repository.LayGiamGia().Where(g => g is { TrangThai: true, DaHetHan: false }).ToList();

    /// <summary>
    /// Đọc lại mã từ CSDL rồi kiểm tra còn bật, còn hạn và đủ mức tối thiểu. Gọi ngay trước khi thanh toán,
    /// vì mã có thể vừa bị tắt hoặc hết hạn. Null là dùng được, ngược lại là câu báo cho người dùng.
    /// </summary>
    public string? KiemTraMa(int maGiamGia, decimal tamTinh) =>
        repository.LayGiamGia().FirstOrDefault(g => g.MaGiamGia == maGiamGia) is { } ma
            ? ma.LyDoKhongDung(tamTinh)
            : "Không tìm thấy mã giảm giá này.";

    public IReadOnlyList<PhuPhi> LayPhuPhiDangDung() => repository.LayPhuPhi().Where(p => p.TrangThai).ToList();

    public IReadOnlyList<GiamGia> LayTatCaMa(int maNguoiThucHien)
    {
        quyen.YeuCau(maNguoiThucHien, TenMuc, VaiTro.ChuQuan);
        return repository.LayGiamGia();
    }

    public IReadOnlyList<PhuPhi> LayTatCaPhuPhi(int maNguoiThucHien)
    {
        quyen.YeuCau(maNguoiThucHien, TenMuc, VaiTro.ChuQuan);
        return repository.LayPhuPhi();
    }

    /// <summary>Thêm khi MaGiamGia = 0, ngược lại là sửa (không đổi được MaCode). Trả về null nếu thành công.</summary>
    public LoiNhapLieu? LuuGiamGia(int maNguoiThucHien, GiamGia g)
    {
        quyen.YeuCau(maNguoiThucHien, TenMuc, VaiTro.ChuQuan);

        g.MaCode = g.MaCode.Trim().ToUpperInvariant();
        g.TenGiamGia = g.TenGiamGia.Trim();
        if (!MauMaCode().IsMatch(g.MaCode))
            return new("Mã dài 3 đến 30 ký tự, chỉ gồm chữ không dấu, số và các dấu _ -", nameof(g.MaCode));
        if (g.TenGiamGia.Length is 0 or > 120)
            return new("Vui lòng nhập tên khuyến mãi (tối đa 120 ký tự).", nameof(g.TenGiamGia));
        if (KiemTraGiaTri(g.Loai, g.GiaTri) is { } loi)
            return loi;
        if (g.Loai == LoaiGiaTri.SoTien)
            g.GiamToiDa = null;
        if (g.GiamToiDa is { } toiDa && (toiDa <= 0 || toiDa != decimal.Truncate(toiDa)))
            return new("Mức giảm tối đa phải là số tiền lớn hơn 0, hoặc để trống.", nameof(g.GiamToiDa));

        if (g.DonToiThieu < 0 || g.DonToiThieu != decimal.Truncate(g.DonToiThieu))
            return new("Đơn tối thiểu phải là số tiền từ 0 trở lên, hoặc để trống.", nameof(g.DonToiThieu));
        // Mã đang tắt thì cho lưu, để vẫn tắt được mã đã hết hạn.
        if (g.TrangThai && g.NgayHetHan < DateOnly.FromDateTime(DateTime.Today))
            return new("Ngày hết hạn đã qua. Hãy sửa ngày hết hạn hoặc tắt mã.", nameof(g.NgayHetHan));

        return (g.MaGiamGia == 0 ? repository.ThemGiamGia(g, maNguoiThucHien) : repository.SuaGiamGia(g, maNguoiThucHien)) switch
        {
            KetQuaGhi.BiTrung => new("Mã này đã có. Hãy dùng mã khác hoặc bật lại mã cũ.", nameof(g.MaCode)),
            KetQuaGhi.NguoiKhacDaSua => LoiNhapLieu.NguoiKhacDaSua,
            _ => null
        };
    }

    /// <summary>Thêm khi MaPhuPhi = 0, ngược lại là sửa. Trả về null nếu thành công.</summary>
    public LoiNhapLieu? LuuPhuPhi(int maNguoiThucHien, PhuPhi p)
    {
        quyen.YeuCau(maNguoiThucHien, TenMuc, VaiTro.ChuQuan);

        p.TenPhuPhi = p.TenPhuPhi.Trim();
        if (p.TenPhuPhi.Length is 0 or > 120)
            return new("Vui lòng nhập tên phụ phí (tối đa 120 ký tự).", nameof(p.TenPhuPhi));
        if (KiemTraGiaTri(p.Loai, p.GiaTri) is { } loi)
            return loi;
        if (p.Nhom == NhomPhuPhi.GiaoHang)
            p.ApDung = LoaiDonApDung.GiaoHang;
        if ((p.ApDung & LoaiDonApDung.TatCa) == LoaiDonApDung.KhongCo)
            return new("Hãy chọn ít nhất một loại đơn được thu phụ phí này.", nameof(p.ApDung));

        if (p.MaPhuPhi != 0)
            return repository.SuaPhuPhi(p, maNguoiThucHien) == KetQuaGhi.NguoiKhacDaSua ? LoiNhapLieu.NguoiKhacDaSua : null;
        repository.ThemPhuPhi(p, maNguoiThucHien);
        return null;
    }

    private static LoiNhapLieu? KiemTraGiaTri(LoaiGiaTri loai, decimal giaTri) => loai switch
    {
        LoaiGiaTri.PhanTram when giaTri is <= 0 or > 100 =>
            new("Phần trăm phải lớn hơn 0, không quá 100 và tối đa 2 chữ số lẻ.", nameof(GiamGia.GiaTri)),
        LoaiGiaTri.SoTien when giaTri <= 0 || giaTri != decimal.Truncate(giaTri) =>
            new("Số tiền phải là số nguyên lớn hơn 0, ví dụ 20.000.", nameof(GiamGia.GiaTri)),
        _ => null
    };

    [GeneratedRegex(@"\A[A-Z0-9_\-]{3,30}\z")]
    private static partial Regex MauMaCode();
}
