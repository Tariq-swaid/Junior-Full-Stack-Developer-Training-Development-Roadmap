/* ============================================================================
   Project:     E-Commerce & Order Fulfillment Database (Week 2)
   Script:      03-CRUD-and-Queries.sql
   Description: Demonstrates core CRUD operations (Create, Read, Update, Delete)
                and analytical queries using JOINs, aggregations, HAVING, and CTEs.
   ============================================================================ */



   -- ============================================================================
-- PART 1: CRUD OPERATIONS
-- ============================================================================

-- 1.1 CREATE (Insert a test customer, then clean it up in the DELETE step)


IF NOT EXISTS (SELECT 1 FROM dbo.Customers WHERE Email = N'test@Customer@example.com')
BEGIN
    INSERT INTO dbo.Customers (FullName, Email,Phone,City)
    VALUES (N'Test Customer ', N'test@Customer@example.com',N'0790000000',N'Amman');
END ; 
GO 

-- 1.2 READ (Fetch active products with their category name)

SELECT 
p.ProductId,
p.Sku,
p.Name        AS ProductName,
c.Name        AS CategoryName,
p.UnitPrice,
p.StockQuantity
FROM dbo.Products p 
INNER JOIN dbo.Categories c ON p.CategoryId = c.CategoryId
WHERE p.IsActive =1 
ORDER BY c.Name , P.Name;
GO 

-- 1.3 UPDATE (Adjust stock for a specific product safely)
UPDATE dbo.Products
SET StockQuantity = StockQuantity + 5
WHERE Sku = N'HOME-LAMP-02';

SELECT ProductId, Name, Sku, StockQuantity
FROM dbo.Products
WHERE Sku = N'HOME-LAMP-02';
GO

-- 1.4 DELETE (Delete only the temporary test customer that has no orders)
DELETE FROM dbo.Customers
WHERE Email = N'test.customer@example.com'
  AND NOT EXISTS (
      SELECT 1 FROM dbo.Orders o WHERE o.CustomerId = dbo.Customers.CustomerId
  );
GO


-- ============================================================================
-- PART 2: JOINS, AGGREGATIONS & REPORTING QUERIES
-- ============================================================================

-- 2.1 Order Line Items Detail (Multi-table INNER JOIN)


SELECT
    o.OrderId,
    o.OrderDate,
    o.Status,
    o.ShippingCity,
    cu.FullName   AS CustomerName,
    p.Name        AS ProductName,
    oi.Quantity,
    oi.UnitPrice,
    oi.LineTotal
    FROM dbo.Orders o 
    INNER JOIN dbo.Customers cu ON o.CustomerId = cu.CustomerID
    INNER JOIN dbo.OrderItems oi ON o.OrderId    = oi.OrderId
    INNER JOIN dbo.Products p    ON oi.ProductId = p.ProductId
    ORDER BY o.OrderId, oi.OrderItemId;
GO 

-- 2.2 All Customers & Their Order Count / Total Completed Spend (LEFT JOIN)

SELECT 
cu.CustomerID,
cu.FullName,
COUNT(o.OrderID) AS TotalOrdersCount,
COALESCE(SUM(CASE WHEN o.Status = N'Completed' THEN o.TotalAmount ELSE 0 END), 0.00) AS CompletedSpend
FROM dbo.Customers cu
LEFT JOIN dbo.Orders o ON cu.CustomerId = o.CustomerId
GROUP BY cu.CustomerId, cu.FullName, cu.City
ORDER BY CompletedSpend DESC, cu.FullName;
GO


-- 2.3 Completed Revenue by Shipping City (GROUP BY + HAVING)

SELECT
    ShippingCity,
    COUNT(*)           AS CompletedOrdersCount,
    SUM(TotalAmount)   AS TotalRevenue,
    AVG(TotalAmount)   AS AverageOrderValue
FROM dbo.Orders
WHERE Status = N'Completed'
GROUP BY ShippingCity
HAVING SUM(TotalAmount) >= 50.00
ORDER BY TotalRevenue DESC;
GO

-- 2.4 Top Selling Products by Quantity Sold (Completed & Pending Orders)


SELECT
    p.ProductId,
    p.Sku,
    p.Name                 AS ProductName,
    SUM(oi.Quantity)       AS TotalUnitsSold,
    SUM(oi.LineTotal)      AS GrossItemRevenue
FROM dbo.OrderItems oi
INNER JOIN dbo.Orders o   ON oi.OrderId   = o.OrderId
INNER JOIN dbo.Products p ON oi.ProductId = p.ProductId
WHERE o.Status IN (N'Completed', N'Pending')
GROUP BY p.ProductId, p.Sku, p.Name
ORDER BY TotalUnitsSold DESC, GrossItemRevenue DESC;
GO


-- 2.5 Top Spenders CTE (Completed Orders Only)


WITH CustomerCompletedSpend AS (
    SELECT
        cu.CustomerId,
        cu.FullName,
        cu.City,
        COUNT(o.OrderId) AS CompletedOrders,
        SUM(o.TotalAmount) AS TotalSpent
    FROM dbo.Customers cu
    INNER JOIN dbo.Orders o ON cu.CustomerId = o.CustomerId
    WHERE o.Status = N'Completed'
    GROUP BY cu.CustomerId, cu.FullName, cu.City
)
SELECT
    CustomerId,
    FullName,
    City,
    CompletedOrders,
    TotalSpent
FROM CustomerCompletedSpend
ORDER BY TotalSpent DESC;
GO