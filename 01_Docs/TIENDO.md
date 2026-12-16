# TIẾN ĐỘ & CHỐT NGHIỆM THU DỰ ÁN ORDLIST (`Ordlist_WinForms`)

* **Cập nhật:** 2026-12-16 | **Trạng thái:** **HOÀN THÀNH 100% (Bước 0 → Bước 11)**
* **Cục bộ:** `D:\dev\Ordlist_WinForms` | **Google Drive:** https://drive.google.com/drive/folders/1rKEuEsDl9IVq8KlQAcX8XMbfiTkrGVgC

---

## 1. Các bước đã hoàn thành & Bước tiếp theo
* **Đã hoàn thành:**
  * **Bước 0–1:** Cài môi trường VS 2022 + SQL Server 2022 (`localhost`), chạy `database.sql` tạo `OrdlistDB` (8 bảng + dữ liệu mẫu).
  * **Bước 2–9:** Xây dựng 1 project duy nhất `Ordlist` (`.NET Framework 4.8`, `C# 7.3`), `Database.cs`, 7 lớp nghiệp vụ, 8 cặp Form chuẩn Designer (`[Design]` mở tức thì), PBKDF2 + Salt, Transaction, xuất `.docx` thuần `.NET`.
  * **Bước 10–11:** QA Code Review, chuyển chuỗi kết nối sang `App.config`, siết phân quyền tầng BLL & chống hủy trùng, build **Debug & Release (0 Error, 0 Warning)**, hoàn thiện 20 Test Cases, `README.md`, PlantUML ERD/Use Case và 10 câu hỏi phản biện.
* **Bước tiếp theo:** Chạy thử `Ordlist\bin\Release\Ordlist.exe` để khởi tạo Admin lần đầu, chụp ảnh màn hình đưa vào báo cáo và nộp/bảo vệ đồ án.

## 2. Danh sách tệp đã tạo / chỉnh sửa
* **Gốc (`D:\dev\Ordlist_WinForms\`):** `Ordlist.sln`, `database.sql`, `README.md`, `SYSTEM_PROMPT.md`, `TIENDO.md`, `BO_PROMPT_TRIEN_KHAI.md`, `QA_REVIEW_VA_20_TESTCASE.md`, `BAO_CAO_VA_PHAN_BIEN.md`, `.gitignore`
* **Mã nguồn (`Ordlist\`):** `Ordlist.csproj`, `App.config`, `Program.cs`, `Properties\AssemblyInfo.cs`, `Database.cs`, `NhomMon.cs`, `MonAn.cs`, `ThucDonMau.cs`, `NhanVien.cs`, `DonHang.cs`, `CaiDatQuan.cs`, `ThongKe.cs`, `XuatDocx.cs` và 11 cặp Form (`*.cs` + `*.Designer.cs`): `frmDangNhap`, `frmMDI`, `frmMonAn`, `frmNhomMon`, `frmThucDonMau`, `frmNhanVien`, `frmDoiMatKhau`, `frmLenDon`, `frmLichSuDon`, `frmThongKe`, `frmCaiDat`.

## 3. Chữ ký toàn bộ phương thức `public` hiện có (DAL & BLL)
* **`Database.cs`:** `Database()`, `void BeginTran()`, `void Commit()`, `void Rollback()`, `DataTable Execute(string sqlStr, SqlParameter[] parameters = null)`, `int ExecuteNonQuery(string strSQL, SqlParameter[] parameters = null)`, `object ExecuteScalar(string strSQL, SqlParameter[] parameters = null)`
* **`NhomMon.cs`:** `NhomMon()`, `DataTable LayDSNhomMon()`, `void ThemNhomMon(string maCode, string tenNhom, int thuTu)`, `void CapNhatNhomMon(int index_nhom, string maCode, string tenNhom, int thuTu)`, `int DemMonTrongNhom(int index_nhom)`, `void XoaNhomMon(int index_nhom)`
* **`MonAn.cs`:** `MonAn()`, `DataTable LayDSMonAn()`, `DataTable TimMonAn(string tukhoa, int index_nhom)`, `DataTable LayDSNhomMon()`, `void ThemMonAn(string maCode, string tenMon, int index_nhom, string dvt, decimal donGia, string tinhTrang)`, `void CapNhatMonAn(int index_mon, string maCode, string tenMon, int index_nhom, string dvt, decimal donGia, string tinhTrang)`, `void XoaMonAn(int index_mon)`
* **`ThucDonMau.cs`:** `ThucDonMau()`, `DataTable LayDSThucDonMau()`, `DataTable LayChiTietMau(int index_mau)`, `int LuuThucDonMau(int index_mau, string maCode, string tenMau, string moTa, string ghiChu, DataTable dtChiTiet)`, `void XoaThucDonMau(int index_mau)`
* **`NhanVien.cs`:** `NhanVien()`, `bool KiemTraCoNhanVien()`, `static void TaoHashMatKhau(string matKhau, out string hashBase64, out string saltBase64)`, `static bool KiemTraMatKhau(string matKhau, string hashBase64, string saltBase64)`, `void ThemNhanVien(string hoTen, DateTime ngaySinh, string diaChi, string dienThoai, string tenDangNhap, string matKhau, string vaiTro)`, `DataRow DangNhap(string tenDangNhap, string matKhau)`, `DataTable LayDSNhanVien()`, `void CapNhatNhanVien(int index_nv, string hoTen, DateTime ngaySinh, string diaChi, string dienThoai, string vaiTro, bool isAdmin)`, `void DatLaiMatKhau(int index_nv, string matKhauMoi, bool isAdmin)`, `bool DoiMatKhauCaNhan(int index_nv, string matKhauCu, string matKhauMoi)`, `void XoaNhanVien(int index_nv, int maAdminDangNhap, bool isAdmin)`
* **`ThongKe.cs`:** `ThongKe()`, `DataTable LayTongQuanDoanhThu(DateTime tuNgay, DateTime denNgay)`, `DataTable LayDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay)`, `DataTable LayTop10MonBanChay(DateTime tuNgay, DateTime denNgay)`, `DataTable LayDSMonHetHang()`
* **`DonHang.cs`:** `DonHang()`, `bool KiemTraMaGiamGia(string maCode, bool isAdmin, out decimal phanTram, out string loi)`, `int LuuDonHang(string maCodeDon, string tenKhach, string sdtKhach, string banDiaChi, DateTime ngayGiao, int? maThucDonMau, int maNhanVien, decimal tamTinh, string maGiamGia, decimal phanTramGiam, decimal tienGiamGia, decimal phuPhi, decimal phanTramVAT, decimal tienVAT, decimal tongThanhToan, string tinhTrangDon, string ghiChu, DataTable dtChiTiet)`, `DataTable TimDonHang(DateTime tuNgay, DateTime denNgay, string tuKhoa)`, `DataTable LayChiTietDon(int index_dh)`, `bool HuyDonHang(int index_dh, bool isAdmin)`
* **`CaiDatQuan.cs`:** `CaiDatQuan()`, `DataRow LayCaiDat()`, `void CapNhatCaiDat(string tenQuan, string diaChi, string dienThoai, string email, string duongDanMauDocx, decimal vatMacDinh)`
* **`XuatDocx.cs`:** `static void XuatPhieuDatMon(string outputPath, string tenQuan, string diaChiQuan, string sdtQuan, string maDon, string tenKhach, string sdtKhach, string banDiaChi, DateTime ngayLap, decimal tamTinh, decimal tienGiamGia, decimal phuPhi, decimal phanTramVAT, decimal tienVAT, decimal tongThanhToan, string ghiChu, DataTable dtChiTiet)`

## 4. Quy ước kỹ thuật đã chốt
* **Kiến trúc:** 1 project `Ordlist` (.NET 4.8, C# 7.3), 3 lớp (`Database.cs` → BLL → Form), không EF/LINQ/lambda/async/DTO, nền xám mặc định WinForms.
* **CSDL & Bảo mật:** SQL Server `OrdlistDB` (8 bảng viết HOA, `PK_`, `FK_`, không `ON DELETE CASCADE`), 100% `SqlParameter`, xóa mềm `TrangThai = 0`, mật khẩu PBKDF2 SHA256 (100.000 vòng + Salt 16 bytes), chuỗi kết nối đọc từ `App.config`.
* **Giao diện:** Form danh mục chuẩn 3 GroupBox + `ListView` + 6 nút (`Thêm/Xóa/Sửa/Lưu/Hủy/Thoát`), `bool themmoi`, `setNull()`, `setButton(bool val)`, `KiemTraDuLieu()`, `HienthiXxx()`.

## 5. Danh sách kiểm tra nghiệm thu toàn bộ dự án
* [x] Solution biên dịch (Build) sạch cả Debug & Release (`0 Error, 0 Warning`).
* [x] 100% truy vấn SQL có tham số đều dùng `SqlParameter`, không nối chuỗi.
* [x] Phân quyền chặt chẽ giữa `Admin` và `NhanVien` ở cả Form lẫn lớp nghiệp vụ (`DonHang.KiemTraMaGiamGia`, `DonHang.HuyDonHang`, `frmCaiDat`).
* [x] Lên đơn chặn món `TinhTrangMon = 'Het'` và lưu `DONHANG` + `CHITIETDONHANG` trong Transaction.
* [x] Hủy đơn chỉ dành cho Admin và chặn hủy trùng lặp (`TrangThai = 1`, trả `false` nếu đã hủy).
* [x] Xuất `.docx` thuần `.NET` không phụ thuộc Microsoft Office, hiển thị đủ thông tin quán/khách/bảng món/VAT/tổng tiền.
* [x] Báo cáo thống kê (`ThongKe.cs` + `frmThongKe` + biểu đồ `Chart`) loại trừ hoàn toàn đơn đã hủy (`TrangThai = 0`) và chỉ mở cho Admin.
* [x] Quản lý Nhân viên & Cấp lại mật khẩu (`frmNhanVien`, chỉ Admin, chặn tự xóa chính mình) + Đổi mật khẩu cá nhân (`frmDoiMatKhau`).
* [x] Đóng gói bản Release (`Ordlist\bin\Release\Ordlist.exe` + `Ordlist.exe.config`) chạy độc lập qua cấu hình `App.config`.
