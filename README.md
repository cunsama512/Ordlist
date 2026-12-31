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

## Cài bản nhà hàng cho quán

Bản nhà hàng dùng để bán hàng thật: dữ liệu bắt đầu trống, không có tài khoản mẫu và cần mã kích hoạt. Quán nhận bộ cài `Ordlist-Setup-<phiên bản>.exe` và mã từ người bán. Muốn xem thử thì dùng bản demo ở trên.

**Cần có:** Windows 10 bản 1809 trở lên, 64-bit. Mỗi quán chọn một máy giữ dữ liệu, bật suốt giờ bán, có ít nhất 2 GB RAM và 6 GB trống. Không cần Internet.

### Cài và kích hoạt

1. Chạy file Setup trên **máy giữ dữ liệu**. Bộ cài tự kiểm tra máy và cài SQL Server nếu thiếu. Nếu Windows hiện "Windows protected your PC", hãy chắc chắn file đến từ người bán, rồi bấm **More info**, **Run anyway**.
2. Mở Ordlist. Màn hình **Kích hoạt** hiện mã máy dạng `XXXX-XXXX-XXXX-XXXX`. Bấm **Chép mã** và gửi cho người bán.
3. Dán mã nhận được vào ô **Mã kích hoạt**, hoặc bấm **Lấy từ tệp...**, rồi bấm **Kích hoạt**.
4. Nhập thông tin quán và tạo tài khoản Chủ quán. App hiện **mã khôi phục** đúng một lần: ghi ra giấy và cất kỹ, vì cần nó khi Chủ quán quên mật khẩu.
5. Quán có nhiều máy: chạy cùng file Setup trên từng máy còn lại, chọn **Máy phụ, nối tới máy giữ dữ liệu**, rồi làm theo [hướng dẫn nối nhiều máy](Ordlist_data/docs/nhieu-may-va-ban-ban.md). Máy phụ không cần mã.

Mỗi mã dùng cho một máy giữ dữ liệu và chỉ nhập một lần. Cài lại Windows hoặc đổi máy giữ dữ liệu thì cần mã mới.

### Cập nhật

1. Chủ quán vào **Cài đặt**, bấm **Sao lưu ngay** và chép bản sao ra USB.
2. Đóng Ordlist trên mọi máy.
3. Trên máy giữ dữ liệu, chạy file Setup mới đè lên bản cũ, rồi mở app để nâng cấp dữ liệu.
4. Cập nhật các máy phụ. Mọi máy phải dùng cùng phiên bản.

### Gỡ cài đặt

Mở Settings của Windows, mục Apps, rồi gỡ Ordlist. App hỏi giữ hay xóa dữ liệu, mặc định là giữ.

Muốn xóa sạch, chọn **Xóa hẳn dữ liệu của quán**. Từ bản 1.0.1, bộ gỡ hỏi thêm có gỡ SQL Server không, nếu chính bộ cài đã thêm nó vào và trong đó không còn dữ liệu nào. SQL Server có sẵn từ trước và các file sao lưu luôn được giữ lại.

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
