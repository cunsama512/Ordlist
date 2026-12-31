# Ordlist

Phần mềm gọi món và tính tiền cho nhà hàng, chạy trên Windows. Phục vụ lên đơn, bếp nhận phiếu, Thu ngân thu tiền, Chủ quán xem doanh thu, tất cả dùng chung một cơ sở dữ liệu trong mạng của quán.

Đồ án môn Lập trình Windows, viết bằng C# (.NET 10, WinForms) và SQL Server.

![Màn hình lên đơn: thực đơn có ảnh bên trái, đơn đang lập bên phải](Ordlist_data/docs/hinh/len-don.png)

## Tính năng

- **Lên đơn** tại chỗ, mang đi, giao hàng, với món lẻ, combo, ghi chú món, mã giảm giá, phụ phí và VAT.
- **Giao hàng** theo ba bước Chờ giao, Đang giao, Đã giao, khách trả tiền trước hoặc trả lúc nhận.
- **Phiếu bếp** tự xếp hàng chờ in ở máy quầy. Sửa đơn đã gửi thì phiếu mới chỉ ghi phần thay đổi.
- **Thanh toán** bằng tiền mặt, chuyển khoản (hiện ảnh QR của quán) hoặc thẻ. In hóa đơn nhiệt 80 mm hoặc xuất Word.
- **Ca làm**: Thu ngân nhập tiền đầu ca, cuối ca đếm két và chốt. Chốt xong app tự sao lưu.
- **Báo cáo** doanh thu, món bán chạy, đơn hủy, ca làm và nhật ký thao tác, xuất được Excel.
- **Nhiều máy cùng lúc**: hai người sửa một đơn thì người lưu sau được báo, không ghi đè âm thầm.
- **Hướng dẫn có sẵn trong app**: việc cần làm theo từng vai trò khi đăng nhập, F1 mở file hướng dẫn.
- **Giao diện sáng và tối**, tự khóa sau 15 phút không dùng.

![Trang tổng quan của Chủ quán: doanh thu, số đơn, biểu đồ theo giờ và món bán chạy](Ordlist_data/docs/hinh/tong-quan.png)

## Chạy thử

Cần Windows 64-bit, .NET 10 SDK và SQL Server LocalDB (hoặc một SQL Server đã cài).

```
git clone https://github.com/cunsama512/Ordlist.git
cd Ordlist/Ordlist_data
dotnet run --project src/Ordlist.UI
```

Lần đầu, app tự tạo dữ liệu mẫu, không cần chạy script SQL. Ở bảng điều khiển demo, bấm **Mở cả ba cửa sổ** để xem ba vai trò làm việc cùng lúc.

| Tài khoản mẫu | Vai trò | Mật khẩu |
|---|---|---|
| `admin` | Chủ quán | `123456` |
| `thungan` | Thu ngân | `123456` |
| `phucvu` | Phục vụ | `123456` |

Các tài khoản này chỉ có trong bản demo. Bản nhà hàng bắt đầu trống và Chủ quán tự đặt mật khẩu. Đóng gói `.exe` và chạy test: xem [Ordlist_data/README.md](Ordlist_data/README.md).

## Mã nguồn

| Thư mục | Nội dung |
|---|---|
| [Ordlist_data/src](Ordlist_data/src/README.md) | Bốn tầng: `Core`, `Data`, `Business`, `UI` |
| [Ordlist_data/tests](Ordlist_data/tests/README.md) | Test tự động (xUnit) |
| [Ordlist_data/docs](Ordlist_data/docs/README.md) | Kiến trúc, cách nối nhiều máy |
| [Ordlist_data/dong-goi](Ordlist_data/dong-goi/README.md) | Đóng gói thành `Setup.exe`, quản lý phiên bản |
| [database](database/README.md) | Script SQL Server và các bản nâng cấp |
| [requirements](requirements/yeu-cau-chuc-nang.md) | Yêu cầu và quy tắc nghiệp vụ |

Muốn sửa mã nguồn, đọc [AGENTS.md](AGENTS.md) trước.

## Chưa có

Báo cáo Crystal Reports, bán hàng khi mất mạng, tích điểm và hóa đơn điện tử.

## Nguồn hình ảnh

- Ảnh món trong bản demo lấy từ Wikimedia Commons, mỗi ảnh có giấy phép riêng: [NGUON_ANH.txt](Ordlist_data/src/Ordlist.UI/Demo/AnhMon/NGUON_ANH.txt).
- Hình ở trang đăng nhập ghép từ Fluent UI Emoji của Microsoft, giấy phép MIT: [NGUON_HINH.txt](Ordlist_data/src/Ordlist.UI/HinhAnh/NGUON_HINH.txt).
