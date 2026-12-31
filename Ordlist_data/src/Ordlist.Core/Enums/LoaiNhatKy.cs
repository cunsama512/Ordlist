namespace Ordlist.Core.Enums;

/// <summary>Tên trùng với giá trị lưu trong cột NhatKy.Loai, nên không đổi tên các mục đã có.</summary>
public enum LoaiNhatKy
{
    SuaGia,
    HuyDon,
    DatLaiMatKhau,
    KhoaTaiKhoan,
    MoKhoaTaiKhoan,
    DoiVat,
    KhuyenMai,
    DoiCaiDat,
    LechTienCa,
    PhucHoi,
    TaoMaKhoiPhuc,
    KhoiPhucMatKhau,
    ThemTaiKhoan,
    DoiTaiKhoan,
    ChotCaThay,
    GiaoKhongDuoc
}

public static class TenHienThiNhatKy
{
    public static string TenHienThi(this LoaiNhatKy loai) => loai switch
    {
        LoaiNhatKy.SuaGia => "Sửa giá",
        LoaiNhatKy.HuyDon => "Hủy đơn",
        LoaiNhatKy.DatLaiMatKhau => "Đặt lại mật khẩu",
        LoaiNhatKy.KhoaTaiKhoan => "Khóa tài khoản",
        LoaiNhatKy.MoKhoaTaiKhoan => "Mở khóa tài khoản",
        LoaiNhatKy.DoiVat => "Đổi VAT",
        LoaiNhatKy.KhuyenMai => "Khuyến mãi và phụ phí",
        LoaiNhatKy.DoiCaiDat => "Đổi cài đặt",
        LoaiNhatKy.LechTienCa => "Chốt ca lệch tiền",
        LoaiNhatKy.PhucHoi => "Phục hồi dữ liệu",
        LoaiNhatKy.TaoMaKhoiPhuc => "Tạo mã khôi phục",
        LoaiNhatKy.KhoiPhucMatKhau => "Đặt mật khẩu bằng mã khôi phục",
        LoaiNhatKy.ThemTaiKhoan => "Thêm tài khoản",
        LoaiNhatKy.DoiTaiKhoan => "Đổi tên đăng nhập, vai trò",
        LoaiNhatKy.ChotCaThay => "Chốt ca thay",
        LoaiNhatKy.GiaoKhongDuoc => "Giao hàng không được",
        _ => loai.ToString()
    };
}
