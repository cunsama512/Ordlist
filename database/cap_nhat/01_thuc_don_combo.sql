-- =========================================================================
-- NÂNG CẤP 01: Thực đơn và combo. Mở bằng SSMS rồi bấm Execute (F5).
-- KHÔNG xóa dữ liệu, chạy lại nhiều lần cũng không sao.
-- Chỉ cần chạy nếu cơ sở dữ liệu được tạo trước khi có mục Combo.
-- =========================================================================
USE ORDLIST;
GO

IF COL_LENGTH(N'dbo.Combo', N'GiaCombo') IS NULL
BEGIN
    ALTER TABLE dbo.Combo ADD GiaCombo DECIMAL(18,0) NULL
        CONSTRAINT CK_Combo_GiaCombo CHECK (GiaCombo >= 0);

    -- Đặt giá cho 4 combo mẫu, chỉ đúng một lần lúc vừa thêm cột.
    -- Combo khác để trống giá thì bán theo tổng giá lẻ cho tới khi Chủ quán đặt giá.
    EXEC (N'
        UPDATE c SET GiaCombo = g.Gia
        FROM dbo.Combo c
        JOIN (VALUES (''CB_TRUA1'', 89000), (''CB_CAPHE'', 62000), (''CB_NHOM4'', 319000), (''CB_TIEC6'', 415000))
            AS g(KyHieu, Gia) ON g.KyHieu = c.KyHieu;');
END
GO

-- Ảnh món nằm trong CSDL để mọi máy trong quán đều thấy.
IF COL_LENGTH(N'dbo.MonAn', N'AnhMon') IS NULL
    ALTER TABLE dbo.MonAn ADD AnhMon VARBINARY(MAX) NULL;

-- Số phiên bản tăng mỗi lần sửa, để phát hiện hai máy cùng sửa một mục.
IF COL_LENGTH(N'dbo.MonAn', N'PhienBan') IS NULL
    ALTER TABLE dbo.MonAn ADD PhienBan INT NOT NULL CONSTRAINT DF_MonAn_PhienBan DEFAULT (1);
IF COL_LENGTH(N'dbo.Combo', N'PhienBan') IS NULL
    ALTER TABLE dbo.Combo ADD PhienBan INT NOT NULL CONSTRAINT DF_Combo_PhienBan DEFAULT (1);
IF COL_LENGTH(N'dbo.DanhMuc', N'PhienBan') IS NULL
    ALTER TABLE dbo.DanhMuc ADD PhienBan INT NOT NULL CONSTRAINT DF_DanhMuc_PhienBan DEFAULT (1);
GO
