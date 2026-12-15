-- ============================================================================
-- CSDL: MiniSupermarketDb (Hệ thống Quản lý Bán lẻ & Tồn kho Siêu thị Mini)
-- Tổng hợp từ:
--   1. Database_Schema_MiniSupermarket_DoAn.md
--   2. Bài giảng Thực hành Phụ lục - Khởi tạo 6 thực thể & Data Seeding
-- Lưu ý: Bảng Products dùng cột [Price] theo đúng Models/Product.cs & Seed Data
--        trong file Phụ lục (thay cho CostPrice, SellingPrice, Unit ở file Schema).
-- ============================================================================

IF DB_ID(N'MiniSupermarketDb') IS NULL
BEGIN
    CREATE DATABASE [MiniSupermarketDb];
END
GO

USE [MiniSupermarketDb];
GO

-- ============================================================================
-- XÓA BẢNG CŨ (NẾU CÓ) THEO THỨ TỰ KHÓA NGOẠI ĐỂ TẠO LẠI SẠCH SẼ
-- ============================================================================
DROP TABLE IF EXISTS [dbo].[OrderDetails];
DROP TABLE IF EXISTS [dbo].[Orders];
DROP TABLE IF EXISTS [dbo].[Products];
DROP TABLE IF EXISTS [dbo].[Customers];
DROP TABLE IF EXISTS [dbo].[Categories];
DROP TABLE IF EXISTS [dbo].[Users];
GO

-- ============================================================================
-- 1. BẢNG USERS (Quản lý Nhân viên & Phân quyền)
-- ============================================================================
CREATE TABLE [dbo].[Users] (
    [UserId]       INT            IDENTITY(1,1) NOT NULL,
    [Username]     NVARCHAR(50)   NOT NULL,
    [PasswordHash] NVARCHAR(MAX)  NOT NULL,
    [FullName]     NVARCHAR(100)  NOT NULL,
    [Role]         NVARCHAR(50)   NOT NULL,
    [IsActive]     BIT            NOT NULL CONSTRAINT [DF_Users_IsActive] DEFAULT (1),

    CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED ([UserId] ASC),
    CONSTRAINT [UQ_Users_Username] UNIQUE NONCLUSTERED ([Username] ASC)
);
GO

-- ============================================================================
-- 2. BẢNG CATEGORIES (Quản lý Nhóm hàng)
-- ============================================================================
CREATE TABLE [dbo].[Categories] (
    [CategoryId]   INT            IDENTITY(1,1) NOT NULL,
    [CategoryName] NVARCHAR(100)  NOT NULL,
    [Description]  NVARCHAR(255)  NULL,

    CONSTRAINT [PK_Categories] PRIMARY KEY CLUSTERED ([CategoryId] ASC),
    CONSTRAINT [UQ_Categories_CategoryName] UNIQUE NONCLUSTERED ([CategoryName] ASC)
);
GO

-- ============================================================================
-- 3. BẢNG PRODUCTS (Quản lý Hàng hóa & Tồn kho)
-- ============================================================================
CREATE TABLE [dbo].[Products] (
    [ProductId]     INT            IDENTITY(1,1) NOT NULL,
    [Barcode]       VARCHAR(50)    NOT NULL,
    [ProductName]   NVARCHAR(150)  NOT NULL,
    [Price]         DECIMAL(18, 2) NOT NULL,
    [StockQuantity] INT            NOT NULL,
    [CategoryId]    INT            NOT NULL,

    CONSTRAINT [PK_Products] PRIMARY KEY CLUSTERED ([ProductId] ASC),
    CONSTRAINT [UQ_Products_Barcode] UNIQUE NONCLUSTERED ([Barcode] ASC),
    CONSTRAINT [CK_Products_Price] CHECK ([Price] >= 0),
    CONSTRAINT [CK_Products_StockQuantity] CHECK ([StockQuantity] >= 0),
    CONSTRAINT [FK_Products_Categories_CategoryId] FOREIGN KEY ([CategoryId])
        REFERENCES [dbo].[Categories] ([CategoryId])
        ON DELETE NO ACTION
);
GO

-- ============================================================================
-- 4. BẢNG CUSTOMERS (Quản lý Khách hàng thân thiết)
-- ============================================================================
CREATE TABLE [dbo].[Customers] (
    [CustomerId]     INT            IDENTITY(1,1) NOT NULL,
    [CustomerName]   NVARCHAR(100)  NOT NULL,
    [PhoneNumber]    VARCHAR(15)    NOT NULL,
    [Address]        NVARCHAR(200)  NULL,
    [RewardPoints]   INT            NOT NULL CONSTRAINT [DF_Customers_RewardPoints] DEFAULT (0),
    [MembershipRank] NVARCHAR(50)   NOT NULL CONSTRAINT [DF_Customers_MembershipRank] DEFAULT (N'Chuẩn'),

    CONSTRAINT [PK_Customers] PRIMARY KEY CLUSTERED ([CustomerId] ASC),
    CONSTRAINT [UQ_Customers_PhoneNumber] UNIQUE NONCLUSTERED ([PhoneNumber] ASC)
);
GO

-- ============================================================================
-- 5. BẢNG ORDERS (Quản lý Hóa đơn bán hàng)
-- ============================================================================
CREATE TABLE [dbo].[Orders] (
    [OrderId]         INT            IDENTITY(1,1) NOT NULL,
    [OrderCode]       VARCHAR(50)    NOT NULL,
    [CreatedDate]     DATETIME       NOT NULL CONSTRAINT [DF_Orders_CreatedDate] DEFAULT (GETDATE()),
    [CustomerId]      INT            NOT NULL,
    [CashierUsername] NVARCHAR(50)   NOT NULL,
    [TotalItems]      INT            NOT NULL,
    [FinalAmount]     DECIMAL(18, 2) NOT NULL,
    [RewardPoints]    INT            NOT NULL CONSTRAINT [DF_Orders_RewardPoints] DEFAULT (0),

    CONSTRAINT [PK_Orders] PRIMARY KEY CLUSTERED ([OrderId] ASC),
    CONSTRAINT [UQ_Orders_OrderCode] UNIQUE NONCLUSTERED ([OrderCode] ASC),
    CONSTRAINT [FK_Orders_Customers_CustomerId] FOREIGN KEY ([CustomerId])
        REFERENCES [dbo].[Customers] ([CustomerId])
        ON DELETE NO ACTION
);
GO

-- ============================================================================
-- 6. BẢNG ORDERDETAILS (Chi tiết Hóa đơn bán hàng)
-- ============================================================================
CREATE TABLE [dbo].[OrderDetails] (
    [OrderDetailId] INT            IDENTITY(1,1) NOT NULL,
    [OrderId]       INT            NOT NULL,
    [ProductId]     INT            NOT NULL,
    [Quantity]      INT            NOT NULL,
    [UnitPrice]     DECIMAL(18, 2) NOT NULL,
    [LineTotal]     DECIMAL(18, 2) NOT NULL,

    CONSTRAINT [PK_OrderDetails] PRIMARY KEY CLUSTERED ([OrderDetailId] ASC),
    CONSTRAINT [CK_OrderDetails_Quantity] CHECK ([Quantity] > 0),
    CONSTRAINT [FK_OrderDetails_Orders_OrderId] FOREIGN KEY ([OrderId])
        REFERENCES [dbo].[Orders] ([OrderId])
        ON DELETE CASCADE,
    CONSTRAINT [FK_OrderDetails_Products_ProductId] FOREIGN KEY ([ProductId])
        REFERENCES [dbo].[Products] ([ProductId])
        ON DELETE NO ACTION
);
GO

-- ============================================================================
-- DATA SEEDING (DỮ LIỆU MẪU CHUẨN THEO FILE PHỤ LỤC)
-- ============================================================================

-- 1. Users (15 dòng)
SET IDENTITY_INSERT [dbo].[Users] ON;
INSERT INTO [dbo].[Users] ([UserId], [Username], [PasswordHash], [FullName], [Role], [IsActive]) VALUES
(1,  N'admin',       N'admin@123',   N'Nguyễn Quản Trị',         N'Admin',     1),
(2,  N'manager01',   N'manager@123', N'Trần Cửa Hàng Trưởng',    N'Admin',     1),
(3,  N'cashier01',   N'cashier@123', N'Lê Thu Ngân 1',           N'Cashier',   1),
(4,  N'cashier02',   N'cashier@123', N'Phạm Thu Ngân 2',         N'Cashier',   1),
(5,  N'cashier03',   N'cashier@123', N'Hoàng Thu Ngân 3',        N'Cashier',   1),
(6,  N'cashier04',   N'cashier@123', N'Vũ Thu Ngân 4',           N'Cashier',   1),
(7,  N'cashier05',   N'cashier@123', N'Đỗ Thu Ngân 5',           N'Cashier',   1),
(8,  N'cashier06',   N'cashier@123', N'Ngô Thu Ngân 6',          N'Cashier',   1),
(9,  N'cashier07',   N'cashier@123', N'Bùi Thu Ngân 7',          N'Cashier',   1),
(10, N'warehouse01', N'wh@123',      N'Đặng Thủ Kho 1',          N'Warehouse', 1),
(11, N'warehouse02', N'wh@123',      N'Trương Thủ Kho 2',        N'Warehouse', 1),
(12, N'warehouse03', N'wh@123',      N'Lý Kiểm Kê',              N'Warehouse', 1),
(13, N'cashier08',   N'cashier@123', N'Mai Thu Ngân 8',          N'Cashier',   1),
(14, N'cashier09',   N'cashier@123', N'Dương Thu Ngân 9',        N'Cashier',   1),
(15, N'staff_lock',  N'lock@123',    N'Hồ Nhân Viên Nghỉ Việc',  N'Cashier',   0);
SET IDENTITY_INSERT [dbo].[Users] OFF;
GO

-- 2. Categories (15 dòng)
SET IDENTITY_INSERT [dbo].[Categories] ON;
INSERT INTO [dbo].[Categories] ([CategoryId], [CategoryName], [Description]) VALUES
(1,  N'Bánh kẹo & Đồ ăn vặt',       N'Snack khoai tây, bánh quy bơ, kẹo trái cây'),
(2,  N'Nước giải khát & Trà',        N'Nước ngọt lon, nước khoáng thiên nhiên, trà xanh đóng chai'),
(3,  N'Sữa & Sản phẩm từ sữa',       N'Sữa tươi tiệt trùng, sữa đặc, sữa chua ăn, phô mai lát'),
(4,  N'Mì gói & Thực phẩm ăn liền',  N'Mì ăn liền, hủ tiếu, phở khô, cháo gói dinh dưỡng'),
(5,  N'Gia vị & Dầu ăn',             N'Nước mắm cá cơm, hạt nêm, dầu ăn nguyên chất, muối i-ốt'),
(6,  N'Đồ hộp & Chế biến sẵn',       N'Cá hộp sốt cà, thịt heo hầm hộp, pate gan, xúc xích ăn liền'),
(7,  N'Hóa phẩm tẩy rửa',            N'Nước giặt xả, nước lau sàn nhà, nước rửa chén, bột tẩy'),
(8,  N'Chăm sóc cá nhân',            N'Dầu gội đầu, sữa tắm dưỡng ẩm, kem đánh răng, xà phòng'),
(9,  N'Đồ gia dụng tiện ích',        N'Màng bọc thực phẩm, túi rác sinh học, khăn giấy rút, pin tiểu'),
(10, N'Rau củ tươi sạch',            N'Cà chua bi, rau cải xanh, khoai tây, cà rốt Đà Lạt'),
(11, N'Thịt tươi & Thủy sản',        N'Thịt ba chỉ heo, ức gà phi lê, cá phi lê tươi sống'),
(12, N'Thực phẩm đông lạnh',         N'Bánh bao nhân thịt, há cảo hấp, cá viên, bò viên chiên'),
(13, N'Cà phê & Ngũ cốc',            N'Cà phê hòa tan 3in1, bột yến mạch, bột ngũ cốc dinh dưỡng'),
(14, N'Văn phòng phẩm mini',         N'Bút bi bấm, vở viết học sinh, kéo cắt giấy văn phòng'),
(15, N'Vật tư đóng gói POS',         N'Bao xốp quầy thu ngân, giấy in bill nhiệt k80, tem dán nhãn');
SET IDENTITY_INSERT [dbo].[Categories] OFF;
GO

-- 3. Products (20 dòng)
SET IDENTITY_INSERT [dbo].[Products] ON;
INSERT INTO [dbo].[Products] ([ProductId], [Barcode], [ProductName], [Price], [StockQuantity], [CategoryId]) VALUES
(1,  '893456789001', N'Snack Khoai Tây O''Star Gói 60g',                12500.00,  150, 1),
(2,  '893456789002', N'Bánh Quy Bơ Danisa Hộp Thiếc 454g',             135000.00, 40,  1),
(3,  '893456789003', N'Kẹo Dẻo Chupa Chups Hương Trái Cây 90g',        15000.00,  120, 1),
(4,  '893456789004', N'Bánh Chocopie Orion Hộp 12 Cái',                54000.00,  60,  1),
(5,  '893456789005', N'Nước Ngọt Coca Cola Lon 320ml',                 10000.00,  320, 2),
(6,  '893456789006', N'Nước Khoáng Thiên Nhiên Lavie Chai 500ml',      6000.00,   200, 2),
(7,  '893456789007', N'Trà Xanh Không Độ Chai 455ml',                  11000.00,  180, 2),
(8,  '893456789008', N'Nước Tăng Lực Red Bull Lon 250ml',              14500.00,  150, 2),
(9,  '893456789009', N'Sữa Tươi Tiệt Trùng Vinamilk Có Đường 1L',      34500.00,  85,  3),
(10, '893456789010', N'Phô Mai Con Bò Cười Hộp 8 Miếng',               39000.00,  60,  3),
(11, '893456789011', N'Sữa Chua Ăn Vinamilk Có Đường Lốc 4 Hộp',       28000.00,  95,  3),
(12, '893456789012', N'Sữa Đặc Có Đường Ông Thọ Lon 380g',             26000.00,  110, 3),
(13, '893456789013', N'Mì Tôm Hảo Hảo Chua Cay Gói 75g',               4500.00,   500, 4),
(14, '893456789014', N'Phở Bò Đệ Nhất Gói 68g',                        8500.00,   140, 4),
(15, '893456789015', N'Mì Trộn Tương Đen Koreno Gói 115g',             14000.00,  80,  4),
(16, '893456789016', N'Dầu Ăn Simply Nguyên Chất Can 2L',              125000.00, 45,  5),
(17, '893456789017', N'Nước Mắm Nam Ngư Đệ Nhị Chai 900ml',            30000.00,  90,  5),
(18, '893456789018', N'Hạt Nêm Knorr Từ Thịt Thăn Gói 400g',           36000.00,  75,  5),
(19, '893456789019', N'Cá Nục Sốt Cà Ba Cô Gái Hộp 155g',              19000.00,  130, 6),
(20, '893456789020', N'Nước Rửa Chén Sunlight Chanh Chai 750g',        29000.00,  80,  7);
SET IDENTITY_INSERT [dbo].[Products] OFF;
GO

-- 4. Customers (15 dòng)
SET IDENTITY_INSERT [dbo].[Customers] ON;
INSERT INTO [dbo].[Customers] ([CustomerId], [CustomerName], [PhoneNumber], [Address], [RewardPoints], [MembershipRank]) VALUES
(1,  N'Trần Văn Hoàng',     '0903123456', N'123 Lê Lợi, Quận 1, TPHCM',               120, N'Bạc'),
(2,  N'Nguyễn Thị Kim Loan','0918234567', N'45 Điện Biên Phủ, Quận Bình Thạnh, TPHCM',350, N'Vàng'),
(3,  N'Lê Minh Trí',        '0977345678', N'88 Nam Kỳ Khởi Nghĩa, Quận 3, TPHCM',     45,  N'Chuẩn'),
(4,  N'Phạm Hồng Nhung',    '0988456789', N'102 Quang Trung, Quận Gò Vấp, TPHCM',     520, N'Bạch Kim'),
(5,  N'Võ Thành Nam',       '0909567890', N'15 Phan Xích Long, Quận Phú Nhuận, TPHCM',80,  N'Chuẩn'),
(6,  N'Đỗ Thị Mỹ Duyên',    '0933678901', N'234 Hoàng Văn Thụ, Quận Tân Bình, TPHCM',210, N'Bạc'),
(7,  N'Hoàng Quốc Bảo',     '0944789012', N'312 Ba Tháng Hai, Quận 10, TPHCM',        15,  N'Chuẩn'),
(8,  N'Bùi Lan Hương',      '0966890123', N'56 Nguyễn Thị Thập, Quận 7, TPHCM',       410, N'Vàng'),
(9,  N'Đặng Tuấn Kiệt',     '0922901234', N'79 Kinh Dương Vương, Quận Bình Tân, TPHCM',95, N'Chuẩn'),
(10, N'Ngô Thanh Vân',      '0971012345', N'18 Hoàng Diệu, Quận 4, TPHCM',            650, N'Bạch Kim'),
(11, N'Trương Đình Trọng',  '0982123456', N'405 Lê Văn Khương, Quận 12, TPHCM',       30,  N'Chuẩn'),
(12, N'Lý Mỹ Lệ',           '0904234567', N'123 Long Thuận, TP. Thủ Đức, TPHCM',      180, N'Bạc'),
(13, N'Vũ Đức Thịnh',       '0915345678', N'67 Lũy Bán Bích, Quận Tân Phú, TPHCM',    290, N'Bạc'),
(14, N'Phan Bích Thủy',     '0936456789', N'142 Phạm Thế Hiển, Quận 8, TPHCM',        480, N'Vàng'),
(15, N'Dương Gia Huy',      '0977567890', N'89 An Dương Vương, Quận 5, TPHCM',        0,   N'Chuẩn');
SET IDENTITY_INSERT [dbo].[Customers] OFF;
GO

-- 5. Orders (15 dòng)
SET IDENTITY_INSERT [dbo].[Orders] ON;
INSERT INTO [dbo].[Orders] ([OrderId], [OrderCode], [CreatedDate], [CustomerId], [CashierUsername], [TotalItems], [FinalAmount], [RewardPoints]) VALUES
(1,  'HD20261001-001', '2026-10-01T08:30:00', 1,  N'cashier01', 3,  57000.00,  5),
(2,  'HD20261001-002', '2026-10-01T09:15:00', 2,  N'cashier01', 2,  145000.00, 14),
(3,  'HD20261001-003', '2026-10-01T10:00:00', 3,  N'cashier02', 10, 45000.00,  4),
(4,  'HD20261002-001', '2026-10-02T08:45:00', 4,  N'cashier02', 4,  138000.00, 13),
(5,  'HD20261002-002', '2026-10-02T11:20:00', 5,  N'cashier03', 2,  69000.00,  6),
(6,  'HD20261003-001', '2026-10-03T14:10:00', 6,  N'cashier03', 3,  53500.00,  5),
(7,  'HD20261003-002', '2026-10-03T16:40:00', 7,  N'cashier04', 5,  30000.00,  3),
(8,  'HD20261004-001', '2026-10-04T09:05:00', 8,  N'cashier04', 2,  155000.00, 15),
(9,  'HD20261004-002', '2026-10-04T13:30:00', 9,  N'cashier05', 4,  48500.00,  4),
(10, 'HD20261005-001', '2026-10-05T10:50:00', 10, N'cashier05', 6,  168000.00, 16),
(11, 'HD20261005-002', '2026-10-05T17:15:00', 11, N'cashier06', 8,  36000.00,  3),
(12, 'HD20261006-001', '2026-10-06T08:20:00', 12, N'cashier06', 2,  108000.00, 10),
(13, 'HD20261006-002', '2026-10-06T15:00:00', 13, N'cashier07', 3,  78000.00,  7),
(14, 'HD20261007-001', '2026-10-07T12:10:00', 14, N'cashier07', 1,  125000.00, 12),
(15, 'HD20261007-002', '2026-10-07T18:45:00', 15, N'cashier01', 4,  40000.00,  4);
SET IDENTITY_INSERT [dbo].[Orders] OFF;
GO

-- 6. OrderDetails (18 dòng)
SET IDENTITY_INSERT [dbo].[OrderDetails] ON;
INSERT INTO [dbo].[OrderDetails] ([OrderDetailId], [OrderId], [ProductId], [Quantity], [UnitPrice], [LineTotal]) VALUES
(1,  1,  5,  1, 10000.00,  10000.00),
(2,  1,  1,  1, 12500.00,  12500.00),
(3,  1,  9,  1, 34500.00,  34500.00),
(4,  2,  2,  1, 135000.00, 135000.00),
(5,  2,  5,  1, 10000.00,  10000.00),
(6,  3,  13, 10, 4500.00,  45000.00),
(7,  4,  9,  4, 34500.00,  138000.00),
(8,  5,  9,  1, 34500.00,  34500.00),
(9,  5,  9,  1, 34500.00,  34500.00),
(10, 6,  4,  1, 53500.00,  53500.00),
(11, 7,  6,  5, 6000.00,   30000.00),
(12, 8,  16, 1, 125000.00, 125000.00),
(13, 8,  17, 1, 30000.00,  30000.00),
(14, 9,  3,  2, 15000.00,  30000.00),
(15, 9,  7,  1, 11000.00,  11000.00),
(16, 10, 4,  2, 54000.00,  108000.00),
(17, 10, 18, 2, 30000.00,  60000.00),
(18, 14, 16, 1, 125000.00, 125000.00);
SET IDENTITY_INSERT [dbo].[OrderDetails] OFF;
GO
