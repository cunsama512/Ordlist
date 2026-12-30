# Ordlist.Data

Nơi duy nhất trong mã C# chạy câu SQL.

- `DbHelper`: mở kết nối và đổi lỗi SQL thành câu tiếng Việt
- `ChuoiKetNoi`: chuỗi kết nối cho máy giữ dữ liệu và máy nối qua mạng
- `KhoiTaoCsdl`: tạo hoặc nâng cấp CSDL mỗi lần mở app
- `KichBanSql`: đọc các script được nhúng từ thư mục `database`
- `QuanLyCsdl`: việc quản trị, chỉ chạy trên máy giữ dữ liệu. Đây là chỗ duy nhất có lệnh xóa CSDL
- [`Repositories/`](Repositories/README.md): đọc và ghi từng loại dữ liệu

Các bản nâng cấp CSDL nằm ở [`database/cap_nhat`](../../../database/cap_nhat/README.md).
