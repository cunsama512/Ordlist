using System.Globalization;
using Ordlist.Core.Enums;

namespace Ordlist.Core.Entities;

public class GiamGia
{
    public int MaGiamGia { get; set; }
    public string MaCode { get; set; } = string.Empty;
    public string TenGiamGia { get; set; } = string.Empty;
    public PhamViGiam PhamVi { get; set; }
    public LoaiGiaTri Loai { get; set; }
    public decimal GiaTri { get; set; }

    /// <summary>Số tiền giảm nhiều nhất, chỉ dùng khi giảm theo phần trăm. Null là không giới hạn.</summary>
    public decimal? GiamToiDa { get; set; }

    /// <summary>Vẫn dùng được trong cả ngày này. Null là không hết hạn.</summary>
    public DateOnly? NgayHetHan { get; set; }

    /// <summary>Tiền món (chưa giảm, chưa phụ phí và VAT) ít nhất để dùng được mã. 0 là đơn nào cũng dùng được.</summary>
    public decimal DonToiThieu { get; set; }

    /// <summary>CSDL tính lúc đọc, theo ngày của máy chủ, nên không phụ thuộc đồng hồ từng máy.</summary>
    public bool DaHetHan { get; set; }

    public bool TrangThai { get; set; } = true;

    /// <summary>Null là dùng được cho đơn có tiền món này, ngược lại là câu giải thích cho người dùng.</summary>
    public string? LyDoKhongDung(decimal tamTinh)
    {
        if (!TrangThai)
            return $"Mã {MaCode} đã tắt.";
        if (DaHetHan)
            return $"Mã {MaCode} đã hết hạn.";
        return tamTinh < DonToiThieu
            ? $"Mã {MaCode} chỉ dùng cho đơn từ {DonToiThieu.ToString("#,##0", CultureInfo.GetCultureInfo("vi-VN"))} đ tiền món."
            : null;
    }

    /// <summary>Phiên bản lúc đọc từ CSDL, dùng để phát hiện máy khác đã sửa.</summary>
    public byte[] PhienBan { get; set; } = [];
}
