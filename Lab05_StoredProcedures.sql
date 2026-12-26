-- =========================================================================
-- BUỔI 5 - TIẾT 3: STORED PROCEDURES BÁO CÁO DOANH THU & TOP SẢN PHẨM
-- Database: VoMinhQuang_BachHoaBaTuDb
-- =========================================================================

USE [VoMinhQuang_BachHoaBaTuDb];
GO

-- 1. sp_GetRevenueByCashier: Thống kê doanh thu theo từng nhân viên thu ngân
IF OBJECT_ID('dbo.sp_GetRevenueByCashier', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetRevenueByCashier;
GO

CREATE PROCEDURE dbo.sp_GetRevenueByCashier
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CashierUsername,
        COUNT(OrderId) AS TotalOrders,
        SUM(FinalAmount) AS TotalRevenue,
        SUM(RewardPoints) AS TotalPointsAwarded
    FROM dbo.Orders
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC;
END
GO

-- 2. Bài tập mở rộng 3.1: sp_GetRevenueByDateRange (Thống kê doanh thu theo khoảng ngày)
IF OBJECT_ID('dbo.sp_GetRevenueByDateRange', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetRevenueByDateRange;
GO

CREATE PROCEDURE dbo.sp_GetRevenueByDateRange
    @FromDate DATETIME,
    @ToDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CashierUsername,
        COUNT(OrderId) AS TotalOrders,
        SUM(FinalAmount) AS TotalRevenue,
        SUM(RewardPoints) AS TotalPointsAwarded
    FROM dbo.Orders
    WHERE CreatedDate >= @FromDate AND CreatedDate <= @ToDate
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC;
END
GO

-- 3. Bài tập mở rộng 3.2: sp_GetTop5SellingProducts (Top 5 sản phẩm bán chạy nhất)
IF OBJECT_ID('dbo.sp_GetTop5SellingProducts', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetTop5SellingProducts;
GO

CREATE PROCEDURE dbo.sp_GetTop5SellingProducts
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 5
        p.ProductId,
        p.Barcode,
        p.ProductName,
        SUM(od.Quantity) AS TotalQuantitySold,
        SUM(od.LineTotal) AS TotalSalesAmount
    FROM dbo.OrderDetails od
    INNER JOIN dbo.Products p ON od.ProductId = p.ProductId
    GROUP BY p.ProductId, p.Barcode, p.ProductName
    ORDER BY TotalQuantitySold DESC, TotalSalesAmount DESC;
END
GO
