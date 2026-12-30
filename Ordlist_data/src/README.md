# Mã nguồn

| Project | Việc chính |
|---|---|
| [Ordlist.Core](Ordlist.Core/README.md) | Kiểu dữ liệu và interface dùng chung |
| [Ordlist.Data](Ordlist.Data/README.md) | Nói chuyện với SQL Server |
| [Ordlist.Business](Ordlist.Business/README.md) | Quy tắc bán hàng, tính tiền, kiểm tra quyền |
| [Ordlist.UI](Ordlist.UI/README.md) | Cửa sổ, trang và in ấn |

Đường đi của một thao tác: trang ở `UI` gọi service ở `Business`, service kiểm tra rồi gọi repository ở `Data`. Repository trả về kiểu dữ liệu khai báo trong `Core`.
