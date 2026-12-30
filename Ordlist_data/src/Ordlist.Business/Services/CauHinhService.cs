using System.IO.Compression;
using System.Text.RegularExpressions;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.Core.Interfaces;

namespace Ordlist.Business.Services;

/// <summary>Thông tin quán, VAT, ảnh, mẫu hóa đơn và sao lưu. Ai cũng đọc được thông tin quán, chỉ Chủ quán được đổi.</summary>
public partial class CauHinhService(ICauHinhRepository repository, ISaoLuuRepository saoLuuRepository, KiemTraQuyen quyen)
{
    public const int DungLuongToiDa = 5 * 1024 * 1024;
    public const int SoBanTuDong = 30;
    private const string TenMuc = "mục Cài đặt";

    public CauHinhQuan Lay() => repository.Lay();

    /// <summary>Lưu cả ảnh và mẫu hóa đơn vào CSDL. Trả về null nếu thành công.</summary>
    public LoiNhapLieu? Luu(int maNguoiThucHien, CauHinhQuan c)
    {
        YeuCauChuQuan(maNguoiThucHien);

        c.TenQuan = c.TenQuan.Trim();
        c.DiaChi = c.DiaChi.Trim();
        c.DienThoai = DauTrongSo().Replace(c.DienThoai, string.Empty);
        if (c.TenQuan.Length is 0 or > 150)
            return new("Vui lòng nhập tên quán (tối đa 150 ký tự).", nameof(c.TenQuan));
        if (c.DiaChi.Length is 0 or > 250)
            return new("Vui lòng nhập địa chỉ quán (tối đa 250 ký tự).", nameof(c.DiaChi));
        if (!MauDienThoaiQuan().IsMatch(c.DienThoai))
            return new("Điện thoại quán phải có 8 đến 11 chữ số.", nameof(c.DienThoai));
        if (c.VatMacDinh is < 0 or > 100)
            return new("VAT phải từ 0 đến 100, tối đa 2 chữ số lẻ.", nameof(c.VatMacDinh));
        c.Slogan = c.Slogan.Trim();
        if (c.Slogan.Length > 100)
            return new("Slogan tối đa 100 ký tự.", nameof(c.Slogan));
        c.GhiChuCuoi = c.GhiChuCuoi.Trim();
        if (c.GhiChuCuoi.Length > 500)
            return new("Lời nhắn cuối hóa đơn tối đa 500 ký tự.", nameof(c.GhiChuCuoi));
        if (!LaAnhHopLe(c.LogoAnh))
            return new("Logo phải là ảnh PNG hoặc JPG, tối đa 5 MB.", nameof(c.LogoAnh));
        if (!LaAnhHopLe(c.AnhQR))
            return new("Ảnh QR phải là ảnh PNG hoặc JPG, tối đa 5 MB.", nameof(c.AnhQR));
        if (c.MauHoaDon is not null && !LaDocxHopLe(c.MauHoaDon))
            return new("Mẫu hóa đơn phải là tệp Word .docx mở được, tối đa 5 MB.", nameof(c.MauHoaDon));

        return repository.Luu(c, maNguoiThucHien) == KetQuaGhi.NguoiKhacDaSua ? LoiNhapLieu.NguoiKhacDaSua : null;
    }

    /// <summary>Tệp nằm trên máy chạy SQL Server, không phải trên máy đang mở app. DanhSach null là máy này chỉ được sao lưu.</summary>
    public (string May, string ThuMuc, DateTime? LanTuDong, IReadOnlyList<BanSaoLuu>? DanhSach) LayBanSaoLuu(int maNguoiThucHien)
    {
        YeuCauChuQuan(maNguoiThucHien);
        var (may, thuMuc) = saoLuuRepository.LayNoiLuu();
        return (may, thuMuc, saoLuuRepository.LayLanTuDongGanNhat(), saoLuuRepository.CoQuyenPhucHoi() ? saoLuuRepository.LayDanhSach() : null);
    }

    /// <summary>Các máy sẽ bị ngắt kết nối nếu phục hồi bây giờ.</summary>
    public IReadOnlyList<string> LayMayDangNoi(int maNguoiThucHien)
    {
        YeuCauChuQuan(maNguoiThucHien);
        return saoLuuRepository.LayMayDangNoi();
    }

    public string SaoLuu(int maNguoiThucHien)
    {
        YeuCauChuQuan(maNguoiThucHien);
        return saoLuuRepository.SaoLuu();
    }

    /// <summary>
    /// Gọi sau khi đã chốt ca xong. Không ném lỗi, để sao lưu hỏng không làm hỏng việc chốt ca; màn hình chỉ cần hiện ThongBao.
    /// Có thể mất vài phút, nên chạy nền và chờ xong mới cho đóng app.
    /// </summary>
    public KetQuaSaoLuu SaoLuuKhiChotCa(int maNguoiThucHien)
    {
        try
        {
            quyen.YeuCau(maNguoiThucHien, "tự sao lưu", VaiTro.ChuQuan, VaiTro.ThuNgan);
            return new(true, $"Đã tự sao lưu vào tệp {saoLuuRepository.SaoLuuTuDong(SoBanTuDong)} trên máy chủ dữ liệu.");
        }
        catch (Exception ex) when (ex is LoiCsdlException or KhongDuQuyenException)
        {
            return new(false, $"Ca đã chốt xong, nhưng CHƯA sao lưu được dữ liệu. {ex.Message} Hãy báo Chủ quán.");
        }
    }

    /// <summary>
    /// Thay toàn bộ dữ liệu hiện tại. Màn hình phải hỏi xác nhận trước khi gọi và cho đăng nhập lại sau đó,
    /// vì tài khoản đang dùng có thể khác trong bản cũ. Trả về tên bản sao lưu dữ liệu ngay trước khi phục hồi.
    /// </summary>
    public string PhucHoi(int maNguoiThucHien, string tenTep)
    {
        YeuCauChuQuan(maNguoiThucHien);
        return saoLuuRepository.PhucHoi(tenTep, maNguoiThucHien);
    }

    private void YeuCauChuQuan(int ma) => quyen.YeuCau(ma, TenMuc, VaiTro.ChuQuan);

    /// <summary>Nhận biết ảnh theo nội dung, không tin phần đuôi của tên tệp. Null là chưa đặt ảnh, cũng hợp lệ.</summary>
    private static bool LaAnhHopLe(byte[]? anh) =>
        anh is null || (anh.Length <= DungLuongToiDa
                        && (anh.AsSpan().StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A])
                            || anh.AsSpan().StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF])));

    private static bool LaDocxHopLe(byte[] tep)
    {
        if (tep.Length > DungLuongToiDa)
            return false;
        try
        {
            using var zip = new ZipArchive(new MemoryStream(tep), ZipArchiveMode.Read);
            return zip.GetEntry("word/document.xml") is not null;
        }
        catch (InvalidDataException)
        {
            return false;
        }
    }

    [GeneratedRegex(@"[\s.\-()]")]
    internal static partial Regex DauTrongSo();

    [GeneratedRegex(@"\A[0-9]{8,11}\z")]
    internal static partial Regex MauDienThoaiQuan();
}
