-- Nâng cấp 03b: mã giảm giá có ngày hết hạn và mức đơn tối thiểu. Chạy lại nhiều lần được, không xóa dữ liệu.
-- NgayHetHan NULL là không hết hạn; mã vẫn dùng được trong cả ngày hết hạn. DonToiThieu so với tiền món (TamTinh).
USE ORDLIST;
GO

IF COL_LENGTH(N'dbo.GiamGia', N'NgayHetHan') IS NULL
    ALTER TABLE dbo.GiamGia ADD NgayHetHan DATE NULL;
IF COL_LENGTH(N'dbo.GiamGia', N'DonToiThieu') IS NULL
    ALTER TABLE dbo.GiamGia ADD DonToiThieu DECIMAL(18,0) NOT NULL
        CONSTRAINT DF_GiamGia_DonToiThieu DEFAULT (0)
        CONSTRAINT CK_GiamGia_DonToiThieu CHECK (DonToiThieu >= 0);
GO
