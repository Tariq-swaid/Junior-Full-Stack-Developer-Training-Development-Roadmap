
/* ============================================================================
   Project:     E-Commerce & Order Fulfillment Database (Week 2)
   Script:      01-Schema-DDL.sql
   Description: Creates the database, tables, constraints, relationships,
                and indexes for order fulfillment and sales analytics.
   ============================================================================ */





   IF Db_ID(N'Week02_OrderFullfillmentdb') Is Null 
   BEGIN 
   CREATE DATABASE Week02_OrderFullfillmentDb;
   END;

   GO 
   Use Week02_OrderFullfillmentDb;
   
   GO


-- 1. Customer Table 


Create Table dbo.Customers (

CustomerID INT  IDENTITY (1,1) NOT NULL ,
FullName NVARCHAR  (120)    NOT NULL , 
Email NVARCHAR (160) NOT NULL ,
Phone NVARCHAR (30) NULL ,
City  NVARCHAR(60) NOT NULL,
CreatedAt DATETIME  NOT NULL CONSTRAINT  DF_Customers_CreatedAt DEFAULT SYSUTCDATETIME(),
CONSTRAINT PK_Customers PRIMARY KEY CLUSTERED (CustomerID),
CONSTRAINT UQ_Customers_Email UNIQUE (Email),
CONSTRAINT CK_Customers_FullName_NotEmpty CHECK (LEN(LTRIM(RTRIM(FullName))) > 0),
CONSTRAINT CK_Customers_City_NotEmpty CHECK (LEN(LTRIM(RTRIM(City))) > 0)
);
GO 

-- 2. Categories Table


CREATE TABLE dbo.Categories (
CategoryId INT IDENTITY(1,1) NOT NULL,
Name        NVARCHAR(100) NOT NULL ,
CONSTRAINT PK_Categories PRIMARY KEY CLUSTERED (CategoryId),
CONSTRAINT UQ_Categories_Name UNIQUE (Name),
CONSTRAINT CK_Categories_Name_NotEmpty CHECK (LEN(LTRIM(RTRIM(Name))) > 0)
);

-- 3. Products Table

CREATE TABLE dbo.Products (

ProductId     INT IDENTITY(1,1) NOT NULL,
CategoryId    INT               NOT NULL,
Name          NVARCHAR(150)     NOT NULL,
Sku           NVARCHAR(50)      NOT NULL,
UnitPrice     DECIMAL(10, 2)    NOT NULL,
StockQuantity INT               NOT NULL,
IsActive      BIT               NOT NULL CONSTRAINT DF_Products_IsActive DEFAULT 1,
CreatedAt     DATETIME2(0)      NOT NULL CONSTRAINT DF_Products_CreatedAt DEFAULT SYSUTCDATETIME(),

CONSTRAINT PK_Products PRIMARY KEY CLUSTERED  (ProductID),
CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryId)
REFERENCES dbo.Categories (CategoryId) 
    ON DELETE NO ACTION
    ON UPDATE NO ACTION,
    CONSTRAINT UQ_Products_Sku UNIQUE (Sku),
    CONSTRAINT CK_Products_Name_NotEmpty CHECK (LEN(LTRIM(RTRIM(Name))) > 0),
    CONSTRAINT CK_Products_UnitPrice_Positive CHECK (UnitPrice > 0),
    CONSTRAINT CK_Products_StockQuantity_NonNegative CHECK (StockQuantity >= 0)
);

GO 

-- 4. Orders Table 

CREATE TABLE dbo.Orders (
    OrderId        INT IDENTITY(1001,1) NOT NULL,
    CustomerId     INT                  NOT NULL,
    OrderDate      DATETIME2(0)         NOT NULL CONSTRAINT DF_Orders_OrderDate DEFAULT SYSUTCDATETIME(),
    Status         NVARCHAR(20)         NOT NULL CONSTRAINT DF_Orders_Status DEFAULT N'Pending',
    ShippingCity   NVARCHAR(60)         NOT NULL,
    DiscountAmount DECIMAL(10, 2)       NOT NULL CONSTRAINT DF_Orders_DiscountAmount DEFAULT 0.00,
    TotalAmount    DECIMAL(10, 2)       NOT NULL CONSTRAINT DF_Orders_TotalAmount DEFAULT 0.00,
   
   CONSTRAINT PK_Orders PRIMARY KEY CLUSTERED (OrderId),
   CONSTRAINT FK_Orders_Customers FOREIGN KEY (CustomerId)
        REFERENCES dbo.Customers (CustomerId)
        ON DELETE NO ACTION
        ON UPDATE NO ACTION,
    CONSTRAINT CK_Orders_Status CHECK (Status IN (N'Pending', N'Completed', N'Cancelled')),
    CONSTRAINT CK_Orders_ShippingCity_NotEmpty CHECK (LEN(LTRIM(RTRIM(ShippingCity))) > 0),
    CONSTRAINT CK_Orders_DiscountAmount_NonNegative CHECK (DiscountAmount >= 0),
    CONSTRAINT CK_Orders_TotalAmount_NonNegative CHECK (TotalAmount >= 0)
);
GO

-- 5. OrderItems Table (Junction / Line Items)

CREATE TABLE dbo.OrderItems
(
    OrderItemId INT IDENTITY(1,1) NOT NULL,
    OrderId     INT               NOT NULL,
    ProductId   INT               NOT NULL,
    Quantity    INT               NOT NULL,
    UnitPrice   DECIMAL(10, 2)    NOT NULL,
    LineTotal   AS (CAST(Quantity * UnitPrice AS DECIMAL(12, 2))) PERSISTED,

    CONSTRAINT PK_OrderItems PRIMARY KEY CLUSTERED (OrderItemId),
    CONSTRAINT FK_OrderItems_Orders FOREIGN KEY (OrderId)
        REFERENCES dbo.Orders (OrderId)
        ON DELETE CASCADE
        ON UPDATE NO ACTION,
    CONSTRAINT FK_OrderItems_Products FOREIGN KEY (ProductId)
        REFERENCES dbo.Products (ProductId)
        ON DELETE NO ACTION
        ON UPDATE NO ACTION,
    CONSTRAINT UQ_OrderItems_Order_Product UNIQUE (OrderId, ProductId),
    CONSTRAINT CK_OrderItems_Quantity_Positive CHECK (Quantity > 0),
    CONSTRAINT CK_OrderItems_UnitPrice_Positive CHECK (UnitPrice > 0)
);
GO

-- 6. OrderStatusHistory Table (Audit Trail)
CREATE TABLE dbo.OrderStatusHistory
(
    HistoryId INT IDENTITY(1,1) NOT NULL,
    OrderId   INT               NOT NULL,
    OldStatus NVARCHAR(20)      NULL,
    NewStatus NVARCHAR(20)      NOT NULL,
    ChangedAt DATETIME2(0)      NOT NULL CONSTRAINT DF_OrderStatusHistory_ChangedAt DEFAULT SYSUTCDATETIME(),
    Notes     NVARCHAR(250)     NULL,

    CONSTRAINT PK_OrderStatusHistory PRIMARY KEY CLUSTERED (HistoryId),
    CONSTRAINT FK_OrderStatusHistory_Orders FOREIGN KEY (OrderId)
        REFERENCES dbo.Orders (OrderId)
        ON DELETE CASCADE
        ON UPDATE NO ACTION,
    CONSTRAINT CK_OrderStatusHistory_NewStatus CHECK (NewStatus IN (N'Pending', N'Completed', N'Cancelled'))
);
GO

-- Indexes for Foreign Keys & Common Query Filters
CREATE NONCLUSTERED INDEX IX_Products_CategoryId ON dbo.Products (CategoryId);
CREATE NONCLUSTERED INDEX IX_Orders_CustomerId ON dbo.Orders (CustomerId);
CREATE NONCLUSTERED INDEX IX_Orders_Status_OrderDate ON dbo.Orders (Status, OrderDate DESC);
CREATE NONCLUSTERED INDEX IX_OrderItems_ProductId ON dbo.OrderItems (ProductId);
CREATE NONCLUSTERED INDEX IX_OrderStatusHistory_OrderId ON dbo.OrderStatusHistory (OrderId);
GO