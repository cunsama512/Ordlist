-- ============================================================================
-- ORDLIST - CƠ SỞ DỮ LIỆU SQL SERVER (T-SQL)
-- Phần mềm Quản lý lên đơn món ăn theo mẫu & Xuất file .docx
-- Dùng để nộp báo cáo / chạy trên SQL Server Management Studio (SSMS)
-- ============================================================================
IF DB_ID(N'OrdlistDB') IS NULL
BEGIN
    CREATE DATABASE OrdlistDB;
END
GO

USE OrdlistDB;
GO

-- Xóa bảng theo thứ tự khóa ngoại nếu chạy lại script
IF OBJECT_ID(N'dbo.OrderItems', N'U') IS NOT NULL DROP TABLE dbo.OrderItems;
IF OBJECT_ID(N'dbo.Orders', N'U') IS NOT NULL DROP TABLE dbo.Orders;
IF OBJECT_ID(N'dbo.MenuTemplateItems', N'U') IS NOT NULL DROP TABLE dbo.MenuTemplateItems;
IF OBJECT_ID(N'dbo.MenuTemplates', N'U') IS NOT NULL DROP TABLE dbo.MenuTemplates;
IF OBJECT_ID(N'dbo.MenuItems', N'U') IS NOT NULL DROP TABLE dbo.MenuItems;
IF OBJECT_ID(N'dbo.Categories', N'U') IS NOT NULL DROP TABLE dbo.Categories;
IF OBJECT_ID(N'dbo.Users', N'U') IS NOT NULL DROP TABLE dbo.Users;
IF OBJECT_ID(N'dbo.StoreSettings', N'U') IS NOT NULL DROP TABLE dbo.StoreSettings;
GO

-- 1. Bảng Tài khoản người dùng
CREATE TABLE dbo.Users (
    UserId        INT IDENTITY(1,1) PRIMARY KEY,
    Username      NVARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash  NVARCHAR(255) NOT NULL,
    FullName      NVARCHAR(100) NOT NULL,
    Role          NVARCHAR(20)  NOT NULL CONSTRAINT DF_Users_Role DEFAULT N'Staff'
                  CONSTRAINT CK_Users_Role CHECK (Role IN (N'Admin', N'Staff')),
    IsActive      BIT           NOT NULL CONSTRAINT DF_Users_Active DEFAULT 1,
    CreatedAt     DATETIME2     NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT SYSDATETIME()
);
GO

-- 2. Bảng Nhóm món ăn
CREATE TABLE dbo.Categories (
    CategoryId    INT IDENTITY(1,1) PRIMARY KEY,
    CategoryCode  NVARCHAR(30)  NOT NULL UNIQUE,
    CategoryName  NVARCHAR(100) NOT NULL,
    Description   NVARCHAR(255) NULL,
    SortOrder     INT           NOT NULL CONSTRAINT DF_Categories_Sort DEFAULT 0
);
GO

-- 3. Bảng Danh mục món ăn
CREATE TABLE dbo.MenuItems (
    MenuItemId    INT IDENTITY(1,1) PRIMARY KEY,
    ItemCode      NVARCHAR(30)   NOT NULL UNIQUE,
    ItemName      NVARCHAR(150)  NOT NULL,
    CategoryId    INT            NOT NULL,
    UnitPrice     DECIMAL(18, 0) NOT NULL CONSTRAINT CK_MenuItems_Price CHECK (UnitPrice >= 0),
    Unit          NVARCHAR(30)   NOT NULL CONSTRAINT DF_MenuItems_Unit DEFAULT N'Phần',
    ImagePath     NVARCHAR(500)  NULL,
    Status        NVARCHAR(20)   NOT NULL CONSTRAINT DF_MenuItems_Status DEFAULT N'Available'
                  CONSTRAINT CK_MenuItems_Status CHECK (Status IN (N'Available', N'OutOfStock')),
    IsDeleted     BIT            NOT NULL CONSTRAINT DF_MenuItems_Deleted DEFAULT 0,
    CONSTRAINT FK_MenuItems_Categories FOREIGN KEY (CategoryId) REFERENCES dbo.Categories(CategoryId)
);
GO

-- 4. Bảng Combo / Thực đơn mẫu
CREATE TABLE dbo.MenuTemplates (
    TemplateId    INT IDENTITY(1,1) PRIMARY KEY,
    TemplateCode  NVARCHAR(30)  NOT NULL UNIQUE,
    TemplateName  NVARCHAR(150) NOT NULL,
    Description   NVARCHAR(300) NULL,
    DefaultNote   NVARCHAR(300) NULL,
    IsActive      BIT           NOT NULL CONSTRAINT DF_MenuTemplates_Active DEFAULT 1,
    CreatedAt     DATETIME2     NOT NULL CONSTRAINT DF_MenuTemplates_CreatedAt DEFAULT SYSDATETIME()
);
GO

-- 5. Bảng Chi tiết Combo / Thực đơn mẫu
CREATE TABLE dbo.MenuTemplateItems (
    TemplateItemId  INT IDENTITY(1,1) PRIMARY KEY,
    TemplateId      INT           NOT NULL,
    MenuItemId      INT           NOT NULL,
    DefaultQuantity INT           NOT NULL CONSTRAINT DF_TemplateItems_Qty DEFAULT 1
                    CONSTRAINT CK_TemplateItems_Qty CHECK (DefaultQuantity > 0),
    DefaultNote     NVARCHAR(255) NULL,
    CONSTRAINT FK_TemplateItems_Templates FOREIGN KEY (TemplateId) REFERENCES dbo.MenuTemplates(TemplateId) ON DELETE CASCADE,
    CONSTRAINT FK_TemplateItems_MenuItems FOREIGN KEY (MenuItemId) REFERENCES dbo.MenuItems(MenuItemId),
    CONSTRAINT UQ_TemplateItems UNIQUE (TemplateId, MenuItemId)
);
GO

-- 6. Bảng Đơn hàng
CREATE TABLE dbo.Orders (
    OrderId         INT IDENTITY(1,1) PRIMARY KEY,
    OrderCode       NVARCHAR(40)   NOT NULL UNIQUE,
    CustomerName    NVARCHAR(120)  NOT NULL,
    CustomerPhone   NVARCHAR(30)   NULL,
    TableOrAddress  NVARCHAR(200)  NULL,
    OrderDate       DATETIME2      NOT NULL CONSTRAINT DF_Orders_OrderDate DEFAULT SYSDATETIME(),
    DeliveryDate    NVARCHAR(50)   NULL,
    TemplateId      INT            NULL,
    UserId          INT            NOT NULL,
    Subtotal        DECIMAL(18, 0) NOT NULL CONSTRAINT DF_Orders_Subtotal DEFAULT 0,
    DiscountCode    NVARCHAR(40)   NULL,
    DiscountPercent DECIMAL(5, 2)  NOT NULL CONSTRAINT DF_Orders_DiscPct DEFAULT 0,
    DiscountAmount  DECIMAL(18, 0) NOT NULL CONSTRAINT DF_Orders_DiscAmt DEFAULT 0,
    Surcharge       DECIMAL(18, 0) NOT NULL CONSTRAINT DF_Orders_Surcharge DEFAULT 0,
    VatPercent      DECIMAL(5, 2)  NOT NULL CONSTRAINT DF_Orders_VatPct DEFAULT 8,
    VatAmount       DECIMAL(18, 0) NOT NULL CONSTRAINT DF_Orders_VatAmt DEFAULT 0,
    GrandTotal      DECIMAL(18, 0) NOT NULL CONSTRAINT DF_Orders_GrandTotal DEFAULT 0,
    Status          NVARCHAR(20)   NOT NULL CONSTRAINT DF_Orders_Status DEFAULT N'Draft'
                    CONSTRAINT CK_Orders_Status CHECK (Status IN (N'Draft', N'Confirmed', N'Exported', N'Completed', N'Cancelled')),
    Note            NVARCHAR(500)  NULL,
    CONSTRAINT FK_Orders_Templates FOREIGN KEY (TemplateId) REFERENCES dbo.MenuTemplates(TemplateId) ON DELETE SET NULL,
    CONSTRAINT FK_Orders_Users     FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId)
);
GO

-- 7. Bảng Chi tiết đơn hàng
CREATE TABLE dbo.OrderItems (
    OrderItemId       INT IDENTITY(1,1) PRIMARY KEY,
    OrderId           INT            NOT NULL,
    MenuItemId        INT            NULL,
    ItemNameSnapshot  NVARCHAR(150)  NOT NULL,
    UnitSnapshot      NVARCHAR(30)   NOT NULL CONSTRAINT DF_OrderItems_Unit DEFAULT N'Phần',
    UnitPriceSnapshot DECIMAL(18, 0) NOT NULL CONSTRAINT CK_OrderItems_Price CHECK (UnitPriceSnapshot >= 0),
    Quantity          INT            NOT NULL CONSTRAINT CK_OrderItems_Qty CHECK (Quantity > 0),
    LineTotal         DECIMAL(18, 0) NOT NULL CONSTRAINT CK_OrderItems_Total CHECK (LineTotal >= 0),
    ItemNote          NVARCHAR(255)  NULL,
    CONSTRAINT FK_OrderItems_Orders    FOREIGN KEY (OrderId) REFERENCES dbo.Orders(OrderId) ON DELETE CASCADE,
    CONSTRAINT FK_OrderItems_MenuItems FOREIGN KEY (MenuItemId) REFERENCES dbo.MenuItems(MenuItemId) ON DELETE SET NULL
);
GO

-- 8. Bảng Cài đặt quán
CREATE TABLE dbo.StoreSettings (
    SettingId         INT PRIMARY KEY CONSTRAINT CK_StoreSettings_SingleRow CHECK (SettingId = 1),
    StoreName         NVARCHAR(150) NOT NULL,
    Address           NVARCHAR(300) NOT NULL,
    Phone             NVARCHAR(30)  NOT NULL,
    Email             NVARCHAR(100) NULL,
    LogoPath          NVARCHAR(500) NULL,
    DocxTemplatePath  NVARCHAR(500) NULL,
    DefaultVatPercent DECIMAL(5, 2) NOT NULL CONSTRAINT DF_StoreSettings_Vat DEFAULT 8
);
GO

-- ============================================================================
-- NHẬP LIỆU MẪU (SEED DATA)
-- ============================================================================
INSERT INTO dbo.Users (Username, PasswordHash, FullName, Role, IsActive) VALUES
(N'admin',    N'123456', N'Nguyễn Minh Quản Lý', N'Admin', 1),
(N'nhanvien', N'123456', N'Trần Thị Thu Ngân',   N'Staff', 1);

INSERT INTO dbo.Categories (CategoryCode, CategoryName, Description, SortOrder) VALUES
(N'KHAIVI',     N'Khai vị',      N'Các món khai vị nhẹ, gỏi, chả giò', 1),
(N'MONCHINH',   N'Món chính',    N'Phở, cơm, bún, món mặn chủ đạo',    2),
(N'LAU_NUONG',  N'Lẩu & Nướng',  N'Món lẩu và nướng cho bàn tiệc',     3),
(N'DOUONG',     N'Đồ uống',      N'Trà, cà phê, nước ép, nước ngọt',   4),
(N'TRANGMIENG', N'Tráng miệng',  N'Chè, trái cây, bánh ngọt',          5);

INSERT INTO dbo.MenuItems (ItemCode, ItemName, CategoryId, UnitPrice, Unit, Status) VALUES
(N'MC01', N'Phở Bò Đặc Biệt',         2,  65000, N'Tô',    N'Available'),
(N'MC02', N'Cơm Tấm Sườn Bì Chả',     2,  55000, N'Đĩa',   N'Available'),
(N'KV01', N'Gỏi Cuốn Tôm Thịt',       1,  35000, N'Phần',  N'Available'),
(N'DU01', N'Trà Đào Cam Sả',          4,  30000, N'Ly',    N'Available'),
(N'DU02', N'Cà Phê Sữa Đá',           4,  25000, N'Ly',    N'Available'),
(N'KV02', N'Gỏi Ngó Sen Tôm Thịt',    1, 120000, N'Đĩa',   N'Available'),
(N'KV03', N'Chả Giò Hải Sản',         1,  95000, N'Đĩa',   N'Available'),
(N'MC03', N'Gà Ta Hấp Lá Chanh',      2, 280000, N'Con',   N'Available'),
(N'LN01', N'Lẩu Thái Hải Sản',        3, 350000, N'Nồi',   N'Available'),
(N'LN02', N'Bò Nướng Tảng Sốt Tiêu',  3, 240000, N'Phần',  N'OutOfStock'),
(N'DU03', N'Nước Ép Dưa Hấu',         4,  28000, N'Ly',    N'Available'),
(N'TM01', N'Trái Cây Thập Cẩm',       5,  85000, N'Đĩa',   N'Available');

INSERT INTO dbo.MenuTemplates (TemplateCode, TemplateName, Description, DefaultNote) VALUES
(N'SET_TIEC_01',   N'Set Tiệc Gia Đình (6 người)', N'Thực đơn đặt tiệc gia đình gồm khai vị, món chính, lẩu và tráng miệng', N'Lên món khai vị trước 15 phút'),
(N'COMBO_TRUA',    N'Combo Văn Phòng Tiết Kiệm',   N'Suất ăn trưa nhanh gồm cơm tấm, gỏi cuốn và trà đào',                   N'Giao trước 11h45'),
(N'THUC_DON_NHOM', N'Thực Đơn Nhóm 4 Người',       N'Combo ăn nhóm gồm phở, cơm tấm và cà phê sữa đá',                       N'Để riêng nước dùng');

INSERT INTO dbo.MenuTemplateItems (TemplateId, MenuItemId, DefaultQuantity, DefaultNote) VALUES
(1, 6,  1, N'Ít cay'),
(1, 7,  1, N'Kèm tương ớt'),
(1, 8,  1, N'Chặt miếng vừa ăn'),
(1, 9,  1, N'Nước lẩu để riêng'),
(1, 12, 1, N'Ướp lạnh'),
(2, 2,  1, N'Thêm đồ chua'),
(2, 3,  1, N'Chấm tương đen'),
(2, 4,  1, N'Ít đường, ít đá'),
(3, 1,  2, N'Không hành'),
(3, 2,  2, N''),
(3, 5,  4, N'Ít sữa');

INSERT INTO dbo.StoreSettings (SettingId, StoreName, Address, Phone, Email, LogoPath, DocxTemplatePath, DefaultVatPercent) VALUES
(1, N'QUÁN ĂN ORDLIST BISTRO', N'123 Nguyễn Văn Cừ, Quận 5, TP.HCM', N'0909 123 456', N'lienhe@ordlist.vn', N'', N'', 8.0);

INSERT INTO dbo.Orders (OrderCode, CustomerName, CustomerPhone, TableOrAddress, OrderDate, DeliveryDate, TemplateId, UserId, Subtotal, DiscountCode, DiscountPercent, DiscountAmount, Surcharge, VatPercent, VatAmount, GrandTotal, Status, Note) VALUES
(N'ORD-20261215-001', N'Anh Hoàng Nam',  N'0912 345 678', N'Bàn 05 - Tầng 1', '2026-12-15 11:15:00', N'2026-12-15 12:00:00', 1, 1, 930000, N'GIAM10', 10, 93000, 0,     8, 66960, 903960, N'Exported',  N'Khách đặt sinh nhật gia đình'),
(N'ORD-20261215-002', N'Chị Minh Thư',   N'0988 222 333', N'VP Bitexco - Q1', '2026-12-15 11:30:00', N'2026-12-15 12:15:00', 2, 2, 240000, N'',       0,  0,     15000, 8, 20400, 275400, N'Completed', N'Giao tận nơi, có phụ phí ship'),
(N'ORD-20261216-001', N'Nhóm Khoa CNTT', N'0903 777 888', N'Phòng VIP 02',    '2026-12-16 09:30:00', N'2026-12-16 18:00:00', 3, 1, 340000, N'GIAM20', 20, 68000, 0,     8, 21760, 293760, N'Confirmed', N'Xuất phiếu báo giá trước');

INSERT INTO dbo.OrderItems (OrderId, MenuItemId, ItemNameSnapshot, UnitSnapshot, UnitPriceSnapshot, Quantity, LineTotal, ItemNote) VALUES
(1, 6,  N'Gỏi Ngó Sen Tôm Thịt', N'Đĩa',  120000, 1, 120000, N'Ít cay'),
(1, 7,  N'Chả Giò Hải Sản',      N'Đĩa',   95000, 1,  95000, N'Kèm tương ớt'),
(1, 8,  N'Gà Ta Hấp Lá Chanh',   N'Con',  280000, 1, 280000, N'Chặt miếng vừa ăn'),
(1, 9,  N'Lẩu Thái Hải Sản',     N'Nồi',  350000, 1, 350000, N'Nước lẩu để riêng'),
(1, 12, N'Trái Cây Thập Cẩm',    N'Đĩa',   85000, 1,  85000, N'Ướp lạnh'),
(2, 2,  N'Cơm Tấm Sườn Bì Chả',  N'Đĩa',   55000, 2, 110000, N'Thêm đồ chua'),
(2, 3,  N'Gỏi Cuốn Tôm Thịt',    N'Phần',  35000, 2,  70000, N'Chấm tương đen'),
(2, 4,  N'Trà Đào Cam Sả',       N'Ly',    30000, 2,  60000, N'Ít đường'),
(3, 1,  N'Phở Bò Đặc Biệt',      N'Tô',    65000, 2, 130000, N'Không hành'),
(3, 2,  N'Cơm Tấm Sườn Bì Chả',  N'Đĩa',   55000, 2, 110000, N''),
(3, 5,  N'Cà Phê Sữa Đá',        N'Ly',    25000, 4, 100000, N'Ít sữa');
GO

-- Kiểm tra nhanh dữ liệu sau khi tạo
SELECT N'Users' AS Bang, COUNT(*) AS SoDong FROM dbo.Users
UNION ALL SELECT N'Categories', COUNT(*) FROM dbo.Categories
UNION ALL SELECT N'MenuItems', COUNT(*) FROM dbo.MenuItems
UNION ALL SELECT N'MenuTemplates', COUNT(*) FROM dbo.MenuTemplates
UNION ALL SELECT N'MenuTemplateItems', COUNT(*) FROM dbo.MenuTemplateItems
UNION ALL SELECT N'Orders', COUNT(*) FROM dbo.Orders
UNION ALL SELECT N'OrderItems', COUNT(*) FROM dbo.OrderItems
UNION ALL SELECT N'StoreSettings', COUNT(*) FROM dbo.StoreSettings;
GO
