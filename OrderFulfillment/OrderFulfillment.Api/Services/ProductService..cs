using Microsoft.EntityFrameworkCore;
using OrderFulfillment.Api.Data;
using OrderFulfillment.Api.Data.Entities;
using OrderFulfillment.Api.DTOs;
using OrderFulfillment.Api.Exceptions;

namespace OrderFulfillment.Api.Services
{
    public class ProductService( AppDbContext context) : IProductService
    {
        private readonly AppDbContext _context = context;
        public async Task<ProductDto> CreateAsync(CreateProductDto dto)
        {
            
            var category = await _context.Categories.FindAsync(dto.CategoryId) ??
                throw new NotFoundException($"Category with ID {dto.CategoryId} not found.");
            var product = new Product
            {
                CategoryId = dto.CategoryId,
                Name = dto.Name.Trim(),
                Sku = dto.Sku.Trim(),
                UnitPrice = dto.UnitPrice,
                StockQuantity = dto.StockQuantity,
                IsActive = dto.IsActive,
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return new ProductDto
            (
             product.ProductId,
            product.CategoryId,
            category.Name,
            product.Name,
            product.Sku,
            product.UnitPrice,
            product.StockQuantity,
            product.IsActive,
            product.CreatedAt
            );  
        }

        public async Task<bool> DeleteAsync(int id)
        {
          var product = await _context.Products.FindAsync(id);
            if (product is null)
            {
                throw new NotFoundException($"Product with id \"{id}\" not found.");
            }
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync(int? categoryId = null, string? search = null)
        {
                    var query = _context.Products
                .AsNoTracking().Include(p=> p.Category)
                .AsQueryable();

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.Name.Contains(search) || p.Sku.Contains(search));
            }


            return await query
             .OrderByDescending(p => p.CreatedAt)
             .Select(p => new ProductDto(
                 p.ProductId,
                 p.CategoryId,
                 p.Category.Name,
                 p.Name,
                 p.Sku,
                 p.UnitPrice,
                 p.StockQuantity,
                 p.IsActive,
                 p.CreatedAt
             ))
             .ToListAsync();


        }

        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product is null)
                return null;
            return new ProductDto
            (
                product.ProductId,
                product.CategoryId,
                product.Category.Name,
                product.Name,
                product.Sku,
                product.UnitPrice,
                product.StockQuantity,
                product.IsActive,
                product.CreatedAt
            );  
        }

        public async Task<bool> UpdateAsync(int id, UpdateProductDto dto)
        {
            var product = await _context.Products.FindAsync(id);

            if (product is null)
            {
                throw new NotFoundException($"Product with id \"{id}\" not found.");
            }

            var categoryExists = await _context.Categories.AnyAsync(c=>c.CategoryId == dto.CategoryId);

            if (!categoryExists)
            
                throw new NotFoundException($"Category with ID {dto.CategoryId} not found.");


                product.CategoryId = dto.CategoryId;
                product.Name = dto.Name.Trim();
                product.Sku = dto.Sku.Trim();
                product.UnitPrice = dto.UnitPrice;
                product.StockQuantity = dto.StockQuantity;
                product.IsActive = dto.IsActive;

                
            
            
            
                await _context.SaveChangesAsync();
                return true;
            




        }
    }
}
