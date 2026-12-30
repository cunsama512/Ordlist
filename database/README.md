# Cơ sở dữ liệu

Ordlist dùng SQL Server. Bình thường không cần chạy file nào ở đây bằng tay: các script được nhúng vào app, và app tự tạo hoặc nâng cấp CSDL khi mở.

| File | Dùng để |
|---|---|
| `csdl_sql_server_ordlist.sql` | Script chính: bảng, view, thủ tục và dữ liệu mẫu |
| [`cap_nhat/`](cap_nhat/README.md) | Các bản nâng cấp cho CSDL đã có dữ liệu |

**Cẩn thận:** chạy script chính bằng SSMS sẽ xóa và tạo lại mọi bảng trong CSDL `ORDLIST`. Chỉ làm vậy trên máy lập trình, không bao giờ làm trên máy của quán.

Tên CSDL: bản demo dùng `ORDLIST_DEMO`, bản nhà hàng dùng `ORDLIST_NHAHANG`.
