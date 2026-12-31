-- Nâng cấp 14: Mã kích hoạt của bản nhà hàng, mỗi máy giữ dữ liệu một dòng. Chạy lại nhiều lần được, KHÔNG xóa dữ liệu.
USE ORDLIST;
GO

IF OBJECT_ID(N'dbo.KichHoat', N'U') IS NULL
    CREATE TABLE dbo.KichHoat (
        MaMay VARCHAR(20) NOT NULL CONSTRAINT PK_KichHoat PRIMARY KEY,
        MaKichHoat VARCHAR(200) NOT NULL,
        NgayKichHoat DATETIME NOT NULL CONSTRAINT DF_KichHoat_Ngay DEFAULT (GETDATE())
    );
GO
