-- =========================================================================
-- 06: TÁCH VAT KHỎI DOANH THU
-- Chạy SAU 05_bao_cao_ca.sql. Chạy lại nhiều lần được, KHÔNG đổi dữ liệu.
-- Doanh thu trước VAT = tiền đã thu - VAT, gồm cả phụ phí và phần làm tròn tiền mặt.
-- =========================================================================
USE ORDLIST;
GO
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO
CREATE OR ALTER VIEW dbo.vw_DonDaThu AS
SELECT d.MaDonHang, d.SoDon, d.LoaiDon, d.NgayDat,
       t.NgayThanhToan, CAST(t.NgayThanhToan AS DATE) AS Ngay,
       d.MaNguoiDung AS MaNguoiLap,
       ISNULL(t.MaNguoiThu, d.MaNguoiDung) AS MaNguoiThu,
       t.HinhThuc,
       d.TamTinh AS TienMon, d.TienGiam, d.TongPhuPhi AS PhuPhi, d.TienVAT,
       t.SoTienCanThu - d.TongTien AS LamTron,
       t.SoTienCanThu AS DoanhThu,
       t.SoTienCanThu - d.TienVAT AS DoanhThuTruocVAT
FROM dbo.DonHang AS d
JOIN dbo.ThanhToan AS t ON t.MaDonHang = d.MaDonHang
WHERE d.TrangThai = 2;
GO

CREATE OR ALTER PROCEDURE dbo.BaoCaoDoanhThuNgay @TuNgay DATE, @DenNgay DATE AS
BEGIN
    SET NOCOUNT ON;
    WITH Ngay AS (
        SELECT @TuNgay AS Ngay WHERE @TuNgay <= @DenNgay
        UNION ALL
        SELECT DATEADD(DAY, 1, Ngay) FROM Ngay WHERE Ngay < @DenNgay
    )
    SELECT n.Ngay, COUNT(v.MaDonHang) AS SoDon,
           ISNULL(SUM(v.TienMon), 0) AS TienMon, ISNULL(SUM(v.TienGiam), 0) AS TienGiam,
           ISNULL(SUM(v.PhuPhi), 0) AS PhuPhi, ISNULL(SUM(v.TienVAT), 0) AS TienVAT,
           ISNULL(SUM(v.LamTron), 0) AS LamTron, ISNULL(SUM(v.DoanhThu), 0) AS DoanhThu,
           ISNULL(SUM(v.DoanhThuTruocVAT), 0) AS DoanhThuTruocVAT
    FROM Ngay AS n
    LEFT JOIN dbo.vw_DonDaThu AS v
        ON v.NgayThanhToan >= n.Ngay AND v.NgayThanhToan < DATEADD(DAY, 1, n.Ngay)
    GROUP BY n.Ngay
    ORDER BY n.Ngay
    OPTION (MAXRECURSION 0);
END
GO

CREATE OR ALTER PROCEDURE dbo.TongQuanHomNay AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @HomNay DATE = GETDATE();
    SELECT n.Ngay, ban.SoDon, ban.DoanhThu, huy.SoDonHuy, huy.TienHoan, ban.TienVAT
    FROM (VALUES (@HomNay), (DATEADD(DAY, -1, @HomNay))) AS n(Ngay)
    CROSS APPLY (
        SELECT COUNT(*) AS SoDon, ISNULL(SUM(DoanhThu), 0) AS DoanhThu, ISNULL(SUM(TienVAT), 0) AS TienVAT FROM dbo.vw_DonDaThu
        WHERE NgayThanhToan >= n.Ngay AND NgayThanhToan < DATEADD(DAY, 1, n.Ngay)) AS ban
    CROSS APPLY (
        SELECT COUNT(*) AS SoDonHuy, ISNULL(SUM(TienHoan), 0) AS TienHoan FROM dbo.vw_DonHuy
        WHERE NgayHuy >= n.Ngay AND NgayHuy < DATEADD(DAY, 1, n.Ngay)) AS huy
    ORDER BY n.Ngay DESC;
END
GO
