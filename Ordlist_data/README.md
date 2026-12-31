# Ordlist

Ứng dụng quản lý bán hàng / gọi món WinForms theo kiến trúc 4 tầng (`Core`, `Data`, `Business`, `UI`). Từng thư mục trong [src](src/README.md) có README riêng.

## Chạy trên Windows

1. Cài .NET 10 SDK (hoặc Visual Studio 2026 có mục ".NET desktop development") và SQL Server Express LocalDB (thường có sẵn cùng Visual Studio). Không cần SSMS.
2. Không cần chạy script: lần mở đầu, ứng dụng tự tạo CSDL `ORDLIST_DEMO` với dữ liệu mẫu, các lần sau giữ nguyên dữ liệu. Bản demo mở bảng điều khiển trước: từ đó mở ba cửa sổ Phục vụ, Thu ngân, Chủ quán, hoặc đặt lại dữ liệu mẫu.
3. Máy không có LocalDB thì bản demo dùng SQL Server đã cài. Nếu SQL Server đang tắt, ứng dụng hỏi rồi bật lên, và tắt lại khi đóng hết cửa sổ. Muốn chỉ định một SQL Server khác thì sửa trong `src/Ordlist.UI/appsettings.json` (trong JSON phải viết hai dấu `\`).
4. Chạy từ thư mục này: `dotnet run --project src/Ordlist.UI`

Tạo file `.exe` bấm đúp là chạy, không cần cài .NET: `dotnet publish src/Ordlist.UI -p:PublishProfile=win-x64`. Kết quả nằm ở thư mục `publish`, luôn chép `appsettings.json` đi cùng file `.exe`.

Bản bán cho nhà hàng (dữ liệu trống, nhập thông tin quán ở lần mở đầu, nối nhiều máy): dùng `-p:PublishProfile=win-x64-nhahang`. Xem [nhiều máy và bản bán](docs/nhieu-may-va-ban-ban.md).

Tài khoản thử, mật khẩu `123456`: `admin` (Chủ quán), `thungan` (Thu ngân), `phucvu` (Phục vụ).

Đóng gói thành `Setup.exe` để gửi cho người khác: bấm đúp `dong-goi/Dong goi.cmd`. Xem [bộ cài đặt](dong-goi/README.md).

## Test

`dotnet test tests/Ordlist.Tests`. Muốn chạy cả test với SQL Server thật thì đặt biến môi trường `ORDLIST_TEST_DB` là chuỗi kết nối.

## Thêm một mục vào menu

1. Viết trang kế thừa `TrangCoSo` (là UserControl), ghi đè `ApDungMau` để có sáng/tối. Tô nút, ô nhập và bảng bằng `ToMau`.
2. Thêm service của phần mình vào `src/Ordlist.UI/DichVu.cs`.
3. Trong `frmMain.TaoDanhSachMuc()`, điền trang vào đúng mục, ví dụ:

```csharp
// Chỉ Chủ quán thấy mục này. Bỏ LaChuQuan thì vai trò nào cũng thấy.
new("Báo cáo", () => new ucBaoCao(_dichVu.BaoCao, _dichVu.NhatKy, _nguoiDung), LaChuQuan, BieuTuong.BaoCao),
```

Nút "Thu ngân" (Phục vụ thấy là "Lên đơn") nằm trong constructor của `frmMain`.

- Mục chưa có trang tự hiện "Mục này chưa làm".
- Ẩn mục chưa đủ để chặn quyền: service cũng phải tự kiểm tra vai trò như `NhanVienService`.
- Mỗi lần bấm menu là tạo trang mới và hủy trang cũ, nên dữ liệu đang nhập dở phải tự lưu hoặc hỏi trước.
