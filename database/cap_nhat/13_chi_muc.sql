-- =========================================================================
-- 13: CHỈ MỤC CHO ĐƠN HÀNG, PHIẾU BẾP VÀ BÁO CÁO DOANH THU NGÀY
-- Chạy SAU 12_hoan_tien.sql. Chạy lại nhiều lần được, KHÔNG xóa dữ liệu.
-- Thiếu các chỉ mục này thì mỗi lần lưu đơn phải quét và khóa cả bảng: quán có nhiều đơn sẽ chậm dần,
-- và nhiều máy lưu cùng lúc thì chặn nhau, có máy bị báo "Có người khác vừa sửa cùng lúc".
-- =========================================================================
USE ORDLIST;
GO
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO
IF INDEXPROPERTY(OBJECT_ID(N'dbo.DonHang'), 'IX_DonHang_NgayDat', 'IndexID') IS NULL
    CREATE INDEX IX_DonHang_NgayDat ON dbo.DonHang (NgayDat) INCLUDE (TrangThai);
IF INDEXPROPERTY(OBJECT_ID(N'dbo.DonHang'), 'IX_DonHang_TrangThai', 'IndexID') IS NULL
    CREATE INDEX IX_DonHang_TrangThai ON dbo.DonHang (TrangThai, NgayDat) INCLUDE (NgayHuy);
IF INDEXPROPERTY(OBJECT_ID(N'dbo.DonHang'), 'IX_DonHang_KhoaLuu', 'IndexID') IS NULL
    CREATE INDEX IX_DonHang_KhoaLuu ON dbo.DonHang (KhoaLuu);
IF INDEXPROPERTY(OBJECT_ID(N'dbo.DonHang'), 'IX_DonHang_MaKhachHang', 'IndexID') IS NULL
    CREATE INDEX IX_DonHang_MaKhachHang ON dbo.DonHang (MaKhachHang, SoDienThoai);
IF INDEXPROPERTY(OBJECT_ID(N'dbo.KhachHang'), 'IX_KhachHang_DienThoai', 'IndexID') IS NULL
    CREATE INDEX IX_KhachHang_DienThoai ON dbo.KhachHang (DienThoai);
IF INDEXPROPERTY(OBJECT_ID(N'dbo.DonHangCombo'), 'IX_DonHangCombo_MaDonHang', 'IndexID') IS NULL
    CREATE INDEX IX_DonHangCombo_MaDonHang ON dbo.DonHangCombo (MaDonHang);
-- Xóa một dòng combo của đơn nháp thì SQL Server phải tìm xem còn món nào thuộc combo đó.
IF INDEXPROPERTY(OBJECT_ID(N'dbo.ChiTietDonHang'), 'IX_ChiTietDonHang_MaDonHangCombo', 'IndexID') IS NULL
    CREATE INDEX IX_ChiTietDonHang_MaDonHangCombo ON dbo.ChiTietDonHang (MaDonHangCombo);
IF INDEXPROPERTY(OBJECT_ID(N'dbo.ChiTietPhuPhi'), 'IX_ChiTietPhuPhi_MaDonHang', 'IndexID') IS NULL
    CREATE INDEX IX_ChiTietPhuPhi_MaDonHang ON dbo.ChiTietPhuPhi (MaDonHang);
IF INDEXPROPERTY(OBJECT_ID(N'dbo.PhieuBep'), 'IX_PhieuBep_NgayGui', 'IndexID') IS NULL
    CREATE INDEX IX_PhieuBep_NgayGui ON dbo.PhieuBep (NgayGui);
GO

-- Ngày không bán vẫn có một dòng bằng 0. Cộng đơn theo ngày trước rồi mới ghép với lịch,
-- nếu không SQL Server phải dò lại bảng đơn cho từng ngày.
CREATE OR ALTER PROCEDURE dbo.BaoCaoDoanhThuNgay @TuNgay DATE, @DenNgay DATE AS
BEGIN
    SET NOCOUNT ON;
    WITH Ngay AS (
        SELECT @TuNgay AS Ngay WHERE @TuNgay <= @DenNgay
        UNION ALL
        SELECT DATEADD(DAY, 1, Ngay) FROM Ngay WHERE Ngay < @DenNgay
    ), Ban AS (
        SELECT Ngay, COUNT(*) AS SoDon, SUM(TienMon) AS TienMon, SUM(TienGiam) AS TienGiam, SUM(PhuPhi) AS PhuPhi,
               SUM(TienVAT) AS TienVAT, SUM(LamTron) AS LamTron, SUM(DoanhThu) AS DoanhThu, SUM(DoanhThuTruocVAT) AS DoanhThuTruocVAT
        FROM dbo.vw_DonDaThu
        WHERE NgayThanhToan >= @TuNgay AND NgayThanhToan < DATEADD(DAY, 1, @DenNgay)
        GROUP BY Ngay
    )
    SELECT n.Ngay, ISNULL(b.SoDon, 0) AS SoDon,
           ISNULL(b.TienMon, 0) AS TienMon, ISNULL(b.TienGiam, 0) AS TienGiam,
           ISNULL(b.PhuPhi, 0) AS PhuPhi, ISNULL(b.TienVAT, 0) AS TienVAT,
           ISNULL(b.LamTron, 0) AS LamTron, ISNULL(b.DoanhThu, 0) AS DoanhThu,
           ISNULL(b.DoanhThuTruocVAT, 0) AS DoanhThuTruocVAT
    FROM Ngay AS n
    LEFT JOIN Ban AS b ON b.Ngay = n.Ngay
    ORDER BY n.Ngay
    OPTION (MAXRECURSION 0);
END
GO
