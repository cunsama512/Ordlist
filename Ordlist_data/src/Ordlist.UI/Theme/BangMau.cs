namespace Ordlist.UI.Theme;

/// <summary>Bộ màu theo vai trò. Màn hình nào cũng lấy màu ở đây, không ghi màu cứng trong form.</summary>
public sealed record BangMau
{
    /// <summary>Nền của trang.</summary>
    public required Color Nen { get; init; }
    /// <summary>Nền của thẻ, bảng, hộp thoại.</summary>
    public required Color NenThe { get; init; }
    /// <summary>Nền ô nhập.</summary>
    public required Color OChu { get; init; }
    public required Color Chu { get; init; }
    public required Color ChuPhu { get; init; }
    /// <summary>Đường kẻ mảnh giữa các dòng và quanh thẻ.</summary>
    public required Color Vien { get; init; }
    /// <summary>Viền ô nhập và nút, đậm hơn đường kẻ để thấy rõ chỗ bấm.</summary>
    public required Color VienO { get; init; }
    public required Color NhanManh { get; init; }
    public required Color ChuTrenNhanManh { get; init; }
    public required Color ChuNhanManh { get; init; }
    /// <summary>Nền nhạt cùng tông nhấn mạnh: dòng đang chọn, tiêu đề bảng, nút phụ khi trỏ chuột.</summary>
    public required Color NenNhat { get; init; }
    public required Color NenKhoa { get; init; }
    public required Color ChuKhoa { get; init; }
    /// <summary>Thanh và cột biểu đồ.</summary>
    public required Color BieuDo { get; init; }
    /// <summary>Phần rãnh còn trống phía sau thanh biểu đồ.</summary>
    public required Color Ranh { get; init; }
    public required Color NenMenu { get; init; }
    public required Color ChuMenu { get; init; }
    public required Color MenuDangChon { get; init; }
    /// <summary>Nửa bên trái của màn hình đăng nhập.</summary>
    public required Color NenGioiThieu { get; init; }
    public required Color Loi { get; init; }
    /// <summary>Nền dòng đơn chưa thu tiền. Ba màu nền này đủ nhạt để chữ Chu và Loi vẫn đọc rõ.</summary>
    public required Color NenChuaThu { get; init; }
    public required Color NenDonCu { get; init; }
    public required Color NenDangGiao { get; init; }

    public static readonly BangMau Sang = new()
    {
        Nen = Ma(0xEFF5FD),
        NenThe = Color.White,
        OChu = Color.White,
        Chu = Ma(0x172B4D),
        ChuPhu = Ma(0x51607A),
        Vien = Ma(0xDCE5F2),
        VienO = Ma(0xC4D1E4),
        NhanManh = Ma(0x1463D8),
        ChuTrenNhanManh = Color.White,
        ChuNhanManh = Ma(0x1463D8),
        NenNhat = Ma(0xE6EFFC),
        NenKhoa = Ma(0xF4F5F7),
        ChuKhoa = Ma(0x667085),
        BieuDo = Ma(0x1463D8),
        Ranh = Ma(0xE9F0FA),
        NenMenu = Ma(0xDDEAFB),
        ChuMenu = Ma(0x33507D),
        MenuDangChon = Color.White,
        NenGioiThieu = Ma(0xCFE1FB),
        Loi = Ma(0xB42318),
        NenChuaThu = Ma(0xFFF0CC),
        NenDonCu = Ma(0xFCDEDA),
        NenDangGiao = Ma(0xCDE2FD)
    };

    public static readonly BangMau Toi = new()
    {
        Nen = Ma(0x0F1826),
        NenThe = Ma(0x19253A),
        OChu = Ma(0x131E30),
        Chu = Ma(0xE9EFF9),
        ChuPhu = Ma(0xA6B5CD),
        Vien = Ma(0x2B3A54),
        VienO = Ma(0x4A5C7C),
        NhanManh = Ma(0x1D66D6),
        ChuTrenNhanManh = Color.White,
        ChuNhanManh = Ma(0x8DBAFF),
        NenNhat = Ma(0x243652),
        NenKhoa = Ma(0x1F2B40),
        ChuKhoa = Ma(0x9AA9C1),
        BieuDo = Ma(0x5C9BF5),
        Ranh = Ma(0x26354E),
        NenMenu = Ma(0x131E30),
        ChuMenu = Ma(0xB4C3DB),
        MenuDangChon = Ma(0x24406E),
        NenGioiThieu = Ma(0x172B4E),
        Loi = Ma(0xFFB4A8),
        NenChuaThu = Ma(0x4A3B1E),
        NenDonCu = Ma(0x522A33),
        NenDangGiao = Ma(0x1F4473)
    };

    private static Color Ma(int rgb) => Color.FromArgb(255, Color.FromArgb(rgb));
}
