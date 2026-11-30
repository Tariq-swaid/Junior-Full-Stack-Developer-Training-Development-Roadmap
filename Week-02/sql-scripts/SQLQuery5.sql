/* ============================================================================
   Project:     E-Commerce & Order Fulfillment Database (Week 2)
   Script:      05-Transactions.sql
   Description: Demonstrates atomic order placement using a Table-Valued
                Parameter, BEGIN TRANSACTION, COMMIT, and ROLLBACK on failure.
   ============================================================================ */

USE Week02_OrderFullfillmentDb;
GO

-- 1. Table-Valued Parameter Type for Order Line Items
IF TYPE_ID(N'dbo.OrderItemInputType') IS NULL
BEGIN;
    CREATE TYPE dbo.OrderItemInputType AS TABLE
    (
        ProductId INT NOT NULL,
        Quantity  INT NOT NULL
    );
END;
GO

-- 2. Atomic Order Placement Stored Procedure
CREATE OR ALTER PROCEDURE dbo.sp_PlaceOrder
    @CustomerId     INT,
    @ShippingCity   NVARCHAR(60),
    @DiscountAmount DECIMAL(10, 2) = 0.00,
    @Items          dbo.OrderItemInputType READONLY
AS
BEGIN;
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @ShippingCity = LTRIM(RTRIM(@ShippingCity));

    IF @ShippingCity = N''
    BEGIN;
        THROW 50010, N'ShippingCity is required.', 1;
    END;

    IF @DiscountAmount < 0
    BEGIN;
        THROW 50011, N'DiscountAmount cannot be negative.', 1;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.Customers WHERE CustomerId = @CustomerId)
    BEGIN;
        THROW 50012, N'Customer was not found.', 1;
    END;

    IF NOT EXISTS (SELECT 1 FROM @Items)
    BEGIN;
        THROW 50013, N'Order must contain at least one item.', 1;
    END;

    IF EXISTS (SELECT 1 FROM @Items WHERE Quantity <= 0)
    BEGIN;
        THROW 50014, N'All order items must have Quantity greater than zero.', 1;
    END;

    -- Aggregate duplicate ProductIds if passed in the same order request
    DECLARE @AggregatedItems TABLE
    (
        ProductId INT PRIMARY KEY,
        Quantity  INT NOT NULL
    );

    INSERT INTO @AggregatedItems (ProductId, Quantity)
    SELECT
        ProductId,
        SUM(Quantity) AS Quantity
    FROM @Items
    GROUP BY ProductId;

    BEGIN TRY;
        BEGIN TRANSACTION;

        -- Verify all products exist and are active
        IF EXISTS (
            SELECT 1
            FROM @AggregatedItems ai
            LEFT JOIN dbo.Products p ON ai.ProductId = p.ProductId
            WHERE p.ProductId IS NULL OR p.IsActive = 0
        )
        BEGIN;
            THROW 50015, N'One or more products do not exist or are inactive.', 1;
        END;

        -- Verify sufficient stock for every requested item
        IF EXISTS (
            SELECT 1
            FROM @AggregatedItems ai
            INNER JOIN dbo.Products p ON ai.ProductId = p.ProductId
            WHERE p.StockQuantity < ai.Quantity
        )
        BEGIN;
            THROW 50016, N'Insufficient stock for one or more products. Transaction rolled back.', 1;
        END;

        -- Calculate subtotal using current product prices
        DECLARE @Subtotal DECIMAL(12, 2);
        SELECT @Subtotal = SUM(CAST(ai.Quantity * p.UnitPrice AS DECIMAL(12, 2)))
        FROM @AggregatedItems ai
        INNER JOIN dbo.Products p ON ai.ProductId = p.ProductId;

        IF @DiscountAmount > @Subtotal
        BEGIN;
            THROW 50017, N'DiscountAmount cannot exceed order subtotal.', 1;
        END;

        DECLARE @TotalAmount DECIMAL(10, 2) = CAST((@Subtotal - @DiscountAmount) AS DECIMAL(10, 2));

        -- Insert Order header
        INSERT INTO dbo.Orders (CustomerId, Status, ShippingCity, DiscountAmount, TotalAmount)
        VALUES (@CustomerId, N'Pending', @ShippingCity, @DiscountAmount, @TotalAmount);

        DECLARE @NewOrderId INT = CAST(SCOPE_IDENTITY() AS INT);

        -- Insert Order line items with snapshot UnitPrice
        INSERT INTO dbo.OrderItems (OrderId, ProductId, Quantity, UnitPrice)
        SELECT
            @NewOrderId,
            ai.ProductId,
            ai.Quantity,
            p.UnitPrice
        FROM @AggregatedItems ai
        INNER JOIN dbo.Products p ON ai.ProductId = p.ProductId;

        -- Deduct stock quantities atomically
        UPDATE p
        SET p.StockQuantity = p.StockQuantity - ai.Quantity
        FROM dbo.Products p
        INNER JOIN @AggregatedItems ai ON p.ProductId = ai.ProductId;

        -- Log initial order status in history
        INSERT INTO dbo.OrderStatusHistory (OrderId, OldStatus, NewStatus, Notes)
        VALUES (@NewOrderId, NULL, N'Pending', N'Order placed via atomic sp_PlaceOrder transaction');

        COMMIT TRANSACTION;

        -- Return created order summary
        SELECT
            o.OrderId,
            o.CustomerId,
            c.FullName AS CustomerName,
            o.OrderDate,
            o.Status,
            o.ShippingCity,
            @Subtotal AS Subtotal,
            o.DiscountAmount,
            o.TotalAmount
        FROM dbo.Orders o
        INNER JOIN dbo.Customers c ON o.CustomerId = c.CustomerId
        WHERE o.OrderId = @NewOrderId;
    END TRY
    BEGIN CATCH;
        IF @@TRANCOUNT > 0
        BEGIN;
            ROLLBACK TRANSACTION;
        END;
        THROW;
    END CATCH;
END;
GO