using System.Security.Cryptography;
using Ordlist.Business.Security;
using Ordlist.Core.Interfaces;

namespace Ordlist.Business.Services;

/// <summary>Thành công thì có MaMoi, là lần duy nhất đọc được mã này. Thất bại thì MaMoi là null và có câu báo lỗi.</summary>
public record KetQuaMaKhoiPhuc(string? MaMoi, string Loi = "");

/// <summary>Mã khôi phục để Chủ quán tự đặt lại mật khẩu khi quên. CSDL chỉ giữ mã đã băm; mỗi mã dùng được một lần.</summary>
public class MaKhoiPhucService(IMaKhoiPhucRepository repository, AuthService authService)
{
    public const int SoLanThuToiDa = 5;
    public const int SoPhutKhoa = 15;
    public const string SaiMa = "Tên đăng nhập hoặc mã khôi phục không đúng.";

    // Không có số và chữ dễ nhìn nhầm (0 O 1 I L). Không có nguyên âm, D và W, để bộ gõ tiếng Việt
    // đang bật cũng không biến mã thành chữ có dấu. 16 ký tự từ 25 ký tự này là khoảng 74 bit ngẫu nhiên.
    private const string KyTu = "23456789BCFGHJKMNPQRSTVXZ";
    private const int DoDai = 16;

    private static readonly (string Hash, string Salt) HashGia = MatKhauHasher.TaoHash("khong-dung");

    /// <summary>Tạo mã mới cho Chủ quán, mã cũ hết tác dụng. Hỏi mật khẩu để người mượn máy đang mở không tự lấy được mã.</summary>
    public KetQuaMaKhoiPhuc TaoMa(string tenDangNhap, string matKhau)
    {
        var dangNhap = authService.DangNhap(tenDangNhap, matKhau);
        if (dangNhap.NguoiDung is not { } nguoiDung)
            return new(null, dangNhap.ThongBao == AuthService.SaiThongTin ? "Mật khẩu không đúng." : dangNhap.ThongBao);

        var ma = SinhMa();
        var (hash, salt) = MatKhauHasher.TaoHash(ChuanHoa(ma));
        return repository.LuuMa(nguoiDung.MaNguoiDung, hash, salt)
            ? new(ma)
            : new(null, "Chỉ Chủ quán mới có mã khôi phục.");
    }

    /// <summary>Dùng mã khôi phục để đặt mật khẩu mới. Thành công thì trả về mã mới thay cho mã vừa dùng.</summary>
    public KetQuaMaKhoiPhuc DatLaiMatKhau(string tenDangNhap, string maKhoiPhuc, string matKhauMoi)
    {
        var ten = tenDangNhap.Trim();
        var maDaNhap = ChuanHoa(maKhoiPhuc);
        if (ten.Length == 0 || maDaNhap.Length == 0)
            return new(null, "Vui lòng nhập tên đăng nhập và mã khôi phục.");
        // Các lỗi gõ thiếu này không tính vào số lần nhập sai.
        if (maDaNhap.Length != DoDai)
            return new(null, $"Mã khôi phục có {DoDai} chữ và số. Bạn đã nhập {maDaNhap.Length}.");
        if (AuthService.KiemTraMatKhauMoi(matKhauMoi) is { } loi)
            return new(null, loi);

        var daLuu = repository.TinhMotLanThu(ten, SoLanThuToiDa, SoPhutKhoa);
        // Không có tài khoản vẫn băm một lần, để thời gian trả lời không lộ ra tên nào tồn tại.
        var dung = MatKhauHasher.KiemTra(maDaNhap, daLuu?.Hash ?? HashGia.Hash, daLuu?.Salt ?? HashGia.Salt);
        if (daLuu is null || !dung)
            return new(null, repository.SoPhutConKhoa(ten) is > 0 and var phut
                ? $"Đã nhập sai quá {SoLanThuToiDa} lần. Hãy thử lại sau {phut} phút."
                : SaiMa);

        var maMoi = SinhMa();
        var (matKhauHash, matKhauSalt) = MatKhauHasher.TaoHash(matKhauMoi);
        var (maHash, maSalt) = MatKhauHasher.TaoHash(ChuanHoa(maMoi));
        return repository.DatMatKhau(daLuu, matKhauHash, matKhauSalt, maHash, maSalt) ? new(maMoi) : new(null, SaiMa);
    }

    private static string SinhMa() =>
        string.Join('-', RandomNumberGenerator.GetString(KyTu, DoDai).Chunk(4).Select(nhom => new string(nhom)));

    /// <summary>Nhận cả chữ thường và mọi kiểu cách nhóm: gạch ngang, dấu cách hoặc viết liền.</summary>
    private static string ChuanHoa(string ma) => string.Concat(ma.Where(char.IsLetterOrDigit)).ToUpperInvariant();
}
