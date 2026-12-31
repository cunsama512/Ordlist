# Ordlist.UI

Ứng dụng Windows Forms, project để chạy.

- `Program.cs`: điểm bắt đầu
- `DichVu.cs`: ghép repository với service, nơi đăng ký service mới
- [`Forms/`](Forms/README.md): các cửa sổ và trang
- [`Controls/`](Controls/README.md): thành phần giao diện dùng lại
- [`Theme/`](Theme/README.md): màu, nút, sáng và tối
- [`Printing/`](Printing/README.md): hóa đơn nhiệt và phiếu bếp
- [`Settings/`](Settings/README.md): cấu hình lưu trên từng máy
- [`Demo/`](Demo/README.md): phần chỉ có ở bản demo
- [`HuongDan/`](HuongDan/README.md): nguồn của file hướng dẫn sử dụng `Ordlist.chm`
- `HinhAnh/`: logo và hình trang đăng nhập. `NGUON_HINH.txt` ghi nguồn, giấy phép và luôn đi kèm app
- [`Templates/`](Templates/README.md): mẫu hóa đơn Word
- `Properties/PublishProfiles/`: cách đóng gói hai bản

`appsettings.json` thuộc bản demo, `appsettings.NhaHang.json` thuộc bản nhà hàng. Lúc đóng gói, app tự lấy đúng file và đặt tên là `appsettings.json`.
