# BƯỚC 10: RÀ SOÁT CHẤT LƯỢNG MÃ NGUỒN (CODE REVIEW) & 20 CA KIỂM THỬ — ORDLIST

## 1. Báo cáo Rà soát Mã nguồn (QA Code Review)

| ID | Mức độ | Tệp & Phương thức | Vấn đề phát hiện | Biện pháp khắc phục (Đã áp dụng) | Trạng thái |
| :---: | :---: | :--- | :--- | :--- | :---: |
| **QA-01** | **Trung bình** | `Database.cs` → `Database()` | Chuỗi kết nối `strCnn` bị hardcode trong code; khi mang sang máy khác đổi tên SQL Server phải biên dịch lại. | Chuyển chuỗi kết nối sang `App.config` (`<connectionStrings name="OrdlistDB">`) và đọc bằng `ConfigurationManager.ConnectionStrings["OrdlistDB"]`. | **ĐÃ SỬA** |
| **QA-02** | **Trung bình** | `DonHang.cs` → `HuyDonHang()` | Chưa kiểm tra quyền `Admin` ở tầng nghiệp vụ (chỉ ẩn nút trên Form) và chưa báo lỗi khi hủy lại đơn đã hủy (`affected == 0`). | Thêm tham số `bool isAdmin` (ném `UnauthorizedAccessException` nếu không phải Admin) và trả về `bool` (`affected > 0`) để `frmLichSuDon` cảnh báo hủy trùng. | **ĐÃ SỬA** |
| **QA-03** | **Đạt chuẩn** | Toàn bộ lớp nghiệp vụ (`MonAn.cs`, `NhomMon.cs`, `DonHang.cs`, `NhanVien.cs`...) | Kiểm tra SQL Injection: 100% truy vấn có tham số đều dùng `SqlParameter`, không nối chuỗi, không `string.Format`. | Đạt chuẩn an toàn CWE-89. | **ĐẠT** |
| **QA-04** | **Đạt chuẩn** | `Database.cs`, `DonHang.cs`, `ThucDonMau.cs` | Kiểm tra đóng kết nối & Transaction: `ExecuteNonQuery`/`ExecuteScalar` dùng `try...finally` đóng kết nối; lưu đơn/mẫu/hủy đơn bọc `BeginTran`/`Commit`/`Rollback`. | Đạt chuẩn toàn vẹn dữ liệu ACID. | **ĐẠT** |
| **QA-05** | **Đạt chuẩn** | `NhanVien.cs` → `TaoHashMatKhau` / `KiemTraMatKhau` | Mật khẩu dùng PBKDF2 (`Rfc2898DeriveBytes` + SHA256, 100.000 vòng lặp, Salt 16 byte ngẫu nhiên), so sánh hằng thời gian (constant-time). | Đạt chuẩn bảo mật mật khẩu. | **ĐẠT** |

---

## 2. Bảng 20 Ca Kiểm Thử (Test Cases — Bao gồm đầy đủ tình huống biên)

| Mã TC | Chức năng | Các bước thực hiện | Dữ liệu đầu vào | Kết quả mong đợi |
| :---: | :--- | :--- | :--- | :--- |
| **TC01** | Khởi tạo Admin lần đầu | Mở app khi bảng `NHANVIEN` rỗng → nhập thông tin → bấm **Tạo Admin**. | Họ tên: `Quản Lý`, User: `admin`, Pass: `123456` | Tạo thành công, lưu `MatKhauHash` + `MatKhauSalt` PBKDF2, tự đăng nhập vào `frmMDI`. |
| **TC02** | Khởi tạo Admin — mật khẩu ngắn | Mở app khi `NHANVIEN` rỗng → nhập mật khẩu < 6 ký tự → bấm **Tạo Admin**. | User: `admin`, Pass: `123` | Chặn tạo, hiển thị cảnh báo `"Mật khẩu tối thiểu 6 ký tự!"`. |
| **TC03** | Đăng nhập thành công (Admin) | Nhập đúng tài khoản Admin → nhấn `Enter`. | `admin` / `123456` | Mở `frmMDI`, `StatusStrip` hiện `Vai trò: Admin`, hiển thị menu `Cài đặt quán`. |
| **TC04** | Đăng nhập sai nhiều lần | Nhập sai mật khẩu 3 lần liên tiếp → bấm **Đăng nhập**. | `admin` / `sai123` | Báo lỗi chung `"Sai tên đăng nhập hoặc mật khẩu!"` (không lộ tài khoản có tồn tại hay không). |
| **TC05** | Đăng nhập để trống | Để trống ô tên đăng nhập hoặc mật khẩu → bấm **Đăng nhập**. | `""` / `""` | Báo `"Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!"`. |
| **TC06** | Phân quyền Nhân viên | Đăng nhập tài khoản vai trò `NhanVien`. | Vai trò: `NhanVien` | Ẩn menu `Cài đặt quán`, khóa nút `Làm mới` ở `frmLenDon`, ẩn nút `Hủy đơn` ở `frmLichSuDon`. |
| **TC07** | Quản lý Món ăn — Thêm mới | Mở `frmMonAn` → **Thêm** → nhập thông tin → **Lưu**. | Mã `MC99`, Tên `Bún Bò Huế`, Giá `60000`, ĐVT `Tô`, `Con` | Thêm vào `MONAN`, hiển thị trên `lsvMonAn`, gọi `setNull()` và `setButton(true)`. |
| **TC08** | Quản lý Món ăn — Giá âm / Tên rỗng | Bấm **Thêm** → để trống tên món → bấm **Lưu**. | Tên `""`, Giá `0` | Chặn lưu, hiển thị `"Tên món ăn không được để trống!"`, focus vào `txtTenMon`. |
| **TC09** | Tìm kiếm món chứa ký tự nháy đơn `'` | Gõ chuỗi SQL Injection vào `txtTimKiem` ở `frmMonAn`. | `' OR 1=1 --` | Không văng lỗi SQL (`SqlParameter` xử lý an toàn), danh sách trả về 0 dòng khớp. |
| **TC10** | Tô màu cảnh báo món Hết | Xem danh sách `lsvMonAn` có món `LN02` (`TinhTrangMon = 'Het'`). | Dữ liệu mẫu `LN02` | Dòng `LN02 - Bò Nướng Tảng Sốt Tiêu` tự động tô nền hồng nhạt (`Color.MistyRose`). |
| **TC11** | Xóa mềm Nhóm món — còn món hoạt động | Mở `frmNhomMon` → chọn nhóm `Món chính` → bấm **Xóa**. | Nhóm `MONCHINH` (còn món `TrangThai = 1`) | Chặn xóa, cảnh báo `"Không thể xóa! Nhóm này vẫn còn X món ăn đang hoạt động."`. |
| **TC12** | Xóa mềm Nhóm món — nhóm rỗng | Tạo nhóm mới `TEST` không có món → chọn → bấm **Xóa** → chọn `Yes`. | Nhóm `TEST` | Cập nhật `NHOMMON.TrangThai = 0`, biến mất khỏi `lsvNhomMon` (không xóa vật lý). |
| **TC13** | Quản lý Combo / Thực đơn mẫu | Mở `frmThucDonMau` → **Tạo mẫu mới** → thêm 2 món → **Lưu mẫu**. | Mã `CB_TEST`, 2 món SL 1 | Lưu `THUCDONMAU` và `CHITIETTHUCDONMAU` trong 1 Transaction thành công. |
| **TC14** | Lên đơn — Nạp từ Thực đơn mẫu | Mở `frmLenDon` → chọn `Set Tiệc Gia Đình` → bấm **Nạp món từ mẫu**. | Mẫu `SET_TIEC_01` | Đổ đủ 5 món mẫu lên `lsvChiTiet`, tự tính Tạm tính = `930,000 đ` và VAT 8%. |
| **TC15** | Lên đơn — Chặn chọn món đang `Het` | Chọn món `Bò Nướng Tảng Sốt Tiêu` (`Het`) → bấm **+ Thêm món**. | Món `LN02` (`Het`) | Hiện `MessageBox` cảnh báo món hết hàng, KHÔNG thêm vào giỏ. |
| **TC16** | Lên đơn — Nhân viên áp mã VIP `GIAM20` | Đăng nhập `NhanVien` → nhập `GIAM20` → bấm **Áp mã**. | Mã `GIAM20`, vai trò `NhanVien` | Chặn áp mã, báo `"Mã GIAM20 chỉ dành cho tài khoản Admin!"`. |
| **TC17** | Lên đơn — Công thức tính tiền chuẩn | 2 món tổng `200,000 đ`, áp `GIAM10` (-10%), Phụ phí `20,000 đ`, VAT `8%`. | `TamTinh=200000`, `Giam=10%`, `PhuPhi=20000`, `VAT=8%` | `SauGiam = 200,000 - 20,000 + 20,000 = 200,000`; `VAT = 16,000`; `Tổng = 216,000 đ`. |
| **TC18** | Lưu đơn & Xuất phiếu `.docx` | Nhập tên khách → bấm **LƯU ĐƠN & XUẤT PHIẾU .DOCX** → chọn đường dẫn. | Khách: `Anh Nam`, 5 món | Lưu `DONHANG` + `CHITIETDONHANG` trong Transaction, tạo file `.docx` mở được trên Word đầy đủ bảng món & tổng tiền. |
| **TC19** | Hủy đơn hàng 2 lần (tình huống biên) | Đăng nhập Admin → mở `frmLichSuDon` → chọn đơn đã hủy → bấm **Hủy đơn** lần 2. | Đơn có `TrangThai = 0` | `DonHang.HuyDonHang` trả về `false`, cảnh báo `"Đơn hàng này đã được hủy trước đó!"`. |
| **TC20** | Không mở trùng 2 cửa sổ con MDI | Trên `frmMDI`, bấm menu `Quản lý Món ăn` 2 lần liên tiếp. | Menu `Danh mục → Quản lý Món ăn` | Chỉ có duy nhất 1 cửa sổ `frmMonAn` được kích hoạt (`Activate()`), không nhân bản cửa sổ. |
