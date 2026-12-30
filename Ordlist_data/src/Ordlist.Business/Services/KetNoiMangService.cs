using System.Security.Cryptography;
using Ordlist.Core.Enums;
using Ordlist.Core.Interfaces;

namespace Ordlist.Business.Services;

/// <summary>Cho các máy khác trong quán dùng chung dữ liệu của máy này.</summary>
public class KetNoiMangService
{
    // Bỏ các ký tự dễ đọc nhầm (0/O, 1/I/L) vì mật khẩu này được chép tay sang máy khác.
    private const string KyTu = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";

    private readonly KiemTraQuyen _quyen;
    private readonly IQuanLyCsdl _quanLyCsdl;

    public KetNoiMangService(KiemTraQuyen quyen, IQuanLyCsdl quanLyCsdl)
    {
        _quyen = quyen;
        _quanLyCsdl = quanLyCsdl;
    }

    /// <summary>Tạo mật khẩu kết nối mới. Mật khẩu cũ hết dùng được, các máy đã nối phải nhập lại.</summary>
    public string TaoMatKhau(int maNguoiThucHien)
    {
        _quyen.YeuCau(maNguoiThucHien, "mục Cho máy khác kết nối", VaiTro.ChuQuan);
        var matKhau = string.Join('-', Enumerable.Range(0, 4).Select(_ => RandomNumberGenerator.GetString(KyTu, 4)));
        _quanLyCsdl.DatTaiKhoanMang(matKhau);
        return matKhau;
    }

    /// <summary>Trả về null nếu máy này đã sẵn sàng nhận kết nối, ngược lại là việc còn phải làm.</summary>
    public string? KiemTra(string matKhau) => _quanLyCsdl.KiemTraKetNoiMang(matKhau);
}
