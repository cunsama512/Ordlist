-- Dữ liệu mẫu của nhóm để test nhanh (Categories, Products, DiningTables, Orders, OrderItems)

INSERT INTO Categories (Id, Name, IsActive) VALUES
(1, N'Cà phê', 1),
(2, N'Trà & Trà sữa', 1),
(3, N'Đồ ăn vặt', 1);

INSERT INTO Products (Id, Name, Price, CategoryId, IsAvailable) VALUES
(1, N'Cà phê đen', 22000, 1, 1),
(2, N'Cà phê sữa đá', 29000, 1, 1),
(3, N'Trà đào cam sả', 35000, 2, 1),
(4, N'Trà sữa trân châu', 38000, 2, 1),
(5, N'Khoai tây chiên', 30000, 3, 1);

INSERT INTO DiningTables (Id, Name, Capacity, Status) VALUES
(1, N'Bàn 01', 4, 1),
(2, N'Bàn 02', 4, 0),
(3, N'Bàn 03', 6, 0),
(4, N'Mang về', 0, 0);

INSERT INTO Orders (Id, TableId, CreatedAt, PaidAt, Status, PaymentMethod) VALUES
(1, 2, '2026-12-15 09:00:00', '2026-12-15 09:30:00', 2, 0),
(2, 1, '2026-12-15 10:15:00', NULL, 1, NULL);

INSERT INTO OrderItems (Id, OrderId, ProductId, ProductName, Quantity, UnitPrice, Note) VALUES
(1, 1, 2, N'Cà phê sữa đá', 2, 29000, N'Ít đá'),
(2, 1, 5, N'Khoai tây chiên', 1, 30000, NULL),
(3, 2, 3, N'Trà đào cam sả', 1, 35000, N'Ít ngọt');
