# HuongDan

Nguồn của file hướng dẫn sử dụng `Ordlist.chm` (HTML Help). File `.chm` được nhúng vào `.exe`; trong app nhấn F1 để mở.

- `*.htm`: mỗi trang một file, sửa bằng Notepad hay VS Code, lưu dạng UTF-8
- `kieu.css`: kiểu chữ và màu chung
- `Ordlist.hhc`: cây mục lục bên trái, lưu bằng bảng mã Windows-1258 (Vietnamese)
- `Ordlist.hhp`: danh sách file và thiết lập, cũng dùng Windows-1258

Sửa trang nào xong thì tạo lại `.chm` rồi mới build app, bằng một trong hai cách:

- Mở `Ordlist.hhp` bằng HTML Help Workshop, bấm Compile
- Dùng `chmcmd` đi kèm Free Pascal: `chmcmd Ordlist.hhp`

Thêm trang mới thì ghi tên vào `Ordlist.hhp`, `Ordlist.hhc` và `index.htm`. Trang mở bằng F1 ở từng mục khai báo trong `Forms/Help/NoiDungHuongDan.cs`.

Mở thẳng `Ordlist.chm` tải từ Internet mà thấy trang trắng thì chuột phải vào file, chọn Properties, đánh dấu Unblock.
