using Ordlist.Business.Security;
using Ordlist.Core.Entities;
using Ordlist.Core.Enums;
using Ordlist.Core.Interfaces;

namespace Ordlist.Business.Services;

/// <summary>Thiết lập quán ở lần mở đầu tiên. Chỉ chạy được khi CSDL chưa có tài khoản nào.</summary>
public class ThietLapService
{
    private readonly IThietLapRepository _repository;

    public ThietLapService(IThietLapRepository repository)
    {
        _repository = repository;
    }

    public bool CanThietLap() => _repository.CanThietLap();

    /// <summary>Lưu thông tin quán và tài khoản Chủ quán đầu tiên. Trả về null nếu thành công.</summary>
    public LoiNhapLieu? Luu(ThongTinQuan quan, NguoiDung chuQuan, string matKhau)
    {
        quan.TenQuan = quan.TenQuan.Trim();
        quan.DiaChi = quan.DiaChi.Trim();
        quan.DienThoai = CauHinhService.DauTrongSo().Replace(quan.DienThoai, string.Empty);
        chuQuan.HoTen = chuQuan.HoTen.Trim();
        chuQuan.TenDangNhap = chuQuan.TenDangNhap.Trim();

        if (quan.TenQuan.Length is 0 or > 150)
            return new("Vui lòng nhập tên quán (tối đa 150 ký tự).", nameof(quan.TenQuan));
        if (quan.DiaChi.Length is 0 or > 250)
            return new("Vui lòng nhập địa chỉ quán (tối đa 250 ký tự).", nameof(quan.DiaChi));
        if (!CauHinhService.MauDienThoaiQuan().IsMatch(quan.DienThoai))
            return new("Điện thoại quán phải có 8 đến 11 chữ số.", nameof(quan.DienThoai));
        if (quan.VatMacDinh is < 0 or > 100)
            return new("VAT phải từ 0 đến 100.", nameof(quan.VatMacDinh));
        if (chuQuan.HoTen.Length is 0 or > 100)
            return new("Vui lòng nhập họ tên Chủ quán (tối đa 100 ký tự).", nameof(chuQuan.HoTen));
        if (!NhanVienService.MauTenDangNhap().IsMatch(chuQuan.TenDangNhap))
            return new("Tên đăng nhập dài 3 đến 50 ký tự, chỉ gồm chữ không dấu, số và các dấu . _ -", nameof(chuQuan.TenDangNhap));
        if (AuthService.KiemTraMatKhauMoi(matKhau) is { } loiMatKhau)
            return new(loiMatKhau, nameof(chuQuan.MatKhauHash));

        (chuQuan.MatKhauHash, chuQuan.MatKhauSalt) = MatKhauHasher.TaoHash(matKhau);
        chuQuan.VaiTro = VaiTro.ChuQuan;
        return _repository.Luu(quan, chuQuan)
            ? null
            : new("Quán đã được thiết lập ở máy khác. Hãy đóng cửa sổ này và mở lại Ordlist để đăng nhập.");
    }
}
