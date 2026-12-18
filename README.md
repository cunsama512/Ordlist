# Ordlist — Phần mềm Quản lý Lên Đơn Món Ăn Theo Mẫu & Xuất File `.docx`

Ứng dụng Desktop Windows (**C# WinForms trên .NET 8 + Guna.UI2 + SQLite + OpenXML SDK**) hỗ trợ quán ăn/nhà hàng quản lý thực đơn, tạo Combo/Thực đơn mẫu, lên đơn nhanh kết hợp tùy chỉnh món, tính chiết khấu/phụ phí/VAT tự động, xuất phiếu đặt món `.docx`, quản lý & cấp tài khoản nhân viên, và thống kê doanh thu.

Ngoài bản chính `.NET 8 + Guna.UI2` (`Ordlist.sln`), repo còn đính kèm bản chuẩn Lab 08 (`.NET Framework 4.8 + SQL Server 2022`) tại `Ordlist_Net48_SQLServer/` cùng đầy đủ file SQL, backup `.bak`, QA Review, 20 Test Case và tài liệu phản biện.

## Cấu trúc dự án
```
Ordlist/
├── 01_Docs/                     # QA Review, 20 Test Cases, Báo cáo & 10 câu phản biện, Quy chuẩn Lab08
├── 02_Design/
│   ├── Database/                # Ordlist_ERD.erdplus, ordlist_sqlite.sql, database_OrdlistDB_SQLServer2022.sql, OrdlistDB.bak
│   └── UML/                     # UseCase_Class_Activity.md (Use Case, Class, Activity)
├── 04_SampleData/               # Dữ liệu menu mẫu (menu_mau.csv)
├── Ordlist_Net48_SQLServer/     # Bản chuẩn Lab 08 (.NET Framework 4.8 + SQL Server 2022, 11 Form thuần)
├── src/
│   ├── Ordlist.Core/            # Entities, Enums, ReportModels
│   ├── Ordlist.Data/            # SQLite DbHelper, Migrations & Repositories
│   ├── Ordlist.Business/        # AuthService, MenuService, TemplateService, OrderService, ReportService, DocxExportService
│   └── Ordlist.UI/              # 10 giao diện WinForms (.NET 8 + Guna.UI2, mở được VS [Design])
├── tests/
│   └── Ordlist.Tests/           # 7 xUnit Tests (Auth/RBAC, Order/Cancel, Formula, Report, Docx Export)
└── Ordlist.sln
```

## 10 Giao diện WinForms (`src/Ordlist.UI`)
1. **Đăng nhập (`frmLogin`)**: Xác thực qua CSDL SQLite, phân quyền Quản lý / Nhân viên, hỗ trợ gửi yêu cầu cấp lại mật khẩu.
   - Tài khoản Quản lý (Admin): `admin` / `123456`
   - Tài khoản Nhân viên (Staff): `nhanvien` / `123456`
2. **Màn hình chính (`frmMain`)**: Sidebar điều hướng Guna.UI2 tự động ẩn/hiện menu theo vai trò, hỗ trợ Đổi mật khẩu & Đăng xuất.
3. **Lên đơn theo mẫu & Xuất `.docx` (`frmLenDon`)**: Nạp nhanh Combo/Thực đơn mẫu, thêm/bớt món lẻ, cảnh báo món Hết, mã giảm giá (`GIAM10`, `GIAM20` chỉ dành cho Quản lý), phụ phí, VAT, lưu SQLite và xuất phiếu `.docx`.
4. **Quản lý danh mục món ăn (`frmQuanLyMon`)**: Thêm/sửa/xóa, tìm kiếm, lọc theo nhóm/trạng thái, chuyển nhanh Còn/Hết.
5. **Quản lý Combo / Thực đơn mẫu (`frmQuanLyCombo`)**: Tạo/sửa/xóa các Set tiệc, Combo trưa, Thực đơn nhóm.
6. **Lịch sử đơn hàng (`frmLichSuDon`)**: Tra cứu, lọc đơn, xem chi tiết, mở sửa, nhân bản đơn cũ, xuất lại `.docx`, và **Hủy đơn (Admin)**.
7. **Cài đặt & Sao lưu (`frmCaiDat`)** *(Admin)*: Cấu hình thông tin quán, chọn biểu mẫu `.docx` tùy chỉnh và sao lưu tệp CSDL `.db`.
8. **Quản lý Nhân viên & Cấp lại tài khoản (`frmQuanLyNhanVien`)** *(Admin)*: Tạo tài khoản mới, phân vai trò, cấp lại mật khẩu cho nhân viên quên mật khẩu, khóa/mở khóa tài khoản (chặn tự khóa Admin đang đăng nhập).
9. **Báo cáo Thống kê Doanh thu (`frmThongKe`)** *(Admin)*: Lọc theo khoảng ngày, 3 thẻ KPI (Tổng doanh thu, Số đơn hợp lệ, Giá trị TB/đơn — loại trừ đơn đã hủy), bảng doanh thu theo ngày và Top 10 món bán chạy.
10. **Đổi mật khẩu cá nhân (`frmDoiMatKhau`)** *(Mọi tài khoản)*: Xác thực mật khẩu cũ trước khi cập nhật mật khẩu mới.

## Phân quyền Quản lý (Admin) vs Nhân viên (Staff)
| Chức năng | Quản lý (Admin) | Nhân viên (Staff) |
|---|:---:|:---:|
| Lên đơn, nạp Combo, xuất `.docx`, dùng mã `GIAM10` | ✅ | ✅ |
| Dùng mã VIP `GIAM20`, Làm mới đơn | ✅ | ❌ |
| Xem/thêm/sửa món & Combo | ✅ | ✅ |
| Xóa món, xóa Combo | ✅ | ❌ |
| Xem lịch sử, sửa, nhân bản, xuất lại `.docx` | ✅ | ✅ |
| Hủy đơn hàng (`CancelOrder`) | ✅ | ❌ |
| Quản lý Nhân viên, tạo TK & cấp lại mật khẩu | ✅ | ❌ |
| Báo cáo Thống kê doanh thu | ✅ | ❌ |
| Cài đặt quán & Sao lưu CSDL | ✅ | ❌ |
| Tự đổi mật khẩu cá nhân | ✅ | ✅ |

## Cách chạy nhanh
```powershell
dotnet build Ordlist.sln
dotnet test Ordlist.sln
dotnet run --project src/Ordlist.UI/Ordlist.UI.csproj
```
