# Hướng dẫn cho người và AI sửa mã nguồn

Đọc file này trước khi sửa. Quy tắc nghiệp vụ nằm ở [requirements](requirements/yeu-cau-chuc-nang.md), cách từng phần hoạt động nằm ở [architecture.md](Ordlist_data/docs/architecture.md).

## Lệnh hay dùng

Chạy trong thư mục `Ordlist_data`:

```
dotnet build Ordlist.slnx
dotnet run --project src/Ordlist.UI
dotnet test tests/Ordlist.Tests
```

- Cần .NET 10 SDK hoặc Visual Studio 2026. Visual Studio 2022 không hỗ trợ `net10.0`.
- Build trên Linux hoặc macOS thì thêm `-p:EnableWindowsTargeting=true`. App chỉ chạy được trên Windows.
- Test cần SQL Server chỉ chạy khi biến môi trường `ORDLIST_TEST_DB` có chuỗi kết nối. Hãy dùng máy test: `DuLieuDemoTests` cần CSDL `ORDLIST_DEMO` chưa tồn tại.

## Cấu trúc

`UI` gọi `Business`, `Business` dùng interface trong `Core`, `Data` triển khai các interface đó. `DichVu.cs` ở tầng UI là nơi ghép tất cả lại.

- Câu SQL chỉ nằm trong `Ordlist.Data` và `database`.
- Kiểm tra quyền nằm ở service, đọc lại vai trò từ CSDL. Ẩn nút trên giao diện là chưa đủ.
- Tiền chỉ tính ở `TinhTienService`. Giao diện chỉ hiển thị.

## Những điều không được phá

1. **Không xóa hay tạo lại CSDL của quán** khi khởi động hoặc cập nhật. Chỉ có bước gỡ cài đặt được xóa. Riêng bản demo có nút đặt lại, chỉ tác động tới `ORDLIST_DEMO`.
2. **Không sửa file `database/cap_nhat` đã giao.** Cần đổi thì thêm file số tiếp theo (hiện tại là `19`) và sửa `csdl_sql_server_ordlist.sql` cho khớp.
3. **Không ghi đè âm thầm.** Hai máy sửa cùng một dữ liệu thì người lưu sau phải được báo. Giữ nguyên các chỗ kiểm tra `PhienBan`.
4. **Không xóa món đã bán, đơn hay nhân viên.** Món chuyển sang "Ngừng bán", đơn thì hủy, tài khoản thì khóa.
5. **Không ghi mật khẩu, hash, salt hay mã khôi phục** vào nhật ký, file cấu hình hoặc thông báo lỗi.
6. **Mã chỉ dành cho demo** phải nằm trong `src/Ordlist.UI/Demo` hoặc khối `#if BAN_DEMO`.
7. **Không đưa khóa bí mật hay công cụ tạo mã kích hoạt** vào kho mã nguồn này. Ở đây chỉ có khóa công khai.
8. **Thay đổi quan trọng phải ghi nhật ký** bằng `NhatKyRepository.Ghi`, trong cùng giao dịch với thay đổi đó.
9. **Đổi thực đơn, khuyến mãi hay cài đặt** thì gọi `ThayDoiRepository.Ghi` trong cùng giao dịch. Thiếu bước này các máy khác không biết để tải lại.

## Cách viết

- Tên lớp, hàm và cột CSDL viết tiếng Việt không dấu: `DonHang`, `TinhTien`. Form bắt đầu bằng `frm`, trang bằng `uc`.
- Chữ hiện cho người dùng là tiếng Việt có dấu, ngắn, nói rõ cần làm gì tiếp.
- Trang mới kế thừa `TrangCoSo`, form mới kế thừa `FormCoSo`. Lấy màu từ `BangMau`, không ghi màu cứng.
- Việc gọi CSDL từ giao diện chạy nền để cửa sổ không bị đơ.
- Dùng lại thứ có sẵn trước khi viết mới: `OTien`, `ToMau`, `KhungDanhSach`, `BangSoLieu`, `TimKiem`.

## Trước khi coi là xong

- Build được cả hai bản. Bản nhà hàng: `dotnet build src/Ordlist.UI -p:BanCaiDat=NhaHang`.
- Test đạt. Sửa lỗi thì thêm một test cho lỗi đó.
- Đổi cách hoạt động thì sửa luôn tài liệu liên quan, gồm cả hướng dẫn cho người dùng ở `src/Ordlist.UI/HuongDan` và `Forms/Help/NoiDungHuongDan.cs`.
- Ra bản mới thì tăng `Version` trong `Ordlist_data/Directory.Build.props`, xem `Ordlist_data/dong-goi/README.md`.
