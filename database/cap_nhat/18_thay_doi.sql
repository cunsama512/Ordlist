-- Nâng cấp 18: số phiên bản của thực đơn, khuyến mãi và cài đặt. Chạy lại nhiều lần được, KHÔNG xóa dữ liệu.
-- Mỗi lần có người đổi thì thêm một dòng với số lớn hơn. Các máy chỉ hỏi số lớn nhất, khác số đã biết mới tải lại.
USE ORDLIST;
GO

IF OBJECT_ID(N'dbo.ThayDoi', N'U') IS NULL
CREATE TABLE dbo.ThayDoi (
    So INT NOT NULL CONSTRAINT PK_ThayDoi PRIMARY KEY,
    Luc DATETIME NOT NULL CONSTRAINT DF_ThayDoi_Luc DEFAULT (GETDATE()),
    MaNguoi INT NULL,                           -- người đổi
    NoiDung NVARCHAR(300) NULL                  -- câu hiện ở popup; NULL thì chỉ tải lại, không báo
);
GO
