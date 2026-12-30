# Repositories

Mỗi lớp lo một nhóm dữ liệu, ví dụ `DonHangRepository` cho đơn hàng, `ThucDonRepository` cho món và combo.

Khi viết hàm ghi:

- Luôn truyền giá trị bằng tham số, không ghép chuỗi vào câu SQL.
- Các thay đổi đi cùng nhau thì nằm trong một giao dịch.
- Nhận mã người thực hiện và gọi `NhatKyRepository.Ghi` trong cùng giao dịch nếu thay đổi cần lưu vết.
- So `PhienBan` để không ghi đè dữ liệu máy khác vừa sửa.
