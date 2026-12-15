-- Schema chuẩn cho Ordlist (tương thích SQLite / SQL cơ bản)
CREATE TABLE IF NOT EXISTS Categories (
    Id INTEGER PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1
);

CREATE TABLE IF NOT EXISTS Products (
    Id INTEGER PRIMARY KEY,
    Name NVARCHAR(150) NOT NULL,
    Price DECIMAL(18, 2) NOT NULL,
    CategoryId INTEGER NOT NULL,
    IsAvailable BIT NOT NULL DEFAULT 1,
    FOREIGN KEY (CategoryId) REFERENCES Categories(Id)
);

CREATE TABLE IF NOT EXISTS DiningTables (
    Id INTEGER PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL,
    Capacity INTEGER NOT NULL DEFAULT 4,
    Status INTEGER NOT NULL DEFAULT 0 -- 0: Available, 1: Occupied, 2: Reserved
);

CREATE TABLE IF NOT EXISTS Orders (
    Id INTEGER PRIMARY KEY,
    TableId INTEGER NULL,
    CreatedAt DATETIME NOT NULL,
    PaidAt DATETIME NULL,
    Status INTEGER NOT NULL DEFAULT 0, -- 0: Draft, 1: Confirmed, 2: Paid, 3: Cancelled
    PaymentMethod INTEGER NULL,        -- 0: Cash, 1: BankTransfer, 2: Card, 3: EWallet
    FOREIGN KEY (TableId) REFERENCES DiningTables(Id)
);

CREATE TABLE IF NOT EXISTS OrderItems (
    Id INTEGER PRIMARY KEY,
    OrderId INTEGER NOT NULL,
    ProductId INTEGER NOT NULL,
    ProductName NVARCHAR(150) NOT NULL,
    Quantity INTEGER NOT NULL,
    UnitPrice DECIMAL(18, 2) NOT NULL,
    Note NVARCHAR(255) NULL,
    FOREIGN KEY (OrderId) REFERENCES Orders(Id),
    FOREIGN KEY (ProductId) REFERENCES Products(Id)
);
