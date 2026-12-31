-- Nâng cấp 17: mỗi phụ phí ghi rõ thu ở loại đơn nào (tại chỗ, mang đi, giao hàng).
-- Chạy lại nhiều lần được, không xóa dữ liệu, không đụng tới đơn đã lưu.
-- Phí khác đang có giữ như trước (mang đi và giao hàng), Chủ quán tự chọn lại. Riêng hai khoản mẫu bị sai
-- thì sửa luôn, nếu quán chưa đổi tên: phòng lạnh chỉ thu tại chỗ, khăn lạnh và gia vị thu ở mọi loại đơn.
USE ORDLIST;
GO

IF COL_LENGTH(N'dbo.PhuPhi', N'ApDungTaiCho') IS NULL
BEGIN
    ALTER TABLE dbo.PhuPhi ADD
        ApDungTaiCho BIT NOT NULL CONSTRAINT DF_PhuPhi_ApDungTaiCho DEFAULT (0),
        ApDungMangDi BIT NOT NULL CONSTRAINT DF_PhuPhi_ApDungMangDi DEFAULT (1),
        ApDungGiaoHang BIT NOT NULL CONSTRAINT DF_PhuPhi_ApDungGiaoHang DEFAULT (1),
        CONSTRAINT CK_PhuPhi_ApDung CHECK (ApDungTaiCho = 1 OR ApDungMangDi = 1 OR ApDungGiaoHang = 1);

    -- Nằm trong EXEC vì cột vừa thêm chưa dùng được trong cùng lô, và chỉ được chạy một lần để không đè lựa chọn của quán.
    EXEC (N'
        UPDATE dbo.PhuPhi SET ApDungMangDi = 0 WHERE NhomPhuPhi = N''GiaoHang'';
        UPDATE dbo.PhuPhi SET ApDungTaiCho = 1, ApDungMangDi = 0, ApDungGiaoHang = 0
        WHERE KyHieu = ''PP_VIP'' AND TenPhuPhi = N''Phí phục vụ phòng lạnh / VIP'' AND NhomPhuPhi = N''Khac'';
        UPDATE dbo.PhuPhi SET ApDungTaiCho = 1
        WHERE KyHieu = ''PP_KHAN'' AND TenPhuPhi = N''Phí khăn lạnh & gia vị thêm'' AND NhomPhuPhi = N''Khac'';');
END
GO
