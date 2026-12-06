using Microsoft.EntityFrameworkCore;
using OrderFulfillment.Api.Data.Entities;

namespace OrderFulfillment.Api.Data;

public static class SeedData
{
    public static async Task InitializeAsync(AppDbContext context)
    {
        if (await context.Categories.AnyAsync())
            return;

        var electronics = new Category { Name = "Electronics" };
        var accessories = new Category { Name = "Accessories" };

        context.Categories.AddRange(electronics, accessories);
        await context.SaveChangesAsync(); 

        context.Products.AddRange(
            new Product
            {
                CategoryId = electronics.CategoryId,
                Name = "Wireless Mechanical Keyboard",
                Sku = "SKU-KB-001",
                UnitPrice = 75.00m,
                StockQuantity = 25,
                IsActive = true
            },
            new Product
            {
                CategoryId = accessories.CategoryId,
                Name = "USB-C Multiport Hub",
                Sku = "SKU-HUB-002",
                UnitPrice = 35.50m,
                StockQuantity = 40,
                IsActive = true
            }
        );

        await context.SaveChangesAsync();
    }
}