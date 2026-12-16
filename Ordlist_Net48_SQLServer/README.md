# ORDLIST — Phần mềm Quản lý Lên Đơn Món Ăn Theo Mẫu & Xuất File `.docx`

Ứng dụng Desktop Windows xây dựng theo chuẩn kiến trúc 3 lớp (WinForms `.NET Framework 4.8`, `C# 7.3`, `SQL Server 2022`, `ADO.NET`), hỗ trợ quán ăn/nhà hàng/dịch vụ đặt tiệc quản lý danh mục món ăn, thiết lập Combo/Thực đơn mẫu, lên đơn nhanh kết hợp tùy chỉnh, tính toán chiết khấu/phụ phí/VAT tự động và xuất phiếu đặt món/báo giá ra file Microsoft Word (`.docx`) không phụ thuộc cài đặt Office.

## 1. Công nghệ & Kiến trúc
- **Ngôn ngữ & Framework:** C# 7.3, Windows Forms, `.NET Framework 4.8` (mở `[Design]` tức thì trên Visual Studio 2022, không thư viện giao diện ngoài).
- **Cơ sở dữ liệu:** Microsoft SQL Server 2022 / 2019 (`OrdlistDB`), truy cập dữ liệu thuần ADO.NET (`System.Data.SqlClient` + `SqlParameter` + `SqlTransaction`).
- **Bảo mật:** Mật khẩu băm **PBKDF2** (`Rfc2898DeriveBytes` + SHA256, 100.000 vòng lặp + Salt 16 bytes riêng cho từng tài khoản).
- **Xuất Word `.docx`:** OpenXML WordprocessingML thuần `.NET` (`System.IO.Compression`), hoạt động độc lập không cần cài Microsoft Word.

## 2. Cấu trúc thư mục dự án
```text
Ordlist_WinForms/
├── Ordlist.sln                  # Solution Visual Studio 2022
├── database.sql                 # Script tạo CSDL OrdlistDB (8 bảng + dữ liệu mẫu)
├── SYSTEM_PROMPT.md             # Chỉ dẫn gốc & quy chuẩn kiến trúc 3 lớp
├── TIENDO.md                    # Nhật ký tiến độ từng bước
├── BO_PROMPT_TRIEN_KHAI.md      # Bộ 12 Prompt triển khai đầy đủ
├── QA_REVIEW_VA_20_TESTCASE.md  # Báo cáo Code Review & 20 Test Cases
├── BAO_CAO_VA_PHAN_BIEN.md      # PlantUML ERD/Use Case, Dàn ý báo cáo & 10 câu hỏi phản biện
└── Ordlist/                     # Project duy nhất (3 lớp)
    ├── App.config               # Cấu hình chuỗi kết nối SQL Server (OrdlistDB)
    ├── Database.cs              # Tầng DAL (Execute, ExecuteNonQuery, ExecuteScalar, Transaction)
    ├── NhomMon.cs, MonAn.cs, ThucDonMau.cs, NhanVien.cs, DonHang.cs, CaiDatQuan.cs, XuatDocx.cs
    └── frmDangNhap, frmMDI, frmMonAn, frmNhomMon, frmThucDonMau, frmLenDon, frmLichSuDon, frmCaiDat
```

## 3. Hướng dẫn Cài đặt & Triển khai trên máy mới (Bản Release)
1. **Cài đặt SQL Server 2019 / 2022 Express** (chọn Windows Authentication).
2. **Tạo CSDL `OrdlistDB`:** Mở `database.sql` trong SSMS (hoặc chạy bằng `sqlcmd`) để tạo đủ 8 bảng và dữ liệu mẫu (5 nhóm món, 12 món ăn, 3 thực đơn mẫu, 1 cài đặt quán).
3. **Cấu hình `Ordlist.exe.config` (từ `App.config`)** trong thư mục `Ordlist\bin\Release\`:
   ```xml
   <connectionStrings>
     <add name="OrdlistDB"
          connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=OrdlistDB;Integrated Security=True;TrustServerCertificate=True;"
          providerName="System.Data.SqlClient" />
   </connectionStrings>
   ```
   *(Nếu dùng SQL Server bản mặc định, để `Data Source=localhost` hoặc `.`.)*
4. **Chạy `Ordlist.exe` & Khởi tạo Admin lần đầu:**
   - Do bảng `NHANVIEN` chưa hardcode tài khoản mẫu, lần mở đầu tiên phần mềm tự chuyển sang màn hình **KHỞI TẠO TÀI KHOẢN ADMIN**.
   - Nhập Họ tên, Tên đăng nhập (vd: `admin`) và Mật khẩu (>= 6 ký tự) → bấm **Tạo Admin**. Từ lần sau dùng tài khoản này để đăng nhập.
