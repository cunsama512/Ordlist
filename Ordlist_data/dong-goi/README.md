# Bộ cài đặt

Đóng gói Ordlist thành một file `Setup.exe` bằng [Inno Setup](https://jrsoftware.org/isinfo.php). Máy khách không cần có sẵn .NET, SQL Server hay Internet.

| Bản | File ra | Cài vào | SQL Server đi kèm |
|---|---|---|---|
| Demo | `Ordlist-Demo-Setup-<phiên bản>.exe` | `C:\OrdlistDemo` | 2022 Express LocalDB |
| Nhà hàng | `Ordlist-Setup-<phiên bản>.exe` | `C:\Ordlist` | 2022 Express, tên `SQLEXPRESS` |

## Dựng bộ cài

Bấm đúp `Dong goi.cmd` trên máy Windows có .NET 10 SDK. Lần đầu cần Internet để tải Inno Setup và SQL Server, các lần sau dùng lại. Kết quả nằm trong `ket-qua`.

Bản nhà hàng chỉ dựng được khi đã gắn khóa kích hoạt của bạn vào [KhoaCongKhai.cs](../src/Ordlist.Business/KichHoat/KhoaCongKhai.cs). Chưa có khóa thì dựng riêng bản demo.

Chỉ dựng một bản: `"Dong goi.cmd" -Ban NhaHang` hoặc `-Ban Demo`.

## Ra phiên bản mới

1. Tăng `Version` trong [Directory.Build.props](../Directory.Build.props): sửa lỗi thì tăng số cuối, thêm tính năng thì tăng số giữa.
2. Dựng lại rồi gửi `Setup.exe` mới. Khách chạy đè lên bản cũ, dữ liệu giữ nguyên.
3. Quán có nhiều máy thì cập nhật và mở Ordlist ở máy giữ dữ liệu trước.

Bộ cài không cho cài bản cũ đè lên bản mới, vì bản cũ không đọc được dữ liệu đã nâng cấp. App đang mở thì bộ cài nhắc đóng trước.

## Bộ cài làm gì trên máy khách

1. Hỏi máy này giữ dữ liệu hay nối tới máy khác (chỉ bản nhà hàng).
2. Kiểm tra máy. Dòng "Chưa đạt" thì chưa cài được, kèm cách xử lý.

   | Kiểm tra | Yêu cầu |
   |---|---|
   | Windows | 10 bản 1809 trở lên, 64-bit. Máy chip ARM chỉ làm được máy phụ |
   | RAM | 2 GB cho máy giữ dữ liệu. Dưới 4 GB thì cảnh báo |
   | Ổ Windows còn trống | 6 GB cho máy giữ dữ liệu, 2 GB cho bản demo, 1 GB khi không phải cài SQL Server |
   | Loại ổ đĩa | Ổ NVMe báo sector lớn hơn 4 KB làm SQL Server không chạy. Bộ cài hỏi rồi sửa theo [hướng dẫn của Microsoft](https://learn.microsoft.com/troubleshoot/sql/database-engine/database-file-operations/troubleshoot-os-4kb-disk-sector-size) |

3. Cài SQL Server nếu thiếu, cho người đang dùng Windows quyền mở. Đã có thì dùng lại.
4. Nếu được chọn: bật kết nối mạng của SQL Server và mở cổng 1433 cho mạng Private.
5. Chép chương trình và tạo lối tắt. Người dùng Windows thường không sửa được thư mục cài.

Cơ sở dữ liệu do app tự tạo ở lần mở đầu.

## Gỡ cài đặt

Gỡ trong Settings của Windows, mục Apps, không cần file gỡ riêng. Cửa sổ của Ordlist hỏi giữ hay xóa dữ liệu, mặc định giữ.

Muốn xóa sạch: chọn "Xóa hẳn dữ liệu của quán", rồi chọn Có khi được hỏi gỡ SQL Server. Câu hỏi này chỉ hiện khi SQL Server do chính bộ cài thêm vào và không còn dữ liệu nào. SQL Server có sẵn trên máy, hoặc còn dữ liệu của chương trình khác, luôn được giữ. File sao lưu cũng được giữ, muốn xóa thì tự xóa.

Hai thứ không gỡ theo: thư viện Visual C++ của Microsoft và thiết lập ổ đĩa sector 4 KB, vì chương trình khác có thể đang cần.

## Khi khách báo lỗi

Xin thư mục `C:\ProgramData\Ordlist\nhat-ky-cai-dat`. File `.exe` chưa có chữ ký số nên Windows có thể hiện "Windows protected your PC": bấm **More info**, **Run anyway**.

Cài không cần bấm: `Ordlist-Setup-1.0.0.exe /VERYSILENT /VAITRO=mayphu`, hoặc `/VAITRO=maychu /CHOMAYKHAC=1`.

## Các file

| File | Việc |
|---|---|
| `Ordlist.iss` | Kịch bản Inno Setup: các trang, kiểm tra máy, cập nhật, gỡ |
| `cai-sql.ps1` | Nằm trong `Setup.exe`, cài và cấu hình SQL Server trên máy khách |
| `dong-goi.ps1` | Dựng `Setup.exe` |
| `thu-bo-cai.ps1` | Cài, mở, cập nhật rồi gỡ thử. Chỉ chạy trên máy thử; GitHub Actions tự chạy khi mã nguồn thay đổi |
| `Vietnamese.isl` | Bản dịch của cộng đồng Inno Setup |

Không đổi `AppId` trong `Ordlist.iss`, nếu không Windows sẽ coi bản mới là một chương trình khác.
