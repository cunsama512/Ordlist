-- =========================================================================
-- 16: TRẠNG THÁI GIAO HÀNG
-- Chạy SAU 02_len_don.sql. Chạy lại nhiều lần được, KHÔNG xóa dữ liệu.
-- Tách khỏi cột TrangThai: đơn có thể đi giao khi chưa thu tiền, khách trả lúc nhận.
-- Lúc khách nhận hàng dùng cột NgayGiao có sẵn.
-- =========================================================================
USE ORDLIST;
GO
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO
IF COL_LENGTH(N'dbo.DonHang', N'TrangThaiGiao') IS NULL
BEGIN
    ALTER TABLE dbo.DonHang ADD
        TrangThaiGiao INT NOT NULL CONSTRAINT DF_DonHang_TrangThaiGiao DEFAULT (0), -- 0 = chờ giao, 1 = đang giao, 2 = đã giao
        NgayDiGiao DATETIME NULL;

    -- Đúng một lần lúc vừa thêm cột: đơn giao hàng đã thu tiền từ trước được coi là đã giao,
    -- nếu không mọi đơn cũ sẽ hiện "chờ giao".
    EXEC (N'UPDATE dbo.DonHang SET TrangThaiGiao = 2 WHERE LoaiDon = N''GiaoHang'' AND TrangThai = 2;');
END
GO
IF OBJECT_ID(N'dbo.CK_DonHang_TrangThaiGiao', N'C') IS NULL
    ALTER TABLE dbo.DonHang ADD CONSTRAINT CK_DonHang_TrangThaiGiao CHECK (
        TrangThaiGiao IN (0, 1, 2)
        AND (TrangThaiGiao = 0 OR LoaiDon = N'GiaoHang')
        AND (TrangThaiGiao <> 2 OR TrangThai <> 1)); -- đã giao thì phải thu tiền rồi
GO
