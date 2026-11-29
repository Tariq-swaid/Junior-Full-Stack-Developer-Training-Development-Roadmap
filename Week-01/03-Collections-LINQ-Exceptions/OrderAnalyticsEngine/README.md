# Order & Sales Analytics Engine

A console-based order management and sales analytics application built with C# to practice Collections, LINQ queries, custom domain exceptions, and resilient error handling.

## Overview

The application simulates an e-commerce order workflow with pre-seeded sample orders, interactive order creation, FIFO queue processing, order cancellation, and real-time sales analytics powered by LINQ.

## Collections & Architecture

- **`Models/Order.cs` & `OrderStatus`:** Represents an order (`OrderId`, `CustomerName`, `City`, `Subtotal`, `DiscountAmount`, computed `Total`, `Status`, `CreatedAtUTC`) and lifecycle states (`Pending`, `Completed`, `Cancelled`).
- **`Exceptions/DomainExceptions.cs`:** Custom domain exceptions (`DomainException`, `OrderNotFoundException`, `InvalidOrderOperationException`, `InvalidPromoCodeException`) for business-rule violations.
- **`Services/OrderService.cs`:** Coordinates order creation, queue processing, cancellation, and initial seed data using appropriate collections:
  - `List<Order>`: Primary store for all orders.
  - `Dictionary<int, Order>`: Fast lookup by order ID.
  - `Dictionary<string, decimal>`: Case-insensitive promo code discounts (`SAVE10`, `VIP15`, `WELCOME20`).
  - `HashSet<string>`: Case-insensitive supported delivery cities (`Amman`, `Irbid`, `Zarqa`, `Aqaba`).
  - `Queue<Order>`: FIFO queue for processing pending orders in arrival order.
- **`Services/OrderAnalyticsService.cs`:** Computes sales summaries (`Count`, `Sum`, `Average`, `Max`), completed sales grouped by city (`GroupBy` + `OrderByDescending`), high-value order filtering (`Where`), and chronological sorting (`OrderByDescending`).
- **`Program.cs`:** Interactive console menu with `try / catch` exception handling (`DomainException`, `FormatException`, `OverflowException`) and color-coded status feedback.

## Business Rules

1. **Order Creation:** Requires a non-empty customer name, a supported city, a positive subtotal (`> 0`), and a valid promo code if provided.
2. **Queue Processing:** Dequeues the oldest pending order and marks it `Completed`; throws `InvalidOrderOperationException` if no pending orders remain.
3. **Order Cancellation:** Throws `OrderNotFoundException` for unknown IDs and `InvalidOrderOperationException` if the order is already `Completed` or `Cancelled`.
4. **Error Handling:** Domain and input errors are caught cleanly without crashing the console loop.

## How to Run

From the `Week-01` directory:

```bash
dotnet build
dotnet run --project 03-Collections-LINQ-Exceptions/OrderAnalyticsEngine/OrderAnalyticsEngine.csproj