/* ============================================================================
   Project:     E-Commerce & Order Fulfillment Database (Week 2)
   Script:      02-Seed-Data.sql
   Description: Inserts realistic sample data across Categories, Products,
                Customers, Orders, OrderItems, and OrderStatusHistory.
                Idempotent so it can be re-run safely during testing.
   ============================================================================ */


   USE Week02_OrderFullfillmentDb; 
GO

-- 1. Categories
IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE Name = N'Electronics')
BEGIN
    INSERT INTO dbo.Categories (Name)
    VALUES
        (N'Electronics'),
        (N'Accessories'),
        (N'Home & Office'),
        (N'Apparel');
END;
GO

-- 2. Products 
IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE Sku = N'ELEC-KEYB-01')
BEGIN 
DECLARE @CatElectronics INT = (SELECT CategoryId FROM dbo.Categories WHERE Name = N'Electronics');
DECLARE @CatAccessories INT = (SELECT CategoryId FROM dbo.Categories WHERE Name = N'Accessories');
DECLARE @CatHomeOffice  INT = (SELECT CategoryId FROM dbo.Categories WHERE Name = N'Home & Office');
DECLARE @CatApparel     INT = (SELECT CategoryId FROM dbo.Categories WHERE Name = N'Apparel');

INSERT INTO dbo.Products (CategoryId, Name, Sku, UnitPrice, StockQuantity, IsActive)
    VALUES
        (@CatElectronics, N'Mechanical Keyboard',     N'ELEC-KEYB-01', 65.00, 25, 1),
        (@CatElectronics, N'Wireless Gaming Mouse',   N'ELEC-MOUS-02', 40.00, 40, 1),
        (@CatAccessories, N'USB-C Hub 7-in-1',        N'ACCS-HUB7-01', 35.00, 30, 1),
        (@CatHomeOffice,  N'Ergonomic Laptop Stand',  N'HOME-STND-01', 28.00, 15, 1),
        (@CatHomeOffice,  N'LED Desk Lamp',           N'HOME-LAMP-02', 22.00,  8, 1),
        (@CatApparel,     N'Everyday Cotton Hoodie',  N'APPR-HOOD-01', 30.00, 50, 1),
        (@CatApparel,     N'Classic Running Cap',     N'APPR-CAP0-02', 12.00,  0, 1); -- Out of stock for testing
END;
GO

-- 3. Customers 

IF NOT EXISTS (SELECT 1 FROM dbo.Customers WHERE Email = N'tariq.swaid@example.com')
BEGIN
    INSERT INTO dbo.Customers (FullName, Email, Phone, City)
    VALUES
        (N'Tariq Swaid',    N'tariq.swaid@example.com',  N'0797271355', N'Amman'),
        (N'Lina Haddad',    N'lina.haddad@example.com',  N'0791112233', N'Irbid'),
        (N'Omar Mansour',   N'omar.mansour@example.com', N'0784445566', N'Amman'),
        (N'Sara Al-Khatib', N'sara.khatib@example.com',  N'0779998877', N'Zarqa'),
        (N'Zaid Nabulsi',   N'zaid.nabulsi@example.com', N'0795551212', N'Aqaba'),
        (N'Rami Khasawneh', N'rami.kh@example.com',      N'0781239876', N'Amman'); -- Customer with no orders yet
END;
GO

-- 4. Orders, OrderItems & OrderStatusHistory 
IF NOT EXISTS (SELECT 1 FROM dbo.Orders)
BEGIN
    DECLARE @CustTariq INT = (SELECT CustomerId FROM dbo.Customers WHERE Email = N'tariq.swaid@example.com');
    DECLARE @CustLina  INT = (SELECT CustomerId FROM dbo.Customers WHERE Email = N'lina.haddad@example.com');
    DECLARE @CustOmar  INT = (SELECT CustomerId FROM dbo.Customers WHERE Email = N'omar.mansour@example.com');
    DECLARE @CustSara  INT = (SELECT CustomerId FROM dbo.Customers WHERE Email = N'sara.khatib@example.com');
    DECLARE @CustZaid  INT = (SELECT CustomerId FROM dbo.Customers WHERE Email = N'zaid.nabulsi@example.com');

    DECLARE @ProdKeyboard INT = (SELECT ProductId FROM dbo.Products WHERE Sku = N'ELEC-KEYB-01');
    DECLARE @ProdMouse    INT = (SELECT ProductId FROM dbo.Products WHERE Sku = N'ELEC-MOUS-02');
    DECLARE @ProdHub      INT = (SELECT ProductId FROM dbo.Products WHERE Sku = N'ACCS-HUB7-01');
    DECLARE @ProdStand    INT = (SELECT ProductId FROM dbo.Products WHERE Sku = N'HOME-STND-01');
    DECLARE @ProdLamp     INT = (SELECT ProductId FROM dbo.Products WHERE Sku = N'HOME-LAMP-02');
    DECLARE @ProdHoodie   INT = (SELECT ProductId FROM dbo.Products WHERE Sku = N'APPR-HOOD-01');

    -- Order 1: Completed order in Amman (Tariq) -> 65*1 + 40*1 = 105 - 5 discount = 100.00
    INSERT INTO dbo.Orders (CustomerId, OrderDate, Status, ShippingCity, DiscountAmount, TotalAmount)
    VALUES (@CustTariq, DATEADD(HOUR, -10, SYSUTCDATETIME()), N'Completed', N'Amman', 5.00, 100.00);
    DECLARE @Order1 INT = SCOPE_IDENTITY();

    INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity, UnitPrice)
    VALUES
        (@Order1, @ProdKeyboard, 1, 65.00),
        (@Order1, @ProdMouse,    1, 40.00);

    INSERT INTO dbo.OrderStatusHistory (OrderId, OldStatus, NewStatus, ChangedAt, Notes)
    VALUES
        (@Order1, NULL,        N'Pending',   DATEADD(HOUR, -10, SYSUTCDATETIME()), N'Order created'),
        (@Order1, N'Pending',   N'Completed', DATEADD(HOUR, -9,  SYSUTCDATETIME()), N'Order fulfilled and delivered');

    -- Order 2: Completed order in Irbid (Lina) -> 35*2 = 70.00
    INSERT INTO dbo.Orders (CustomerId, OrderDate, Status, ShippingCity, DiscountAmount, TotalAmount)
    VALUES (@CustLina, DATEADD(HOUR, -8, SYSUTCDATETIME()), N'Completed', N'Irbid', 0.00, 70.00);
    DECLARE @Order2 INT = SCOPE_IDENTITY();

    INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity, UnitPrice)
    VALUES (@Order2, @ProdHub, 2, 35.00);

    INSERT INTO dbo.OrderStatusHistory (OrderId, OldStatus, NewStatus, ChangedAt, Notes)
    VALUES
        (@Order2, NULL,        N'Pending',   DATEADD(HOUR, -8, SYSUTCDATETIME()), N'Order created'),
        (@Order2, N'Pending',   N'Completed', DATEADD(HOUR, -7, SYSUTCDATETIME()), N'Order fulfilled and delivered');

    -- Order 3: Completed order in Amman (Omar) -> 28*2 + 30*2 = 56 + 60 = 116 - 16 discount = 100.00
    INSERT INTO dbo.Orders (CustomerId, OrderDate, Status, ShippingCity, DiscountAmount, TotalAmount)
    VALUES (@CustOmar, DATEADD(HOUR, -5, SYSUTCDATETIME()), N'Completed', N'Amman', 16.00, 100.00);
    DECLARE @Order3 INT = SCOPE_IDENTITY();

    INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity, UnitPrice)
    VALUES
        (@Order3, @ProdStand,  2, 28.00),
        (@Order3, @ProdHoodie, 2, 30.00);

    INSERT INTO dbo.OrderStatusHistory (OrderId, OldStatus, NewStatus, ChangedAt, Notes)
    VALUES
        (@Order3, NULL,        N'Pending',   DATEADD(HOUR, -5, SYSUTCDATETIME()), N'Order created'),
        (@Order3, N'Pending',   N'Completed', DATEADD(HOUR, -4, SYSUTCDATETIME()), N'Order fulfilled and delivered');

    -- Order 4: Cancelled order in Zarqa (Sara) -> 22*1 = 22.00
    INSERT INTO dbo.Orders (CustomerId, OrderDate, Status, ShippingCity, DiscountAmount, TotalAmount)
    VALUES (@CustSara, DATEADD(HOUR, -3, SYSUTCDATETIME()), N'Cancelled', N'Zarqa', 0.00, 22.00);
    DECLARE @Order4 INT = SCOPE_IDENTITY();

    INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity, UnitPrice)
    VALUES (@Order4, @ProdLamp, 1, 22.00);

    INSERT INTO dbo.OrderStatusHistory (OrderId, OldStatus, NewStatus, ChangedAt, Notes)
    VALUES
        (@Order4, NULL,        N'Pending',   DATEADD(HOUR, -3, SYSUTCDATETIME()), N'Order created'),
        (@Order4, N'Pending',   N'Cancelled', DATEADD(HOUR, -2, SYSUTCDATETIME()), N'Cancelled by customer request');

    -- Order 5: Pending order in Aqaba (Zaid) -> 65*1 + 35*1 = 100.00
    INSERT INTO dbo.Orders (CustomerId, OrderDate, Status, ShippingCity, DiscountAmount, TotalAmount)
    VALUES (@CustZaid, DATEADD(HOUR, -1, SYSUTCDATETIME()), N'Pending', N'Aqaba', 0.00, 100.00);
    DECLARE @Order5 INT = SCOPE_IDENTITY();

    INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity, UnitPrice)
    VALUES
        (@Order5, @ProdKeyboard, 1, 65.00),
        (@Order5, @ProdHub,      1, 35.00);

    INSERT INTO dbo.OrderStatusHistory (OrderId, OldStatus, NewStatus, ChangedAt, Notes)
    VALUES
        (@Order5, NULL, N'Pending', DATEADD(HOUR, -1, SYSUTCDATETIME()), N'Order created and awaiting fulfillment');
END;
GO

-- Quick verification counts
SELECT 'Categories'         AS TableName, COUNT(*) AS [RowCount] FROM dbo.Categories
UNION ALL
SELECT 'Products'           AS TableName, COUNT(*) AS [RowCount] FROM dbo.Products
UNION ALL
SELECT 'Customers'          AS TableName, COUNT(*) AS [RowCount] FROM dbo.Customers
UNION ALL
SELECT 'Orders'             AS TableName, COUNT(*) AS [RowCount] FROM dbo.Orders
UNION ALL
SELECT 'OrderItems'         AS TableName, COUNT(*) AS [RowCount] FROM dbo.OrderItems
UNION ALL
SELECT 'OrderStatusHistory' AS TableName, COUNT(*) AS [RowCount] FROM dbo.OrderStatusHistory;
GO