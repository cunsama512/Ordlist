-- ============================================================================
-- ORDLIST - CƠ SỞ DỮ LIỆU SQLITE (ordlist.db)
-- Phần mềm Quản lý lên đơn món ăn theo mẫu & Xuất file .docx
-- ============================================================================
PRAGMA foreign_keys = ON;

-- 1. Bảng Tài khoản người dùng (Users)
CREATE TABLE IF NOT EXISTS Users (
    UserId        INTEGER PRIMARY KEY AUTOINCREMENT,
    Username      TEXT    NOT NULL UNIQUE,
    PasswordHash  TEXT    NOT NULL,
    FullName      TEXT    NOT NULL,
    Role          TEXT    NOT NULL DEFAULT 'Staff' CHECK (Role IN ('Admin', 'Staff')),
    IsActive      INTEGER NOT NULL DEFAULT 1,
    CreatedAt     TEXT    NOT NULL DEFAULT (datetime('now', 'localtime'))
);

-- 2. Bảng Nhóm món ăn (Categories)
CREATE TABLE IF NOT EXISTS Categories (
    CategoryId    INTEGER PRIMARY KEY AUTOINCREMENT,
    CategoryCode  TEXT    NOT NULL UNIQUE,
    CategoryName  TEXT    NOT NULL,
    Description   TEXT    DEFAULT '',
    SortOrder     INTEGER NOT NULL DEFAULT 0
);

-- 3. Bảng Danh mục món ăn (MenuItems)
CREATE TABLE IF NOT EXISTS MenuItems (
    MenuItemId    INTEGER PRIMARY KEY AUTOINCREMENT,
    ItemCode      TEXT    NOT NULL UNIQUE,
    ItemName      TEXT    NOT NULL,
    CategoryId    INTEGER NOT NULL,
    UnitPrice     REAL    NOT NULL CHECK (UnitPrice >= 0),
    Unit          TEXT    NOT NULL DEFAULT 'Phần',
    ImagePath     TEXT    DEFAULT '',
    Status        TEXT    NOT NULL DEFAULT 'Available' CHECK (Status IN ('Available', 'OutOfStock')),
    IsDeleted     INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId)
);

-- 4. Bảng Combo / Thực đơn mẫu (MenuTemplates)
CREATE TABLE IF NOT EXISTS MenuTemplates (
    TemplateId    INTEGER PRIMARY KEY AUTOINCREMENT,
    TemplateCode  TEXT    NOT NULL UNIQUE,
    TemplateName  TEXT    NOT NULL,
    Description   TEXT    DEFAULT '',
    DefaultNote   TEXT    DEFAULT '',
    IsActive      INTEGER NOT NULL DEFAULT 1,
    CreatedAt     TEXT    NOT NULL DEFAULT (datetime('now', 'localtime'))
);

-- 5. Bảng Chi tiết Combo / Thực đơn mẫu (MenuTemplateItems)
CREATE TABLE IF NOT EXISTS MenuTemplateItems (
    TemplateItemId  INTEGER PRIMARY KEY AUTOINCREMENT,
    TemplateId      INTEGER NOT NULL,
    MenuItemId      INTEGER NOT NULL,
    DefaultQuantity INTEGER NOT NULL DEFAULT 1 CHECK (DefaultQuantity > 0),
    DefaultNote     TEXT    DEFAULT '',
    FOREIGN KEY (TemplateId) REFERENCES MenuTemplates(TemplateId) ON DELETE CASCADE,
    FOREIGN KEY (MenuItemId) REFERENCES MenuItems(MenuItemId),
    UNIQUE (TemplateId, MenuItemId)
);

-- 6. Bảng Đơn hàng (Orders)
CREATE TABLE IF NOT EXISTS Orders (
    OrderId         INTEGER PRIMARY KEY AUTOINCREMENT,
    OrderCode       TEXT    NOT NULL UNIQUE,
    CustomerName    TEXT    NOT NULL,
    CustomerPhone   TEXT    DEFAULT '',
    TableOrAddress  TEXT    DEFAULT '',
    OrderDate       TEXT    NOT NULL DEFAULT (datetime('now', 'localtime')),
    DeliveryDate    TEXT    DEFAULT '',
    TemplateId      INTEGER NULL,
    UserId          INTEGER NOT NULL,
    Subtotal        REAL    NOT NULL DEFAULT 0,
    DiscountCode    TEXT    DEFAULT '',
    DiscountPercent REAL    NOT NULL DEFAULT 0,
    DiscountAmount  REAL    NOT NULL DEFAULT 0,
    Surcharge       REAL    NOT NULL DEFAULT 0,
    VatPercent      REAL    NOT NULL DEFAULT 8,
    VatAmount       REAL    NOT NULL DEFAULT 0,
    GrandTotal      REAL    NOT NULL DEFAULT 0,
    Status          TEXT    NOT NULL DEFAULT 'Draft' CHECK (Status IN ('Draft', 'Confirmed', 'Exported', 'Completed', 'Cancelled')),
    Note            TEXT    DEFAULT '',
    FOREIGN KEY (TemplateId) REFERENCES MenuTemplates(TemplateId) ON DELETE SET NULL,
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

-- 7. Bảng Chi tiết đơn hàng (OrderItems)
CREATE TABLE IF NOT EXISTS OrderItems (
    OrderItemId       INTEGER PRIMARY KEY AUTOINCREMENT,
    OrderId           INTEGER NOT NULL,
    MenuItemId        INTEGER NULL,
    ItemNameSnapshot  TEXT    NOT NULL,
    UnitSnapshot      TEXT    NOT NULL DEFAULT 'Phần',
    UnitPriceSnapshot REAL    NOT NULL CHECK (UnitPriceSnapshot >= 0),
    Quantity          INTEGER NOT NULL CHECK (Quantity > 0),
    LineTotal         REAL    NOT NULL CHECK (LineTotal >= 0),
    ItemNote          TEXT    DEFAULT '',
    FOREIGN KEY (OrderId) REFERENCES Orders(OrderId) ON DELETE CASCADE,
    FOREIGN KEY (MenuItemId) REFERENCES MenuItems(MenuItemId) ON DELETE SET NULL
);

-- 8. Bảng Cài đặt quán (StoreSettings)
CREATE TABLE IF NOT EXISTS StoreSettings (
    SettingId         INTEGER PRIMARY KEY CHECK (SettingId = 1),
    StoreName         TEXT    NOT NULL,
    Address           TEXT    NOT NULL,
    Phone             TEXT    NOT NULL,
    Email             TEXT    DEFAULT '',
    LogoPath          TEXT    DEFAULT '',
    DocxTemplatePath  TEXT    DEFAULT '',
    DefaultVatPercent REAL    NOT NULL DEFAULT 8
);

-- ============================================================================
-- DỮ LIỆU MẪU (SEED DATA)
-- ============================================================================
INSERT OR IGNORE INTO Users (UserId, Username, PasswordHash, FullName, Role, IsActive) VALUES
(1, 'admin',    '123456', 'Nguyễn Minh Quản Lý', 'Admin', 1),
(2, 'nhanvien', '123456', 'Trần Thị Thu Ngân',   'Staff', 1);

INSERT OR IGNORE INTO Categories (CategoryId, CategoryCode, CategoryName, Description, SortOrder) VALUES
(1, 'KHAIVI',     'Khai vị',      'Các món khai vị nhẹ, gỏi, chả giò', 1),
(2, 'MONCHINH',   'Món chính',    'Phở, cơm, bún, món mặn chủ đạo',    2),
(3, 'LAU_NUONG',  'Lẩu & Nướng',  'Món lẩu và nướng cho bàn tiệc',     3),
(4, 'DOUONG',     'Đồ uống',      'Trà, cà phê, nước ép, nước ngọt',   4),
(5, 'TRANGMIENG', 'Tráng miệng',  'Chè, trái cây, bánh ngọt',          5);

INSERT OR IGNORE INTO MenuItems (MenuItemId, ItemCode, ItemName, CategoryId, UnitPrice, Unit, Status) VALUES
(1,  'MC01', 'Phở Bò Đặc Biệt',         2,  65000, 'Tô',    'Available'),
(2,  'MC02', 'Cơm Tấm Sườn Bì Chả',     2,  55000, 'Đĩa',   'Available'),
(3,  'KV01', 'Gỏi Cuốn Tôm Thịt',       1,  35000, 'Phần',  'Available'),
(4,  'DU01', 'Trà Đào Cam Sả',          4,  30000, 'Ly',    'Available'),
(5,  'DU02', 'Cà Phê Sữa Đá',           4,  25000, 'Ly',    'Available'),
(6,  'KV02', 'Gỏi Ngó Sen Tôm Thịt',    1, 120000, 'Đĩa',   'Available'),
(7,  'KV03', 'Chả Giò Hải Sản',         1,  95000, 'Đĩa',   'Available'),
(8,  'MC03', 'Gà Ta Hấp Lá Chanh',      2, 280000, 'Con',   'Available'),
(9,  'LN01', 'Lẩu Thái Hải Sản',        3, 350000, 'Nồi',   'Available'),
(10, 'LN02', 'Bò Nướng Tảng Sốt Tiêu',  3, 240000, 'Phần',  'OutOfStock'),
(11, 'DU03', 'Nước Ép Dưa Hấu',         4,  28000, 'Ly',    'Available'),
(12, 'TM01', 'Trái Cây Thập Cẩm',       5,  85000, 'Đĩa',   'Available');

INSERT OR IGNORE INTO MenuTemplates (TemplateId, TemplateCode, TemplateName, Description, DefaultNote) VALUES
(1, 'SET_TIEC_01',   'Set Tiệc Gia Đình (6 người)', 'Thực đơn đặt tiệc gia đình gồm khai vị, món chính, lẩu và tráng miệng', 'Lên món khai vị trước 15 phút'),
(2, 'COMBO_TRUA',    'Combo Văn Phòng Tiết Kiệm',   'Suất ăn trưa nhanh gồm cơm tấm, gỏi cuốn và trà đào',                   'Giao trước 11h45'),
(3, 'THUC_DON_NHOM', 'Thực Đơn Nhóm 4 Người',       'Combo ăn nhóm gồm phở, cơm tấm và cà phê sữa đá',                       'Để riêng nước dùng');

INSERT OR IGNORE INTO MenuTemplateItems (TemplateId, MenuItemId, DefaultQuantity, DefaultNote) VALUES
(1, 6,  1, 'Ít cay'),
(1, 7,  1, 'Kèm tương ớt'),
(1, 8,  1, 'Chặt miếng vừa ăn'),
(1, 9,  1, 'Nước lẩu để riêng'),
(1, 12, 1, 'Ướp lạnh'),
(2, 2,  1, 'Thêm đồ chua'),
(2, 3,  1, 'Chấm tương đen'),
(2, 4,  1, 'Ít đường, ít đá'),
(3, 1,  2, 'Không hành'),
(3, 2,  2, ''),
(3, 5,  4, 'Ít sữa');

INSERT OR IGNORE INTO StoreSettings (SettingId, StoreName, Address, Phone, Email, LogoPath, DocxTemplatePath, DefaultVatPercent) VALUES
(1, 'QUÁN ĂN ORDLIST BISTRO', '123 Nguyễn Văn Cừ, Quận 5, TP.HCM', '0909 123 456', 'lienhe@ordlist.vn', '', '', 8.0);

INSERT OR IGNORE INTO Orders (OrderId, OrderCode, CustomerName, CustomerPhone, TableOrAddress, OrderDate, DeliveryDate, TemplateId, UserId, Subtotal, DiscountCode, DiscountPercent, DiscountAmount, Surcharge, VatPercent, VatAmount, GrandTotal, Status, Note) VALUES
(1, 'ORD-20261215-001', 'Anh Hoàng Nam',    '0912 345 678', 'Bàn 05 - Tầng 1',      '2026-12-15 11:15:00', '2026-12-15 12:00:00', 1, 1, 930000, 'GIAM10', 10, 93000, 0,     8, 66960, 903960, 'Exported',  'Khách đặt sinh nhật gia đình'),
(2, 'ORD-20261215-002', 'Chị Minh Thư',     '0988 222 333', 'VP Bitexco - Q1',      '2026-12-15 11:30:00', '2026-12-15 12:15:00', 2, 2, 240000, '',       0,  0,     15000, 8, 20400, 275400, 'Completed', 'Giao tận nơi, có phụ phí ship'),
(3, 'ORD-20261216-001', 'Nhóm Khoa CNTT',   '0903 777 888', 'Phòng VIP 02',         '2026-12-16 09:30:00', '2026-12-16 18:00:00', 3, 1, 340000, 'GIAM20', 20, 68000, 0,     8, 21760, 293760, 'Confirmed', 'Xuất phiếu báo giá trước');

INSERT OR IGNORE INTO OrderItems (OrderId, MenuItemId, ItemNameSnapshot, UnitSnapshot, UnitPriceSnapshot, Quantity, LineTotal, ItemNote) VALUES
(1, 6,  'Gỏi Ngó Sen Tôm Thịt', 'Đĩa',  120000, 1, 120000, 'Ít cay'),
(1, 7,  'Chả Giò Hải Sản',      'Đĩa',   95000, 1,  95000, 'Kèm tương ớt'),
(1, 8,  'Gà Ta Hấp Lá Chanh',   'Con',  280000, 1, 280000, 'Chặt miếng vừa ăn'),
(1, 9,  'Lẩu Thái Hải Sản',     'Nồi',  350000, 1, 350000, 'Nước lẩu để riêng'),
(1, 12, 'Trái Cây Thập Cẩm',    'Đĩa',   85000, 1,  85000, 'Ướp lạnh'),
(2, 2,  'Cơm Tấm Sườn Bì Chả',  'Đĩa',  55000, 2, 110000, 'Thêm đồ chua'),
(2, 3,  'Gỏi Cuốn Tôm Thịt',    'Phần', 35000, 2,  70000, 'Chấm tương đen'),
(2, 4,  'Trà Đào Cam Sả',       'Ly',   30000, 2,  60000, 'Ít đường'),
(3, 1,  'Phở Bò Đặc Biệt',      'Tô',   65000, 2, 130000, 'Không hành'),
(3, 2,  'Cơm Tấm Sườn Bì Chả',  'Đĩa',  55000, 2, 110000, ''),
(3, 5,  'Cà Phê Sữa Đá',        'Ly',   25000, 4, 100000, 'Ít sữa');
