USE [BanGachAppDb];
GO

-- Xóa theo đúng thứ tự để tránh lỗi FK (con trước, cha sau)
DELETE FROM [InvoiceItems];
DELETE FROM [Invoices];
DELETE FROM [Products];
DELETE FROM [Categories];
DELETE FROM [Customers];
DELETE FROM [Users];
GO

-- Reset identity để Id bắt đầu lại từ 1 (tùy chọn, cho sạch)
DBCC CHECKIDENT ('InvoiceItems', RESEED, 0);
DBCC CHECKIDENT ('Categories', RESEED, 0);
DBCC CHECKIDENT ('Customers', RESEED, 0);
DBCC CHECKIDENT ('Users', RESEED, 0);
GO

-- Admin pass: admin => SHA256: jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=
INSERT INTO [Users] ([Username], [PasswordHash], [Role])
VALUES ('admin', 'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', 1);

INSERT INTO [Users] ([Username], [PasswordHash], [Role])
VALUES ('staff', 'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', 0);
GO

-- ============ CUSTOMERS ============
INSERT INTO [Customers] ([CompanyName], [TaxCode], [Address], [ContactPerson], [Phone])
VALUES
(N'Công ty CP Xây dựng Hòa Bình', '0301234567', N'234 Điện Biên Phủ, TP.HCM', N'Nguyễn Văn A', '0901234567'),
(N'Tập đoàn Coteccons', '0309876543', N'123 Lê Duẩn, Hà Nội', N'Trần Thị B', '0987654321');
GO

-- ============ CATEGORIES ============
INSERT INTO [Categories] ([Name])
VALUES
(N'Gạch ốp lát'),
(N'Thiết bị vệ sinh');
GO

-- ============ PRODUCTS ============
DECLARE @CatGach INT = (SELECT Id FROM [Categories] WHERE [Name] = N'Gạch ốp lát');
DECLARE @CatTB   INT = (SELECT Id FROM [Categories] WHERE [Name] = N'Thiết bị vệ sinh');

INSERT INTO [Products] ([Code], [Name], [Category], [CategoryId], [Price], [Stock])
VALUES
('GO001', N'Gạch ốp lát 60x60 Vân Đá',   N'Gạch ốp lát',      @CatGach, 185000,   420),
('GO002', N'Gạch ốp lát 80x80 Marble',   N'Gạch ốp lát',      @CatGach, 265000,   180),
('GO003', N'Gạch ốp tường 30x60 Trắng',  N'Gạch ốp lát',      @CatGach,  95000,   610),
('TB001', N'Bồn cầu 2 khối cao cấp',     N'Thiết bị vệ sinh', @CatTB,  2450000,    35);
GO



DECLARE @Cust1 INT = (SELECT Id FROM [Customers] WHERE [CompanyName] = N'Công ty CP Xây dựng Hòa Bình');
DECLARE @Cust2 INT = (SELECT Id FROM [Customers] WHERE [CompanyName] = N'Tập đoàn Coteccons');

INSERT INTO [Invoices] ([Code], [Date], [Type], [CustomerId], [CustomerName], [Total], [Status])
VALUES
('HD260101001', '2026-07-25 09:30:00', 0, @Cust1, N'Công ty CP Xây dựng Hòa Bình', 3145000, 0),
('HD260101002', '2026-07-26 14:10:00', 0, @Cust2, N'Tập đoàn Coteccons',            795000, 0),
('NH260101001', '2026-07-27 08:00:00', 1, NULL,   N'Nhà cung cấp gạch An Phát',   9250000, 0);
GO

INSERT INTO [InvoiceItems] ([InvoiceCode], [ProductCode], [ProductName], [Quantity], [Price])
VALUES
('HD260101001', 'GO001', N'Gạch ốp lát 60x60 Vân Đá', 17, 185000),
('HD260101002', 'GO003', N'Gạch ốp tường 30x60 Trắng', 3, 95000),
('NH260101001', 'GO002', N'Gạch ốp lát 80x80 Marble', 35, 265000);
GO