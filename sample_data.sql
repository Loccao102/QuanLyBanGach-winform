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

-- ================== KHÁCH HÀNG (5) ==================
INSERT INTO [Customers] ([CompanyName], [TaxCode], [Address], [ContactPerson], [Phone])
VALUES
(N'Công ty CP Xây dựng Hòa Bình',              '0301234567', N'234 Điện Biên Phủ, TP.HCM',         N'Nguyễn Văn A',  '0901234567'),
(N'Tập đoàn Coteccons',                        '0309876543', N'123 Lê Duẩn, Hà Nội',               N'Trần Thị B',    '0987654321'),
(N'Công ty TNHH Xây dựng Delta',               '0312345678', N'56 Nguyễn Trãi, Đà Nẵng',           N'Lê Văn C',      '0912345678'),
(N'Công ty CP Đầu tư Xây dựng Central',        '0323456789', N'89 Trường Chinh, Cần Thơ',          N'Phạm Thị D',    '0923456789'),
(N'Công ty TNHH Vật liệu xây dựng Miền Nam',   '0334567890', N'12 Quang Trung, Bình Dương',        N'Hoàng Văn E',   '0934567890');
GO

-- ================== DANH MỤC (5) ==================
INSERT INTO [Categories] ([Name])
VALUES
(N'Gạch ốp lát'),
(N'Thiết bị vệ sinh'),
(N'Sơn nước'),
(N'Vật liệu xây dựng'),
(N'Phụ kiện nội thất');
GO

DECLARE @CatGach INT = (SELECT Id FROM [Categories] WHERE [Name] = N'Gạch ốp lát');
DECLARE @CatTB   INT = (SELECT Id FROM [Categories] WHERE [Name] = N'Thiết bị vệ sinh');
DECLARE @CatSon  INT = (SELECT Id FROM [Categories] WHERE [Name] = N'Sơn nước');
DECLARE @CatVL   INT = (SELECT Id FROM [Categories] WHERE [Name] = N'Vật liệu xây dựng');
DECLARE @CatPK   INT = (SELECT Id FROM [Categories] WHERE [Name] = N'Phụ kiện nội thất');

-- ================== SẢN PHẨM (20) ==================
INSERT INTO [Products] ([Code], [Name], [Category], [CategoryId], [Price], [Stock])
VALUES
-- Gạch ốp lát
('GO001', N'Gạch ốp lát 60x60 Vân Đá',        N'Gạch ốp lát',        @CatGach,  185000,  420),
('GO002', N'Gạch ốp lát 80x80 Marble',        N'Gạch ốp lát',        @CatGach,  265000,  180),
('GO003', N'Gạch ốp tường 30x60 Trắng',       N'Gạch ốp lát',        @CatGach,   95000,  610),
('GO004', N'Gạch lát nền 40x40 Chống trơn',   N'Gạch ốp lát',        @CatGach,   78000,  500),

-- Thiết bị vệ sinh
('TB001', N'Bồn cầu 2 khối cao cấp',          N'Thiết bị vệ sinh',   @CatTB,   2450000,   35),
('TB002', N'Lavabo treo tường sứ trắng',      N'Thiết bị vệ sinh',   @CatTB,    950000,   60),
('TB003', N'Vòi sen tắm đứng inox',           N'Thiết bị vệ sinh',   @CatTB,   1350000,   45),
('TB004', N'Bồn tắm nằm Acrylic 1.7m',        N'Thiết bị vệ sinh',   @CatTB,   5200000,   12),

-- Sơn nước
('SN001', N'Sơn nội thất Dulux 5L',           N'Sơn nước',           @CatSon,   780000,  150),
('SN002', N'Sơn ngoại thất chống thấm 18L',   N'Sơn nước',           @CatSon,  1650000,   80),
('SN003', N'Sơn lót chống kiềm 5L',           N'Sơn nước',           @CatSon,   420000,  200),
('SN004', N'Sơn chống rỉ kim loại 3L',        N'Sơn nước',           @CatSon,   350000,  130),

-- Vật liệu xây dựng
('VL001', N'Xi măng Hà Tiên PCB40 (bao 50kg)',N'Vật liệu xây dựng',  @CatVL,     95000,  800),
('VL002', N'Cát xây dựng (m3)',               N'Vật liệu xây dựng',  @CatVL,    320000,  300),
('VL003', N'Thép xây dựng phi 10 (cây 11.7m)',N'Vật liệu xây dựng',  @CatVL,    145000,  400),
('VL004', N'Gạch xây tuynel 2 lỗ (viên)',     N'Vật liệu xây dựng',  @CatVL,      1200, 20000),

-- Phụ kiện nội thất
('PK001', N'Tay nắm cửa inox cao cấp',        N'Phụ kiện nội thất',  @CatPK,    185000,  220),
('PK002', N'Bản lề cửa thủy lực',             N'Phụ kiện nội thất',  @CatPK,     95000,  300),
('PK003', N'Khóa cửa điện tử vân tay',        N'Phụ kiện nội thất',  @CatPK,   2850000,   25),
('PK004', N'Ke góc kệ trang trí inox',        N'Phụ kiện nội thất',  @CatPK,     65000,  400);
GO


--DECLARE @Cust1 INT = (SELECT Id FROM [Customers] WHERE [CompanyName] = N'Công ty CP Xây dựng Hòa Bình');
--DECLARE @Cust2 INT = (SELECT Id FROM [Customers] WHERE [CompanyName] = N'Tập đoàn Coteccons');

--INSERT INTO [Invoices] ([Code], [Date], [Type], [CustomerId], [CustomerName], [Total], [Status])
--VALUES
--('HD260101001', '2026-07-25 09:30:00', 0, @Cust1, N'Công ty CP Xây dựng Hòa Bình', 3145000, 0),
--('HD260101002', '2026-07-26 14:10:00', 0, @Cust2, N'Tập đoàn Coteccons',            795000, 0),
--('NH260101001', '2026-07-27 08:00:00', 1, NULL,   N'Nhà cung cấp gạch An Phát',   9250000, 0);
--GO

--INSERT INTO [InvoiceItems] ([InvoiceCode], [ProductCode], [ProductName], [Quantity], [Price])
--VALUES
--('HD260101001', 'GO001', N'Gạch ốp lát 60x60 Vân Đá', 17, 185000),
--('HD260101002', 'GO003', N'Gạch ốp tường 30x60 Trắng', 3, 95000),
--('NH260101001', 'GO002', N'Gạch ốp lát 80x80 Marble', 35, 265000);
--GO