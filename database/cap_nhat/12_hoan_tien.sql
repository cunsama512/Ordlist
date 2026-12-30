-- =========================================================================
-- 12: CÁCH TRẢ LẠI TIỀN KHI HỦY ĐƠN ĐÃ THANH TOÁN
-- Chạy SAU 05_bao_cao_ca.sql. Chạy lại nhiều lần được, KHÔNG xóa dữ liệu.
-- Chỉ tiền trả lại bằng tiền mặt mới trừ vào két, và trừ vào ca đang mở lúc hủy.
-- =========================================================================
USE ORDLIST;
GO
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO
IF COL_LENGTH(N'dbo.DonHang', N'HinhThucHoan') IS NULL
    ALTER TABLE dbo.DonHang ADD
        HinhThucHoan NVARCHAR(30) NULL CONSTRAINT CK_DonHang_HinhThucHoan CHECK (HinhThucHoan IN (N'TienMat', N'ChuyenKhoan')),
        TienHoan DECIMAL(18,0) NULL CONSTRAINT CK_DonHang_TienHoan CHECK (TienHoan >= 0),
        MaCaHoan INT NULL CONSTRAINT FK_DonHang_CaHoan REFERENCES dbo.CaLam(MaCa);
GO

CREATE OR ALTER VIEW dbo.vw_DonHuy AS
SELECT d.MaDonHang, d.SoDon, d.LoaiDon, d.NgayDat,
       COALESCE(d.NgayHuy, t.NgayThanhToan, d.NgayDat) AS NgayHuy,
       d.MaNguoiDung AS MaNguoiLap, lap.HoTen AS NguoiLap,
       d.MaNguoiHuy, huy.HoTen AS NguoiHuy,
       ISNULL(d.LyDoHuy, N'') AS LyDoHuy,
       d.TongTien AS GiaTriDon,
       t.HinhThuc, t.NgayThanhToan,
       CASE WHEN t.MaDonHang IS NULL THEN NULL ELSE ISNULL(t.MaNguoiThu, d.MaNguoiDung) END AS MaNguoiThu,
       CASE WHEN t.MaDonHang IS NULL THEN 0 ELSE ISNULL(d.TienHoan, t.SoTienCanThu) END AS TienHoan,
       d.HinhThucHoan, d.MaCaHoan
FROM dbo.DonHang AS d
JOIN dbo.NguoiDung AS lap ON lap.MaNguoiDung = d.MaNguoiDung
LEFT JOIN dbo.NguoiDung AS huy ON huy.MaNguoiDung = d.MaNguoiHuy
LEFT JOIN dbo.ThanhToan AS t ON t.MaDonHang = d.MaDonHang
WHERE d.TrangThai = 0;
GO

CREATE OR ALTER VIEW dbo.vw_CaLam AS
SELECT c.MaCa, c.MaThuNgan, nd.HoTen AS TenThuNgan, c.MoLuc, c.DongLuc, c.TienDauCa,
       ban.SoDon, ban.DoanhThu, ban.ChuyenKhoan, ban.The,
       thu.TienMatThu, hoan.TienMatHoan,
       ISNULL(c.TienDuKien, c.TienDauCa + thu.TienMatThu - hoan.TienMatHoan) AS TienDuKien,
       c.TienDem, c.TienDem - c.TienDuKien AS ChenhLech, ISNULL(c.LyDoLech, N'') AS LyDoLech
FROM dbo.CaLam AS c
JOIN dbo.NguoiDung AS nd ON nd.MaNguoiDung = c.MaThuNgan
CROSS APPLY (
    SELECT COUNT(*) AS SoDon, ISNULL(SUM(v.DoanhThu), 0) AS DoanhThu,
           ISNULL(SUM(CASE WHEN v.HinhThuc = N'ChuyenKhoan' THEN v.DoanhThu END), 0) AS ChuyenKhoan,
           ISNULL(SUM(CASE WHEN v.HinhThuc = N'The' THEN v.DoanhThu END), 0) AS The
    FROM dbo.vw_DonDaThu AS v
    WHERE v.MaNguoiThu = c.MaThuNgan AND v.NgayThanhToan >= c.MoLuc
      AND (c.DongLuc IS NULL OR v.NgayThanhToan < c.DongLuc)) AS ban
CROSS APPLY (
    SELECT ISNULL(SUM(t.SoTienCanThu), 0) AS TienMatThu
    FROM dbo.ThanhToan AS t
    JOIN dbo.DonHang AS d ON d.MaDonHang = t.MaDonHang
    WHERE t.HinhThuc = N'TienMat' AND ISNULL(t.MaNguoiThu, d.MaNguoiDung) = c.MaThuNgan
      AND t.NgayThanhToan >= c.MoLuc AND (c.DongLuc IS NULL OR t.NgayThanhToan < c.DongLuc)) AS thu
CROSS APPLY (
    SELECT ISNULL(SUM(h.TienHoan), 0) AS TienMatHoan
    FROM dbo.vw_DonHuy AS h
    WHERE (h.HinhThucHoan = N'TienMat' AND h.MaCaHoan = c.MaCa)
       OR (h.HinhThucHoan IS NULL AND h.HinhThuc = N'TienMat'
           AND h.NgayHuy >= c.MoLuc AND (c.DongLuc IS NULL OR h.NgayHuy < c.DongLuc)
           AND (h.MaNguoiHuy = c.MaThuNgan
                OR (h.MaNguoiThu = c.MaThuNgan AND NOT EXISTS (
                     SELECT 1 FROM dbo.CaLam AS k
                     WHERE k.MaThuNgan = h.MaNguoiHuy AND h.NgayHuy >= k.MoLuc
                       AND (k.DongLuc IS NULL OR h.NgayHuy < k.DongLuc)))))) AS hoan;
GO

CREATE OR ALTER PROCEDURE dbo.BaoCaoDonHuy @TuNgay DATE, @DenNgay DATE AS
BEGIN
    SET NOCOUNT ON;
    SELECT SoDon, LoaiDon, NgayDat, NgayHuy, NguoiLap, ISNULL(NguoiHuy, N'') AS NguoiHuy, LyDoHuy,
           GiaTriDon, ISNULL(HinhThuc, N'') AS HinhThuc, TienHoan,
           COALESCE(HinhThucHoan, HinhThuc, N'') AS HinhThucHoan
    FROM dbo.vw_DonHuy
    WHERE NgayHuy >= @TuNgay AND NgayHuy < DATEADD(DAY, 1, @DenNgay)
    ORDER BY NgayHuy, MaDonHang;
END
GO
