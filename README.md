# Order Fulfillment API

A backend **ASP.NET Core Web API** for e-commerce order fulfillment built with **Entity Framework Core**, **SQL Server**, and **JWT Authentication**. It manages user authentication, product catalogs, customers, and transactional order processing with stock deduction, unit-price locking, and order status history.

---

## How Phase 3 Points Were Implemented

* **ASP.NET Core Web API:** Structured the backend around HTTP endpoints, DTOs, `appsettings.json` configuration, and middleware pipeline setup.
* **Controllers, Services, and Dependency Injection:** Kept controllers focused on HTTP requests and responses, placed business logic and database transactions inside services, and registered services and `AppDbContext` via built-in Dependency Injection.
* **Entity Framework Core:** Modeled `Users`, `Customers`, `Categories`, `Products`, `Orders`, and `OrderStatusHistory` with SQL Server migrations and relational queries.
* **REST API Development:** Implemented standard resource routes (`GET`, `POST`, `PUT`, `PATCH`, `DELETE`) with consistent HTTP status codes (`200`, `201`, `204`, `400`, `401`, `403`, `404`, `409`, `500`).
* **Authentication, Authorization, and JWT:** Added user registration and login backed by SQL Server, hashed passwords with `PasswordHasher<User>`, issued JWT Bearer tokens, and restricted sensitive endpoints by role (`[Authorize]` / `[Authorize(Roles = "Admin")]`).
* **API Validation and Error Handling:** Validated incoming DTOs with `DataAnnotations` and handled domain and unexpected errors centrally through `GlobalExceptionMiddleware`.

---

## How to Run and Test

### 1. Configure Connection String
Open `appsettings.json` (or `appsettings.Development.json`) and update `ConnectionStrings:DefaultConnection` to point to your SQL Server instance:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=OrderFulfillmentDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

> **Note:** Make sure your `Jwt` section in `appsettings.json` also includes a valid `Key`, `Issuer`, and `Audience`.

### 2. Run the API
Open a terminal in the project root folder and run:

```bash
dotnet ef database update
dotnet run
```

When the application starts, EF Core applies migrations and seeds initial data (including the default admin account). Copy the running `https://localhost:<port>` URL shown in the console.

### 3. Test Endpoints Using `OrderFulfillment.Api.http`
1. Open **`OrderFulfillment.Api.http`** in Visual Studio or VS Code.
2. Update `@host` at the top of the file with your running server URL and port.
3. Send the **Login** request first, copy the returned `token`, and paste it into `@token`.
4. Run the remaining requests in order (**Categories -> Products -> Customers -> Orders**) to verify success responses, validation and business errors, rollback behavior, and status updates.