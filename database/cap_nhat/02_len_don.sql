-- Nâng cấp 02: Lên đơn và thanh toán. Mở bằng SSMS rồi bấm Execute (F5).
-- Chạy lại nhiều lần được, KHÔNG xóa dữ liệu.
USE ORDLIST;
GO

-- Hủy đơn: lý do, người hủy, lúc hủy. PhienBan chặn hai máy ghi đè lên cùng một đơn nháp.
IF COL_LENGTH(N'dbo.DonHang', N'LyDoHuy') IS NULL
    ALTER TABLE dbo.DonHang ADD LyDoHuy NVARCHAR(300) NULL;
IF COL_LENGTH(N'dbo.DonHang', N'MaNguoiHuy') IS NULL
    ALTER TABLE dbo.DonHang ADD MaNguoiHuy INT NULL CONSTRAINT FK_DonHang_NguoiHuy REFERENCES dbo.NguoiDung(MaNguoiDung);
IF COL_LENGTH(N'dbo.DonHang', N'NgayHuy') IS NULL
    ALTER TABLE dbo.DonHang ADD NgayHuy DATETIME NULL;
IF COL_LENGTH(N'dbo.DonHang', N'PhienBan') IS NULL
    ALTER TABLE dbo.DonHang ADD PhienBan ROWVERSION NOT NULL;
-- Khóa của lần soạn đơn: mất mạng lúc đang lưu rồi bấm lại cũng không tạo hai đơn.
IF COL_LENGTH(N'dbo.DonHang', N'KhoaLuu') IS NULL
    ALTER TABLE dbo.DonHang ADD KhoaLuu UNIQUEIDENTIFIER NULL;

-- Người thu tiền, có thể khác người lập đơn (Phục vụ lưu nháp, Thu ngân thanh toán).
IF COL_LENGTH(N'dbo.ThanhToan', N'MaNguoiThu') IS NULL
    ALTER TABLE dbo.ThanhToan ADD MaNguoiThu INT NULL CONSTRAINT FK_ThanhToan_NguoiThu REFERENCES dbo.NguoiDung(MaNguoiDung);
-- Tiền mặt làm tròn đến 1.000 đ. SoTienCanThu = DonHang.TongTien + TienLamTron.
IF COL_LENGTH(N'dbo.ThanhToan', N'TienLamTron') IS NULL
    ALTER TABLE dbo.ThanhToan ADD TienLamTron DECIMAL(18,0) NOT NULL CONSTRAINT DF_ThanhToan_TienLamTron DEFAULT (0);
GO

-- Combo bán theo giá combo: tên và giá lưu tại lúc lập đơn.
IF OBJECT_ID(N'dbo.DonHangCombo', N'U') IS NULL
CREATE TABLE dbo.DonHangCombo (
    MaDonHangCombo INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DonHangCombo PRIMARY KEY,
    MaDonHang INT NOT NULL CONSTRAINT FK_DonHangCombo_DonHang REFERENCES dbo.DonHang(MaDonHang),
    MaCombo INT NOT NULL CONSTRAINT FK_DonHangCombo_Combo REFERENCES dbo.Combo(MaCombo),
    TenCombo NVARCHAR(150) NOT NULL,
    SoLuong INT NOT NULL CONSTRAINT CK_DonHangCombo_SL CHECK (SoLuong > 0),
    DonGia DECIMAL(18,0) NOT NULL CONSTRAINT CK_DonHangCombo_Gia CHECK (DonGia >= 0),
    ThanhTien DECIMAL(18,0) NOT NULL,
    GhiChu NVARCHAR(250) NULL
);
GO

-- Món thuộc combo nào của đơn. NULL = món gọi lẻ.
-- Món trong combo: DonGia là giá lẻ, ThanhTien là phần tiền combo chia cho món đó.
IF COL_LENGTH(N'dbo.ChiTietDonHang', N'MaDonHangCombo') IS NULL
    ALTER TABLE dbo.ChiTietDonHang ADD MaDonHangCombo INT NULL
        CONSTRAINT FK_ChiTietDonHang_DonHangCombo REFERENCES dbo.DonHangCombo(MaDonHangCombo);
GO

-- Các cột màn hình lên đơn cần đọc. File 01 và 03 cũng thêm các cột này; có rồi thì bỏ qua.
IF COL_LENGTH(N'dbo.Combo', N'GiaCombo') IS NULL
    ALTER TABLE dbo.Combo ADD GiaCombo DECIMAL(18,0) NULL;
IF COL_LENGTH(N'dbo.MonAn', N'AnhMon') IS NULL
    ALTER TABLE dbo.MonAn ADD AnhMon VARBINARY(MAX) NULL;
IF COL_LENGTH(N'dbo.CauHinh', N'LogoAnh') IS NULL
    ALTER TABLE dbo.CauHinh ADD LogoAnh VARBINARY(MAX) NULL;
IF COL_LENGTH(N'dbo.CauHinh', N'AnhQR') IS NULL
    ALTER TABLE dbo.CauHinh ADD AnhQR VARBINARY(MAX) NULL;
IF COL_LENGTH(N'dbo.CauHinh', N'GhiChuCuoi') IS NULL
    ALTER TABLE dbo.CauHinh ADD GhiChuCuoi NVARCHAR(500) NULL;
IF COL_LENGTH(N'dbo.CauHinh', N'MauHoaDon') IS NULL
    ALTER TABLE dbo.CauHinh ADD MauHoaDon VARBINARY(MAX) NULL;
GO
