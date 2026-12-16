# BỘ 10 PROMPT TRIỂN KHAI DỰ ÁN ORDLIST (CHUẨN KIẾN TRÚC 3 LỚP CỦA THẦY)

> Sử dụng kèm tệp `SYSTEM_PROMPT.md` và thư mục Google Drive `Ordlist_WinForms`.

---

## Giai đoạn 1: Khởi tạo nền tảng và kiến trúc lõi

### Prompt 0: Thiết lập bối cảnh & Kiểm tra kết nối Drive
```text
[Dán toàn bộ nội dung Chỉ dẫn gốc trong SYSTEM_PROMPT.md vào đầu tin nhắn này]
@Google Drive Hãy kiểm tra thư mục dự án Ordlist_WinForms trên Google Drive của tôi. Chưa viết code. Hãy tóm tắt lại kiến trúc 3 lớp, quy chuẩn đặt tên và công thức tính tiền Ordlist bạn sẽ áp dụng, đồng thời hỏi tôi những điểm còn chưa rõ về nghiệp vụ quán ăn/đặt tiệc trước khi bắt đầu Bước 1.
```

### Prompt 1: Thiết kế Cơ sở dữ liệu (`database.sql`)
```text
Bước 1: Kiểm tra và hoàn thiện script SQL Server 2022 (database.sql) tạo cơ sở dữ liệu OrdlistDB.
1. Cấu trúc 8 bảng viết HOA không dấu:
- NHOMMON(MaNhomMon, MaCodeNhom, TenNhomMon, ThuTu, TrangThai)
- MONAN(MaMonAn, MaCodeMon, TenMonAn, MaNhomMon, DonViTinh, DonGia, HinhAnh, TinhTrangMon, TrangThai)
- THUCDONMAU(MaThucDonMau, MaCodeMau, TenThucDonMau, MoTa, GhiChuMacDinh, TrangThai)
- CHITIETTHUCDONMAU(MaThucDonMau, MaMonAn, SoLuongMacDinh, GhiChuMacDinh)
- NHANVIEN(MaNhanVien, HoTenNhanVien, NgaySinh, DiaChi, DienThoai, TenDangNhap, MatKhauHash, MatKhauSalt, VaiTro, TrangThai)
- DONHANG(MaDonHang, MaCodeDon, TenKhachHang, DienThoaiKhach, BanHoacDiaChi, NgayLap, NgayGiao, MaThucDonMau, MaNhanVien, TamTinh, MaGiamGia, PhanTramGiam, TienGiamGia, PhuPhi, PhanTramVAT, TienVAT, TongThanhToan, TinhTrangDon, GhiChu, TrangThai)
- CHITIETDONHANG(MaDonHang, MaMonAn, TenMonLuu, DonViTinhLuu, DonGiaLuu, SoLuong, ThanhTien, GhiChuMon)
- CAIDATQUAN(MaCaiDat, TenQuan, DiaChi, DienThoai, Email, DuongDanLogo, DuongDanMauDocx, VATMacDinh)
2. Ràng buộc: CONSTRAINT PK_..., ALTER TABLE ADD CONSTRAINT FK_..., không ON DELETE CASCADE, UNIQUE cho MaCode/TenDangNhap, CHECK DonGia >= 0, SoLuong > 0, TrangThai mặc định 1.
3. Dữ liệu mẫu: 5 nhóm món, 12 món ăn (có ít nhất 1 món TinhTrangMon = N'Het'), 3 thực đơn mẫu kèm chi tiết, 1 dòng CAIDATQUAN (chưa tạo NHANVIEN vì sẽ băm PBKDF2 ở Bước 4).
```

### Prompt 2: Khởi tạo Project `Ordlist` và Lớp kết nối lõi (`Database.cs`)
```text
@Google Drive Đọc tệp database.sql và TIENDO.md trong thư mục Ordlist_WinForms.
Bước 2: Hướng dẫn tạo project Ordlist (Windows Forms App - .NET Framework 4.8, C# 7.3) trong Visual Studio 2022 và xây dựng lớp Database.cs:
- Chuỗi kết nối strCnn tới Server=localhost;Database=OrdlistDB;Integrated Security=True;TrustServerCertificate=True;
- Đầy đủ phương thức: Execute(string sql, SqlParameter[] parameters = null), ExecuteNonQuery, ExecuteScalar, BeginTran, Commit, Rollback (quản lý SqlConnection và SqlTransaction an toàn).
- Viết đoạn kiểm tra kết nối tạm thời đếm số món trong bảng MONAN.
- Cập nhật TIENDO.md và Tiêu chí nghiệm thu.
```

### Prompt 3: Xây dựng Module mẫu chuẩn (`MonAn.cs` & `frmMonAn`)
```text
@Google Drive Đọc database.sql, Database.cs và TIENDO.md trong thư mục Ordlist_WinForms.
Bước 3: Xây dựng module Quản lý Danh mục Món ăn làm khuôn mẫu chuẩn cho toàn dự án:
- Lớp nghiệp vụ MonAn.cs: LayDSMonAn(), LayDSNhomMon(), ThemMonAn(...), CapNhatMonAn(...), CapNhatTinhTrangMon(int index_mon, string tinhTrang), XoaMonAn(int index_mon) (xóa mềm TrangThai = 0).
- Giao diện frmMonAn.cs và frmMonAn.Designer.cs theo đúng chuẩn 3 GroupBox (Thông tin chi tiết 2 cột, 6 nút Thêm/Xóa/Sửa/Lưu/Hủy/Thoát, Thông tin chung chứa ListView Details), biến bool themmoi, setNull(), setButton(bool val), KiemTraDuLieu(), HienthiMonAn().
- Hỗ trợ chọn TinhTrangMon ('Con' / 'Het') và đường dẫn ảnh món ăn. Đảm bảo mở được bằng Visual Studio Designer.
```

### Prompt 4: Hệ thống Đăng nhập PBKDF2, Phân quyền và Form chính (`frmMDI`)
```text
@Google Drive Đọc toàn bộ tệp .cs, database.sql và TIENDO.md trong thư mục Ordlist_WinForms.
Bước 4: Xây dựng bảo mật, phân quyền và màn hình chính:
- Lớp NhanVien.cs: KiemTraCoNhanVien(), DangNhap(tenDangNhap, matKhau), LayDSNhanVien(), ThemNhanVien(...), băm mật khẩu PBKDF2 (Rfc2898DeriveBytes SHA256, 100.000 vòng lặp + Salt 16-32 bytes).
- Nếu bảng NHANVIEN chưa có dữ liệu, hiển thị form tạo tài khoản Admin đầu tiên (không hardcode mật khẩu).
- Tạo frmDangNhap (cs + Designer.cs) hỗ trợ nhấn Enter, báo lỗi chung "Sai tên đăng nhập hoặc mật khẩu".
- Tạo frmMDI (IsMdiContainer = true) có MenuStrip: Hệ thống (Đổi mật khẩu, Cài đặt quán, Đăng xuất, Thoát), Danh mục (Món ăn, Nhóm món, Combo/Thực đơn mẫu, Nhân viên), Đơn hàng (Lên đơn theo mẫu, Lịch sử đơn hàng), Thống kê (Doanh thu).
- Lưu public static MaNhanVien, HoTenNhanVien, VaiTro trên frmMDI; hiển thị lên StatusStrip; ẩn menu Nhân viên, Cài đặt quán, Thống kê nếu VaiTro là Nhân viên.
```

---

## Giai đoạn 2: Xây dựng các phân hệ nghiệp vụ Ordlist

### Prompt 5: Quản lý Nhóm món & Nâng cấp tìm kiếm/cảnh báo Món hết hàng
```text
@Google Drive Đọc các tệp .cs, database.sql và TIENDO.md trong thư mục Ordlist_WinForms.
Bước 5:
1. Tạo NhomMon.cs, frmNhomMon.cs và frmNhomMon.Designer.cs (tiêu đề QUẢN LÝ NHÓM MÓN ĂN). Khi xóa nhóm món, chặn nếu vẫn còn món ăn TrangThai = 1 thuộc nhóm đó.
2. Nâng cấp frmMonAn (chỉ đưa đoạn code bổ sung): thêm txtTimKiem, cboLocNhomMon, cboLocTinhTrang phía trên ListView; thêm TimMonAn(...) trong MonAn.cs dùng SqlParameter; tô màu nền Color.MistyRose cho các dòng món đang TinhTrangMon = 'Het'.
3. Gắn frmNhomMon vào menu frmMDI.
```

### Prompt 6: Quản lý Combo / Thực đơn mẫu, Nhân viên & Đổi mật khẩu
```text
@Google Drive Đọc các tệp .cs, database.sql và TIENDO.md trong thư mục Ordlist_WinForms.
Bước 6:
1. Module Combo / Thực đơn mẫu: Tạo ThucDonMau.cs, frmThucDonMau.cs và frmThucDonMau.Designer.cs. Cho phép tạo/sửa/xóa mềm các thực đơn mẫu (Set tiệc, Combo trưa, Thực đơn tuần) cùng danh sách món thành phần (CHITIETTHUCDONMAU: SoLuongMacDinh, GhiChuMacDinh) dùng Transaction khi lưu.
2. Module Nhân viên: Tạo frmNhanVien (cs + Designer.cs), bổ sung CapNhatNhanVien, XoaNhanVien, DatLaiMatKhau vào NhanVien.cs. Không hiển thị MatKhauHash/Salt, không cho Admin tự xóa mình.
3. Tạo frmDoiMatKhau gắn vào menu Hệ thống.
```

### Prompt 7: Lên đơn món ăn theo mẫu, Tùy chỉnh & Tính tiền (Transaction)
```text
@Google Drive Đọc các tệp .cs, database.sql và TIENDO.md trong thư mục Ordlist_WinForms.
Bước 7: Xây dựng phân hệ Lên đơn món ăn theo mẫu (DonHang.cs và frmLenDon):
1. Giao diện frmLenDon (cs + Designer.cs, tiêu đề LÊN ĐƠN MÓN ĂN THEO MẪU):
- GroupBox "Thông tin đơn & Thực đơn mẫu": nhập khách hàng, SĐT, bàn/địa chỉ, ngày giao, chọn cboThucDonMau + nút Nạp mẫu.
- Khu vực trái: danh sách món ăn, chọn SL, ghi chú món (ít cay, không hành...), nút Thêm vào đơn (cảnh báo và chặn nếu TinhTrangMon = 'Het').
- Khu vực phải: ListView chi tiết đơn hàng (tùy chỉnh thêm/bớt/sửa số lượng/ghi chú món).
- Khu vực dưới: Mã giảm giá (GIAM10 cho mọi NV, GIAM20 chỉ Admin), Phụ phí, % VAT, tự động tính Tạm tính, Tiền giảm giá, VAT và Tổng thanh toán theo công thức chuẩn Ordlist.
2. Lưu đơn trong DonHang.cs (LuuDonHang) bằng BeginTran / Commit / Rollback: lưu DONHANG lấy SCOPE_IDENTITY(), duyệt vòng lặp lưu CHITIETDONHANG kèm snapshot tên/đơn giá/ĐVT.
```

### Prompt 8: Tra cứu Lịch sử đơn, Nhân bản, Hủy đơn & Xuất file `.docx`
```text
@Google Drive Đọc các tệp .cs, database.sql và TIENDO.md trong thư mục Ordlist_WinForms.
Bước 8:
1. Tạo XuatDocx.cs dùng DocumentFormat.OpenXml (thuần .NET): đọc file mẫu .docx cấu hình trong CAIDATQUAN (thay thế placeholder {TenQuan}, {TenKhach}, {Ban}, {NgayDat}, {TongTien}... và nhân bản dòng bảng món ăn) hoặc tự sinh phiếu đặt món/báo giá chuẩn nếu chưa chọn file mẫu.
2. Tạo frmLichSuDon (cs + Designer.cs): lọc đơn theo khoảng ngày (NgayLap >= @tungay AND NgayLap < @denngay), từ khóa, trạng thái; hiển thị lsvDonHang phía trên và lsvChiTiet phía dưới.
3. Hỗ trợ 3 nút thao tác: Nhân bản đơn cũ sang frmLenDon, Xuất lại phiếu .docx, và Hủy đơn (chỉ Admin, cập nhật TrangThai = 0 trong Transaction).
4. Tích hợp hỏi "Xuất phiếu .docx ngay?" sau khi lưu đơn thành công ở frmLenDon.
```

---

## Giai đoạn 3: Cài đặt, Thống kê & Đóng gói

### Prompt 9: Cài đặt quán, Thống kê doanh thu & Xuất Excel
```text
@Google Drive Đọc các tệp .cs, database.sql và TIENDO.md trong thư mục Ordlist_WinForms.
Bước 9:
1. Tạo CaiDatQuan.cs và frmCaiDat (cs + Designer.cs, chỉ Admin): cấu hình Tên quán, Địa chỉ, SĐT, Email, Logo, đường dẫn file mẫu .docx, VAT mặc định.
2. Tạo ThongKe.cs và frmThongKe (cs + Designer.cs, chỉ Admin, tiêu đề BÁO CÁO THỐNG KÊ DOANH THU): lọc khoảng thời gian (chỉ tính DONHANG có TrangThai = 1), hiển thị Tổng doanh thu, Tổng số đơn, Giá trị trung bình/đơn, Biểu đồ cột Chart theo ngày, Top 10 món đặt nhiều nhất, và Xuất Excel bằng ClosedXML.
```

### Prompt 10: Rà soát chất lượng mã nguồn (Code Review) & Kịch bản kiểm thử
```text
@Google Drive Hãy đọc toàn bộ tất cả các tệp .cs và database.sql hiện có trong thư mục dự án Ordlist_WinForms của tôi trên Google Drive.
Bước 10: Đóng vai kỹ sư kiểm thử (QA) và rà soát toàn diện dự án Ordlist:
1. Rà soát mã nguồn thực tế trên Visual Studio, phân loại lỗi hoặc rủi ro tiềm ẩn theo mức độ nghiêm trọng (Nghiêm trọng / Trung bình / Nhẹ), chỉ rõ tên file và phương thức:
- Câu SQL nối chuỗi hoặc thiếu SqlParameter.
- Kết nối CSDL hoặc Transaction chưa được đóng/Rollback triệt để khi gặp ngoại lệ.
- Thiếu kiểm tra phân quyền Admin / Nhân viên ở tầng giao diện hoặc nghiệp vụ (áp mã GIAM20, hủy đơn, cài đặt quán).
- Lỗi NullReferenceException, DBNull, chia cho 0 hoặc lệch chuẩn kiến trúc 3 lớp.
2. Cung cấp đoạn code sửa lỗi chính xác cho từng vấn đề phát hiện được (không viết lại phần đã đúng).
3. Thiết kế bảng 20 ca kiểm thử (Test Cases) gồm các cột: Mã TC, Chức năng, Các bước thực hiện, Dữ liệu đầu vào, Kết quả mong đợi (bắt buộc gồm các tình huống biên: chọn món đang 'Het', hủy đơn 2 lần, nhập ký tự nháy đơn ' vào ô tìm kiếm, đăng nhập sai nhiều lần, nhân viên áp mã GIAM20, xuất .docx khi danh sách món dài hoặc file mẫu không tồn tại).
```

### Prompt 11: Đóng gói triển khai & Hoàn thiện tài liệu dự án
```text
@Google Drive Đọc cấu trúc thư mục và các tệp trong Ordlist_WinForms trên Google Drive.
Bước 11: Hoàn tất đóng gói sản phẩm và bộ tài liệu kỹ thuật Ordlist:
1. Hướng dẫn chuyển chuỗi kết nối từ Database.cs sang App.config (System.Configuration.ConfigurationManager) để đổi tên SQL Server trên máy khách hàng mà không cần biên dịch lại.
2. Hướng dẫn xuất bản thư mục chạy Release và quy trình triển khai sang máy mới (cài SQL Server Express, chạy database.sql, cấu hình App.config).
3. Viết tệp README.md chuyên nghiệp gồm: Giới thiệu phần mềm Ordlist, Công nghệ sử dụng, Cấu trúc thư mục, Hướng dẫn cài đặt và khởi tạo tài khoản Admin lần đầu.
4. Cung cấp mã nguồn sơ đồ ERD và Use Case bằng cú pháp PlantUML khớp 100% với 8 bảng trong OrdlistDB và các chức năng đã xây dựng.
5. Lập dàn ý báo cáo kỹ thuật hoàn chỉnh và bộ 10 câu hỏi phản biện chuyên sâu về kiến trúc 3 lớp, Transaction SQL Server, băm mật khẩu PBKDF2 + Salt và cơ chế xuất .docx OpenXML kèm gợi ý trả lời ngắn gọn.
```

---

## PHẦN 4: BỘ PROMPT XỬ LÝ TÌNH HUỐNG & ĐỒNG BỘ TIẾN ĐỘ

### 1. Khi gặp lỗi biên dịch (Build) hoặc lỗi khi chạy (Runtime)
```text
@Google Drive Tôi đang thực hiện Bước [Số bước] và gặp lỗi trong Visual Studio (thư mục Ordlist_WinForms):
- Thông báo lỗi nguyên văn: [Dán lỗi từ Error List hoặc hộp thoại Exception]
- Tệp và số dòng báo lỗi: [Tên file, dòng số]
- Thao tác dẫn đến lỗi: [Mô tả ngắn gọn]
Hãy đối chiếu với mã nguồn hiện tại của tôi trên Google Drive, chỉ ra nguyên nhân gốc rễ và cung cấp đoạn code cần sửa kèm vị trí đặt. Không viết lại toàn bộ file và không tự ý đổi tên các control/phương thức đang có.
```

### 2. Khi Form không mở được giao diện thiết kế (Designer Error)
```text
@Google Drive Form [Tên Form] trong Ordlist_WinForms đang báo lỗi không mở được trình thiết kế Designer trong Visual Studio:
- Nội dung lỗi Designer: [Dán thông báo lỗi]
Hãy đọc hai tệp [TênForm].cs và [TênForm].Designer.cs trên Google Drive, tìm nguyên nhân (như lệnh khởi tạo dữ liệu, vòng lặp hoặc biến sai vị trí trong InitializeComponent) và đưa ra phần code cần chỉnh sửa để Designer hoạt động bình thường, giữ nguyên tên toàn bộ control và sự kiện.
```

### 3. Lệnh chốt bước (Dùng sau khi mỗi bước chạy thành công trên Visual Studio)
```text
@Google Drive Tôi đã hoàn thành và kiểm thử đạt yêu cầu Bước [Số bước] trên Visual Studio, các tệp code mới nhất đã được đồng bộ lên thư mục Ordlist_WinForms trên Google Drive.
Hãy đọc lại các tệp vừa cập nhật và viết lại toàn bộ nội dung tệp TIENDO.md (ngắn gọn trong 1 trang) gồm:
1. Các bước đã hoàn thành và bước tiếp theo.
2. Danh sách các tệp đã tạo hoặc chỉnh sửa.
3. Chữ ký tất cả phương thức public hiện có trong Database.cs và các lớp nghiệp vụ.
4. Các quy ước kỹ thuật đã chốt.
```

---

## Danh sách kiểm tra nghiệm thu toàn bộ dự án Ordlist
- [ ] Solution biên dịch (Build) sạch, không có lỗi hoặc cảnh báo nghiêm trọng.
- [ ] Toàn bộ truy vấn SQL có tham số đều sử dụng `SqlParameter`, không nối chuỗi.
- [ ] Phân quyền chặt chẽ giữa Admin và Nhân viên ở cả giao diện lẫn tầng nghiệp vụ (mã `GIAM20`, hủy đơn, cài đặt quán).
- [ ] Thao tác lên đơn kiểm tra tình trạng món (`TinhTrangMon = 'Het'`), chặn chọn món hết hàng và lưu `DONHANG` + `CHITIETDONHANG` trong Transaction.
- [ ] Chức năng xuất `.docx` xuất đúng thông tin quán, khách hàng, bảng món ăn, giảm giá, phụ phí, VAT và tổng thanh toán.
- [ ] Chức năng hủy đơn chỉ dành cho Admin và chặn hủy trùng lặp (`TrangThai = 1`).
- [ ] Báo cáo thống kê loại trừ hoàn toàn các đơn đã hủy (`TrangThai = 0`).
- [ ] Đóng gói bản Release hoạt động độc lập trên máy tính khác thông qua cấu hình `App.config`.
