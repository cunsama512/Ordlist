# Bản demo, bản nhà hàng và nhiều máy trong một quán

## Hai bản, một mã nguồn

| | Bản demo | Bản nhà hàng |
|---|---|---|
| Đóng gói | `dotnet publish src/Ordlist.UI -p:PublishProfile=win-x64` | `dotnet publish src/Ordlist.UI -p:PublishProfile=win-x64-nhahang` |
| Thư mục ra | `publish` | `publish-nhahang` |
| `BanCaiDat` trong appsettings.json | `Demo` | `NhaHang` |
| Nơi chứa dữ liệu | LocalDB, không có thì SQL Server đã cài | SQL Server Express |
| Tên CSDL | `ORDLIST_DEMO` | `ORDLIST_NHAHANG` |
| Dữ liệu ban đầu | Món có ảnh, khách, 3 tài khoản mẫu, khoảng 30 ngày đơn và ca làm | Trống, nhập qua form ở lần mở đầu |
| Nơi lưu kết nối | appsettings.json | `C:\ProgramData\Ordlist\ketnoi.json`, mật khẩu mã hóa bằng Windows |

Phần chỉ có ở bản demo nằm trong `src/Ordlist.UI/Demo` và trong các khối `#if BAN_DEMO`. File `.exe` của bản nhà hàng được biên dịch không có phần này, nên sửa appsettings.json cũng không bật lên được. Bản nhà hàng không bao giờ tự tắt SQL Server, vì máy khác trong quán đang dùng.

Ảnh món của bản demo nằm trong `src/Ordlist.UI/Demo/AnhMon`, tên file là ký hiệu món. Thêm hay đổi ảnh thì ghi nguồn vào `NGUON_ANH.txt` ở đó; file này phải luôn đi cùng bản demo gửi cho người khác.

`BanCaiDat` chỉ có tác dụng khi CSDL chưa có. Đổi nhầm giá trị này không làm mất hay trộn dữ liệu đã có.

## Kích hoạt bản nhà hàng

1. Mở Ordlist ở máy giữ dữ liệu. Sau khi chọn nơi lưu dữ liệu, app hiện mã máy, dạng `XXXX-XXXX-XXXX-XXXX`.
2. Quán gửi mã máy cho người bán. Người bán tạo mã kích hoạt bằng công cụ riêng rồi gửi lại, dạng chữ để dán hoặc tệp `.txt`.
3. Dán mã hoặc bấm "Lấy từ tệp...", rồi bấm Kích hoạt. Chỉ làm một lần, không cần Internet. Các máy khác trong quán không phải nhập.

Cài lại Windows hoặc đổi máy giữ dữ liệu thì mã máy đổi, phải xin mã mới. Dữ liệu cũ vẫn dùng được sau khi nhập.

Trước khi đóng gói lần đầu, dán khóa công khai của công cụ tạo mã vào `src/Ordlist.Business/KichHoat/KhoaCongKhai.cs`.

## Demo ba vai trò trên một máy

`Ordlist.UI.exe` mở bảng điều khiển demo. Mỗi vai trò là một tiến trình riêng: `--vai phucvu`, `--vai thungan`, `--vai admin`, tự đăng nhập bằng tài khoản mẫu. Mỗi vai trò có file cài đặt riêng `%AppData%\Ordlist\caidat-demo-<vai>.json`, nên không ghi đè lên nhau. `--dang-nhap` mở thẳng màn hình đăng nhập thường.

## Mỗi lần mở ứng dụng

1. Máy giữ dữ liệu: CSDL chưa có thì tạo. Đã có thì chỉ chạy các file `database/cap_nhat` chưa chạy, mỗi file một giao dịch.
2. Máy nối qua mạng: chỉ kiểm tra. Không tạo, không cập nhật.
3. Không có đường nào trong ứng dụng xóa hoặc tạo lại CSDL, trừ bước gỡ cài đặt. Riêng bản demo có thêm nút "Đặt lại dữ liệu demo", chỉ chịu làm trên CSDL tên `ORDLIST_DEMO`.

Khi có bản mới: cập nhật và mở Ordlist ở máy giữ dữ liệu trước, rồi tới các máy khác. Không chép đè `appsettings.json` của bản này lên bản kia.

## Cài cho một quán có nhiều máy

Cách nhanh nhất là dùng [Setup.exe](../dong-goi/README.md):

1. Máy giữ dữ liệu: chọn "Máy giữ dữ liệu" và đánh dấu "Cho các máy khác trong quán nối vào máy này". Mở Ordlist, nhập thông tin quán, chọn Có ở câu hỏi về máy khác, bấm "Tạo mật khẩu mới".
2. Các máy khác: chọn "Máy phụ", mở Ordlist, nhập tên máy và mật khẩu đó.

Phần dưới là cách tự làm từng bước khi không dùng `Setup.exe`.

**Máy giữ dữ liệu** (máy mở suốt giờ bán, nên là máy thu ngân)

1. Cài SQL Server Express, giữ tên mặc định `SQLEXPRESS`. Cài thêm SSMS.
2. Mở Ordlist, chọn "Máy này giữ dữ liệu", nhập mã kích hoạt, rồi nhập thông tin quán và tài khoản Chủ quán.
3. Ở câu hỏi về máy khác, chọn Có, rồi làm bốn bước trên màn hình:
   1. SSMS: chuột phải tên server, Properties, Security, chọn "SQL Server and Windows Authentication mode".
   2. SQL Server Configuration Manager: Protocols for SQLEXPRESS, bật TCP/IP; mở TCP/IP, IP Addresses, IPAll: xóa trống TCP Dynamic Ports, TCP Port gõ `1433`.
   3. SQL Server Services: Restart dịch vụ SQL Server (SQLEXPRESS).
   4. Windows Defender Firewall with Advanced Security: Inbound Rules, New Rule, Port, TCP 1433, Allow, chỉ chọn Private. Mạng của quán phải đang để là Private.
4. Bấm "Tạo mật khẩu mới", ghi lại địa chỉ và mật khẩu, bấm "Kiểm tra máy này".

**Các máy khác**: mở Ordlist, chọn "Nối tới máy khác trong quán", nhập địa chỉ và mật khẩu. Không cần cài SQL Server.

Nên dùng tên máy thay cho địa chỉ IP, vì IP có thể đổi khi khởi động lại router.

Không mở cổng 1433 ra Internet (không cấu hình port forwarding trên router).

## Quyền của các máy nối qua mạng

Dùng chung tài khoản SQL `ordlist_app`: đọc, ghi dữ liệu và sao lưu. Không tạo, sửa, xóa được bảng. Quyền Chủ quán, Thu ngân, Phục vụ vẫn do Ordlist kiểm tra theo tài khoản đăng nhập. Mật khẩu kết nối mã hóa theo máy: ai dùng được Windows trên máy đó và biết lập trình thì vẫn giải mã được, nên máy bị mất thì phải tạo mật khẩu mới.

## Gỡ cài đặt

Cài bằng `Setup.exe` thì gỡ trong Settings của Windows, dùng bản giải nén thì bấm đúp `Go cai dat Ordlist.cmd`. Cả hai mở cùng một cửa sổ. Mặc định giữ dữ liệu. Muốn xóa thì cần mật khẩu Chủ quán và gõ xác nhận; ô "Sao lưu trước khi xóa" được chọn sẵn, sao lưu lỗi thì không xóa. File sao lưu nằm trong thư mục Backup của SQL Server trên máy giữ dữ liệu. Máy nối qua mạng chỉ xóa được cài đặt của chính nó.
