# Test

Chạy trong thư mục `Ordlist_data`:

```
dotnet test tests/Ordlist.Tests
```

Mặc định chỉ chạy những test không cần CSDL. Muốn chạy với SQL Server thật, trước hết mở `database/csdl_sql_server_ordlist.sql` trong SSMS và chạy để có CSDL `ORDLIST`, rồi gõ trong PowerShell:

```
$env:ORDLIST_TEST_DB = "Server=.\SQLEXPRESS;Database=ORDLIST;Integrated Security=True;TrustServerCertificate=True"
dotnet test tests/Ordlist.Tests
```

Chỉ dùng SQL Server trên máy test, đừng trỏ vào máy của quán. Nếu đã mở bản demo trên máy này thì xóa CSDL `ORDLIST_DEMO` trước, vì `DuLieuDemoTests` tự tạo lại nó.

Tên file cho biết phần được thử, ví dụ `TinhTienServiceTests` thử công thức tính tiền. `KhoNguoiDungGia` là kho giả, giúp test chạy mà không cần CSDL.
