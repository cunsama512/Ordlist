# Ordlist — Phần mềm Quản lý Lên Đơn Món Ăn Theo Mẫu & Xuất File `.docx`

Ứng dụng Desktop Windows (C# WinForms trên .NET 8 + SQLite + OpenXML SDK) hỗ trợ quán ăn/nhà hàng quản lý thực đơn, tạo Combo/Thực đơn mẫu, lên đơn nhanh kết hợp tùy chỉnh món, tính chiết khấu/phụ phí/VAT tự động và xuất phiếu đặt món/báo giá ra file Microsoft Word (`.docx`).

## Cấu trúc dự án
```
Ordlist/
├── 01_Docs/                 # Tài liệu yêu cầu, quy trình, hướng dẫn
├── 02_Design/
│   ├── Database/            # Ordlist_ERD.erdplus, ordlist_sqlite.sql, ordlist_sqlserver.sql
│   └── UML/                 # UseCase_Class_Activity.md (Use Case, Class, Activity)
├── 04_SampleData/           # Dữ liệu menu mẫu (menu_mau.csv)
├── src/
│   ├── Ordlist.Core/        # Entities & Enums
│   ├── Ordlist.Data/        # SQLite DbHelper, Migrations & Repositories
│   ├── Ordlist.Business/    # Services & DocxExportService (OpenXML SDK)
│   └── Ordlist.UI/          # 7 giao diện WinForms (.NET 8)
├── tests/
│   └── Ordlist.Tests/       # xUnit Tests
└── Ordlist.sln
```

## 7 Giao diện đã xây dựng
1. **Đăng nhập (`frmLogin`)**: Xác thực qua CSDL SQLite, phân quyền Quản lý / Nhân viên, hỗ trợ Quên mật khẩu.
   - Tài khoản Quản lý: `admin` / `123456`
   - Tài khoản Nhân viên: `nhanvien` / `123456`
2. **Màn hình chính (`frmMain`)**: Thanh điều hướng sidebar các module & thông tin phiên đăng nhập.
3. **Lên đơn theo mẫu & Xuất `.docx` (`frmLenDon`)**: Nạp nhanh Combo/Thực đơn mẫu, thêm/bớt món lẻ, cảnh báo món Hết, mã giảm giá (`GIAM10`, `GIAM20` cho Quản lý), phụ phí, VAT, lưu SQLite và xuất phiếu `.docx`.
4. **Quản lý danh mục món ăn (`frmQuanLyMon`)**: Thêm/sửa/xóa, tìm kiếm, lọc theo nhóm/trạng thái, chuyển nhanh Còn/Hết.
5. **Quản lý Combo / Thực đơn mẫu (`frmQuanLyCombo`)**: Tạo/sửa/xóa các Set tiệc, Combo trưa, Thực đơn nhóm.
6. **Lịch sử đơn hàng (`frmLichSuDon`)**: Tra cứu, lọc đơn, xem chi tiết, mở sửa, nhân bản đơn cũ và xuất lại `.docx`.
7. **Cài đặt & Sao lưu (`frmCaiDat`)**: Cấu hình thông tin quán, chọn biểu mẫu `.docx` tùy chỉnh và sao lưu tệp CSDL `.db`.

## Cách chạy nhanh
```powershell
dotnet build Ordlist.sln
dotnet test Ordlist.sln
dotnet run --project src/Ordlist.UI/Ordlist.UI.csproj
```
