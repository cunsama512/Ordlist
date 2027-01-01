# Main

Đăng nhập, cửa sổ chính và những thứ luôn chạy cùng cửa sổ chính.

- `frmLogin` sống suốt ứng dụng: đăng nhập xong thì ẩn, đăng xuất thì hiện lại.
- `frmMain` chứa menu, phím tắt và các trang. Menu khai báo trong `TaoDanhSachMuc()`.
- `TuDongKhoa`, `frmKhoaManHinh`: khóa sau 15 phút không dùng.
- `TheoDoiThayDoi`: 5 giây hỏi số phiên bản một lần. Trang dùng dữ liệu chung thì cài `INhanThayDoi`, không tự đặt Timer.
- `DongCuaSoCon`: đóng hộp thoại đang mở khi tài khoản bị khóa.
- `ChuongDonMoi`: báo máy Thu ngân khi Phục vụ lưu đơn mới.
- `frmQuenMatKhau`, `frmMaKhoiPhuc`: đặt lại mật khẩu bằng mã khôi phục.
