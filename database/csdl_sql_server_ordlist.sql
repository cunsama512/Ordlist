-- =========================================================================
-- CSDL ORDLIST cho SQL Server. Mở bằng SSMS rồi bấm Execute (F5).
-- LƯU Ý: chạy lại script này sẽ XÓA toàn bộ các bảng và tạo lại dữ liệu mẫu.
-- Chỉ dùng trên máy lập trình, KHÔNG BAO GIỜ chạy trên máy nhà hàng. Ứng dụng tự tạo CSDL ở lần mở đầu.
-- Tài khoản thử: admin / thungan / phucvu, mật khẩu 123456.
-- Riêng phucvu đang ở trạng thái mật khẩu tạm, nên phải đổi mật khẩu khi đăng nhập.
-- MatKhauHash = PBKDF2-SHA256, 100.000 vòng, 32 byte, viết dạng hex.
-- MatKhauSalt = 16 byte ngẫu nhiên riêng cho từng tài khoản, viết dạng Base64.
-- =========================================================================
USE master;
GO

IF DB_ID(N'ORDLIST') IS NULL
BEGIN
    CREATE DATABASE ORDLIST;
END
GO

USE ORDLIST;
GO

-- =========================================================================
-- 1. XÓA BẢNG CŨ NẾU CHẠY LẠI SCRIPT (THEO THỨ TỰ KHÓA NGOẠI)
-- =========================================================================
-- Danh sách cập nhật đã chạy, do ứng dụng tự ghi (xem cap_nhat/README.md).
IF OBJECT_ID(N'dbo.PhienBanCsdl', N'U') IS NOT NULL DROP TABLE dbo.PhienBanCsdl;
IF OBJECT_ID(N'dbo.NhatKy', N'U') IS NOT NULL DROP TABLE dbo.NhatKy;
IF OBJECT_ID(N'dbo.ThayDoi', N'U') IS NOT NULL DROP TABLE dbo.ThayDoi;
IF OBJECT_ID(N'dbo.KichHoat', N'U') IS NOT NULL DROP TABLE dbo.KichHoat;
IF OBJECT_ID(N'dbo.ThanhToan', N'U') IS NOT NULL DROP TABLE dbo.ThanhToan;
IF OBJECT_ID(N'dbo.ChiTietPhuPhi', N'U') IS NOT NULL DROP TABLE dbo.ChiTietPhuPhi;
IF OBJECT_ID(N'dbo.ChiTietPhieuBep', N'U') IS NOT NULL DROP TABLE dbo.ChiTietPhieuBep;
IF OBJECT_ID(N'dbo.PhieuBep', N'U') IS NOT NULL DROP TABLE dbo.PhieuBep;
IF OBJECT_ID(N'dbo.ChiTietDonHang', N'U') IS NOT NULL DROP TABLE dbo.ChiTietDonHang;
IF OBJECT_ID(N'dbo.DonHangCombo', N'U') IS NOT NULL DROP TABLE dbo.DonHangCombo;
IF OBJECT_ID(N'dbo.DonHang', N'U') IS NOT NULL DROP TABLE dbo.DonHang;
IF OBJECT_ID(N'dbo.CaLam', N'U') IS NOT NULL DROP TABLE dbo.CaLam;
IF OBJECT_ID(N'dbo.ChiTietCombo', N'U') IS NOT NULL DROP TABLE dbo.ChiTietCombo;
IF OBJECT_ID(N'dbo.Combo', N'U') IS NOT NULL DROP TABLE dbo.Combo;
IF OBJECT_ID(N'dbo.MonAn', N'U') IS NOT NULL DROP TABLE dbo.MonAn;
IF OBJECT_ID(N'dbo.DanhMuc', N'U') IS NOT NULL DROP TABLE dbo.DanhMuc;
IF OBJECT_ID(N'dbo.GiamGia', N'U') IS NOT NULL DROP TABLE dbo.GiamGia;
IF OBJECT_ID(N'dbo.PhuPhi', N'U') IS NOT NULL DROP TABLE dbo.PhuPhi;
IF OBJECT_ID(N'dbo.KhachHang', N'U') IS NOT NULL DROP TABLE dbo.KhachHang;
IF OBJECT_ID(N'dbo.NguoiDung', N'U') IS NOT NULL DROP TABLE dbo.NguoiDung;
IF OBJECT_ID(N'dbo.CauHinh', N'U') IS NOT NULL DROP TABLE dbo.CauHinh;
GO

-- [ORDLIST:CAU_TRUC] Ứng dụng tự chạy từ đây tới [ORDLIST:HET_CAU_TRUC] khi tạo CSDL mới. Không đặt DROP, DELETE, USE ở giữa.
-- =========================================================================
-- 2. TẠO CÁC BẢNG (PASCALCASE TIẾNG VIỆT KHÔNG DẤU)
-- =========================================================================

CREATE TABLE dbo.CauHinh (
    MaCauHinh INT NOT NULL CONSTRAINT PK_CauHinh PRIMARY KEY,
    TenQuan NVARCHAR(150) NOT NULL,
    DiaChi NVARCHAR(250) NOT NULL,
    DienThoai VARCHAR(20) NOT NULL,
    LogoPath NVARCHAR(260) NULL,
    DuongDanMauDocx NVARCHAR(260) NULL,
    ThuMucXuat NVARCHAR(260) NULL,
    VATMacDinh DECIMAL(5,2) NOT NULL CONSTRAINT DF_CauHinh_VAT DEFAULT (10.00),
    SoBanSaoLuuToiDa INT NOT NULL CONSTRAINT DF_CauHinh_Backup DEFAULT (30),
    LogoAnh VARBINARY(MAX) NULL,
    AnhQR VARBINARY(MAX) NULL,
    MauHoaDon VARBINARY(MAX) NULL,
    GhiChuCuoi NVARCHAR(500) NULL,
    Slogan NVARCHAR(100) NULL,
    AmBaoDonMoi BIT NOT NULL CONSTRAINT DF_CauHinh_AmBaoDonMoi DEFAULT (1), -- máy Thu ngân kêu khi Phục vụ lưu đơn mới
    PhienBan ROWVERSION, -- tự đổi mỗi lần sửa, để app không ghi đè lên thay đổi của máy khác
    CONSTRAINT CK_CauHinh_MotDong CHECK (MaCauHinh = 1),
    CONSTRAINT CK_CauHinh_VAT CHECK (VATMacDinh >= 0 AND VATMacDinh <= 100)
);

CREATE TABLE dbo.NguoiDung (
    MaNguoiDung INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_NguoiDung PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    NgaySinh DATE NULL,
    DiaChi NVARCHAR(250) NULL,
    DienThoai VARCHAR(15) NULL,
    TenDangNhap VARCHAR(50) NOT NULL CONSTRAINT UQ_NguoiDung_TenDangNhap UNIQUE,
    MatKhauHash VARCHAR(128) NOT NULL,
    MatKhauSalt VARCHAR(64) NOT NULL,
    PhaiDoiMatKhau BIT NOT NULL CONSTRAINT DF_NguoiDung_PhaiDoiMatKhau DEFAULT (1), -- 1 = đang dùng mật khẩu tạm
    Email VARCHAR(100) NULL,
    CCCD VARCHAR(12) NULL,
    NgayVaoLam DATE NULL,
    VaiTro NVARCHAR(30) NOT NULL,
    TrangThai BIT NOT NULL CONSTRAINT DF_NguoiDung_TrangThai DEFAULT (1),
    MaKhoiPhucHash VARCHAR(128) NULL, -- Mã khôi phục của Chủ quán, chỉ lưu dạng băm. NULL = chưa tạo mã
    MaKhoiPhucSalt VARCHAR(64) NULL,
    MaKhoiPhucSoLanSai INT NOT NULL CONSTRAINT DF_NguoiDung_MaKhoiPhucSoLanSai DEFAULT (0),
    MaKhoiPhucKhoaDen DATETIME NULL,
    CONSTRAINT CK_NguoiDung_CCCD CHECK (LEN(CCCD) = 12 AND CCCD NOT LIKE '%[^0-9]%'),
    CONSTRAINT CK_NguoiDung_VaiTro CHECK (VaiTro IN (N'Chủ quán', N'Thu ngân', N'Phục vụ'))
);

CREATE TABLE dbo.KhachHang (
    MaKhachHang INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_KhachHang PRIMARY KEY,
    HoTenKhachHang NVARCHAR(100) NOT NULL,
    DienThoai VARCHAR(15) NOT NULL,
    DiaChi NVARCHAR(250) NULL,
    TrangThai BIT NOT NULL CONSTRAINT DF_KhachHang_TrangThai DEFAULT (1),
    PhienBan ROWVERSION
);

CREATE TABLE dbo.DanhMuc (
    MaDanhMuc INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DanhMuc PRIMARY KEY,
    KyHieu VARCHAR(30) NOT NULL CONSTRAINT UQ_DanhMuc_KyHieu UNIQUE,
    TenDanhMuc NVARCHAR(100) NOT NULL,
    ThuTu INT NOT NULL CONSTRAINT DF_DanhMuc_ThuTu DEFAULT (0),
    TrangThai BIT NOT NULL CONSTRAINT DF_DanhMuc_TrangThai DEFAULT (1),
    PhienBan INT NOT NULL CONSTRAINT DF_DanhMuc_PhienBan DEFAULT (1), -- Tăng mỗi lần sửa, để phát hiện hai máy cùng sửa
    TrangThaiGoiY NVARCHAR(500) NOT NULL CONSTRAINT DF_DanhMuc_TrangThaiGoiY DEFAULT (N'') -- Trạng thái món bấm nhanh, cách nhau bằng dấu phẩy
);

CREATE TABLE dbo.MonAn (
    MaMonAn INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_MonAn PRIMARY KEY,
    KyHieu VARCHAR(30) NOT NULL CONSTRAINT UQ_MonAn_KyHieu UNIQUE,
    TenMonAn NVARCHAR(150) NOT NULL,
    MaDanhMuc INT NOT NULL,
    DonViTinh NVARCHAR(30) NOT NULL,
    DonGia DECIMAL(18,0) NOT NULL,
    HinhAnh NVARCHAR(260) NULL, -- Không dùng nữa, ảnh nằm ở cột AnhMon
    AnhMon VARBINARY(MAX) NULL,  -- Ảnh JPEG đã thu nhỏ, để mọi máy trong quán đều thấy
    ConHang BIT NOT NULL CONSTRAINT DF_MonAn_ConHang DEFAULT (1),
    TrangThai BIT NOT NULL CONSTRAINT DF_MonAn_TrangThai DEFAULT (1),
    PhienBan INT NOT NULL CONSTRAINT DF_MonAn_PhienBan DEFAULT (1),
    CONSTRAINT CK_MonAn_DonGia CHECK (DonGia >= 0)
);

CREATE TABLE dbo.Combo (
    MaCombo INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Combo PRIMARY KEY,
    KyHieu VARCHAR(30) NOT NULL CONSTRAINT UQ_Combo_KyHieu UNIQUE,
    TenCombo NVARCHAR(150) NOT NULL,
    MoTa NVARCHAR(300) NULL,
    GhiChuMacDinh NVARCHAR(250) NULL,
    GiaCombo DECIMAL(18,0) NULL, -- Giá riêng của combo; NULL thì bán theo tổng giá lẻ
    TrangThai BIT NOT NULL CONSTRAINT DF_Combo_TrangThai DEFAULT (1),
    PhienBan INT NOT NULL CONSTRAINT DF_Combo_PhienBan DEFAULT (1),
    CONSTRAINT CK_Combo_GiaCombo CHECK (GiaCombo >= 0)
);

CREATE TABLE dbo.ChiTietCombo (
    MaCombo INT NOT NULL,
    MaMonAn INT NOT NULL,
    SoLuongMacDinh INT NOT NULL CONSTRAINT DF_ChiTietCombo_SL DEFAULT (1),
    GhiChuMacDinh NVARCHAR(200) NULL,
    CONSTRAINT PK_ChiTietCombo PRIMARY KEY (MaCombo, MaMonAn),
    CONSTRAINT CK_ChiTietCombo_SL CHECK (SoLuongMacDinh > 0)
);

CREATE TABLE dbo.GiamGia (
    MaGiamGia INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_GiamGia PRIMARY KEY,
    MaCode VARCHAR(30) NOT NULL CONSTRAINT UQ_GiamGia_MaCode UNIQUE,
    TenGiamGia NVARCHAR(120) NOT NULL,
    PhamViApDung NVARCHAR(20) NOT NULL,
    LoaiGiam NVARCHAR(20) NOT NULL,
    GiaTri DECIMAL(18,2) NOT NULL,
    GiamToiDa DECIMAL(18,0) NULL,
    NgayHetHan DATE NULL, -- vẫn dùng được trong cả ngày này
    DonToiThieu DECIMAL(18,0) NOT NULL CONSTRAINT DF_GiamGia_DonToiThieu DEFAULT (0),
    TrangThai BIT NOT NULL CONSTRAINT DF_GiamGia_TrangThai DEFAULT (1),
    PhienBan ROWVERSION,
    CONSTRAINT CK_GiamGia_PhamVi CHECK (PhamViApDung IN (N'ToanDon', N'GiaoHang')),
    CONSTRAINT CK_GiamGia_Loai CHECK (LoaiGiam IN (N'PhanTram', N'SoTien')),
    CONSTRAINT CK_GiamGia_GiaTri CHECK (GiaTri >= 0),
    CONSTRAINT CK_GiamGia_DonToiThieu CHECK (DonToiThieu >= 0)
);

CREATE TABLE dbo.PhuPhi (
    MaPhuPhi INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PhuPhi PRIMARY KEY,
    KyHieu VARCHAR(30) NOT NULL CONSTRAINT UQ_PhuPhi_KyHieu UNIQUE,
    TenPhuPhi NVARCHAR(120) NOT NULL,
    NhomPhuPhi NVARCHAR(20) NOT NULL,
    LoaiPhuPhi NVARCHAR(20) NOT NULL,
    GiaTri DECIMAL(18,2) NOT NULL,
    TrangThai BIT NOT NULL CONSTRAINT DF_PhuPhi_TrangThai DEFAULT (1),
    ApDungTaiCho BIT NOT NULL CONSTRAINT DF_PhuPhi_ApDungTaiCho DEFAULT (0),
    ApDungMangDi BIT NOT NULL CONSTRAINT DF_PhuPhi_ApDungMangDi DEFAULT (1),
    ApDungGiaoHang BIT NOT NULL CONSTRAINT DF_PhuPhi_ApDungGiaoHang DEFAULT (1),
    PhienBan ROWVERSION,
    CONSTRAINT CK_PhuPhi_Nhom CHECK (NhomPhuPhi IN (N'GiaoHang', N'Khac')),
    CONSTRAINT CK_PhuPhi_Loai CHECK (LoaiPhuPhi IN (N'PhanTram', N'SoTien')),
    CONSTRAINT CK_PhuPhi_GiaTri CHECK (GiaTri >= 0),
    CONSTRAINT CK_PhuPhi_ApDung CHECK (ApDungTaiCho = 1 OR ApDungMangDi = 1 OR ApDungGiaoHang = 1)
);

CREATE TABLE dbo.DonHang (
    MaDonHang INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DonHang PRIMARY KEY,
    SoDon VARCHAR(30) NOT NULL CONSTRAINT UQ_DonHang_SoDon UNIQUE,
    MaNguoiDung INT NOT NULL,
    MaKhachHang INT NULL,
    TenKhach NVARCHAR(100) NULL,
    SoDienThoai VARCHAR(15) NULL,
    BanHoacDiaChi NVARCHAR(250) NULL,
    LoaiDon NVARCHAR(20) NOT NULL CONSTRAINT DF_DonHang_LoaiDon DEFAULT (N'TaiCho'),
    NgayDat DATETIME NOT NULL CONSTRAINT DF_DonHang_NgayDat DEFAULT (GETDATE()),
    TrangThaiGiao INT NOT NULL CONSTRAINT DF_DonHang_TrangThaiGiao DEFAULT (0), -- đơn giao hàng: 0 = chờ giao, 1 = đang giao, 2 = đã giao
    NgayDiGiao DATETIME NULL, -- lúc hàng rời quán
    NgayGiao DATETIME NULL, -- lúc khách nhận hàng
    MaGiamGia INT NULL,
    TamTinh DECIMAL(18,0) NOT NULL CONSTRAINT DF_DonHang_TamTinh DEFAULT (0),
    TienGiam DECIMAL(18,0) NOT NULL CONSTRAINT DF_DonHang_TienGiam DEFAULT (0),
    TongPhuPhi DECIMAL(18,0) NOT NULL CONSTRAINT DF_DonHang_TongPhuPhi DEFAULT (0),
    TyLeVAT DECIMAL(5,2) NOT NULL CONSTRAINT DF_DonHang_TyLeVAT DEFAULT (10.00),
    TienVAT DECIMAL(18,0) NOT NULL CONSTRAINT DF_DonHang_TienVAT DEFAULT (0),
    TongTien DECIMAL(18,0) NOT NULL CONSTRAINT DF_DonHang_TongTien DEFAULT (0),
    GhiChu NVARCHAR(300) NULL,
    TrangThai INT NOT NULL CONSTRAINT DF_DonHang_TrangThai DEFAULT (1), -- 0 = đã hủy, 1 = nháp, 2 = đã thanh toán
    LyDoHuy NVARCHAR(300) NULL,
    MaNguoiHuy INT NULL,
    NgayHuy DATETIME NULL,
    PhienBan ROWVERSION NOT NULL, -- chặn hai máy ghi đè lên cùng một đơn nháp
    KhoaLuu UNIQUEIDENTIFIER NULL, -- mất mạng lúc đang lưu rồi bấm lại cũng không tạo hai đơn
    CONSTRAINT CK_DonHang_LoaiDon CHECK (LoaiDon IN (N'TaiCho', N'MangDi', N'GiaoHang')),
    CONSTRAINT CK_DonHang_TrangThai CHECK (TrangThai IN (0, 1, 2)),
    -- Đã giao thì phải thu tiền rồi. Giống 16_giao_hang.sql.
    CONSTRAINT CK_DonHang_TrangThaiGiao CHECK (
        TrangThaiGiao IN (0, 1, 2)
        AND (TrangThaiGiao = 0 OR LoaiDon = N'GiaoHang')
        AND (TrangThaiGiao <> 2 OR TrangThai <> 1)),
    CONSTRAINT CK_DonHang_TyLeVAT CHECK (TyLeVAT >= 0 AND TyLeVAT <= 100)
);

-- Combo trong đơn: tên và giá lưu tại lúc lập đơn.
CREATE TABLE dbo.DonHangCombo (
    MaDonHangCombo INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DonHangCombo PRIMARY KEY,
    MaDonHang INT NOT NULL,
    MaCombo INT NOT NULL,
    TenCombo NVARCHAR(150) NOT NULL,
    SoLuong INT NOT NULL CONSTRAINT CK_DonHangCombo_SL CHECK (SoLuong > 0),
    DonGia DECIMAL(18,0) NOT NULL CONSTRAINT CK_DonHangCombo_Gia CHECK (DonGia >= 0),
    ThanhTien DECIMAL(18,0) NOT NULL,
    GhiChu NVARCHAR(250) NULL
);

-- Món trong combo: DonGia là giá lẻ, ThanhTien là phần tiền combo chia cho món đó.
CREATE TABLE dbo.ChiTietDonHang (
    MaChiTiet INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ChiTietDonHang PRIMARY KEY,
    MaDonHang INT NOT NULL,
    MaMonAn INT NOT NULL,
    TenMonAn NVARCHAR(150) NOT NULL,
    DonViTinh NVARCHAR(30) NOT NULL,
    SoLuong INT NOT NULL,
    DonGia DECIMAL(18,0) NOT NULL,
    ThanhTien DECIMAL(18,0) NOT NULL,
    GhiChu NVARCHAR(250) NULL,
    MaDonHangCombo INT NULL, -- NULL = món gọi lẻ
    CONSTRAINT CK_ChiTietDonHang_SL CHECK (SoLuong > 0),
    CONSTRAINT CK_ChiTietDonHang_Gia CHECK (DonGia >= 0)
);

CREATE TABLE dbo.ChiTietPhuPhi (
    MaChiTietPhuPhi INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ChiTietPhuPhi PRIMARY KEY,
    MaDonHang INT NOT NULL,
    MaPhuPhi INT NULL,
    TenPhuPhi NVARCHAR(120) NOT NULL,
    NhomPhuPhi NVARCHAR(20) NOT NULL,
    LoaiPhuPhi NVARCHAR(20) NOT NULL,
    GiaTri DECIMAL(18,2) NOT NULL,
    ThanhTienPhuPhi DECIMAL(18,0) NOT NULL,
    CONSTRAINT CK_ChiTietPhuPhi_Nhom CHECK (NhomPhuPhi IN (N'GiaoHang', N'Khac')),
    CONSTRAINT CK_ChiTietPhuPhi_Loai CHECK (LoaiPhuPhi IN (N'PhanTram', N'SoTien'))
);

CREATE TABLE dbo.ThanhToan (
    MaThanhToan INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ThanhToan PRIMARY KEY,
    MaDonHang INT NOT NULL CONSTRAINT UQ_ThanhToan_MaDonHang UNIQUE,
    HinhThuc NVARCHAR(30) NOT NULL,
    SoTienCanThu DECIMAL(18,0) NOT NULL,
    TienKhachDua DECIMAL(18,0) NOT NULL,
    TienThua DECIMAL(18,0) NOT NULL,
    NgayThanhToan DATETIME NOT NULL CONSTRAINT DF_ThanhToan_Ngay DEFAULT (GETDATE()),
    GhiChu NVARCHAR(200) NULL,
    MaNguoiThu INT NULL, -- người thu tiền, có thể khác người lập đơn
    TienLamTron DECIMAL(18,0) NOT NULL CONSTRAINT DF_ThanhToan_TienLamTron DEFAULT (0), -- SoTienCanThu = DonHang.TongTien + TienLamTron
    CONSTRAINT CK_ThanhToan_HinhThuc CHECK (HinhThuc IN (N'TienMat', N'ChuyenKhoan', N'The'))
);
GO

-- =========================================================================
-- 3. RÀNG BUỘC KHÓA NGOẠI (KHÔNG ON DELETE CASCADE)
-- =========================================================================
ALTER TABLE dbo.MonAn ADD CONSTRAINT FK_MonAn_DanhMuc FOREIGN KEY (MaDanhMuc) REFERENCES dbo.DanhMuc(MaDanhMuc);
ALTER TABLE dbo.ChiTietCombo ADD CONSTRAINT FK_ChiTietCombo_Combo FOREIGN KEY (MaCombo) REFERENCES dbo.Combo(MaCombo);
ALTER TABLE dbo.ChiTietCombo ADD CONSTRAINT FK_ChiTietCombo_MonAn FOREIGN KEY (MaMonAn) REFERENCES dbo.MonAn(MaMonAn);
ALTER TABLE dbo.DonHang ADD CONSTRAINT FK_DonHang_NguoiDung FOREIGN KEY (MaNguoiDung) REFERENCES dbo.NguoiDung(MaNguoiDung);
ALTER TABLE dbo.DonHang ADD CONSTRAINT FK_DonHang_KhachHang FOREIGN KEY (MaKhachHang) REFERENCES dbo.KhachHang(MaKhachHang);
ALTER TABLE dbo.DonHang ADD CONSTRAINT FK_DonHang_GiamGia FOREIGN KEY (MaGiamGia) REFERENCES dbo.GiamGia(MaGiamGia);
ALTER TABLE dbo.ChiTietDonHang ADD CONSTRAINT FK_ChiTietDonHang_DonHang FOREIGN KEY (MaDonHang) REFERENCES dbo.DonHang(MaDonHang);
ALTER TABLE dbo.ChiTietDonHang ADD CONSTRAINT FK_ChiTietDonHang_MonAn FOREIGN KEY (MaMonAn) REFERENCES dbo.MonAn(MaMonAn);
ALTER TABLE dbo.ChiTietPhuPhi ADD CONSTRAINT FK_ChiTietPhuPhi_DonHang FOREIGN KEY (MaDonHang) REFERENCES dbo.DonHang(MaDonHang);
ALTER TABLE dbo.ChiTietPhuPhi ADD CONSTRAINT FK_ChiTietPhuPhi_PhuPhi FOREIGN KEY (MaPhuPhi) REFERENCES dbo.PhuPhi(MaPhuPhi);
ALTER TABLE dbo.ThanhToan ADD CONSTRAINT FK_ThanhToan_DonHang FOREIGN KEY (MaDonHang) REFERENCES dbo.DonHang(MaDonHang);
ALTER TABLE dbo.ThanhToan ADD CONSTRAINT FK_ThanhToan_NguoiThu FOREIGN KEY (MaNguoiThu) REFERENCES dbo.NguoiDung(MaNguoiDung);
ALTER TABLE dbo.DonHang ADD CONSTRAINT FK_DonHang_NguoiHuy FOREIGN KEY (MaNguoiHuy) REFERENCES dbo.NguoiDung(MaNguoiDung);
ALTER TABLE dbo.DonHangCombo ADD CONSTRAINT FK_DonHangCombo_DonHang FOREIGN KEY (MaDonHang) REFERENCES dbo.DonHang(MaDonHang);
ALTER TABLE dbo.DonHangCombo ADD CONSTRAINT FK_DonHangCombo_Combo FOREIGN KEY (MaCombo) REFERENCES dbo.Combo(MaCombo);
ALTER TABLE dbo.ChiTietDonHang ADD CONSTRAINT FK_ChiTietDonHang_DonHangCombo FOREIGN KEY (MaDonHangCombo) REFERENCES dbo.DonHangCombo(MaDonHangCombo);
GO

-- Hàng chờ in: máy nào cũng gửi được, máy ở quầy nhận từng phiếu rồi in.
CREATE TABLE dbo.PhieuBep (
    MaPhieuBep INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PhieuBep PRIMARY KEY,
    MaDonHang INT NOT NULL CONSTRAINT FK_PhieuBep_DonHang REFERENCES dbo.DonHang(MaDonHang),
    LanGui INT NOT NULL,
    LaHuyDon BIT NOT NULL CONSTRAINT DF_PhieuBep_LaHuyDon DEFAULT (0),
    MaNguoiGui INT NOT NULL CONSTRAINT FK_PhieuBep_NguoiGui REFERENCES dbo.NguoiDung(MaNguoiDung),
    NgayGui DATETIME NOT NULL CONSTRAINT DF_PhieuBep_NgayGui DEFAULT (GETDATE()),
    LoaiDon NVARCHAR(30) NOT NULL,
    Ban NVARCHAR(250) NULL,
    GhiChu NVARCHAR(300) NULL,
    TrangThai INT NOT NULL CONSTRAINT DF_PhieuBep_TrangThai DEFAULT (0), -- 0 = chờ in, 1 = một máy đã nhận để in, 2 = đã in
    MayIn NVARCHAR(100) NULL, -- tên máy tính đã nhận phiếu
    NgayNhan DATETIME NULL,
    NgayIn DATETIME NULL,
    LoiIn NVARCHAR(300) NULL,
    CONSTRAINT UQ_PhieuBep_LanGui UNIQUE (MaDonHang, LanGui),
    CONSTRAINT CK_PhieuBep_TrangThai CHECK (TrangThai IN (0, 1, 2))
);
GO

-- Mỗi dòng là phần thay đổi so với lần gửi trước: số dương là thêm, số âm là hủy.
-- Cộng mọi phiếu của một đơn ra đúng số món bếp đã được báo.
CREATE TABLE dbo.ChiTietPhieuBep (
    MaChiTietPhieuBep INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ChiTietPhieuBep PRIMARY KEY,
    MaPhieuBep INT NOT NULL CONSTRAINT FK_ChiTietPhieuBep_PhieuBep REFERENCES dbo.PhieuBep(MaPhieuBep),
    MaMonAn INT NOT NULL CONSTRAINT FK_ChiTietPhieuBep_MonAn REFERENCES dbo.MonAn(MaMonAn),
    TenMonAn NVARCHAR(150) NOT NULL,
    SoLuong INT NOT NULL CONSTRAINT CK_ChiTietPhieuBep_SL CHECK (SoLuong <> 0),
    GhiChu NVARCHAR(510) NULL
);
GO

CREATE INDEX IX_PhieuBep_TrangThai ON dbo.PhieuBep(TrangThai, NgayGui);
CREATE INDEX IX_ChiTietPhieuBep_MaPhieuBep ON dbo.ChiTietPhieuBep(MaPhieuBep);
GO

-- Ca làm của Thu ngân.
CREATE TABLE dbo.CaLam (
    MaCa INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CaLam PRIMARY KEY,
    MaThuNgan INT NOT NULL CONSTRAINT FK_CaLam_NguoiDung REFERENCES dbo.NguoiDung(MaNguoiDung),
    MoLuc DATETIME NOT NULL CONSTRAINT DF_CaLam_MoLuc DEFAULT (GETDATE()),
    TienDauCa DECIMAL(18,0) NOT NULL,           -- tiền có sẵn trong két lúc mở ca
    DongLuc DATETIME NULL,                      -- NULL = ca đang mở
    TienDuKien DECIMAL(18,0) NULL,              -- tiền mặt phải có, chốt cứng lúc đóng ca
    TienDem DECIMAL(18,0) NULL,                 -- tiền mặt Thu ngân đếm được
    LyDoLech NVARCHAR(300) NULL,
    CONSTRAINT CK_CaLam_TienDauCa CHECK (TienDauCa >= 0),
    CONSTRAINT CK_CaLam_TienDem CHECK (TienDem >= 0),
    CONSTRAINT CK_CaLam_DongCa CHECK (
        (DongLuc IS NULL AND TienDuKien IS NULL AND TienDem IS NULL)
        OR (DongLuc >= MoLuc AND TienDuKien IS NOT NULL AND TienDem IS NOT NULL)),
    -- Lệch tiền thì bắt buộc có lý do.
    CONSTRAINT CK_CaLam_LyDoLech CHECK (DongLuc IS NULL OR TienDem = TienDuKien OR LEN(ISNULL(LyDoLech, N'')) > 0)
);
GO

-- Cách trả lại tiền khi hủy đơn đã thanh toán, giống 12_hoan_tien.sql. MaCaHoan là ca có két bị lấy tiền mặt ra;
-- NULL khi trả bằng chuyển khoản, hoặc khi Chủ quán hủy lúc không có ca nào mở.
IF COL_LENGTH(N'dbo.DonHang', N'HinhThucHoan') IS NULL
    ALTER TABLE dbo.DonHang ADD
        HinhThucHoan NVARCHAR(30) NULL CONSTRAINT CK_DonHang_HinhThucHoan CHECK (HinhThucHoan IN (N'TienMat', N'ChuyenKhoan')),
        TienHoan DECIMAL(18,0) NULL CONSTRAINT CK_DonHang_TienHoan CHECK (TienHoan >= 0),
        MaCaHoan INT NULL CONSTRAINT FK_DonHang_CaHoan REFERENCES dbo.CaLam(MaCa);
GO

-- Mã kích hoạt của bản nhà hàng, giống 14_kich_hoat.sql.
CREATE TABLE dbo.KichHoat (
    MaMay VARCHAR(20) NOT NULL CONSTRAINT PK_KichHoat PRIMARY KEY,
    MaKichHoat VARCHAR(200) NOT NULL,
    NgayKichHoat DATETIME NOT NULL CONSTRAINT DF_KichHoat_Ngay DEFAULT (GETDATE())
);
GO

-- Số phiên bản để các máy biết khi nào cần tải lại, giống 18_thay_doi.sql.
CREATE TABLE dbo.ThayDoi (
    So INT NOT NULL CONSTRAINT PK_ThayDoi PRIMARY KEY,
    Luc DATETIME NOT NULL CONSTRAINT DF_ThayDoi_Luc DEFAULT (GETDATE()),
    MaNguoi INT NULL,                           -- người đổi
    NoiDung NVARCHAR(300) NULL                  -- câu hiện ở popup; NULL thì chỉ tải lại, không báo
);
GO

-- Nhật ký thao tác, giống 07_nhat_ky.sql.
CREATE TABLE dbo.NhatKy (
    MaNhatKy INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_NhatKy PRIMARY KEY,
    Luc DATETIME NOT NULL CONSTRAINT DF_NhatKy_Luc DEFAULT (GETDATE()),
    MaNguoi INT NULL,
    TenNguoi NVARCHAR(100) NOT NULL,
    Loai VARCHAR(30) NOT NULL,                  -- tên trong enum LoaiNhatKy
    DoiTuong NVARCHAR(300) NOT NULL,
    GiaTriCu NVARCHAR(500) NULL,
    GiaTriMoi NVARCHAR(500) NULL,
    LyDo NVARCHAR(300) NULL
);
GO

IF INDEXPROPERTY(OBJECT_ID(N'dbo.NhatKy'), 'IX_NhatKy_Luc', 'IndexID') IS NULL
    CREATE INDEX IX_NhatKy_Luc ON dbo.NhatKy (Luc);
GO

-- Chỉ được thêm: kể cả tài khoản kết nối của các máy khác cũng không sửa hay xóa được dòng đã ghi.
CREATE OR ALTER TRIGGER dbo.TR_NhatKy_ChiThem ON dbo.NhatKy AFTER UPDATE, DELETE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM deleted)
        THROW 50007, N'Nhật ký chỉ được thêm, không được sửa hoặc xóa.', 1;
END
GO

-- Trang chủ, báo cáo và chốt ca. Giống 05_bao_cao_ca.sql và 06_doanh_thu_truoc_vat.sql, có test đối chiếu.
SET QUOTED_IDENTIFIER ON; -- Bắt buộc ON để dùng được chỉ mục có điều kiện.
SET ANSI_NULLS ON;
GO
-- Một Thu ngân chỉ có một ca đang mở, kể cả khi đăng nhập trên hai máy.
IF INDEXPROPERTY(OBJECT_ID(N'dbo.CaLam'), 'UQ_CaLam_DangMo', 'IndexID') IS NULL
    CREATE UNIQUE INDEX UQ_CaLam_DangMo ON dbo.CaLam (MaThuNgan) WHERE DongLuc IS NULL;
IF INDEXPROPERTY(OBJECT_ID(N'dbo.CaLam'), 'IX_CaLam_MoLuc', 'IndexID') IS NULL
    CREATE INDEX IX_CaLam_MoLuc ON dbo.CaLam (MoLuc);
IF INDEXPROPERTY(OBJECT_ID(N'dbo.ThanhToan'), 'IX_ThanhToan_NgayThanhToan', 'IndexID') IS NULL
    CREATE INDEX IX_ThanhToan_NgayThanhToan ON dbo.ThanhToan (NgayThanhToan);
IF INDEXPROPERTY(OBJECT_ID(N'dbo.ChiTietDonHang'), 'IX_ChiTietDonHang_MaDonHang', 'IndexID') IS NULL
    CREATE INDEX IX_ChiTietDonHang_MaDonHang ON dbo.ChiTietDonHang (MaDonHang);
GO
-- Chỉ mục cho lưu đơn và phiếu bếp, giống 13_chi_muc.sql.
IF INDEXPROPERTY(OBJECT_ID(N'dbo.DonHang'), 'IX_DonHang_NgayDat', 'IndexID') IS NULL
    CREATE INDEX IX_DonHang_NgayDat ON dbo.DonHang (NgayDat) INCLUDE (TrangThai);
IF INDEXPROPERTY(OBJECT_ID(N'dbo.DonHang'), 'IX_DonHang_TrangThai', 'IndexID') IS NULL
    CREATE INDEX IX_DonHang_TrangThai ON dbo.DonHang (TrangThai, NgayDat) INCLUDE (NgayHuy);
IF INDEXPROPERTY(OBJECT_ID(N'dbo.DonHang'), 'IX_DonHang_KhoaLuu', 'IndexID') IS NULL
    CREATE INDEX IX_DonHang_KhoaLuu ON dbo.DonHang (KhoaLuu);
IF INDEXPROPERTY(OBJECT_ID(N'dbo.DonHang'), 'IX_DonHang_MaKhachHang', 'IndexID') IS NULL
    CREATE INDEX IX_DonHang_MaKhachHang ON dbo.DonHang (MaKhachHang, SoDienThoai);
IF INDEXPROPERTY(OBJECT_ID(N'dbo.KhachHang'), 'IX_KhachHang_DienThoai', 'IndexID') IS NULL
    CREATE INDEX IX_KhachHang_DienThoai ON dbo.KhachHang (DienThoai);
IF INDEXPROPERTY(OBJECT_ID(N'dbo.DonHangCombo'), 'IX_DonHangCombo_MaDonHang', 'IndexID') IS NULL
    CREATE INDEX IX_DonHangCombo_MaDonHang ON dbo.DonHangCombo (MaDonHang);
-- Xóa một dòng combo của đơn nháp thì SQL Server phải tìm xem còn món nào thuộc combo đó.
IF INDEXPROPERTY(OBJECT_ID(N'dbo.ChiTietDonHang'), 'IX_ChiTietDonHang_MaDonHangCombo', 'IndexID') IS NULL
    CREATE INDEX IX_ChiTietDonHang_MaDonHangCombo ON dbo.ChiTietDonHang (MaDonHangCombo);
IF INDEXPROPERTY(OBJECT_ID(N'dbo.ChiTietPhuPhi'), 'IX_ChiTietPhuPhi_MaDonHang', 'IndexID') IS NULL
    CREATE INDEX IX_ChiTietPhuPhi_MaDonHang ON dbo.ChiTietPhuPhi (MaDonHang);
IF INDEXPROPERTY(OBJECT_ID(N'dbo.PhieuBep'), 'IX_PhieuBep_NgayGui', 'IndexID') IS NULL
    CREATE INDEX IX_PhieuBep_NgayGui ON dbo.PhieuBep (NgayGui);
GO

-- -------------------------------------------------------------------------
-- 2. VIEW DÙNG CHUNG
-- -------------------------------------------------------------------------

-- Mỗi dòng là một đơn đã thu tiền và không bị hủy.
CREATE OR ALTER VIEW dbo.vw_DonDaThu AS
SELECT d.MaDonHang, d.SoDon, d.LoaiDon, d.NgayDat,
       t.NgayThanhToan, CAST(t.NgayThanhToan AS DATE) AS Ngay,
       d.MaNguoiDung AS MaNguoiLap,
       ISNULL(t.MaNguoiThu, d.MaNguoiDung) AS MaNguoiThu,
       t.HinhThuc,
       d.TamTinh AS TienMon, d.TienGiam, d.TongPhuPhi AS PhuPhi, d.TienVAT,
       t.SoTienCanThu - d.TongTien AS LamTron,
       t.SoTienCanThu AS DoanhThu,
       t.SoTienCanThu - d.TienVAT AS DoanhThuTruocVAT
FROM dbo.DonHang AS d
JOIN dbo.ThanhToan AS t ON t.MaDonHang = d.MaDonHang
WHERE d.TrangThai = 2;
GO

-- Mỗi dòng là một dòng món trong đơn đã thu tiền. Tên và nhóm lấy theo thực đơn hiện tại.
CREATE OR ALTER VIEW dbo.vw_MonDaBan AS
SELECT v.MaDonHang, v.Ngay, v.NgayThanhToan, m.MaMonAn, m.KyHieu, m.TenMonAn, m.DonViTinh,
       dm.MaDanhMuc, dm.TenDanhMuc, dm.ThuTu,
       ct.SoLuong, CASE WHEN ct.MaDonHangCombo IS NULL THEN 0 ELSE ct.SoLuong END AS SoLuongTrongCombo,
       ct.ThanhTien AS TienMon
FROM dbo.vw_DonDaThu AS v
JOIN dbo.ChiTietDonHang AS ct ON ct.MaDonHang = v.MaDonHang
JOIN dbo.MonAn AS m ON m.MaMonAn = ct.MaMonAn
JOIN dbo.DanhMuc AS dm ON dm.MaDanhMuc = m.MaDanhMuc;
GO

-- Mỗi dòng là một đơn bị hủy. TienHoan > 0 nghĩa là khách đã trả tiền trước khi hủy.
CREATE OR ALTER VIEW dbo.vw_DonHuy AS
SELECT d.MaDonHang, d.SoDon, d.LoaiDon, d.NgayDat,
       COALESCE(d.NgayHuy, t.NgayThanhToan, d.NgayDat) AS NgayHuy,
       d.MaNguoiDung AS MaNguoiLap, lap.HoTen AS NguoiLap,
       d.MaNguoiHuy, huy.HoTen AS NguoiHuy,
       ISNULL(d.LyDoHuy, N'') AS LyDoHuy,
       d.TongTien AS GiaTriDon,
       t.HinhThuc, t.NgayThanhToan,
       CASE WHEN t.MaDonHang IS NULL THEN NULL ELSE ISNULL(t.MaNguoiThu, d.MaNguoiDung) END AS MaNguoiThu,
       CASE WHEN t.MaDonHang IS NULL THEN 0 ELSE ISNULL(d.TienHoan, t.SoTienCanThu) END AS TienHoan,
       d.HinhThucHoan, d.MaCaHoan
FROM dbo.DonHang AS d
JOIN dbo.NguoiDung AS lap ON lap.MaNguoiDung = d.MaNguoiDung
LEFT JOIN dbo.NguoiDung AS huy ON huy.MaNguoiDung = d.MaNguoiHuy
LEFT JOIN dbo.ThanhToan AS t ON t.MaDonHang = d.MaDonHang
WHERE d.TrangThai = 0;
GO

-- Mỗi dòng là một ca. Tiền mặt phải có = tiền đầu ca + tiền mặt đã thu - tiền mặt trả lại vì hủy đơn.
-- Tiền mặt đã thu gồm cả đơn sau đó bị hủy, vì tiền đã vào két; lúc hủy mới trừ ra ở cột trả lại.
-- Chỉ tiền trả lại bằng tiền mặt mới trừ, và trừ vào ca đang mở lúc hủy (MaCaHoan, chọn trong DonHangRepository.Huy).
-- Đơn hủy từ trước khi có cột HinhThucHoan thì xem như trả đúng cách khách đã trả, trừ vào ca đang mở của
-- người hủy, không có thì của người thu. Nhờ vậy hủy đơn cũ không làm đổi số của ca đã chốt.
CREATE OR ALTER VIEW dbo.vw_CaLam AS
SELECT c.MaCa, c.MaThuNgan, nd.HoTen AS TenThuNgan, c.MoLuc, c.DongLuc, c.TienDauCa,
       ban.SoDon, ban.DoanhThu, ban.ChuyenKhoan, ban.The,
       thu.TienMatThu, hoan.TienMatHoan,
       ISNULL(c.TienDuKien, c.TienDauCa + thu.TienMatThu - hoan.TienMatHoan) AS TienDuKien,
       c.TienDem, c.TienDem - c.TienDuKien AS ChenhLech, ISNULL(c.LyDoLech, N'') AS LyDoLech
FROM dbo.CaLam AS c
JOIN dbo.NguoiDung AS nd ON nd.MaNguoiDung = c.MaThuNgan
CROSS APPLY (
    SELECT COUNT(*) AS SoDon, ISNULL(SUM(v.DoanhThu), 0) AS DoanhThu,
           ISNULL(SUM(CASE WHEN v.HinhThuc = N'ChuyenKhoan' THEN v.DoanhThu END), 0) AS ChuyenKhoan,
           ISNULL(SUM(CASE WHEN v.HinhThuc = N'The' THEN v.DoanhThu END), 0) AS The
    FROM dbo.vw_DonDaThu AS v
    WHERE v.MaNguoiThu = c.MaThuNgan AND v.NgayThanhToan >= c.MoLuc
      AND (c.DongLuc IS NULL OR v.NgayThanhToan < c.DongLuc)) AS ban
CROSS APPLY (
    SELECT ISNULL(SUM(t.SoTienCanThu), 0) AS TienMatThu
    FROM dbo.ThanhToan AS t
    JOIN dbo.DonHang AS d ON d.MaDonHang = t.MaDonHang
    WHERE t.HinhThuc = N'TienMat' AND ISNULL(t.MaNguoiThu, d.MaNguoiDung) = c.MaThuNgan
      AND t.NgayThanhToan >= c.MoLuc AND (c.DongLuc IS NULL OR t.NgayThanhToan < c.DongLuc)) AS thu
CROSS APPLY (
    SELECT ISNULL(SUM(h.TienHoan), 0) AS TienMatHoan
    FROM dbo.vw_DonHuy AS h
    WHERE (h.HinhThucHoan = N'TienMat' AND h.MaCaHoan = c.MaCa)
       OR (h.HinhThucHoan IS NULL AND h.HinhThuc = N'TienMat'
           AND h.NgayHuy >= c.MoLuc AND (c.DongLuc IS NULL OR h.NgayHuy < c.DongLuc)
           AND (h.MaNguoiHuy = c.MaThuNgan
                OR (h.MaNguoiThu = c.MaThuNgan AND NOT EXISTS (
                     SELECT 1 FROM dbo.CaLam AS k
                     WHERE k.MaThuNgan = h.MaNguoiHuy AND h.NgayHuy >= k.MoLuc
                       AND (k.DongLuc IS NULL OR h.NgayHuy < k.DongLuc)))))) AS hoan;
GO

-- -------------------------------------------------------------------------
-- 3. BỐN BÁO CÁO, @TuNgay và @DenNgay đều được tính vào
-- -------------------------------------------------------------------------

-- Ngày không bán vẫn có một dòng bằng 0. Cộng đơn theo ngày trước rồi mới ghép với lịch,
-- nếu không SQL Server phải dò lại bảng đơn cho từng ngày.
CREATE OR ALTER PROCEDURE dbo.BaoCaoDoanhThuNgay @TuNgay DATE, @DenNgay DATE AS
BEGIN
    SET NOCOUNT ON;
    WITH Ngay AS (
        SELECT @TuNgay AS Ngay WHERE @TuNgay <= @DenNgay
        UNION ALL
        SELECT DATEADD(DAY, 1, Ngay) FROM Ngay WHERE Ngay < @DenNgay
    ), Ban AS (
        SELECT Ngay, COUNT(*) AS SoDon, SUM(TienMon) AS TienMon, SUM(TienGiam) AS TienGiam, SUM(PhuPhi) AS PhuPhi,
               SUM(TienVAT) AS TienVAT, SUM(LamTron) AS LamTron, SUM(DoanhThu) AS DoanhThu, SUM(DoanhThuTruocVAT) AS DoanhThuTruocVAT
        FROM dbo.vw_DonDaThu
        WHERE NgayThanhToan >= @TuNgay AND NgayThanhToan < DATEADD(DAY, 1, @DenNgay)
        GROUP BY Ngay
    )
    SELECT n.Ngay, ISNULL(b.SoDon, 0) AS SoDon,
           ISNULL(b.TienMon, 0) AS TienMon, ISNULL(b.TienGiam, 0) AS TienGiam,
           ISNULL(b.PhuPhi, 0) AS PhuPhi, ISNULL(b.TienVAT, 0) AS TienVAT,
           ISNULL(b.LamTron, 0) AS LamTron, ISNULL(b.DoanhThu, 0) AS DoanhThu,
           ISNULL(b.DoanhThuTruocVAT, 0) AS DoanhThuTruocVAT
    FROM Ngay AS n
    LEFT JOIN Ban AS b ON b.Ngay = n.Ngay
    ORDER BY n.Ngay
    OPTION (MAXRECURSION 0);
END
GO

-- @SoDong = NULL thì lấy hết.
CREATE OR ALTER PROCEDURE dbo.BaoCaoMonBanChay @TuNgay DATE, @DenNgay DATE, @SoDong INT = NULL AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (ISNULL(@SoDong, 2147483647))
           KyHieu, TenMonAn, TenDanhMuc, DonViTinh,
           SUM(SoLuong) AS SoLuong, SUM(SoLuongTrongCombo) AS SoLuongTrongCombo, SUM(TienMon) AS TienMon
    FROM dbo.vw_MonDaBan
    WHERE NgayThanhToan >= @TuNgay AND NgayThanhToan < DATEADD(DAY, 1, @DenNgay)
    GROUP BY MaMonAn, KyHieu, TenMonAn, TenDanhMuc, DonViTinh
    ORDER BY SUM(SoLuong) DESC, SUM(TienMon) DESC, KyHieu;
END
GO

-- Một đơn có người lập (có thể là Phục vụ) và người thu tiền, nên có hai nhóm cột.
-- Tổng cột "lập" bằng tổng cột "thu" và bằng tổng doanh thu.
CREATE OR ALTER PROCEDURE dbo.BaoCaoDoanhThuNhanVien @TuNgay DATE, @DenNgay DATE AS
BEGIN
    SET NOCOUNT ON;
    SELECT nd.HoTen, nd.VaiTro,
           lap.SoDonLap, lap.DoanhThuLap, thu.SoDonThu, thu.DoanhThuThu,
           thu.TienMat, thu.ChuyenKhoan, thu.The, huy.SoDonHuy
    FROM dbo.NguoiDung AS nd
    CROSS APPLY (
        SELECT COUNT(*) AS SoDonLap, ISNULL(SUM(DoanhThu), 0) AS DoanhThuLap
        FROM dbo.vw_DonDaThu
        WHERE MaNguoiLap = nd.MaNguoiDung
          AND NgayThanhToan >= @TuNgay AND NgayThanhToan < DATEADD(DAY, 1, @DenNgay)) AS lap
    CROSS APPLY (
        SELECT COUNT(*) AS SoDonThu, ISNULL(SUM(DoanhThu), 0) AS DoanhThuThu,
               ISNULL(SUM(CASE WHEN HinhThuc = N'TienMat' THEN DoanhThu END), 0) AS TienMat,
               ISNULL(SUM(CASE WHEN HinhThuc = N'ChuyenKhoan' THEN DoanhThu END), 0) AS ChuyenKhoan,
               ISNULL(SUM(CASE WHEN HinhThuc = N'The' THEN DoanhThu END), 0) AS The
        FROM dbo.vw_DonDaThu
        WHERE MaNguoiThu = nd.MaNguoiDung
          AND NgayThanhToan >= @TuNgay AND NgayThanhToan < DATEADD(DAY, 1, @DenNgay)) AS thu
    CROSS APPLY (
        SELECT COUNT(*) AS SoDonHuy FROM dbo.vw_DonHuy
        WHERE MaNguoiHuy = nd.MaNguoiDung
          AND NgayHuy >= @TuNgay AND NgayHuy < DATEADD(DAY, 1, @DenNgay)) AS huy
    WHERE nd.TrangThai = 1 OR lap.SoDonLap + thu.SoDonThu + huy.SoDonHuy > 0
    ORDER BY thu.DoanhThuThu DESC, lap.DoanhThuLap DESC, nd.MaNguoiDung;
END
GO

-- Lọc theo ngày HỦY.
CREATE OR ALTER PROCEDURE dbo.BaoCaoDonHuy @TuNgay DATE, @DenNgay DATE AS
BEGIN
    SET NOCOUNT ON;
    SELECT SoDon, LoaiDon, NgayDat, NgayHuy, NguoiLap, ISNULL(NguoiHuy, N'') AS NguoiHuy, LyDoHuy,
           GiaTriDon, ISNULL(HinhThuc, N'') AS HinhThuc, TienHoan,
           COALESCE(HinhThucHoan, HinhThuc, N'') AS HinhThucHoan
    FROM dbo.vw_DonHuy
    WHERE NgayHuy >= @TuNgay AND NgayHuy < DATEADD(DAY, 1, @DenNgay)
    ORDER BY NgayHuy, MaDonHang;
END
GO

-- Lọc theo ngày MỞ ca.
CREATE OR ALTER PROCEDURE dbo.BaoCaoCaLam @TuNgay DATE, @DenNgay DATE AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.vw_CaLam
    WHERE MoLuc >= @TuNgay AND MoLuc < DATEADD(DAY, 1, @DenNgay)
    ORDER BY MoLuc DESC;
END
GO

-- Tiền thu khi người thu chưa mở ca, nên không ca nào chịu trách nhiệm. @MaNguoiThu = NULL thì tính mọi người.
CREATE OR ALTER PROCEDURE dbo.BaoCaoThuNgoaiCa @TuNgay DATE, @DenNgay DATE, @MaNguoiThu INT = NULL AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) AS SoDon, ISNULL(SUM(v.DoanhThu), 0) AS DoanhThu,
           ISNULL(SUM(CASE WHEN v.HinhThuc = N'TienMat' THEN v.DoanhThu END), 0) AS TienMat
    FROM dbo.vw_DonDaThu AS v
    WHERE v.NgayThanhToan >= @TuNgay AND v.NgayThanhToan < DATEADD(DAY, 1, @DenNgay)
      AND (@MaNguoiThu IS NULL OR v.MaNguoiThu = @MaNguoiThu)
      AND NOT EXISTS (SELECT 1 FROM dbo.CaLam AS c
                      WHERE c.MaThuNgan = v.MaNguoiThu AND v.NgayThanhToan >= c.MoLuc
                        AND (c.DongLuc IS NULL OR v.NgayThanhToan < c.DongLuc));
END
GO

-- -------------------------------------------------------------------------
-- 4. TRANG CHỦ
-- -------------------------------------------------------------------------

-- Hai dòng: hôm nay rồi hôm qua, theo giờ của máy chủ CSDL.
CREATE OR ALTER PROCEDURE dbo.TongQuanHomNay AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @HomNay DATE = GETDATE();
    SELECT n.Ngay, ban.SoDon, ban.DoanhThu, huy.SoDonHuy, huy.TienHoan, ban.TienVAT
    FROM (VALUES (@HomNay), (DATEADD(DAY, -1, @HomNay))) AS n(Ngay)
    CROSS APPLY (
        SELECT COUNT(*) AS SoDon, ISNULL(SUM(DoanhThu), 0) AS DoanhThu, ISNULL(SUM(TienVAT), 0) AS TienVAT FROM dbo.vw_DonDaThu
        WHERE NgayThanhToan >= n.Ngay AND NgayThanhToan < DATEADD(DAY, 1, n.Ngay)) AS ban
    CROSS APPLY (
        SELECT COUNT(*) AS SoDonHuy, ISNULL(SUM(TienHoan), 0) AS TienHoan FROM dbo.vw_DonHuy
        WHERE NgayHuy >= n.Ngay AND NgayHuy < DATEADD(DAY, 1, n.Ngay)) AS huy
    ORDER BY n.Ngay DESC;
END
GO

-- Bốn bảng kết quả: theo giờ, theo thứ (0 = Thứ hai), theo loại đơn, theo nhóm món.
-- Biểu đồ theo ngày dùng BaoCaoDoanhThuNgay.
CREATE OR ALTER PROCEDURE dbo.TongQuanBieuDo @TuNgay DATE, @DenNgay DATE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Het DATETIME = DATEADD(DAY, 1, @DenNgay);

    SELECT DATEPART(HOUR, NgayThanhToan) AS Gio, COUNT(*) AS SoDon, SUM(DoanhThu) AS DoanhThu
    FROM dbo.vw_DonDaThu WHERE NgayThanhToan >= @TuNgay AND NgayThanhToan < @Het
    GROUP BY DATEPART(HOUR, NgayThanhToan) ORDER BY Gio;

    -- 01/01/1900 là thứ hai, cách này không phụ thuộc SET DATEFIRST.
    SELECT DATEDIFF(DAY, '19000101', Ngay) % 7 AS Thu, COUNT(*) AS SoDon, SUM(DoanhThu) AS DoanhThu
    FROM dbo.vw_DonDaThu WHERE NgayThanhToan >= @TuNgay AND NgayThanhToan < @Het
    GROUP BY DATEDIFF(DAY, '19000101', Ngay) % 7 ORDER BY Thu;

    SELECT LoaiDon, COUNT(*) AS SoDon, SUM(DoanhThu) AS DoanhThu
    FROM dbo.vw_DonDaThu WHERE NgayThanhToan >= @TuNgay AND NgayThanhToan < @Het
    GROUP BY LoaiDon;

    SELECT TenDanhMuc, SUM(SoLuong) AS SoLuong, SUM(TienMon) AS TienMon
    FROM dbo.vw_MonDaBan WHERE NgayThanhToan >= @TuNgay AND NgayThanhToan < @Het
    GROUP BY MaDanhMuc, TenDanhMuc ORDER BY SUM(TienMon) DESC;
END
GO

-- -------------------------------------------------------------------------
-- 5. CHỐT CA
-- -------------------------------------------------------------------------

-- KetQua: 0 = đã chốt, 1 = ca không còn mở hoặc không phải của người này, 2 = lệch tiền mà chưa có lý do.
CREATE OR ALTER PROCEDURE dbo.ChotCa
    @MaCa INT, @MaThuNgan INT, @TienDem DECIMAL(18,0), @LyDoLech NVARCHAR(300)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @KetQua INT = 1, @TienDuKien DECIMAL(18,0) = 0;
    SET @LyDoLech = NULLIF(LTRIM(RTRIM(@LyDoLech)), N'');

    BEGIN TRANSACTION;
    IF EXISTS (SELECT 1 FROM dbo.CaLam WITH (UPDLOCK, HOLDLOCK)
               WHERE MaCa = @MaCa AND MaThuNgan = @MaThuNgan AND DongLuc IS NULL)
    BEGIN
        SELECT @TienDuKien = TienDuKien FROM dbo.vw_CaLam WHERE MaCa = @MaCa;
        IF @TienDem <> @TienDuKien AND @LyDoLech IS NULL
            SET @KetQua = 2;
        ELSE
        BEGIN
            UPDATE dbo.CaLam
            SET DongLuc = GETDATE(), TienDuKien = @TienDuKien, TienDem = @TienDem,
                LyDoLech = CASE WHEN @TienDem = @TienDuKien THEN NULL ELSE @LyDoLech END
            WHERE MaCa = @MaCa;
            SET @KetQua = 0;
        END
    END
    COMMIT;
    SELECT @KetQua AS KetQua, @TienDuKien AS TienDuKien;
END
GO
-- Máy nối qua mạng dùng tài khoản chỉ có quyền đọc, ghi bảng, nên phải cho phép gọi các thủ tục này.
GRANT EXECUTE ON dbo.BaoCaoDoanhThuNgay TO public;
GRANT EXECUTE ON dbo.BaoCaoMonBanChay TO public;
GRANT EXECUTE ON dbo.BaoCaoDoanhThuNhanVien TO public;
GRANT EXECUTE ON dbo.BaoCaoDonHuy TO public;
GRANT EXECUTE ON dbo.BaoCaoCaLam TO public;
GRANT EXECUTE ON dbo.BaoCaoThuNgoaiCa TO public;
GRANT EXECUTE ON dbo.TongQuanHomNay TO public;
GRANT EXECUTE ON dbo.TongQuanBieuDo TO public;
GRANT EXECUTE ON dbo.ChotCa TO public;
GO
-- [ORDLIST:HET_CAU_TRUC]

-- [ORDLIST:DU_LIEU_MAU] Chỉ bản demo chạy phần này. Bản nhà hàng bỏ qua, bắt đầu trống.
-- =========================================================================
-- 4. DỮ LIỆU MẪU KHỞI TẠO
-- =========================================================================

-- 4.1 Cấu hình quán mặc định (thông tin MẪU, Chủ quán nhập thông tin thật trong mục Cài đặt)
INSERT INTO dbo.CauHinh (MaCauHinh, TenQuan, DiaChi, DienThoai, LogoPath, DuongDanMauDocx, ThuMucXuat, VATMacDinh, SoBanSaoLuuToiDa)
VALUES (1, N'Ordlist', N'12 Võ Văn Ngân, Thủ Đức, TP.HCM', '0281234567', N'Images\logo_quan.png', N'Templates\PhieuDatMon_Mau.docx', N'Exports', 10.00, 30);

-- 4.2 3 Tài khoản mặc định (Mật khẩu test chung: 123456 - PBKDF2-SHA256 100.000 vòng)
INSERT INTO dbo.NguoiDung (HoTen, NgaySinh, DiaChi, DienThoai, TenDangNhap, MatKhauHash, MatKhauSalt, VaiTro, TrangThai, PhaiDoiMatKhau)
VALUES
(N'Hoàng Quốc Chương', '2005-05-12', N'Thủ Đức, TP.HCM', '0901234567', 'admin',   '6C42AF241E6DA38E1A57EBC436FD4178F75CAC2C85129EB5A86B43B31B2B8AB7', 'yWpTAIHEH3EIhpXms+6bFw==', N'Chủ quán', 1, 0),
(N'Nguyễn Thị Thu Ngân', '2004-08-20', N'Quận 9, TP.HCM', '0902345678', 'thungan', '76CFCDA515AB6BBB835424CD2265C34A0CEB9B99504B0CD0D6C4E95F63AB40E3', 'jU3YNQx62POx1zB/qwapxg==', N'Thu ngân', 1, 0),
(N'Trần Văn Phục Vụ',   '2005-11-02', N'Dĩ An, Bình Dương', '0903456789', 'phucvu',  '8ED916FF351F1F33F901CADB2F5E23B302AF8DCE9FC2F121FC3531FA9CBBEFA6', 'BwXk1GVzSkWw23hkZB+sXw==', N'Phục vụ',  1, 1);

-- 4.3 Khách hàng mẫu (chỉ lưu thông tin mua đồ ăn)
INSERT INTO dbo.KhachHang (HoTenKhachHang, DienThoai, DiaChi, TrangThai)
VALUES
(N'Lê Minh Anh', '0911223344', N'45 Hoàng Diệu 2, Thủ Đức', 1),
(N'Phạm Gia Huy', '0922334455', N'102 Đặng Văn Bi, Thủ Đức', 1),
(N'Võ Ngọc Hân', '0933445566', N'78 Lê Văn Việt, Thủ Đức', 1);

-- 4.4 6 Danh mục món ăn
INSERT INTO dbo.DanhMuc (KyHieu, TenDanhMuc, ThuTu, TrangThai, TrangThaiGoiY)
VALUES
('KHAIVI',    N'Khai vị & Gỏi',        1, 1, N'Không cay, Ít cay, Không hành, Để riêng nước chấm'),
('MONCHINH',  N'Cơm & Món chính',      2, 1, N'Không cay, Ít cay, Không hành, Ít dầu mỡ, Ít cơm'),
('BUNPHO',    N'Bún - Phở - Mì',       3, 1, N'Không cay, Ít cay, Không hành, Ít bánh, Để riêng nước dùng'),
('LAUNUONG',  N'Lẩu & Nướng',          4, 1, N'Không cay, Ít cay, Cay nhiều, Làm trước'),
('DOUONG',    N'Đồ uống & Cà phê',     5, 1, N'Ướp đá, Ít đá, Không đá, Ít ngọt, Uống nóng'),
('TRANGMIENG',N'Tráng miệng',          6, 1, N'Ướp lạnh, Ít ngọt, Không đá');

-- 4.5 40 Món ăn tiêu biểu của quán
INSERT INTO dbo.MonAn (KyHieu, TenMonAn, MaDanhMuc, DonViTinh, DonGia, HinhAnh, ConHang, TrangThai)
VALUES
-- Khai vị & Gỏi (MaDanhMuc = 1)
('KV01', N'Gỏi cuốn tôm thịt (3 cuốn)',       1, N'Phần', 35000, N'Images\kv01.jpg', 1, 1),
('KV02', N'Chả giò hải sản chiên giòn',        1, N'Đĩa',  45000, N'Images\kv02.jpg', 1, 1),
('KV03', N'Gỏi ngó sen tôm thịt',             1, N'Đĩa',  65000, N'Images\kv03.jpg', 1, 1),
('KV04', N'Khoai tây chiên bơ tỏi',           1, N'Đĩa',  30000, N'Images\kv04.jpg', 1, 1),
('KV05', N'Đậu hũ chiên sả ớt',               1, N'Đĩa',  35000, N'Images\kv05.jpg', 1, 1),
('KV06', N'Salad dầu giấm trứng gà',          1, N'Đĩa',  40000, N'Images\kv06.jpg', 0, 1),

-- Cơm & Món chính (MaDanhMuc = 2)
('MC01', N'Cơm tấm sườn bì chả',              2, N'Phần', 45000, N'Images\mc01.jpg', 1, 1),
('MC02', N'Cơm gà xối mỡ mắm tỏi',            2, N'Phần', 48000, N'Images\mc02.jpg', 1, 1),
('MC03', N'Cơm chiên dương châu',             2, N'Phần', 45000, N'Images\mc03.jpg', 1, 1),
('MC04', N'Cơm chiên hải sản',                2, N'Phần', 55000, N'Images\mc04.jpg', 1, 1),
('MC05', N'Cơm bò lúc lắc khoai tây',         2, N'Phần', 65000, N'Images\mc05.jpg', 1, 1),
('MC06', N'Cá lóc kho tộ',                    2, N'Tộ',   75000, N'Images\mc06.jpg', 1, 1),
('MC07', N'Thịt kho trứng nước dừa',          2, N'Phần', 55000, N'Images\mc07.jpg', 1, 1),
('MC08', N'Canh chua cá lóc',                 2, N'Tô',   65000, N'Images\mc08.jpg', 1, 1),
('MC09', N'Rau muống xào tỏi',                2, N'Đĩa',  30000, N'Images\mc09.jpg', 1, 1),
('MC10', N'Cơm trắng thêm',                   2, N'Chén', 10000, N'Images\mc10.jpg', 1, 1),

-- Bún - Phở - Mì (MaDanhMuc = 3)
('BP01', N'Phở bò tái nạm',                   3, N'Tô',   50000, N'Images\bp01.jpg', 1, 1),
('BP02', N'Phở gà ta xé phay',                3, N'Tô',   48000, N'Images\bp02.jpg', 1, 1),
('BP03', N'Bún bò Huế đặc biệt',              3, N'Tô',   55000, N'Images\bp03.jpg', 1, 1),
('BP04', N'Bún thịt nướng chả giò',           3, N'Tô',   45000, N'Images\bp04.jpg', 1, 1),
('BP05', N'Mì xào giòn hải sản',              3, N'Đĩa',  60000, N'Images\bp05.jpg', 1, 1),
('BP06', N'Hủ tiếu Nam Vang',                 3, N'Tô',   50000, N'Images\bp06.jpg', 0, 1),

-- Lẩu & Nướng (MaDanhMuc = 4)
('LN01', N'Lẩu Thái hải sản chua cay',        4, N'Nồi', 220000, N'Images\ln01.jpg', 1, 1),
('LN02', N'Lẩu gà lá é Phú Yên',              4, N'Nồi', 210000, N'Images\ln02.jpg', 1, 1),
('LN03', N'Lẩu bò nhúng dấm',                 4, N'Nồi', 240000, N'Images\ln03.jpg', 1, 1),
('LN04', N'Ba chỉ bò Mỹ nướng sốt BBQ',       4, N'Đĩa', 110000, N'Images\ln04.jpg', 1, 1),
('LN05', N'Tôm sú nướng muối ớt',             4, N'Đĩa', 135000, N'Images\ln05.jpg', 1, 1),
('LN06', N'Mực trứng hấp gừng',               4, N'Đĩa', 120000, N'Images\ln06.jpg', 1, 1),

-- Đồ uống & Cà phê (MaDanhMuc = 5)
('DU01', N'Cà phê đen đá',                    5, N'Ly',   20000, N'Images\du01.jpg', 1, 1),
('DU02', N'Cà phê sữa đá Sài Gòn',            5, N'Ly',   25000, N'Images\du02.jpg', 1, 1),
('DU03', N'Bạc xỉu đá',                       5, N'Ly',   28000, N'Images\du03.jpg', 1, 1),
('DU04', N'Trà đào cam sả',                   5, N'Ly',   32000, N'Images\du04.jpg', 1, 1),
('DU05', N'Trà vải hạt chia',                 5, N'Ly',   32000, N'Images\du05.jpg', 1, 1),
('DU06', N'Nước ép cam tươi',                 5, N'Ly',   30000, N'Images\du06.jpg', 1, 1),
('DU07', N'Coca-Cola / Pepsi lon',            5, N'Lon',  15000, N'Images\du07.jpg', 1, 1),
('DU08', N'Nước suối Aquafina',               5, N'Chai', 10000, N'Images\du08.jpg', 1, 1),

-- Tráng miệng (MaDanhMuc = 6)
('TM01', N'Bánh flan caramel (2 cái)',        6, N'Phần', 20000, N'Images\tm01.jpg', 1, 1),
('TM02', N'Chè khúc bạch hạnh nhân',          6, N'Chén', 28000, N'Images\tm02.jpg', 1, 1),
('TM03', N'Trái cây thập cẩm theo mùa',       6, N'Đĩa',  45000, N'Images\tm03.jpg', 1, 1),
('TM04', N'Sữa chua nếp cẩm',                 6, N'Ly',   25000, N'Images\tm04.jpg', 1, 1);

-- 4.6 4 Combo thực đơn mẫu
INSERT INTO dbo.Combo (KyHieu, TenCombo, MoTa, GhiChuMacDinh, GiaCombo, TrangThai)
VALUES
('CB_TRUA1', N'Combo Cơm Trưa Văn Phòng 1', N'Gồm 1 cơm sườn + 1 canh/rau + 1 cà phê sữa đá', N'Giao trước 11h45', 89000, 1),
('CB_CAPHE', N'Combo Sáng Phở & Cà Phê',    N'1 tô phở bò tái nạm + 1 ly cà phê đen đá',       N'Ít hành', 62000, 1),
('CB_NHOM4', N'Set Lẩu Thái Nhóm 4 Người',  N'1 nồi lẩu Thái + 2 khai vị + 4 nước ngọt',      N'Kèm bún tươi', 319000, 1),
('CB_TIEC6', N'Set Tiệc Gia Đình 6 Người',  N'Gỏi ngó sen + Cá kho + Canh chua + Lẩu gà + Trái cây', N'Set bàn VIP', 415000, 1);

INSERT INTO dbo.ChiTietCombo (MaCombo, MaMonAn, SoLuongMacDinh, GhiChuMacDinh)
VALUES
(1, 7,  1, N'Sườn nướng vừa'),
(1, 15, 1, NULL),
(1, 30, 1, N'Ít đá'),
(2, 17, 1, N'Nước béo riêng'),
(2, 29, 1, NULL),
(3, 23, 1, N'Cay vừa'),
(3, 2,  1, NULL),
(3, 4,  1, NULL),
(3, 35, 4, N'Ướp lạnh'),
(4, 3,  1, NULL),
(4, 12, 1, NULL),
(4, 14, 1, NULL),
(4, 24, 1, NULL),
(4, 39, 1, NULL);

-- 4.7 Danh mục Mã Giảm Giá (chỉ áp dụng 1 mã / đơn)
INSERT INTO dbo.GiamGia (MaCode, TenGiamGia, PhamViApDung, LoaiGiam, GiaTri, GiamToiDa, TrangThai)
VALUES
('GIAM10',   N'Giảm 10% tổng tiền món',       N'ToanDon',  N'PhanTram', 10,    50000, 1),
('GIAM30VIP',N'Giảm 30% đơn tiệc lớn',        N'ToanDon',  N'PhanTram', 30,   300000, 1),
('GIAM20K',  N'Giảm trực tiếp 20.000đ',       N'ToanDon',  N'SoTien',   20000,  NULL, 1),
('FREESHIP', N'Miễn phí giao hàng (tối đa 15k)', N'GiaoHang', N'SoTien', 15000,  NULL, 1),
('SHIP50',   N'Giảm 50% phí giao hàng',       N'GiaoHang', N'PhanTram', 50,    15000, 1);

-- 4.8 Danh mục Phụ Phí (1 đơn có thể chọn nhiều phụ phí)
INSERT INTO dbo.PhuPhi (KyHieu, TenPhuPhi, NhomPhuPhi, LoaiPhuPhi, GiaTri, TrangThai, ApDungTaiCho, ApDungMangDi, ApDungGiaoHang)
VALUES
('PP_SHIP_NOI', N'Phí giao hàng nội khu (< 3km)', N'GiaoHang', N'SoTien',   15000, 1, 0, 0, 1),
('PP_SHIP_XA',  N'Phí giao hàng ngoại khu (>= 3km)',N'GiaoHang', N'SoTien',   25000, 1, 0, 0, 1),
('PP_HOP',      N'Phí hộp xốp & túi mang về',      N'Khac',     N'SoTien',    5000, 1, 0, 1, 1),
('PP_VIP',      N'Phí phục vụ phòng lạnh / VIP',   N'Khac',     N'PhanTram',     5, 1, 1, 0, 0),
('PP_KHAN',     N'Phí khăn lạnh & gia vị thêm',    N'Khac',     N'SoTien',    4000, 1, 1, 1, 1);

-- 4.9 1 Đơn hàng mẫu đã chốt & thanh toán để test Lịch sử đơn / Xuất .docx
INSERT INTO dbo.DonHang (SoDon, MaNguoiDung, MaKhachHang, TenKhach, SoDienThoai, BanHoacDiaChi, LoaiDon, NgayDat, NgayGiao, MaGiamGia, TamTinh, TienGiam, TongPhuPhi, TyLeVAT, TienVAT, TongTien, GhiChu, TrangThai, TrangThaiGiao)
VALUES
('20261216-001', 2, 1, N'Lê Minh Anh', '0911223344', N'45 Hoàng Diệu 2, Thủ Đức', N'GiaoHang', '2026-12-16 10:30:00', '2026-12-16 11:15:00', 4, 280000, 15000, 20000, 8.00, 22800, 307800, N'Giao cổng chính', 2, 2);

INSERT INTO dbo.ChiTietDonHang (MaDonHang, MaMonAn, TenMonAn, DonViTinh, SoLuong, DonGia, ThanhTien, GhiChu)
VALUES
(1, 23, N'Lẩu Thái hải sản chua cay', N'Nồi', 1, 220000, 220000, N'Cay vừa'),
(1, 35, N'Coca-Cola / Pepsi lon',     N'Lon', 4,  15000,  60000, N'Ướp lạnh');

INSERT INTO dbo.ChiTietPhuPhi (MaDonHang, MaPhuPhi, TenPhuPhi, NhomPhuPhi, LoaiPhuPhi, GiaTri, ThanhTienPhuPhi)
VALUES
(1, 1, N'Phí giao hàng nội khu (< 3km)', N'GiaoHang', N'SoTien', 15000, 15000),
(1, 3, N'Phí hộp xốp & túi mang về',     N'Khac',     N'SoTien',  5000,  5000);

INSERT INTO dbo.ThanhToan (MaDonHang, HinhThuc, SoTienCanThu, TienKhachDua, TienThua, NgayThanhToan, GhiChu)
VALUES
(1, N'TienMat', 307800, 350000, 42200, '2026-12-16 10:32:00', N'Khách thanh toán đủ');
GO
-- [ORDLIST:HET_DU_LIEU_MAU]
