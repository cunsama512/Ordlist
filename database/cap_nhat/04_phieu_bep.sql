-- Nâng cấp 04: Phiếu bếp. Mở bằng SSMS rồi bấm Execute (F5).
-- Chạy lại nhiều lần được, KHÔNG xóa dữ liệu. Cần chạy sau file 02.
USE ORDLIST;
GO

-- Hàng chờ in: máy nào cũng gửi được, máy ở quầy nhận từng phiếu rồi in.
IF OBJECT_ID(N'dbo.PhieuBep', N'U') IS NULL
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
IF OBJECT_ID(N'dbo.ChiTietPhieuBep', N'U') IS NULL
CREATE TABLE dbo.ChiTietPhieuBep (
    MaChiTietPhieuBep INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ChiTietPhieuBep PRIMARY KEY,
    MaPhieuBep INT NOT NULL CONSTRAINT FK_ChiTietPhieuBep_PhieuBep REFERENCES dbo.PhieuBep(MaPhieuBep),
    MaMonAn INT NOT NULL CONSTRAINT FK_ChiTietPhieuBep_MonAn REFERENCES dbo.MonAn(MaMonAn),
    TenMonAn NVARCHAR(150) NOT NULL,
    SoLuong INT NOT NULL CONSTRAINT CK_ChiTietPhieuBep_SL CHECK (SoLuong <> 0),
    GhiChu NVARCHAR(510) NULL
);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_PhieuBep_TrangThai')
    CREATE INDEX IX_PhieuBep_TrangThai ON dbo.PhieuBep(TrangThai, NgayGui);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ChiTietPhieuBep_MaPhieuBep')
    CREATE INDEX IX_ChiTietPhieuBep_MaPhieuBep ON dbo.ChiTietPhieuBep(MaPhieuBep);
GO
