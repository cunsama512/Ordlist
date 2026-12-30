-- Nâng cấp 03 (Cài đặt, Khuyến mãi, Khách hàng). Chạy lại nhiều lần được, không xóa dữ liệu.
-- Logo, ảnh QR và mẫu hóa đơn lưu trong CSDL để máy nào trong quán cũng dùng được.
-- PhienBan tự đổi mỗi lần dòng được sửa, để app biết người khác vừa sửa và không ghi đè.
USE ORDLIST;
GO

IF COL_LENGTH(N'dbo.CauHinh', N'LogoAnh') IS NULL
    ALTER TABLE dbo.CauHinh ADD LogoAnh VARBINARY(MAX) NULL;
IF COL_LENGTH(N'dbo.CauHinh', N'AnhQR') IS NULL
    ALTER TABLE dbo.CauHinh ADD AnhQR VARBINARY(MAX) NULL;
IF COL_LENGTH(N'dbo.CauHinh', N'MauHoaDon') IS NULL
    ALTER TABLE dbo.CauHinh ADD MauHoaDon VARBINARY(MAX) NULL;
IF COL_LENGTH(N'dbo.CauHinh', N'GhiChuCuoi') IS NULL
    ALTER TABLE dbo.CauHinh ADD GhiChuCuoi NVARCHAR(500) NULL;
IF COL_LENGTH(N'dbo.CauHinh', N'PhienBan') IS NULL
    ALTER TABLE dbo.CauHinh ADD PhienBan ROWVERSION;
IF COL_LENGTH(N'dbo.KhachHang', N'PhienBan') IS NULL
    ALTER TABLE dbo.KhachHang ADD PhienBan ROWVERSION;
IF COL_LENGTH(N'dbo.GiamGia', N'PhienBan') IS NULL
    ALTER TABLE dbo.GiamGia ADD PhienBan ROWVERSION;
IF COL_LENGTH(N'dbo.PhuPhi', N'PhienBan') IS NULL
    ALTER TABLE dbo.PhuPhi ADD PhienBan ROWVERSION;
GO
