-- =========================================================================
-- 05: TRANG CHỦ, BÁO CÁO VÀ CA LÀM
-- Chạy SAU 02_len_don.sql. Chạy lại nhiều lần được, KHÔNG xóa dữ liệu.
-- Mọi con số báo cáo nằm trong view và thủ tục ở đây, để chương trình khác
-- (ví dụ Crystal Reports) gọi lại mà không phải viết lại công thức.
--
-- Quy tắc tính:
--   * Doanh thu = ThanhToan.SoTienCanThu (đã giảm giá, có phụ phí, VAT và làm tròn),
--     tính vào ngày THANH TOÁN, chỉ gồm đơn DonHang.TrangThai = 2.
--   * Đơn bị hủy (TrangThai = 0) bị trừ khỏi doanh thu, chỉ hiện ở báo cáo đơn hủy.
--   * Tiền món = tổng ChiTietDonHang.ThanhTien, CHƯA trừ giảm giá, chưa VAT.
--     Không nhân SoLuong với DonGia, vì tiền combo đã chia vào ThanhTien.
-- =========================================================================
USE ORDLIST;
GO
-- Bắt buộc ON để dùng được chỉ mục có điều kiện của bảng CaLam.
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO
IF COL_LENGTH('dbo.DonHang', 'NgayHuy') IS NULL OR COL_LENGTH('dbo.DonHang', 'MaNguoiHuy') IS NULL
   OR COL_LENGTH('dbo.DonHang', 'LyDoHuy') IS NULL OR COL_LENGTH('dbo.ThanhToan', 'MaNguoiThu') IS NULL
   OR COL_LENGTH('dbo.ChiTietDonHang', 'MaDonHangCombo') IS NULL
BEGIN
    RAISERROR (N'Hãy chạy 02_len_don.sql trước, rồi chạy lại file này.', 16, 1);
    SET NOEXEC ON; -- Bỏ qua phần còn lại của file.
END
GO

-- -------------------------------------------------------------------------
-- 1. BẢNG CA LÀM: mỗi ca thuộc về một Thu ngân
-- -------------------------------------------------------------------------
IF OBJECT_ID(N'dbo.CaLam', N'U') IS NULL
CREATE TABLE dbo.CaLam (
    MaCa INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CaLam PRIMARY KEY,
    MaThuNgan INT NOT NULL CONSTRAINT FK_CaLam_NguoiDung REFERENCES dbo.NguoiDung(MaNguoiDung),
    MoLuc DATETIME NOT NULL CONSTRAINT DF_CaLam_MoLuc DEFAULT (GETDATE()),
    TienDauCa DECIMAL(18,0) NOT NULL,           -- tiền có sẵn trong két lúc mở ca
    DongLuc DATETIME NULL,                      -- NULL = ca đang mở
    TienDuKien DECIMAL(18,0) NULL,              -- tiền mặt phải có, chốt cứng lúc đóng ca
    TienDem DECIMAL(18,0) NULL,                 -- tiền mặt Thu ngân đếm được
    LyDoLech NVARCHAR(300) NULL,
    CONSTRAINT CK_CaLam_TienDauCa CHECK (TienDauCa >= 0),
    CONSTRAINT CK_CaLam_TienDem CHECK (TienDem >= 0),
    CONSTRAINT CK_CaLam_DongCa CHECK (
        (DongLuc IS NULL AND TienDuKien IS NULL AND TienDem IS NULL)
        OR (DongLuc >= MoLuc AND TienDuKien IS NOT NULL AND TienDem IS NOT NULL)),
    -- Lệch tiền thì bắt buộc có lý do.
    CONSTRAINT CK_CaLam_LyDoLech CHECK (DongLuc IS NULL OR TienDem = TienDuKien OR LEN(ISNULL(LyDoLech, N'')) > 0)
);
GO
-- Một Thu ngân chỉ có một ca đang mở, kể cả khi đăng nhập trên hai máy.
IF INDEXPROPERTY(OBJECT_ID(N'dbo.CaLam'), 'UQ_CaLam_DangMo', 'IndexID') IS NULL
    CREATE UNIQUE INDEX UQ_CaLam_DangMo ON dbo.CaLam (MaThuNgan) WHERE DongLuc IS NULL;
IF INDEXPROPERTY(OBJECT_ID(N'dbo.CaLam'), 'IX_CaLam_MoLuc', 'IndexID') IS NULL
    CREATE INDEX IX_CaLam_MoLuc ON dbo.CaLam (MoLuc);
IF INDEXPROPERTY(OBJECT_ID(N'dbo.ThanhToan'), 'IX_ThanhToan_NgayThanhToan', 'IndexID') IS NULL
    CREATE INDEX IX_ThanhToan_NgayThanhToan ON dbo.ThanhToan (NgayThanhToan);
IF INDEXPROPERTY(OBJECT_ID(N'dbo.ChiTietDonHang'), 'IX_ChiTietDonHang_MaDonHang', 'IndexID') IS NULL
    CREATE INDEX IX_ChiTietDonHang_MaDonHang ON dbo.ChiTietDonHang (MaDonHang);
GO

-- -------------------------------------------------------------------------
-- 2. VIEW DÙNG CHUNG
-- -------------------------------------------------------------------------

-- Mỗi dòng là một đơn đã thu tiền và không bị hủy.
CREATE OR ALTER VIEW dbo.vw_DonDaThu AS
SELECT d.MaDonHang, d.SoDon, d.LoaiDon, d.NgayDat,
       t.NgayThanhToan, CAST(t.NgayThanhToan AS DATE) AS Ngay,
       d.MaNguoiDung AS MaNguoiLap,
       ISNULL(t.MaNguoiThu, d.MaNguoiDung) AS MaNguoiThu,
       t.HinhThuc,
       d.TamTinh AS TienMon, d.TienGiam, d.TongPhuPhi AS PhuPhi, d.TienVAT,
       t.SoTienCanThu - d.TongTien AS LamTron,
       t.SoTienCanThu AS DoanhThu
FROM dbo.DonHang AS d
JOIN dbo.ThanhToan AS t ON t.MaDonHang = d.MaDonHang
WHERE d.TrangThai = 2;
GO

-- Mỗi dòng là một dòng món trong đơn đã thu tiền. Tên và nhóm lấy theo thực đơn hiện tại.
CREATE OR ALTER VIEW dbo.vw_MonDaBan AS
SELECT v.MaDonHang, v.Ngay, v.NgayThanhToan, m.MaMonAn, m.KyHieu, m.TenMonAn, m.DonViTinh,
       dm.MaDanhMuc, dm.TenDanhMuc, dm.ThuTu,
       ct.SoLuong, CASE WHEN ct.MaDonHangCombo IS NULL THEN 0 ELSE ct.SoLuong END AS SoLuongTrongCombo,
       ct.ThanhTien AS TienMon
FROM dbo.vw_DonDaThu AS v
JOIN dbo.ChiTietDonHang AS ct ON ct.MaDonHang = v.MaDonHang
JOIN dbo.MonAn AS m ON m.MaMonAn = ct.MaMonAn
JOIN dbo.DanhMuc AS dm ON dm.MaDanhMuc = m.MaDanhMuc;
GO

-- Mỗi dòng là một đơn bị hủy. TienHoan > 0 nghĩa là khách đã trả tiền trước khi hủy.
CREATE OR ALTER VIEW dbo.vw_DonHuy AS
SELECT d.MaDonHang, d.SoDon, d.LoaiDon, d.NgayDat,
       COALESCE(d.NgayHuy, t.NgayThanhToan, d.NgayDat) AS NgayHuy,
       d.MaNguoiDung AS MaNguoiLap, lap.HoTen AS NguoiLap,
       d.MaNguoiHuy, huy.HoTen AS NguoiHuy,
       ISNULL(d.LyDoHuy, N'') AS LyDoHuy,
       d.TongTien AS GiaTriDon,
       t.HinhThuc, t.NgayThanhToan,
       CASE WHEN t.MaDonHang IS NULL THEN NULL ELSE ISNULL(t.MaNguoiThu, d.MaNguoiDung) END AS MaNguoiThu,
       ISNULL(t.SoTienCanThu, 0) AS TienHoan
FROM dbo.DonHang AS d
JOIN dbo.NguoiDung AS lap ON lap.MaNguoiDung = d.MaNguoiDung
LEFT JOIN dbo.NguoiDung AS huy ON huy.MaNguoiDung = d.MaNguoiHuy
LEFT JOIN dbo.ThanhToan AS t ON t.MaDonHang = d.MaDonHang
WHERE d.TrangThai = 0;
GO

-- Mỗi dòng là một ca. Tiền mặt phải có = tiền đầu ca + tiền mặt đã thu - tiền mặt trả lại vì hủy đơn.
-- Tiền mặt đã thu gồm cả đơn sau đó bị hủy, vì tiền đã vào két; lúc hủy mới trừ ra ở cột trả lại.
-- Tiền trả lại trừ vào ca đang mở của người hủy; người hủy không có ca (Chủ quán) thì trừ vào ca
-- đang mở của người đã thu đơn đó. Nhờ vậy hủy đơn cũ không làm đổi số của ca đã chốt.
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
    WHERE h.HinhThuc = N'TienMat' AND h.NgayHuy >= c.MoLuc AND (c.DongLuc IS NULL OR h.NgayHuy < c.DongLuc)
      AND (h.MaNguoiHuy = c.MaThuNgan
           OR (h.MaNguoiThu = c.MaThuNgan AND NOT EXISTS (
                SELECT 1 FROM dbo.CaLam AS k
                WHERE k.MaThuNgan = h.MaNguoiHuy AND h.NgayHuy >= k.MoLuc
                  AND (k.DongLuc IS NULL OR h.NgayHuy < k.DongLuc))))) AS hoan;
GO

-- -------------------------------------------------------------------------
-- 3. BỐN BÁO CÁO, @TuNgay và @DenNgay đều được tính vào
-- -------------------------------------------------------------------------

-- Ngày không bán vẫn có một dòng bằng 0.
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
           ISNULL(SUM(v.LamTron), 0) AS LamTron, ISNULL(SUM(v.DoanhThu), 0) AS DoanhThu
    FROM Ngay AS n
    LEFT JOIN dbo.vw_DonDaThu AS v
        ON v.NgayThanhToan >= n.Ngay AND v.NgayThanhToan < DATEADD(DAY, 1, n.Ngay)
    GROUP BY n.Ngay
    ORDER BY n.Ngay
    OPTION (MAXRECURSION 0);
END
GO

-- @SoDong = NULL thì lấy hết.
CREATE OR ALTER PROCEDURE dbo.BaoCaoMonBanChay @TuNgay DATE, @DenNgay DATE, @SoDong INT = NULL AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (ISNULL(@SoDong, 2147483647))
           KyHieu, TenMonAn, TenDanhMuc, DonViTinh,
           SUM(SoLuong) AS SoLuong, SUM(SoLuongTrongCombo) AS SoLuongTrongCombo, SUM(TienMon) AS TienMon
    FROM dbo.vw_MonDaBan
    WHERE NgayThanhToan >= @TuNgay AND NgayThanhToan < DATEADD(DAY, 1, @DenNgay)
    GROUP BY MaMonAn, KyHieu, TenMonAn, TenDanhMuc, DonViTinh
    ORDER BY SUM(SoLuong) DESC, SUM(TienMon) DESC, KyHieu;
END
GO

-- Một đơn có người lập (có thể là Phục vụ) và người thu tiền, nên có hai nhóm cột.
-- Tổng cột "lập" bằng tổng cột "thu" và bằng tổng doanh thu.
CREATE OR ALTER PROCEDURE dbo.BaoCaoDoanhThuNhanVien @TuNgay DATE, @DenNgay DATE AS
BEGIN
    SET NOCOUNT ON;
    SELECT nd.HoTen, nd.VaiTro,
           lap.SoDonLap, lap.DoanhThuLap, thu.SoDonThu, thu.DoanhThuThu,
           thu.TienMat, thu.ChuyenKhoan, thu.The, huy.SoDonHuy
    FROM dbo.NguoiDung AS nd
    CROSS APPLY (
        SELECT COUNT(*) AS SoDonLap, ISNULL(SUM(DoanhThu), 0) AS DoanhThuLap
        FROM dbo.vw_DonDaThu
        WHERE MaNguoiLap = nd.MaNguoiDung
          AND NgayThanhToan >= @TuNgay AND NgayThanhToan < DATEADD(DAY, 1, @DenNgay)) AS lap
    CROSS APPLY (
        SELECT COUNT(*) AS SoDonThu, ISNULL(SUM(DoanhThu), 0) AS DoanhThuThu,
               ISNULL(SUM(CASE WHEN HinhThuc = N'TienMat' THEN DoanhThu END), 0) AS TienMat,
               ISNULL(SUM(CASE WHEN HinhThuc = N'ChuyenKhoan' THEN DoanhThu END), 0) AS ChuyenKhoan,
               ISNULL(SUM(CASE WHEN HinhThuc = N'The' THEN DoanhThu END), 0) AS The
        FROM dbo.vw_DonDaThu
        WHERE MaNguoiThu = nd.MaNguoiDung
          AND NgayThanhToan >= @TuNgay AND NgayThanhToan < DATEADD(DAY, 1, @DenNgay)) AS thu
    CROSS APPLY (
        SELECT COUNT(*) AS SoDonHuy FROM dbo.vw_DonHuy
        WHERE MaNguoiHuy = nd.MaNguoiDung
          AND NgayHuy >= @TuNgay AND NgayHuy < DATEADD(DAY, 1, @DenNgay)) AS huy
    WHERE nd.TrangThai = 1 OR lap.SoDonLap + thu.SoDonThu + huy.SoDonHuy > 0
    ORDER BY thu.DoanhThuThu DESC, lap.DoanhThuLap DESC, nd.MaNguoiDung;
END
GO

-- Lọc theo ngày HỦY.
CREATE OR ALTER PROCEDURE dbo.BaoCaoDonHuy @TuNgay DATE, @DenNgay DATE AS
BEGIN
    SET NOCOUNT ON;
    SELECT SoDon, LoaiDon, NgayDat, NgayHuy, NguoiLap, ISNULL(NguoiHuy, N'') AS NguoiHuy, LyDoHuy,
           GiaTriDon, ISNULL(HinhThuc, N'') AS HinhThuc, TienHoan
    FROM dbo.vw_DonHuy
    WHERE NgayHuy >= @TuNgay AND NgayHuy < DATEADD(DAY, 1, @DenNgay)
    ORDER BY NgayHuy, MaDonHang;
END
GO

-- Lọc theo ngày MỞ ca.
CREATE OR ALTER PROCEDURE dbo.BaoCaoCaLam @TuNgay DATE, @DenNgay DATE AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.vw_CaLam
    WHERE MoLuc >= @TuNgay AND MoLuc < DATEADD(DAY, 1, @DenNgay)
    ORDER BY MoLuc DESC;
END
GO

-- Tiền thu khi người thu chưa mở ca, nên không ca nào chịu trách nhiệm. @MaNguoiThu = NULL thì tính mọi người.
CREATE OR ALTER PROCEDURE dbo.BaoCaoThuNgoaiCa @TuNgay DATE, @DenNgay DATE, @MaNguoiThu INT = NULL AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) AS SoDon, ISNULL(SUM(v.DoanhThu), 0) AS DoanhThu,
           ISNULL(SUM(CASE WHEN v.HinhThuc = N'TienMat' THEN v.DoanhThu END), 0) AS TienMat
    FROM dbo.vw_DonDaThu AS v
    WHERE v.NgayThanhToan >= @TuNgay AND v.NgayThanhToan < DATEADD(DAY, 1, @DenNgay)
      AND (@MaNguoiThu IS NULL OR v.MaNguoiThu = @MaNguoiThu)
      AND NOT EXISTS (SELECT 1 FROM dbo.CaLam AS c
                      WHERE c.MaThuNgan = v.MaNguoiThu AND v.NgayThanhToan >= c.MoLuc
                        AND (c.DongLuc IS NULL OR v.NgayThanhToan < c.DongLuc));
END
GO

-- -------------------------------------------------------------------------
-- 4. TRANG CHỦ
-- -------------------------------------------------------------------------

-- Hai dòng: hôm nay rồi hôm qua, theo giờ của máy chủ CSDL.
CREATE OR ALTER PROCEDURE dbo.TongQuanHomNay AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @HomNay DATE = GETDATE();
    SELECT n.Ngay, ban.SoDon, ban.DoanhThu, huy.SoDonHuy, huy.TienHoan
    FROM (VALUES (@HomNay), (DATEADD(DAY, -1, @HomNay))) AS n(Ngay)
    CROSS APPLY (
        SELECT COUNT(*) AS SoDon, ISNULL(SUM(DoanhThu), 0) AS DoanhThu FROM dbo.vw_DonDaThu
        WHERE NgayThanhToan >= n.Ngay AND NgayThanhToan < DATEADD(DAY, 1, n.Ngay)) AS ban
    CROSS APPLY (
        SELECT COUNT(*) AS SoDonHuy, ISNULL(SUM(TienHoan), 0) AS TienHoan FROM dbo.vw_DonHuy
        WHERE NgayHuy >= n.Ngay AND NgayHuy < DATEADD(DAY, 1, n.Ngay)) AS huy
    ORDER BY n.Ngay DESC;
END
GO

-- Bốn bảng kết quả: theo giờ, theo thứ (0 = Thứ hai), theo loại đơn, theo nhóm món.
-- Biểu đồ theo ngày dùng BaoCaoDoanhThuNgay.
CREATE OR ALTER PROCEDURE dbo.TongQuanBieuDo @TuNgay DATE, @DenNgay DATE AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Het DATETIME = DATEADD(DAY, 1, @DenNgay);

    SELECT DATEPART(HOUR, NgayThanhToan) AS Gio, COUNT(*) AS SoDon, SUM(DoanhThu) AS DoanhThu
    FROM dbo.vw_DonDaThu WHERE NgayThanhToan >= @TuNgay AND NgayThanhToan < @Het
    GROUP BY DATEPART(HOUR, NgayThanhToan) ORDER BY Gio;

    -- 01/01/1900 là thứ hai, cách này không phụ thuộc SET DATEFIRST.
    SELECT DATEDIFF(DAY, '19000101', Ngay) % 7 AS Thu, COUNT(*) AS SoDon, SUM(DoanhThu) AS DoanhThu
    FROM dbo.vw_DonDaThu WHERE NgayThanhToan >= @TuNgay AND NgayThanhToan < @Het
    GROUP BY DATEDIFF(DAY, '19000101', Ngay) % 7 ORDER BY Thu;

    SELECT LoaiDon, COUNT(*) AS SoDon, SUM(DoanhThu) AS DoanhThu
    FROM dbo.vw_DonDaThu WHERE NgayThanhToan >= @TuNgay AND NgayThanhToan < @Het
    GROUP BY LoaiDon;

    SELECT TenDanhMuc, SUM(SoLuong) AS SoLuong, SUM(TienMon) AS TienMon
    FROM dbo.vw_MonDaBan WHERE NgayThanhToan >= @TuNgay AND NgayThanhToan < @Het
    GROUP BY MaDanhMuc, TenDanhMuc ORDER BY SUM(TienMon) DESC;
END
GO

-- -------------------------------------------------------------------------
-- 5. CHỐT CA
-- -------------------------------------------------------------------------

-- KetQua: 0 = đã chốt, 1 = ca không còn mở hoặc không phải của người này, 2 = lệch tiền mà chưa có lý do.
CREATE OR ALTER PROCEDURE dbo.ChotCa
    @MaCa INT, @MaThuNgan INT, @TienDem DECIMAL(18,0), @LyDoLech NVARCHAR(300)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @KetQua INT = 1, @TienDuKien DECIMAL(18,0) = 0;
    SET @LyDoLech = NULLIF(LTRIM(RTRIM(@LyDoLech)), N'');

    BEGIN TRANSACTION;
    IF EXISTS (SELECT 1 FROM dbo.CaLam WITH (UPDLOCK, HOLDLOCK)
               WHERE MaCa = @MaCa AND MaThuNgan = @MaThuNgan AND DongLuc IS NULL)
    BEGIN
        SELECT @TienDuKien = TienDuKien FROM dbo.vw_CaLam WHERE MaCa = @MaCa;
        IF @TienDem <> @TienDuKien AND @LyDoLech IS NULL
            SET @KetQua = 2;
        ELSE
        BEGIN
            UPDATE dbo.CaLam
            SET DongLuc = GETDATE(), TienDuKien = @TienDuKien, TienDem = @TienDem,
                LyDoLech = CASE WHEN @TienDem = @TienDuKien THEN NULL ELSE @LyDoLech END
            WHERE MaCa = @MaCa;
            SET @KetQua = 0;
        END
    END
    COMMIT;
    SELECT @KetQua AS KetQua, @TienDuKien AS TienDuKien;
END
GO
-- Máy nối qua mạng dùng tài khoản chỉ có quyền đọc, ghi bảng, nên phải cho phép gọi các thủ tục này.
GRANT EXECUTE ON dbo.BaoCaoDoanhThuNgay TO public;
GRANT EXECUTE ON dbo.BaoCaoMonBanChay TO public;
GRANT EXECUTE ON dbo.BaoCaoDoanhThuNhanVien TO public;
GRANT EXECUTE ON dbo.BaoCaoDonHuy TO public;
GRANT EXECUTE ON dbo.BaoCaoCaLam TO public;
GRANT EXECUTE ON dbo.BaoCaoThuNgoaiCa TO public;
GRANT EXECUTE ON dbo.TongQuanHomNay TO public;
GRANT EXECUTE ON dbo.TongQuanBieuDo TO public;
GRANT EXECUTE ON dbo.ChotCa TO public;
GO
SET NOEXEC OFF;
GO
