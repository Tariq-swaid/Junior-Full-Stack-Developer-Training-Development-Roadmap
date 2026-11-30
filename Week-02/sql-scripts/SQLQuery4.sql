/* ============================================================================
   Project:     E-Commerce & Order Fulfillment Database (Week 2)
   Script:      04-Stored-Procedures.sql
   Description: Reusable stored procedures for customer creation, stock updates,
                customer order summaries, and safe order cancellation with
                audit history and stock restoration.
   ============================================================================ */

USE Week02_OrderFullfillmentDb;
GO

-- 1. Create a new customer
CREATE OR ALTER PROCEDURE dbo.sp_CreateCustomer
    @FullName NVARCHAR(120),
    @Email    NVARCHAR(160),
    @Phone    NVARCHAR(30) = NULL,
    @City     NVARCHAR(60)
AS
BEGIN
    SET NOCOUNT ON;

    SET @FullName = LTRIM(RTRIM(@FullName));
    SET @Email    = LOWER(LTRIM(RTRIM(@Email)));
    SET @City     = LTRIM(RTRIM(@City));
    SET @Phone    = NULLIF(LTRIM(RTRIM(@Phone)), N'');

    IF @FullName = N'' OR @Email = N'' OR @City = N''
    BEGIN;
        THROW 50001, 'FullName, Email, and City are required.', 1;
    END;

    IF EXISTS (SELECT 1 FROM dbo.Customers WHERE LOWER(Email) = @Email)
    BEGIN;
        THROW 50002, 'A customer with this email already exists.', 1;
    END;

    BEGIN TRY
        INSERT INTO dbo.Customers (FullName, Email, Phone, City)
        VALUES (@FullName, @Email, @Phone, @City);

        DECLARE @NewCustomerId INT = CAST(SCOPE_IDENTITY() AS INT);

        SELECT
            CustomerId,
            FullName,
            Email,
            Phone,
            City,
            CreatedAt
        FROM dbo.Customers
        WHERE CustomerId = @NewCustomerId;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH;
END;
GO

-- 2. Adjust product stock quantity (positive to add, negative to deduct)
CREATE OR ALTER PROCEDURE dbo.sp_UpdateProductStock
    @ProductId      INT,
    @QuantityDelta  INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @QuantityDelta = 0
    BEGIN;
        THROW 50003, 'QuantityDelta cannot be zero.', 1;
    END;

    DECLARE @CurrentStock INT;
    SELECT @CurrentStock = StockQuantity
    FROM dbo.Products
    WHERE ProductId = @ProductId;

    IF @CurrentStock IS NULL
    BEGIN;
        THROW 50004, 'Product was not found.', 1;
    END;

    IF (@CurrentStock + @QuantityDelta) < 0
    BEGIN;
        THROW 50005, 'Insufficient stock: resulting stock quantity cannot be negative.', 1;
    END;

    BEGIN TRY
        UPDATE dbo.Products
        SET StockQuantity = StockQuantity + @QuantityDelta
        WHERE ProductId = @ProductId;

        SELECT
            ProductId,
            Sku,
            Name,
            StockQuantity,
            IsActive
        FROM dbo.Products
        WHERE ProductId = @ProductId;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH;
END;
GO

-- 3. Get order summary and total completed spend for a customer
CREATE OR ALTER PROCEDURE dbo.sp_GetCustomerOrderSummary
    @CustomerId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Customers WHERE CustomerId = @CustomerId)
    BEGIN;
        THROW 50006, 'Customer was not found.', 1;
    END;

    SELECT
        cu.CustomerId,
        cu.FullName,
        cu.Email,
        cu.City,
        COUNT(o.OrderId) AS TotalOrders,
        SUM(CASE WHEN o.Status = N'Completed' THEN 1 ELSE 0 END) AS CompletedOrders,
        SUM(CASE WHEN o.Status = N'Pending'   THEN 1 ELSE 0 END) AS PendingOrders,
        SUM(CASE WHEN o.Status = N'Cancelled' THEN 1 ELSE 0 END) AS CancelledOrders,
        COALESCE(SUM(CASE WHEN o.Status = N'Completed' THEN o.TotalAmount ELSE 0 END), 0.00) AS TotalCompletedSpend
    FROM dbo.Customers cu
    LEFT JOIN dbo.Orders o ON cu.CustomerId = o.CustomerId
    WHERE cu.CustomerId = @CustomerId
    GROUP BY cu.CustomerId, cu.FullName, cu.Email, cu.City;
END;
GO

-- 4. Cancel an order safely, restore stock, and log status history
CREATE OR ALTER PROCEDURE dbo.sp_CancelOrder
    @OrderId INT,
    @Reason  NVARCHAR(250) = N'Cancelled via sp_CancelOrder'
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @CurrentStatus NVARCHAR(20);

    SELECT @CurrentStatus = Status
    FROM dbo.Orders
    WHERE OrderId = @OrderId;

    IF @CurrentStatus IS NULL
    BEGIN;
        THROW 50007, 'Order was not found.', 1;
    END;

    IF @CurrentStatus = N'Cancelled'
    BEGIN;
        THROW 50008, 'Order is already cancelled.', 1;
    END;

    DECLARE @StartedTransaction BIT = 0;

    BEGIN TRY
        IF @@TRANCOUNT = 0
        BEGIN
            SET @StartedTransaction = 1;
            BEGIN TRANSACTION;
        END;

        -- Restore stock for items in this order
        UPDATE p
        SET p.StockQuantity = p.StockQuantity + oi.Quantity
        FROM dbo.Products p
        INNER JOIN dbo.OrderItems oi ON p.ProductId = oi.ProductId
        WHERE oi.OrderId = @OrderId;

        -- Update order status
        UPDATE dbo.Orders
        SET Status = N'Cancelled'
        WHERE OrderId = @OrderId;

        -- Record status change in audit history
        INSERT INTO dbo.OrderStatusHistory (OrderId, OldStatus, NewStatus, Notes)
        VALUES (@OrderId, @CurrentStatus, N'Cancelled', @Reason);

        IF @StartedTransaction = 1 AND @@TRANCOUNT > 0
        BEGIN
            COMMIT TRANSACTION;
        END;

        SELECT
            OrderId,
            CustomerId,
            Status,
            ShippingCity,
            DiscountAmount,
            TotalAmount
        FROM dbo.Orders
        WHERE OrderId = @OrderId;
    END TRY
    BEGIN CATCH
        IF @StartedTransaction = 1 AND @@TRANCOUNT > 0
        BEGIN
            ROLLBACK TRANSACTION;
        END;
        THROW;
    END CATCH;
END;
GO