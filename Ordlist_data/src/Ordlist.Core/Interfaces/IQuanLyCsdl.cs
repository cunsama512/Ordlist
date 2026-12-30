namespace Ordlist.Core.Interfaces;

public interface IQuanLyCsdl
{
    /// <summary>Đọc lại toàn bộ bản sao lưu để chắc nó không hỏng. Trả về đường dẫn đầy đủ trên máy chạy SQL Server.</summary>
    string KiemTraBanSao(string thuMuc, string tenTep);

    /// <summary>Xóa hẳn CSDL. Chỉ dùng ở bước gỡ cài đặt, sau khi Chủ quán đã xác nhận.</summary>
    void XoaCsdl();

    /// <summary>Tạo tài khoản SQL cho các máy khác, hoặc đổi mật khẩu nếu đã có. Tài khoản này không sửa được cấu trúc bảng.</summary>
    void DatTaiKhoanMang(string matKhau);

    /// <summary>Thử kết nối qua cổng mạng ngay trên máy này. Trả về null nếu được, ngược lại là việc còn phải làm.</summary>
    string? KiemTraKetNoiMang(string matKhau);
}
