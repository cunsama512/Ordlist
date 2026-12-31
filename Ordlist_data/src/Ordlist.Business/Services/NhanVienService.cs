using System.Text.RegularExpressions;
using Ordlist.Business.Security;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Exceptions;
using Ordlist.Core.Interfaces;

namespace Ordlist.Business.Services;

/// <summary>Lỗi khi lưu nhân viên. Truong là tên thuộc tính của NguoiDung bị sai, để form đưa con trỏ tới đúng ô.</summary>
public record LoiNhanVien(string ThongBao, string? Truong = null);

/// <summary>
/// Nghiệp vụ mục Nhân viên. Mọi hàm đều đọc lại người thực hiện từ CSDL, nên người vừa bị khóa
/// hoặc bị đổi vai trò không thao tác tiếp được. Các hàm ghi trả về null nếu thành công.
/// </summary>
public partial class NhanVienService
{
    public const int TuoiToiThieu = 15;

    private readonly INguoiDungRepository _repository;
    private readonly AuthService _authService;
    private readonly ICaLamRepository _caLam;

    public NhanVienService(INguoiDungRepository repository, AuthService authService, ICaLamRepository caLam)
    {
        _repository = repository;
        _caLam = caLam;
        _authService = authService;
    }

    public IReadOnlyList<NguoiDung> LayDanhSach(int maNguoiThucHien)
    {
        YeuCauChuQuan(maNguoiThucHien);
        return _repository.LayTatCa();
    }

    public LoiNhanVien? Them(int maNguoiThucHien, NguoiDung nhanVien, string matKhauTam)
    {
        YeuCauChuQuan(maNguoiThucHien);
        if (ChuanHoaVaKiemTra(nhanVien) is { } loi)
            return loi;
        if (AuthService.KiemTraMatKhauMoi(matKhauTam) is { } loiMatKhau)
            return new LoiNhanVien(loiMatKhau, nameof(NguoiDung.MatKhauHash));

        (nhanVien.MatKhauHash, nhanVien.MatKhauSalt) = MatKhauHasher.TaoHash(matKhauTam);
        nhanVien.PhaiDoiMatKhau = true;
        nhanVien.TrangThai = true;
        return DoiThanhLoi(_repository.Them(nhanVien, maNguoiThucHien));
    }

    /// <param name="cu">Thông tin lúc mở form, để không ghi đè lên thay đổi vừa lưu ở máy khác.</param>
    public LoiNhanVien? Sua(int maNguoiThucHien, NguoiDung nhanVien, NguoiDung cu)
    {
        YeuCauChuQuan(maNguoiThucHien);
        if (nhanVien.MaNguoiDung == maNguoiThucHien && nhanVien.VaiTro != VaiTro.ChuQuan)
            return new LoiNhanVien("Bạn không thể tự đổi vai trò của chính mình.", nameof(NguoiDung.VaiTro));
        return ChuanHoaVaKiemTra(nhanVien) ?? DoiThanhLoi(_repository.CapNhatThongTin(nhanVien, cu, maNguoiThucHien));
    }

    public LoiNhanVien? DatTrangThai(int maNguoiThucHien, int maNhanVien, bool hoatDong)
    {
        YeuCauChuQuan(maNguoiThucHien);
        if (maNhanVien == maNguoiThucHien && !hoatDong)
            return new LoiNhanVien("Bạn không thể khóa tài khoản đang đăng nhập.");
        return DoiThanhLoi(_repository.DatTrangThai(maNhanVien, hoatDong, maNguoiThucHien));
    }

    /// <summary>Ca nhân viên này đang mở, null nếu không có. Đang mở ca thì chưa khóa và chưa đổi vai trò được.</summary>
    public CaLam? LayCaDangMo(int maNguoiThucHien, int maNhanVien)
    {
        YeuCauChuQuan(maNguoiThucHien);
        return _caLam.LayCaCuaNguoi(maNhanVien, 1).FirstOrDefault(c => c.DangMo);
    }

    /// <summary>
    /// Dùng khi khẩn cấp, như nhân viên bỏ về giữa ca: Chủ quán tự đếm két, chốt ca thay rồi khóa tài khoản ngay.
    /// Luôn phải ghi lý do, kể cả khi tiền khớp.
    /// </summary>
    /// <param name="ca">Ca lấy từ <see cref="LayCaDangMo"/>, với số tiền phải có mà Chủ quán đang thấy.</param>
    public KetQuaChot KhoaVaChotCaThay(int maNguoiThucHien, CaLam ca, decimal? tienDem, string lyDo)
    {
        YeuCauChuQuan(maNguoiThucHien);
        if (ca.MaThuNgan == maNguoiThucHien)
            return new KetQuaChot("Bạn không thể khóa tài khoản đang đăng nhập.", ca.TienDuKien);
        if (tienDem is not >= 0)
            return new KetQuaChot("Vui lòng đếm và nhập số tiền mặt trong két.", ca.TienDuKien);
        lyDo = lyDo.Trim();
        if (lyDo.Length is 0 or > CaLamService.DoDaiLyDo)
            return new KetQuaChot($"Vui lòng ghi lý do chốt ca thay (tối đa {CaLamService.DoDaiLyDo} ký tự).", ca.TienDuKien, true);

        var (ketQua, tienDuKien) = _caLam.ChotCaThayVaKhoa(ca, tienDem.Value, ca.TienDuKien, lyDo, maNguoiThucHien);
        return ketQua switch
        {
            KetQuaChotCa.ThanhCong => new KetQuaChot(null, tienDuKien),
            KetQuaChotCa.SoLieuDaDoi => new KetQuaChot("Vừa có đơn thu tiền hoặc hủy trong ca này nên số tiền phải có đã đổi. Hãy đếm lại két rồi bấm lần nữa.", tienDuKien),
            _ => new KetQuaChot("Ca này vừa được chốt ở máy khác. Hãy đóng lại, bấm Tải lại rồi khóa tài khoản như thường.", ca.TienDuKien)
        };
    }

    public LoiNhanVien? DatLaiMatKhau(int maNguoiThucHien, int maNhanVien, string matKhauTam)
    {
        var chuQuan = YeuCauChuQuan(maNguoiThucHien);
        if (maNhanVien == maNguoiThucHien)
            return new LoiNhanVien("Hãy dùng nút Đổi mật khẩu để đổi mật khẩu của chính bạn.");
        return _authService.DatLaiMatKhau(chuQuan, maNhanVien, matKhauTam) is { } loi ? new LoiNhanVien(loi) : null;
    }

    private NguoiDung YeuCauChuQuan(int maNguoiThucHien) =>
        _repository.LayTheoMa(maNguoiThucHien) is { VaiTro: VaiTro.ChuQuan, TrangThai: true } chuQuan
            ? chuQuan
            : throw new KhongDuQuyenException("Chỉ chủ quán đang hoạt động mới dùng được mục Nhân viên.");

    private static LoiNhanVien? DoiThanhLoi(KetQuaLuu ketQua) => ketQua switch
    {
        KetQuaLuu.ThanhCong => null,
        KetQuaLuu.TrungTenDangNhap => new("Tên đăng nhập này đã có người dùng.", nameof(NguoiDung.TenDangNhap)),
        KetQuaLuu.KhongConChuQuan => new("Quán phải còn ít nhất một Chủ quán đang hoạt động."),
        KetQuaLuu.NguoiKhacDaSua => new("Nhân viên này vừa được sửa ở máy khác. Hãy đóng lại, bấm Tải lại rồi sửa tiếp."),
        KetQuaLuu.DangMoCa => new("Nhân viên này đang mở ca. Hãy nhắc chốt ca trước, rồi mới khóa tài khoản hoặc đổi vai trò.", nameof(NguoiDung.VaiTro)),
        _ => throw new InvalidOperationException($"Kết quả lưu không hợp lệ: {ketQua}")
    };

    private static LoiNhanVien? ChuanHoaVaKiemTra(NguoiDung nv)
    {
        nv.HoTen = nv.HoTen.Trim();
        nv.DiaChi = nv.DiaChi.Trim();
        nv.Email = nv.Email.Trim();
        nv.TenDangNhap = nv.TenDangNhap.Trim();
        nv.Cccd = nv.Cccd.Trim();
        nv.DienThoai = DauTrongSoDienThoai().Replace(nv.DienThoai, string.Empty);

        if (nv.HoTen.Length is 0 or > 100)
            return new("Vui lòng nhập họ tên (tối đa 100 ký tự).", nameof(nv.HoTen));
        if (nv.NgaySinh is not { } ngaySinh || ngaySinh.Year < 1900 || ngaySinh >= DateOnly.FromDateTime(DateTime.Today))
            return new("Vui lòng nhập ngày sinh đúng dạng ngày/tháng/năm.", nameof(nv.NgaySinh));
        if (!MauDienThoai().IsMatch(nv.DienThoai))
            return new("Số điện thoại phải có 10 hoặc 11 chữ số và bắt đầu bằng 0.", nameof(nv.DienThoai));
        if (!MauCccd().IsMatch(nv.Cccd))
            return new("Số CCCD phải có đúng 12 chữ số.", nameof(nv.Cccd));
        if (nv.Email.Length > 100 || !MauEmail().IsMatch(nv.Email))
            return new("Vui lòng nhập email hợp lệ, ví dụ ten@gmail.com.", nameof(nv.Email));
        if (nv.DiaChi.Length is 0 or > 250)
            return new("Vui lòng nhập địa chỉ (tối đa 250 ký tự).", nameof(nv.DiaChi));
        if (nv.NgayVaoLam is not { } ngayVaoLam || ngayVaoLam > DateOnly.FromDateTime(DateTime.Today).AddYears(1))
            return new("Vui lòng nhập ngày vào làm đúng dạng ngày/tháng/năm, không quá 1 năm tới.", nameof(nv.NgayVaoLam));
        if (ngaySinh.AddYears(TuoiToiThieu) > ngayVaoLam)
            return new($"Nhân viên phải đủ {TuoiToiThieu} tuổi vào ngày vào làm.", nameof(nv.NgaySinh));
        if (!MauTenDangNhap().IsMatch(nv.TenDangNhap))
            return new("Tên đăng nhập dài 3 đến 50 ký tự, chỉ gồm chữ không dấu, số và các dấu . _ -", nameof(nv.TenDangNhap));
        return null;
    }

    [GeneratedRegex(@"[\s.\-]")]
    private static partial Regex DauTrongSoDienThoai();

    [GeneratedRegex(@"\A0[0-9]{9,10}\z")]
    private static partial Regex MauDienThoai();

    [GeneratedRegex(@"\A[0-9]{12}\z")]
    private static partial Regex MauCccd();

    [GeneratedRegex(@"\A[A-Za-z0-9._%+\-]+@[A-Za-z0-9\-]+(\.[A-Za-z0-9\-]+)+\z")]
    private static partial Regex MauEmail();

    [GeneratedRegex(@"\A[A-Za-z0-9._\-]{3,50}\z")]
    internal static partial Regex MauTenDangNhap();
}
