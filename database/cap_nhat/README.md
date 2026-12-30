# Cập nhật cơ sở dữ liệu

Mỗi file `<số>_<tên>.sql` được nhúng vào ứng dụng. Khi mở, Ordlist chạy theo thứ tự tên những file chưa có trong bảng `dbo.PhienBanCsdl`, mỗi file một transaction: lỗi giữa chừng thì file đó được hoàn tác, dữ liệu giữ nguyên.

- Chỉ thêm hoặc sửa cấu trúc. Không `DROP TABLE`, `DROP DATABASE`, `TRUNCATE`, `DELETE`; không `USE` CSDL khác (dòng `USE ORDLIST` được bỏ qua để file vẫn chạy được bằng SSMS).
- Viết để chạy lại được, ví dụ `IF COL_LENGTH(N'dbo.Combo', N'GiaCombo') IS NULL ALTER TABLE ...`. Cột mới và câu dùng cột đó phải cách nhau bằng `GO`.
- File đã giao cho khách thì không sửa và không đổi tên nữa, vì máy khách sẽ không chạy lại. Cần đổi tiếp thì thêm file số mới.
- Sửa cả phần cấu trúc trong `csdl_sql_server_ordlist.sql` cho khớp.
