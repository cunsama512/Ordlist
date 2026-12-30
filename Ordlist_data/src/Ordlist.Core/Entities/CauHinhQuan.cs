namespace Ordlist.Core.Entities;

/// <summary>Dòng duy nhất của bảng CauHinh. Ảnh và mẫu hóa đơn nằm trong CSDL để mọi máy trong quán dùng chung.</summary>
public class CauHinhQuan
{
    /// <summary>Đánh dấu thông tin mẫu của script, để nhắc Chủ quán nhập thông tin thật.</summary>
    public const string DauMau = "[MẪU]";

    public string TenQuan { get; set; } = string.Empty;

    /// <summary>Câu giới thiệu hiện dưới tên quán ở màn hình đăng nhập, rỗng nếu quán không dùng.</summary>
    public string Slogan { get; set; } = string.Empty;

    public string DiaChi { get; set; } = string.Empty;
    public string DienThoai { get; set; } = string.Empty;

    /// <summary>Ảnh PNG hoặc JPG, null nếu chưa có.</summary>
    public byte[]? LogoAnh { get; set; }

    /// <summary>Ảnh QR nhận chuyển khoản, null nếu chưa có.</summary>
    public byte[]? AnhQR { get; set; }

    /// <summary>Mẫu Word .docx riêng của quán, null thì dùng mẫu có sẵn của app.</summary>
    public byte[]? MauHoaDon { get; set; }

    /// <summary>Lời nhắn in ở cuối hóa đơn, có thể nhiều dòng, rỗng thì bỏ.</summary>
    public string GhiChuCuoi { get; set; } = string.Empty;

    /// <summary>Máy Thu ngân kêu khi Phục vụ lưu đơn mới.</summary>
    public bool AmBaoDonMoi { get; set; } = true;

    public string? ThuMucXuat { get; set; }
    public decimal VatMacDinh { get; set; } = 10;

    /// <summary>Phiên bản lúc đọc từ CSDL, dùng để phát hiện máy khác đã sửa.</summary>
    public byte[] PhienBan { get; set; } = [];

    public bool ConThongTinMau => TenQuan.Contains(DauMau) || DiaChi.Contains(DauMau);
}
