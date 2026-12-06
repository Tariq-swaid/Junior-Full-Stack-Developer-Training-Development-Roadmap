namespace OrderFulfillment.Api.DTOs;

public record ProductDto(
    int ProductId,
    int CategoryId,
    string CategoryName,
    string Name,
    string Sku,
    decimal UnitPrice,
    int StockQuantity,
    bool IsActive,
    DateTime CreatedAt
);

public record CreateProductDto(
    int CategoryId,
    string Name,
    string Sku,
    decimal UnitPrice,
    int StockQuantity,
    bool IsActive = true
);

public record UpdateProductDto(
    int CategoryId,
    string Name,
    string Sku,
    decimal UnitPrice,
    int StockQuantity,
    bool IsActive
);