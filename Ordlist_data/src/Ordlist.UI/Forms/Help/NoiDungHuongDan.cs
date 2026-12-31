using Ordlist.Core.Enums;

namespace Ordlist.UI.Forms.Help;

/// <param name="Muc">Tên mục trên menu mà nút "Mở" dẫn tới. null khi việc làm tiếp ngay ở mục của việc trước, nên không cần nút.</param>
public sealed record ViecCanLam(string Ten, string CachLam, string? Muc = null);

/// <summary>
/// Chữ trên màn hình "Việc cần làm" và trang tương ứng trong file hướng dẫn. Đổi tên nút hay cách làm ở màn hình nào
/// thì sửa ở đây và trong thư mục HuongDan.
/// </summary>
public static class NoiDungHuongDan
{
    public const string TrangDau = "index.htm";

    public static string LoiDan(VaiTro vaiTro) => vaiTro switch
    {
        VaiTro.ChuQuan => "Lần đầu dùng, hãy làm lần lượt từ 1 đến 4. Những ngày sau chỉ cần việc số 5.",
        VaiTro.ThuNgan => "Đây là các việc trong một ca, theo thứ tự từ đầu ca đến cuối ca.",
        _ => "Đây là cách lên một đơn, từ lúc khách gọi món đến khi bếp nhận phiếu."
    };

    public static IReadOnlyList<ViecCanLam> CacViec(VaiTro vaiTro) => vaiTro switch
    {
        VaiTro.ChuQuan =>
        [
            new("Nhập thông tin quán", "Điền tên quán, địa chỉ, VAT, chọn logo và ảnh QR chuyển khoản, rồi bấm Lưu thông tin quán.", "Cài đặt"),
            new("Tạo thực đơn", "Bấm Danh mục để tạo nhóm món, sau đó bấm Thêm món để nhập giá và ảnh.", "Thực đơn"),
            new("Tạo tài khoản cho nhân viên", "Mỗi người một tài khoản. Đưa mật khẩu tạm cho nhân viên, lần đầu đăng nhập họ sẽ tự đổi.", "Nhân viên"),
            new("Chọn máy in", "Làm ở máy quầy: bấm Chọn máy in, chọn máy in hóa đơn và bật in phiếu bếp cho cả quán.", "Đơn hàng"),
            new("Xem doanh thu mỗi ngày", "Chọn khoảng ngày để xem doanh thu, món bán chạy, đơn hủy và ca làm. Xuất được ra Excel.", "Báo cáo")
        ],
        VaiTro.ThuNgan =>
        [
            new("Mở ca", "Đếm tiền có sẵn trong két, nhập vào Tiền đầu ca rồi bấm Mở ca. Chưa mở ca thì chưa thu tiền được.", "Ca làm"),
            new("Mở đơn của Phục vụ", "Chọn đơn đang ở trạng thái Nháp rồi bấm Mở đơn nháp. Khách mua tại quầy thì tự lên đơn ở mục Thu ngân.", "Đơn hàng"),
            new("Thu tiền", "Bấm Thanh toán (F9), chọn tiền mặt, chuyển khoản hoặc thẻ. Nhận đủ tiền rồi mới bấm Đã nhận đủ tiền.", "Thu ngân"),
            new("Báo món hết", "Chọn món rồi bấm Đổi sang Hết. Các máy khác sẽ tự thấy món đã hết.", "Thực đơn"),
            new("Chốt ca", "Cuối ca, đếm toàn bộ tiền mặt trong két rồi bấm Chốt ca. Tiền lệch thì ghi lý do.", "Ca làm")
        ],
        _ =>
        [
            new("Chọn loại đơn", "Chọn Tại quán, Mang đi hoặc Giao hàng. Đơn giao hàng cần có tên, điện thoại và địa chỉ của khách.", "Lên đơn"),
            new("Thêm món", "Bấm vào ảnh món, hoặc gõ tên không dấu rồi nhấn Enter. Món mờ là món đã hết."),
            new("Ghi yêu cầu của khách", "Bấm nhanh Ít cay, Không hành… ngay sau khi thêm món, hoặc bấm vào tên món trong đơn để gõ."),
            new("Gửi bếp", "Kiểm tra lại đơn rồi bấm Gửi bếp. Phiếu tự in ở máy quầy, Thu ngân cũng thấy đơn này."),
            new("Khách gọi thêm", "Chọn đơn cũ, bấm Mở đơn nháp, thêm món rồi Gửi bếp lần nữa. Bếp chỉ nhận phần thay đổi.", "Đơn hàng")
        ]
    };

    /// <summary>Trang mở ra khi bấm nút xem hướng dẫn đầy đủ trên màn hình "Việc cần làm".</summary>
    public static string TrangCuaVaiTro(VaiTro vaiTro) => vaiTro switch
    {
        VaiTro.ChuQuan => "chu-quan.htm",
        VaiTro.ThuNgan => "thu-ngan.htm",
        _ => "phuc-vu.htm"
    };

    /// <summary>Trang mở ra khi bấm F1 lúc đang ở một mục.</summary>
    public static string TrangCuaMuc(string? muc) => muc is not null && TheoMuc.TryGetValue(muc, out var trang) ? trang : TrangDau;

    public static readonly IReadOnlyDictionary<string, string> TheoMuc = new Dictionary<string, string>
    {
        ["Tổng quan"] = "bao-cao.htm",
        ["Thu ngân"] = "len-don.htm",
        ["Lên đơn"] = "len-don.htm",
        ["Thực đơn"] = "thuc-don.htm",
        ["Combo"] = "thuc-don.htm",
        ["Đơn hàng"] = "don-hang.htm",
        ["Khách hàng"] = "khach-hang.htm",
        ["Khuyến mãi và phụ phí"] = "khuyen-mai.htm",
        ["Nhân viên"] = "nhan-vien.htm",
        ["Ca làm"] = "ca-lam.htm",
        ["Báo cáo"] = "bao-cao.htm",
        ["Cài đặt"] = "cai-dat.htm"
    };
}
