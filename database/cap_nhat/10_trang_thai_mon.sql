-- Nâng cấp 10: Các trạng thái món bấm nhanh theo từng danh mục. Chạy lại nhiều lần được, KHÔNG xóa dữ liệu.
USE ORDLIST;
GO

-- Các lựa chọn cách nhau bằng dấu phẩy, ví dụ N'Ướp đá, Ít đá'. Để trống là danh mục không có nút bấm nhanh.
IF COL_LENGTH(N'dbo.DanhMuc', N'TrangThaiGoiY') IS NULL
BEGIN
    ALTER TABLE dbo.DanhMuc ADD TrangThaiGoiY NVARCHAR(500) NOT NULL CONSTRAINT DF_DanhMuc_TrangThaiGoiY DEFAULT (N'');

    -- Đúng một lần lúc vừa thêm cột: danh mục quen thuộc có sẵn lựa chọn hợp với nó,
    -- danh mục khác giữ các nút chung như trước. Chủ quán sửa lại được.
    EXEC (N'
        UPDATE d SET TrangThaiGoiY = COALESCE(g.GoiY, N''Ướp đá, Ít đá, Không đá, Ít ngọt, Không cay, Ít cay, Cay nhiều, Không hành, Ít dầu mỡ, Làm trước, Mang về'')
        FROM dbo.DanhMuc d
        LEFT JOIN (VALUES
            (''KHAIVI'',     N''Không cay, Ít cay, Không hành, Để riêng nước chấm''),
            (''MONCHINH'',   N''Không cay, Ít cay, Không hành, Ít dầu mỡ, Ít cơm''),
            (''BUNPHO'',     N''Không cay, Ít cay, Không hành, Ít bánh, Để riêng nước dùng''),
            (''LAUNUONG'',   N''Không cay, Ít cay, Cay nhiều, Làm trước''),
            (''DOUONG'',     N''Ướp đá, Ít đá, Không đá, Ít ngọt, Uống nóng''),
            (''TRANGMIENG'', N''Ướp lạnh, Ít ngọt, Không đá''))
            AS g(KyHieu, GoiY) ON g.KyHieu = d.KyHieu;');
END
GO
