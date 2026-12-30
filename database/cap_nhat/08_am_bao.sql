-- Nâng cấp 08: Âm báo ở máy Thu ngân khi Phục vụ lưu đơn mới. Chạy lại nhiều lần được, KHÔNG xóa dữ liệu.
USE ORDLIST;
GO

IF COL_LENGTH(N'dbo.CauHinh', N'AmBaoDonMoi') IS NULL
    ALTER TABLE dbo.CauHinh ADD AmBaoDonMoi BIT NOT NULL CONSTRAINT DF_CauHinh_AmBaoDonMoi DEFAULT (1);
GO
