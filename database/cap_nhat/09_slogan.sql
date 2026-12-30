-- Nâng cấp 09: Slogan của quán, hiện ở màn hình đăng nhập. Chạy lại nhiều lần được, KHÔNG xóa dữ liệu.
USE ORDLIST;
GO

IF COL_LENGTH(N'dbo.CauHinh', N'Slogan') IS NULL
    ALTER TABLE dbo.CauHinh ADD Slogan NVARCHAR(100) NULL;
GO
