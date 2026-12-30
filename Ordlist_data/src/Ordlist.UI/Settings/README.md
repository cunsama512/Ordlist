# Settings

| Lớp | Lưu gì | Ở đâu |
|---|---|---|
| `CauHinhUngDung` | Đang là bản demo hay nhà hàng | `appsettings.json` cạnh file `.exe` |
| `KetNoiMay` | Nơi chứa dữ liệu của quán | `C:\ProgramData\Ordlist\ketnoi.json` |
| `CaiDatNguoiDung` | Máy in, sáng/tối và lựa chọn riêng | `%AppData%\Ordlist\caidat.json` |

`SqlServerTrenMay` tìm các SQL Server đã cài trên máy. Mật khẩu kết nối trong `ketnoi.json` được Windows mã hóa. Không lưu mật khẩu đăng nhập ở bất kỳ file nào.
