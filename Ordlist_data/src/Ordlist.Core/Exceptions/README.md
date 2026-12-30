# Exceptions

Lỗi mà giao diện cần nhận ra để xử lý riêng.

| Lỗi | Khi nào |
|---|---|
| `LoiCsdlException` | Mất kết nối hoặc lỗi SQL, đã có câu báo tiếng Việt |
| `DonDaDoiException` | Máy khác đã lưu đơn nháp này trước |
| `XungDotDuLieuException` | Máy khác vừa sửa món, combo hoặc danh mục |
| `MonHetException` | Có món vừa hết, cần hỏi nhân viên |
| `ChuaMoCaException` | Thu ngân thu tiền khi chưa mở ca |
| `KhongDuQuyenException` | Vai trò không được làm việc này |
| `LoiNghiepVuException` | Dữ liệu nhập chưa hợp lệ |
