# Week 2 — SQL Server Database Development: E-Commerce & Order Fulfillment

A relational database project built with **SQL Server (T-SQL)** modeling an e-commerce and order fulfillment workflow, focusing on data integrity, relational constraints, reporting queries, stored procedures, and atomic transactions (`ACID`).

---

## Project Structure

```text
Week-02/
├── README.md
└── sql-scripts/
    ├── 01-Schema-DDL.sql
    ├── 02-Seed-Data.sql
    ├── 03-CRUD-and-Queries.sql
    ├── 04-Stored-Procedures.sql
    └── 05-Transactions.sql





Core Schema & Relationships
Customers: Stores customer profiles (CustomerId, FullName, Email, Phone, City, CreatedAt) with a UNIQUE constraint on Email and non-empty CHECK constraints.

Categories: Stores product categories (CategoryId, Name) with a UNIQUE constraint on Name.

Products: Stores catalog items (ProductId, CategoryId, Name, Sku, UnitPrice, StockQuantity, IsActive, CreatedAt) linked to Categories, using DECIMAL(10, 2) for currency accuracy and CHECK constraints to prevent negative prices or stock.

Orders: Tracks customer orders (OrderId, CustomerId, OrderDate, Status, ShippingCity, DiscountAmount, TotalAmount) with allowed statuses (Pending, Completed, Cancelled).

OrderItems: Junction table linking Orders and Products (OrderItemId, OrderId, ProductId, Quantity, UnitPrice, LineTotal), preserving historical UnitPrice at order time and computing LineTotal (PERSISTED).

OrderStatusHistory: Audit trail (HistoryId, OrderId, OldStatus, NewStatus, ChangedAt, Notes) recording order status transitions.

Execution Order
Run the scripts sequentially inside SQL Server Management Studio (SSMS) against Week02_OrderFulfillmentDb:

01-Schema-DDL.sql: Creates the database, tables, primary/foreign keys, CHECK/UNIQUE constraints, and nonclustered indexes.

02-Seed-Data.sql: Populates idempotent sample data across categories, products, customers, orders, line items, and status history.

03-CRUD-and-Queries.sql: Demonstrates INSERT, SELECT, UPDATE, and DELETE operations alongside analytical queries (INNER JOIN, LEFT JOIN, GROUP BY, HAVING, and CTE).

04-Stored-Procedures.sql: Implements reusable stored procedures (sp_CreateCustomer, sp_UpdateProductStock, sp_GetCustomerOrderSummary, sp_CancelOrder) with validation and TRY...CATCH error handling.

05-Transactions.sql: Defines dbo.OrderItemInputType and dbo.sp_PlaceOrder to execute order creation, stock deduction, and history logging atomically with BEGIN TRANSACTION, COMMIT TRANSACTION, and ROLLBACK TRANSACTION on failure.

Queries Overview (03-CRUD-and-Queries.sql)
Q1 — CRUD Operations (INSERT, SELECT, UPDATE, DELETE): Adds a test record (INSERT), queries active catalog items and stock (SELECT), updates specific fields safely with WHERE conditions (UPDATE), and removes test data cleanly (DELETE).

Q2 — Customer Order Details (INNER JOIN): Joins Customers, Orders, OrderItems, and Products to display customer details, order status, ordered products, quantities, historical unit prices, and line totals.

Q3 — Products Never Ordered (LEFT JOIN + IS NULL): Uses a LEFT JOIN from Products to OrderItems and filters WHERE oi.OrderItemId IS NULL to identify products with zero order history.

Q4 — Category Revenue & Sales Summary (GROUP BY + HAVING): Aggregates revenue and distinct order counts by category while excluding Cancelled orders, using HAVING to filter categories above a revenue threshold.

Q5 — Top Spending Customers (CTE): Uses a Common Table Expression (WITH) to compute total spending and order counts per customer before ranking top spenders cleanly.




```
