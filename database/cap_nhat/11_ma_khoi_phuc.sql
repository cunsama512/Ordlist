-- Nâng cấp 11: Mã khôi phục để Chủ quán tự đặt lại mật khẩu khi quên. Chạy lại nhiều lần được, KHÔNG xóa dữ liệu.
-- Chỉ lưu dạng băm, không ai đọc lại được mã. NULL là chưa tạo mã.
USE ORDLIST;
GO

IF COL_LENGTH(N'dbo.NguoiDung', N'MaKhoiPhucHash') IS NULL
    ALTER TABLE dbo.NguoiDung ADD MaKhoiPhucHash VARCHAR(128) NULL;
IF COL_LENGTH(N'dbo.NguoiDung', N'MaKhoiPhucSalt') IS NULL
    ALTER TABLE dbo.NguoiDung ADD MaKhoiPhucSalt VARCHAR(64) NULL;
IF COL_LENGTH(N'dbo.NguoiDung', N'MaKhoiPhucSoLanSai') IS NULL
    ALTER TABLE dbo.NguoiDung ADD MaKhoiPhucSoLanSai INT NOT NULL CONSTRAINT DF_NguoiDung_MaKhoiPhucSoLanSai DEFAULT (0);
IF COL_LENGTH(N'dbo.NguoiDung', N'MaKhoiPhucKhoaDen') IS NULL
    ALTER TABLE dbo.NguoiDung ADD MaKhoiPhucKhoaDen DATETIME NULL;
GO
