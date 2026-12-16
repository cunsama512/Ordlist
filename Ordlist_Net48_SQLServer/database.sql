-- ============================================================================
-- CƠ SỞ DỮ LIỆU: OrdlistDB (SQL Server 2022 / 2019)
-- Dự án: Phần mềm Quản lý lên đơn món ăn theo mẫu & Xuất file .docx (Ordlist)
-- Quy chuẩn: Tên bảng viết HOA không dấu, PK_, FK_, không ON DELETE CASCADE,
--            xóa mềm TrangThai = 0, chuỗi nvarchar N'...', tiền decimal(18,0).
-- ============================================================================
IF DB_ID(N'OrdlistDB') IS NULL
BEGIN
    CREATE DATABASE OrdlistDB;
END
GO

USE OrdlistDB;
GO

-- ============================================================================
-- 1. XÓA BẢNG CŨ THEO THỨ TỰ KHÓA NGOẠI (ĐỂ CHẠY LẠI NHIỀU LẦN KHÔNG LỖI)
-- ============================================================================
IF OBJECT_ID(N'dbo.CHITIETDONHANG', N'U') IS NOT NULL DROP TABLE dbo.CHITIETDONHANG;
IF OBJECT_ID(N'dbo.DONHANG', N'U') IS NOT NULL DROP TABLE dbo.DONHANG;
IF OBJECT_ID(N'dbo.CHITIETTHUCDONMAU', N'U') IS NOT NULL DROP TABLE dbo.CHITIETTHUCDONMAU;
IF OBJECT_ID(N'dbo.THUCDONMAU', N'U') IS NOT NULL DROP TABLE dbo.THUCDONMAU;
IF OBJECT_ID(N'dbo.MONAN', N'U') IS NOT NULL DROP TABLE dbo.MONAN;
IF OBJECT_ID(N'dbo.NHOMMON', N'U') IS NOT NULL DROP TABLE dbo.NHOMMON;
IF OBJECT_ID(N'dbo.NHANVIEN', N'U') IS NOT NULL DROP TABLE dbo.NHANVIEN;
IF OBJECT_ID(N'dbo.CAIDATQUAN', N'U') IS NOT NULL DROP TABLE dbo.CAIDATQUAN;
GO

-- ============================================================================
-- 2. TẠO CÁC BẢNG VÀ KHÓA CHÍNH (CONSTRAINT PK_...)
-- ============================================================================

-- 2.1. Bảng Nhóm món ăn
CREATE TABLE dbo.NHOMMON (
    MaNhomMon    INT IDENTITY(1,1) NOT NULL,
    MaCodeNhom   NVARCHAR(30)      NOT NULL,
    TenNhomMon   NVARCHAR(100)     NOT NULL,
    ThuTu        INT               NOT NULL CONSTRAINT DF_NHOMMON_ThuTu DEFAULT 0,
    TrangThai    BIT               NOT NULL CONSTRAINT DF_NHOMMON_TrangThai DEFAULT 1,
    CONSTRAINT PK_NHOMMON PRIMARY KEY (MaNhomMon),
    CONSTRAINT UQ_NHOMMON_MaCode UNIQUE (MaCodeNhom)
);
GO

-- 2.2. Bảng Danh mục món ăn
CREATE TABLE dbo.MONAN (
    MaMonAn       INT IDENTITY(1,1) NOT NULL,
    MaCodeMon     NVARCHAR(30)      NOT NULL,
    TenMonAn      NVARCHAR(150)     NOT NULL,
    MaNhomMon     INT               NOT NULL,
    DonViTinh     NVARCHAR(30)      NOT NULL CONSTRAINT DF_MONAN_DVT DEFAULT N'Phần',
    DonGia        DECIMAL(18, 0)    NOT NULL,
    HinhAnh       NVARCHAR(500)     NULL,
    TinhTrangMon  NVARCHAR(20)      NOT NULL CONSTRAINT DF_MONAN_TinhTrang DEFAULT N'Con',
    TrangThai     BIT               NOT NULL CONSTRAINT DF_MONAN_TrangThai DEFAULT 1,
    CONSTRAINT PK_MONAN PRIMARY KEY (MaMonAn),
    CONSTRAINT UQ_MONAN_MaCode UNIQUE (MaCodeMon),
    CONSTRAINT CK_MONAN_DonGia CHECK (DonGia >= 0),
    CONSTRAINT CK_MONAN_TinhTrang CHECK (TinhTrangMon IN (N'Con', N'Het'))
);
GO

-- 2.3. Bảng Combo / Thực đơn mẫu
CREATE TABLE dbo.THUCDONMAU (
    MaThucDonMau   INT IDENTITY(1,1) NOT NULL,
    MaCodeMau      NVARCHAR(30)      NOT NULL,
    TenThucDonMau  NVARCHAR(150)     NOT NULL,
    MoTa           NVARCHAR(300)     NULL,
    GhiChuMacDinh  NVARCHAR(300)     NULL,
    TrangThai      BIT               NOT NULL CONSTRAINT DF_THUCDONMAU_TrangThai DEFAULT 1,
    CONSTRAINT PK_THUCDONMAU PRIMARY KEY (MaThucDonMau),
    CONSTRAINT UQ_THUCDONMAU_MaCode UNIQUE (MaCodeMau)
);
GO

-- 2.4. Bảng Chi tiết Combo / Thực đơn mẫu (khóa chính kép)
CREATE TABLE dbo.CHITIETTHUCDONMAU (
    MaThucDonMau    INT           NOT NULL,
    MaMonAn         INT           NOT NULL,
    SoLuongMacDinh  INT           NOT NULL CONSTRAINT DF_CTTDM_SoLuong DEFAULT 1,
    GhiChuMacDinh   NVARCHAR(255) NULL,
    CONSTRAINT PK_CHITIETTHUCDONMAU PRIMARY KEY (MaThucDonMau, MaMonAn),
    CONSTRAINT CK_CTTDM_SoLuong CHECK (SoLuongMacDinh > 0)
);
GO

-- 2.5. Bảng Nhân viên (mật khẩu băm PBKDF2 + Salt sẽ tạo từ C# ở Bước 4)
CREATE TABLE dbo.NHANVIEN (
    MaNhanVien     INT IDENTITY(1,1) NOT NULL,
    HoTenNhanVien  NVARCHAR(100)     NOT NULL,
    NgaySinh       DATE              NULL,
    DiaChi         NVARCHAR(250)     NULL,
    DienThoai      NVARCHAR(20)      NULL,
    TenDangNhap    NVARCHAR(50)      NOT NULL,
    MatKhauHash    NVARCHAR(255)     NOT NULL,
    MatKhauSalt    NVARCHAR(255)     NOT NULL,
    VaiTro         NVARCHAR(20)      NOT NULL CONSTRAINT DF_NHANVIEN_VaiTro DEFAULT N'NhanVien',
    TrangThai      BIT               NOT NULL CONSTRAINT DF_NHANVIEN_TrangThai DEFAULT 1,
    CONSTRAINT PK_NHANVIEN PRIMARY KEY (MaNhanVien),
    CONSTRAINT UQ_NHANVIEN_TenDangNhap UNIQUE (TenDangNhap),
    CONSTRAINT CK_NHANVIEN_VaiTro CHECK (VaiTro IN (N'Admin', N'NhanVien'))
);
GO

-- 2.6. Bảng Đơn hàng
CREATE TABLE dbo.DONHANG (
    MaDonHang      INT IDENTITY(1,1) NOT NULL,
    MaCodeDon      NVARCHAR(40)      NOT NULL,
    TenKhachHang   NVARCHAR(120)     NOT NULL,
    DienThoaiKhach NVARCHAR(30)      NULL,
    BanHoacDiaChi  NVARCHAR(200)     NULL,
    NgayLap        DATETIME          NOT NULL CONSTRAINT DF_DONHANG_NgayLap DEFAULT GETDATE(),
    NgayGiao       DATETIME          NULL,
    MaThucDonMau   INT               NULL,
    MaNhanVien     INT               NOT NULL,
    TamTinh        DECIMAL(18, 0)    NOT NULL CONSTRAINT DF_DONHANG_TamTinh DEFAULT 0,
    MaGiamGia      NVARCHAR(40)      NULL,
    PhanTramGiam   DECIMAL(5, 2)     NOT NULL CONSTRAINT DF_DONHANG_PTGiam DEFAULT 0,
    TienGiamGia    DECIMAL(18, 0)    NOT NULL CONSTRAINT DF_DONHANG_TienGiam DEFAULT 0,
    PhuPhi         DECIMAL(18, 0)    NOT NULL CONSTRAINT DF_DONHANG_PhuPhi DEFAULT 0,
    PhanTramVAT    DECIMAL(5, 2)     NOT NULL CONSTRAINT DF_DONHANG_PTVAT DEFAULT 8,
    TienVAT        DECIMAL(18, 0)    NOT NULL CONSTRAINT DF_DONHANG_TienVAT DEFAULT 0,
    TongThanhToan  DECIMAL(18, 0)    NOT NULL CONSTRAINT DF_DONHANG_Tong DEFAULT 0,
    TinhTrangDon   NVARCHAR(30)      NOT NULL CONSTRAINT DF_DONHANG_TinhTrang DEFAULT N'DaXacNhan',
    GhiChu         NVARCHAR(500)     NULL,
    TrangThai      BIT               NOT NULL CONSTRAINT DF_DONHANG_TrangThai DEFAULT 1,
    CONSTRAINT PK_DONHANG PRIMARY KEY (MaDonHang),
    CONSTRAINT UQ_DONHANG_MaCode UNIQUE (MaCodeDon),
    CONSTRAINT CK_DONHANG_TamTinh CHECK (TamTinh >= 0),
    CONSTRAINT CK_DONHANG_Tong CHECK (TongThanhToan >= 0)
);
GO

-- 2.7. Bảng Chi tiết đơn hàng (khóa chính kép)
CREATE TABLE dbo.CHITIETDONHANG (
    MaDonHang     INT            NOT NULL,
    MaMonAn       INT            NOT NULL,
    TenMonLuu     NVARCHAR(150)  NOT NULL,
    DonViTinhLuu  NVARCHAR(30)   NOT NULL,
    DonGiaLuu     DECIMAL(18, 0) NOT NULL,
    SoLuong       INT            NOT NULL,
    ThanhTien     DECIMAL(18, 0) NOT NULL,
    GhiChuMon     NVARCHAR(255)  NULL,
    CONSTRAINT PK_CHITIETDONHANG PRIMARY KEY (MaDonHang, MaMonAn),
    CONSTRAINT CK_CTDH_DonGia CHECK (DonGiaLuu >= 0),
    CONSTRAINT CK_CTDH_SoLuong CHECK (SoLuong > 0),
    CONSTRAINT CK_CTDH_ThanhTien CHECK (ThanhTien >= 0)
);
GO

-- 2.8. Bảng Cài đặt thông tin quán (1 dòng duy nhất)
CREATE TABLE dbo.CAIDATQUAN (
    MaCaiDat         INT            NOT NULL,
    TenQuan          NVARCHAR(150)  NOT NULL,
    DiaChi           NVARCHAR(300)  NOT NULL,
    DienThoai        NVARCHAR(30)   NOT NULL,
    Email            NVARCHAR(100)  NULL,
    DuongDanLogo     NVARCHAR(500)  NULL,
    DuongDanMauDocx  NVARCHAR(500)  NULL,
    VATMacDinh       DECIMAL(5, 2)  NOT NULL CONSTRAINT DF_CAIDAT_VAT DEFAULT 8,
    CONSTRAINT PK_CAIDATQUAN PRIMARY KEY (MaCaiDat),
    CONSTRAINT CK_CAIDATQUAN_SingleRow CHECK (MaCaiDat = 1)
);
GO

-- ============================================================================
-- 3. THÊM KHÓA NGOẠI BẰNG ALTER TABLE (KHÔNG DÙNG ON DELETE CASCADE)
-- ============================================================================
ALTER TABLE dbo.MONAN
    ADD CONSTRAINT FK_MONAN_NHOMMON FOREIGN KEY (MaNhomMon) REFERENCES dbo.NHOMMON(MaNhomMon);

ALTER TABLE dbo.CHITIETTHUCDONMAU
    ADD CONSTRAINT FK_CTTDM_THUCDONMAU FOREIGN KEY (MaThucDonMau) REFERENCES dbo.THUCDONMAU(MaThucDonMau);

ALTER TABLE dbo.CHITIETTHUCDONMAU
    ADD CONSTRAINT FK_CTTDM_MONAN FOREIGN KEY (MaMonAn) REFERENCES dbo.MONAN(MaMonAn);

ALTER TABLE dbo.DONHANG
    ADD CONSTRAINT FK_DONHANG_THUCDONMAU FOREIGN KEY (MaThucDonMau) REFERENCES dbo.THUCDONMAU(MaThucDonMau);

ALTER TABLE dbo.DONHANG
    ADD CONSTRAINT FK_DONHANG_NHANVIEN FOREIGN KEY (MaNhanVien) REFERENCES dbo.NHANVIEN(MaNhanVien);

ALTER TABLE dbo.CHITIETDONHANG
    ADD CONSTRAINT FK_CTDH_DONHANG FOREIGN KEY (MaDonHang) REFERENCES dbo.DONHANG(MaDonHang);

ALTER TABLE dbo.CHITIETDONHANG
    ADD CONSTRAINT FK_CTDH_MONAN FOREIGN KEY (MaMonAn) REFERENCES dbo.MONAN(MaMonAn);
GO

-- ============================================================================
-- 4. CHÈN DỮ LIỆU MẪU (CHƯA TẠO NHANVIEN VÌ MẬT KHẨU SẼ BĂM PBKDF2 TỪ C#)
-- ============================================================================
INSERT INTO dbo.NHOMMON (MaCodeNhom, TenNhomMon, ThuTu) VALUES
(N'KHAIVI',     N'Khai vị',      1),
(N'MONCHINH',   N'Món chính',    2),
(N'LAU_NUONG',  N'Lẩu & Nướng',  3),
(N'DOUONG',     N'Đồ uống',      4),
(N'TRANGMIENG', N'Tráng miệng',  5);

INSERT INTO dbo.MONAN (MaCodeMon, TenMonAn, MaNhomMon, DonViTinh, DonGia, TinhTrangMon) VALUES
(N'MC01', N'Phở Bò Đặc Biệt',         2, N'Tô',    65000, N'Con'),
(N'MC02', N'Cơm Tấm Sườn Bì Chả',     2, N'Đĩa',   55000, N'Con'),
(N'KV01', N'Gỏi Cuốn Tôm Thịt',       1, N'Phần',  35000, N'Con'),
(N'DU01', N'Trà Đào Cam Sả',          4, N'Ly',    30000, N'Con'),
(N'DU02', N'Cà Phê Sữa Đá',           4, N'Ly',    25000, N'Con'),
(N'KV02', N'Gỏi Ngó Sen Tôm Thịt',    1, N'Đĩa',  120000, N'Con'),
(N'KV03', N'Chả Giò Hải Sản',         1, N'Đĩa',   95000, N'Con'),
(N'MC03', N'Gà Ta Hấp Lá Chanh',      2, N'Con',  280000, N'Con'),
(N'LN01', N'Lẩu Thái Hải Sản',        3, N'Nồi',  350000, N'Con'),
(N'LN02', N'Bò Nướng Tảng Sốt Tiêu',  3, N'Phần', 240000, N'Het'),
(N'DU03', N'Nước Ép Dưa Hấu',         4, N'Ly',    28000, N'Con'),
(N'TM01', N'Trái Cây Thập Cẩm',       5, N'Đĩa',   85000, N'Con');

INSERT INTO dbo.THUCDONMAU (MaCodeMau, TenThucDonMau, MoTa, GhiChuMacDinh) VALUES
(N'SET_TIEC_01',   N'Set Tiệc Gia Đình (6 người)', N'Thực đơn đặt tiệc gồm khai vị, món chính, lẩu và tráng miệng', N'Lên khai vị trước 15 phút'),
(N'COMBO_TRUA',    N'Combo Văn Phòng Tiết Kiệm',   N'Suất ăn trưa nhanh gồm cơm tấm, gỏi cuốn và trà đào',          N'Giao trước 11h45'),
(N'THUC_DON_NHOM', N'Thực Đơn Nhóm 4 Người',       N'Combo ăn nhóm gồm phở, cơm tấm và cà phê sữa đá',              N'Để riêng nước dùng');

INSERT INTO dbo.CHITIETTHUCDONMAU (MaThucDonMau, MaMonAn, SoLuongMacDinh, GhiChuMacDinh) VALUES
(1, 6,  1, N'Ít cay'),
(1, 7,  1, N'Kèm tương ớt'),
(1, 8,  1, N'Chặt miếng vừa ăn'),
(1, 9,  1, N'Nước lẩu để riêng'),
(1, 12, 1, N'Ướp lạnh'),
(2, 2,  1, N'Thêm đồ chua'),
(2, 3,  1, N'Chấm tương đen'),
(2, 4,  1, N'Ít đường, ít đá'),
(3, 1,  2, N'Không hành'),
(3, 2,  2, N''),
(3, 5,  4, N'Ít sữa');

INSERT INTO dbo.CAIDATQUAN (MaCaiDat, TenQuan, DiaChi, DienThoai, Email, VATMacDinh) VALUES
(1, N'QUÁN ĂN ORDLIST BISTRO', N'123 Nguyễn Văn Cừ, Quận 5, TP.HCM', N'0909 123 456', N'lienhe@ordlist.vn', 8.0);
GO

-- Kiểm tra kết quả
SELECT N'NHOMMON' AS Bang, COUNT(*) AS SoDong FROM dbo.NHOMMON
UNION ALL SELECT N'MONAN', COUNT(*) FROM dbo.MONAN
UNION ALL SELECT N'THUCDONMAU', COUNT(*) FROM dbo.THUCDONMAU
UNION ALL SELECT N'CHITIETTHUCDONMAU', COUNT(*) FROM dbo.CHITIETTHUCDONMAU
UNION ALL SELECT N'CAIDATQUAN', COUNT(*) FROM dbo.CAIDATQUAN;
GO
