using Ordlist.Core.BanHang;
using Ordlist.Core.Enums;

namespace Ordlist.Core.Interfaces;

/// <param name="MaMoiNhat">Mốc để hỏi lần sau.</param>
/// <param name="CanBao">Có đơn mới từ Phục vụ và Chủ quán không tắt âm báo.</param>
public sealed record TinDonMoi(int MaMoiNhat, bool CanBao);

public interface IDonHangRepository
{
    ThucDonBanHang LayThucDon();
    IReadOnlyDictionary<int, byte[]> LayAnhMon();
    byte[]? LayAnhQr();
    MauPhieu LayMauPhieu();
    KhachQuen? TimKhach(string dienThoai);
    DonHang? LayTheoMa(int maDonHang);
    IReadOnlyList<DonTomTat> Tim(BoLocDon boLoc, int toiDa);

    /// <summary>True nếu người này là Thu ngân và chưa có ca đang mở. Chủ quán thu tiền không cần ca.</summary>
    bool CanMoCa(int maNguoi);

    /// <summary>
    /// Lưu đơn nháp; có <paramref name="khoanThu"/> thì thu tiền và chốt đơn luôn. Tất cả trong một giao dịch.
    /// <paramref name="guiBep"/> thì xếp phiếu bếp cho phần thay đổi; đơn đã gửi bếp thì lần lưu nào cũng xếp phiếu.
    /// Trả về mã đơn, hoặc null nếu đơn mới đã được lưu rồi, hoặc đơn nháp đã bị máy khác sửa, thanh toán hay hủy.
    /// Ném <see cref="Exceptions.ChuaMoCaException"/> nếu người thu là Thu ngân mà không có ca đang mở.
    /// </summary>
    int? Luu(DonHang don, int maNguoi, KhoanThu? khoanThu, bool guiBep);

    /// <summary>
    /// Đổi bước giao hàng của đơn, không đụng tới món và tiền. Về ChoGiao thì ghi nhật ký kèm <paramref name="lyDo"/>.
    /// False nếu đơn đã thay đổi kể từ lúc đọc <paramref name="don"/>.
    /// </summary>
    bool DoiTrangThaiGiao(DonHang don, TrangThaiGiao moi, int maNguoi, string? lyDo = null);

    /// <summary>
    /// Thu tiền đơn đang giao đúng như lúc hàng đi và chuyển sang đã giao, trong một giao dịch. Tiền vào ca đang mở của người thu.
    /// False nếu đơn đã thay đổi; ném <see cref="Exceptions.ChuaMoCaException"/> như <see cref="Luu"/>.
    /// </summary>
    bool ThuTienGiao(DonHang don, int maNguoi, KhoanThu khoanThu);

    /// <summary>Đơn nháp do Phục vụ lập có mã lớn hơn <paramref name="sauMa"/>. Null là chỉ lấy mốc, chưa báo đơn nào.</summary>
    TinDonMoi HoiDonMoi(int? sauMa);

    /// <summary>Hủy và báo bếp nếu đơn đã gửi. Trả về false nếu đơn đã thay đổi kể từ lúc đọc <paramref name="don"/>.</summary>
    /// <param name="hoan">Tiền trả lại khách, null nếu đơn chưa thu tiền. Tiền mặt thì trừ vào một ca đang mở;
    /// Thu ngân chưa mở ca thì ném ChuaMoCaException.</param>
    bool Huy(DonHang don, string lyDo, int maNguoi, KhoanHoan? hoan);
}
