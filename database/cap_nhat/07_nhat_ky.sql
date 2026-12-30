-- Nâng cấp 07: Nhật ký thao tác. Mở bằng SSMS rồi bấm Execute (F5).
-- Chạy lại nhiều lần được, KHÔNG xóa dữ liệu.
USE ORDLIST;
GO

-- Ai đổi gì, lúc nào. Không có khóa ngoại và lưu luôn tên người làm, để dòng cũ vẫn đọc được
-- khi nhân viên đổi tên hoặc dữ liệu được phục hồi từ bản khác. Không bao giờ ghi mật khẩu vào đây.
IF OBJECT_ID(N'dbo.NhatKy', N'U') IS NULL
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
