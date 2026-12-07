using System.ComponentModel.DataAnnotations;

namespace OrderFulfillment.Api.DTOs;

public record ProductDto(
    [Required(ErrorMessage = "Product ID is required.")]
    int ProductId,
    [Required(ErrorMessage = "Category ID is required.")]
    int CategoryId,
    [Required(ErrorMessage = "Category name is required.")]
    [StringLength(100, ErrorMessage = "Category name cannot exceed 100 characters.")]
    string CategoryName,
    [Required(ErrorMessage = "Product name is required.")]
    [StringLength(100, ErrorMessage = "Product name cannot exceed 100 characters.")]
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