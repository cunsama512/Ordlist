using Ordlist.Business.Security;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Interfaces;

namespace Ordlist.Business.Services;

/// <summary>Kết quả đăng nhập: thành công thì có NguoiDung, thất bại thì có ThongBao.</summary>
public record KetQuaDangNhap(NguoiDung? NguoiDung, string ThongBao)
{
    public bool ThanhCong => NguoiDung is not null;
}

public class AuthService
{
    public const int DoDaiMatKhauToiThieu = 6;
    public const string ThieuThongTin = "Vui lòng nhập tên đăng nhập và mật khẩu.";
    public const string SaiThongTin = "Sai tên đăng nhập hoặc mật khẩu.";
    public const string TaiKhoanBiKhoa = "Tài khoản đã bị khóa. Vui lòng liên hệ chủ quán.";

    // Dùng khi không có tài khoản, để thời gian trả lời không lộ ra tên nào tồn tại.
    private static readonly (string Hash, string Salt) HashGia = MatKhauHasher.TaoHash("khong-dung");

    private readonly INguoiDungRepository _nguoiDungRepository;

    public AuthService(INguoiDungRepository nguoiDungRepository)
    {
        _nguoiDungRepository = nguoiDungRepository;
    }

    public KetQuaDangNhap DangNhap(string tenDangNhap, string matKhau)
    {
        if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrEmpty(matKhau))
            return new KetQuaDangNhap(null, ThieuThongTin);

        var nguoiDung = _nguoiDungRepository.LayTheoTenDangNhap(tenDangNhap.Trim());
        var dungMatKhau = MatKhauHasher.KiemTra(
            matKhau,
            nguoiDung?.MatKhauHash ?? HashGia.Hash,
            nguoiDung?.MatKhauSalt ?? HashGia.Salt);

        if (nguoiDung is null || !dungMatKhau)
            return new KetQuaDangNhap(null, SaiThongTin);

        return nguoiDung.TrangThai
            ? new KetQuaDangNhap(nguoiDung, string.Empty)
            : new KetQuaDangNhap(null, TaiKhoanBiKhoa);
    }

    /// <summary>Mở màn hình khóa: chỉ nhận mật khẩu của chính người đang dùng, kiểm tra lại tài khoản trong CSDL.</summary>
    public KetQuaDangNhap MoKhoa(NguoiDung dangDung, string matKhau)
    {
        var ketQua = DangNhap(dangDung.TenDangNhap, matKhau);
        // Tên đăng nhập có thể đã được chuyển cho người khác trong lúc máy này đang khóa.
        return ketQua.ThongBao == SaiThongTin
               || (ketQua.NguoiDung is { } nguoiDung && nguoiDung.MaNguoiDung != dangDung.MaNguoiDung)
            ? new KetQuaDangNhap(null, "Mật khẩu không đúng.")
            : ketQua;
    }

    /// <summary>Người dùng tự đổi mật khẩu. Trả về null nếu thành công, ngược lại là câu báo lỗi.</summary>
    public string? DoiMatKhau(string tenDangNhap, string matKhauCu, string matKhauMoi)
    {
        var ketQua = DangNhap(tenDangNhap, matKhauCu);
        if (ketQua.NguoiDung is not { } nguoiDung)
            return ketQua.ThongBao == SaiThongTin ? "Mật khẩu hiện tại không đúng." : ketQua.ThongBao;

        if (matKhauMoi == matKhauCu)
            return "Mật khẩu mới phải khác mật khẩu hiện tại.";

        return LuuMatKhauMoi(nguoiDung.MaNguoiDung, matKhauMoi, maNguoiDatLai: null);
    }

    /// <summary>Chủ quán đặt mật khẩu tạm cho nhân viên; nhân viên phải đổi ở lần đăng nhập kế tiếp. Trả về null nếu thành công, ngược lại là câu báo lỗi.</summary>
    public string? DatLaiMatKhau(NguoiDung nguoiThucHien, int maNguoiDung, string matKhauMoi) =>
        nguoiThucHien.VaiTro == VaiTro.ChuQuan
            ? LuuMatKhauMoi(maNguoiDung, matKhauMoi, nguoiThucHien.MaNguoiDung)
            : "Chỉ chủ quán được đặt lại mật khẩu.";

    /// <summary>Trả về null nếu mật khẩu đạt yêu cầu, ngược lại là câu báo lỗi.</summary>
    public static string? KiemTraMatKhauMoi(string matKhauMoi) =>
        matKhauMoi.Length < DoDaiMatKhauToiThieu
            ? $"Mật khẩu mới phải có ít nhất {DoDaiMatKhauToiThieu} ký tự."
            : null;

    private string? LuuMatKhauMoi(int maNguoiDung, string matKhauMoi, int? maNguoiDatLai)
    {
        if (KiemTraMatKhauMoi(matKhauMoi) is { } loi)
            return loi;

        var (hash, salt) = MatKhauHasher.TaoHash(matKhauMoi);
        _nguoiDungRepository.CapNhatMatKhau(maNguoiDung, hash, salt, phaiDoiMatKhau: maNguoiDatLai is not null, maNguoiDatLai);
        return null;
    }
}
