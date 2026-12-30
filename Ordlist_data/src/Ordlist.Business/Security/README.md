# Security

`MatKhauHasher` băm mật khẩu và mã khôi phục bằng PBKDF2-SHA256, 100.000 vòng, mỗi lần một salt riêng. Từ bản băm không đọc ngược ra mật khẩu được, nên app chỉ có thể đặt lại chứ không thể cho xem mật khẩu cũ.

Đừng đổi số vòng hay cách băm khi chưa có cách chuyển đổi, vì mọi tài khoản đang dùng sẽ không đăng nhập được.
