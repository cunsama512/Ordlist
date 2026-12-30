using Ordlist.Core.Enums;
using Ordlist.Core.Interfaces;

namespace Ordlist.Business.Services;

/// <summary>Kết quả xóa dữ liệu. Loi là null nếu đã xóa; FileSaoLuu có giá trị nếu đã sao lưu.</summary>
public record KetQuaXoaDuLieu(string? Loi, string? FileSaoLuu = null);

/// <summary>Bước gỡ cài đặt. Đây là nơi duy nhất trong ứng dụng được xóa CSDL.</summary>
public class GoCaiDatService
{
    private readonly AuthService _authService;
    private readonly ISaoLuuRepository _saoLuuRepository;
    private readonly IQuanLyCsdl _quanLyCsdl;

    public GoCaiDatService(AuthService authService, ISaoLuuRepository saoLuuRepository, IQuanLyCsdl quanLyCsdl)
    {
        _authService = authService;
        _saoLuuRepository = saoLuuRepository;
        _quanLyCsdl = quanLyCsdl;
    }

    /// <summary>Kiểm tra Chủ quán, sao lưu nếu được chọn, rồi mới xóa. Sao lưu lỗi thì không xóa.</summary>
    public KetQuaXoaDuLieu XoaDuLieu(string tenDangNhap, string matKhau, bool saoLuuTruoc)
    {
        var dangNhap = _authService.DangNhap(tenDangNhap, matKhau);
        if (dangNhap.NguoiDung is not { } nguoiDung)
            return new(dangNhap.ThongBao);
        if (nguoiDung.VaiTro != VaiTro.ChuQuan)
            return new("Chỉ Chủ quán được xóa dữ liệu của quán.");

        var file = saoLuuTruoc
            ? _quanLyCsdl.KiemTraBanSao(_saoLuuRepository.LayNoiLuu().ThuMuc, _saoLuuRepository.SaoLuu("_truoc-go-cai-dat"))
            : null;
        _quanLyCsdl.XoaCsdl();
        return new(null, file);
    }
}
