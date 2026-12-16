# BƯỚC 11: SƠ ĐỒ PLANTUML, DÀN Ý BÁO CÁO & 10 CÂU HỎI PHẢN BIỆN — ORDLIST

## 1. Mã PlantUML — Sơ đồ ERD (`OrdlistDB` — 8 bảng)

```plantuml
@startuml
hide circle
skinparam linetype ortho

entity "NHOMMON" as nhom {
  * MaNhomMon : INT <<PK>>
  --
  * MaCodeNhom : NVARCHAR(30) <<UQ>>
  * TenNhomMon : NVARCHAR(100)
  ThuTu : INT
  TrangThai : BIT
}

entity "MONAN" as mon {
  * MaMonAn : INT <<PK>>
  --
  * MaCodeMon : NVARCHAR(30) <<UQ>>
  * TenMonAn : NVARCHAR(150)
  * MaNhomMon : INT <<FK>>
  DonViTinh : NVARCHAR(30)
  DonGia : DECIMAL(18,0)
  TinhTrangMon : NVARCHAR(20)
  TrangThai : BIT
}

entity "THUCDONMAU" as mau {
  * MaThucDonMau : INT <<PK>>
  --
  * MaCodeMau : NVARCHAR(30) <<UQ>>
  * TenThucDonMau : NVARCHAR(150)
  MoTa : NVARCHAR(300)
  GhiChuMacDinh : NVARCHAR(300)
  TrangThai : BIT
}

entity "CHITIETTHUCDONMAU" as ctmau {
  * MaThucDonMau : INT <<PK, FK>>
  * MaMonAn : INT <<PK, FK>>
  --
  SoLuongMacDinh : INT
  GhiChuMacDinh : NVARCHAR(255)
}

entity "NHANVIEN" as nv {
  * MaNhanVien : INT <<PK>>
  --
  * HoTenNhanVien : NVARCHAR(100)
  NgaySinh : DATE
  DienThoai : NVARCHAR(20)
  * TenDangNhap : NVARCHAR(50) <<UQ>>
  MatKhauHash : NVARCHAR(255)
  MatKhauSalt : NVARCHAR(255)
  VaiTro : NVARCHAR(20)
  TrangThai : BIT
}

entity "DONHANG" as dh {
  * MaDonHang : INT <<PK>>
  --
  * MaCodeDon : NVARCHAR(40) <<UQ>>
  * TenKhachHang : NVARCHAR(120)
  BanHoacDiaChi : NVARCHAR(200)
  NgayLap : DATETIME
  MaThucDonMau : INT <<FK>>
  * MaNhanVien : INT <<FK>>
  TamTinh : DECIMAL(18,0)
  TienGiamGia : DECIMAL(18,0)
  PhuPhi : DECIMAL(18,0)
  TienVAT : DECIMAL(18,0)
  TongThanhToan : DECIMAL(18,0)
  TinhTrangDon : NVARCHAR(30)
  TrangThai : BIT
}

entity "CHITIETDONHANG" as ctdh {
  * MaDonHang : INT <<PK, FK>>
  * MaMonAn : INT <<PK, FK>>
  --
  TenMonLuu : NVARCHAR(150)
  DonViTinhLuu : NVARCHAR(30)
  DonGiaLuu : DECIMAL(18,0)
  SoLuong : INT
  ThanhTien : DECIMAL(18,0)
  GhiChuMon : NVARCHAR(255)
}

entity "CAIDATQUAN" as cd {
  * MaCaiDat : INT <<PK>>
  --
  TenQuan : NVARCHAR(150)
  DiaChi : NVARCHAR(300)
  DienThoai : NVARCHAR(30)
  DuongDanMauDocx : NVARCHAR(500)
  VATMacDinh : DECIMAL(5,2)
}

nhom ||--o{ mon : "phân loại"
mau ||--|{ ctmau : "chứa món mẫu"
mon ||--o{ ctmau : "thuộc mẫu"
nv ||--o{ dh : "lập đơn"
mau |o--o{ dh : "áp dụng mẫu"
dh ||--|{ ctdh : "gồm chi tiết"
mon ||--o{ ctdh : "tham chiếu"
@enduml
```

## 2. Mã PlantUML — Sơ đồ Use Case

```plantuml
@startuml
left to right direction
actor "Nhân viên / Thu ngân" as NV
actor "Quản lý (Admin)" as QL

rectangle "Hệ thống Ordlist" {
  usecase "UC01: Khởi tạo Admin & Đăng nhập" as UC1
  usecase "UC02: Quản lý Danh mục Món ăn & Trạng thái Còn/Hết" as UC2
  usecase "UC03: Quản lý Nhóm món" as UC3
  usecase "UC04: Quản lý Combo / Thực đơn mẫu" as UC4
  usecase "UC05: Lên đơn theo mẫu, tùy chỉnh & tính VAT/Chiết khấu" as UC5
  usecase "UC06: Xuất phiếu đặt món / báo giá .docx" as UC6
  usecase "UC07: Tra cứu lịch sử & Xuất lại .docx" as UC7
  usecase "UC08: Hủy đơn hàng" as UC8
  usecase "UC09: Cài đặt thông tin quán & VAT mặc định" as UC9
}

NV --> UC1
NV --> UC2
NV --> UC5
NV --> UC6
NV --> UC7

QL --> UC1
QL --> UC2
QL --> UC3
QL --> UC4
QL --> UC5
QL --> UC6
QL --> UC7
QL --> UC8
QL --> UC9
@enduml
```

## 3. Dàn ý Báo cáo Kỹ thuật Đồ án
- **Chương 1: Tổng quan đề tài** (Bài toán thực tế quán ăn/đặt tiệc, mục tiêu, phạm vi trong/ngoài, đối tượng sử dụng).
- **Chương 2: Phân tích & Mô hình hóa yêu cầu** (Use Case, đặc tả chức năng, Activity Diagram luồng lên đơn & xuất `.docx`, Class Diagram 3 lớp).
- **Chương 3: Thiết kế Cơ sở dữ liệu** (ERD 8 bảng `OrdlistDB`, từ điển dữ liệu, ràng buộc `PK_`, `FK_`, `CHECK`, `UNIQUE`, lý do dùng snapshot giá trong `CHITIETDONHANG` và xóa mềm `TrangThai = 0`).
- **Chương 4: Cài đặt & Giao diện** (Kiến trúc 3 lớp `Database.cs` → Nghiệp vụ → Form, PBKDF2, Transaction, OpenXML `.docx`, ảnh chụp 8 màn hình).
- **Chương 5: Kiểm thử & Triển khai** (Bảng 20 Test Cases, hướng dẫn đóng gói Release & cấu hình `App.config`, hướng phát triển).

## 4. Bộ 10 Câu hỏi Phản biện Chuyên sâu & Gợi ý Trả lời

1. **Tại sao tách kiến trúc 3 lớp (`Database.cs` – Lớp nghiệp vụ – Form) thay vì viết SQL thẳng trên Form?**
   - *Trả lời:* Tách biệt trách nhiệm giúp dễ bảo trì; Form không chứa SQL nên đổi cấu trúc bảng hay chuyển hệ CSDL chỉ cần sửa tầng DAL/BLL mà không sửa giao diện.
2. **Tại sao bảng `CHITIETDONHANG` phải lưu thêm `TenMonLuu`, `DonViTinhLuu`, `DonGiaLuu` dù đã có khóa ngoại `MaMonAn`?**
   - *Trả lời:* Để chụp lại (snapshot) giá và tên món tại thời điểm lập đơn. Sau này quán tăng giá món trong `MONAN` thì lịch sử đơn cũ và phiếu `.docx` xuất lại vẫn giữ đúng số tiền khách đã chốt.
3. **Tại sao không dùng `DELETE` vật lý mà dùng xóa mềm (`TrangThai = 0`) và không dùng `ON DELETE CASCADE`?**
   - *Trả lời:* Để bảo toàn lịch sử đơn hàng và tránh mất dữ liệu dây chuyền khi vô tình xóa món ăn hoặc nhóm món từng xuất hiện trong đơn cũ.
4. **Transaction trong `DonHang.LuuDonHang` giải quyết rủi ro gì?**
   - *Trả lời:* Đảm bảo tính nguyên tử (Atomicity): nếu lưu `DONHANG` thành công nhưng chèn 1 dòng `CHITIETDONHANG` bị lỗi, `Rollback()` sẽ hủy toàn bộ để không sinh ra đơn hàng "mồ côi" thiếu chi tiết.
5. **Làm sao phần mềm chống tấn công SQL Injection?**
   - *Trả lời:* 100% câu lệnh SQL có đầu vào người dùng (kể cả `LIKE` tìm kiếm) đều truyền qua `SqlParameter`, không bao giờ nối chuỗi hay dùng `string.Format`.
6. **Tại sao dùng PBKDF2 + Salt riêng cho từng nhân viên thay vì MD5/SHA256 thường?**
   - *Trả lời:* MD5/SHA256 quá nhanh nên dễ bị dò bằng Rainbow Table hoặc brute-force GPU. PBKDF2 chạy 100.000 vòng lặp kèm Salt ngẫu nhiên 16 bytes khiến 2 mật khẩu giống nhau vẫn ra 2 chuỗi hash hoàn toàn khác nhau.
7. **Tại sao cần kiểm tra phân quyền (`VaiTro == "Admin"`) ở cả giao diện lẫn lớp nghiệp vụ (`DonHang.HuyDonHang`)?**
   - *Trả lời:* Ẩn nút trên Form chỉ là trải nghiệm người dùng; kiểm tra ở tầng nghiệp vụ (Defense in Depth) đảm bảo dù gọi từ Form khác hay luồng khác vẫn không thể vượt quyền.
8. **Lọc đơn theo ngày dùng `NgayLap >= @tu AND NgayLap < @den` (ngày kế tiếp 00:00) khác gì `BETWEEN`?**
   - *Trả lời:* Vì `NgayLap` kiểu `DATETIME` có cả giờ:phút:giây; nếu dùng `BETWEEN '2026-12-01' AND '2026-12-16'` sẽ bị bỏ sót toàn bộ đơn lập sau `00:00:00` ngày `16/12`.
9. **Cơ chế xuất file `.docx` của Ordlist hoạt động thế nào khi máy quán không cài Microsoft Word?**
   - *Trả lời:* File `.docx` bản chất là gói ZIP chứa XML chuẩn OpenXML (`word/document.xml`). Lớp `XuatDocx.cs` tạo trực tiếp gói ZIP + XML bằng `System.IO.Compression` thuần `.NET` nên không cần Microsoft Office.
10. **Khi mang bản Release sang máy tính mới có tên SQL Server khác (`.\SQLEXPRESS`), cần sửa gì?**
    - *Trả lời:* Chỉ cần mở tệp `Ordlist.exe.config` bằng Notepad và sửa `Data Source` trong `<connectionStrings>`, không cần mở Visual Studio biên dịch lại.
