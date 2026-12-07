using Microsoft.EntityFrameworkCore;
using OrderFulfillment.Api.Data;
using OrderFulfillment.Api.Data.Entities;
using OrderFulfillment.Api.DTOs;
using OrderFulfillment.Api.Exceptions;
using static OrderFulfillment.Api.DTOs.CategoryDtos;

namespace OrderFulfillment.Api.Services
{
    public class CategoryService(AppDbContext context) : ICategoryService
    {
        private readonly AppDbContext _context = context;
        public async Task<CategoryDtos.CategoryDto> CreateAsync(CategoryDtos.CreateCategoryDto dto)
        {
            var name = dto.Name.Trim();
            if (string.IsNullOrWhiteSpace(name))
                throw new BadRequestException("Category name is required.");

            var exists = await _context.Categories.AnyAsync(c => c.Name == name);
            if (exists)
                throw new ConflictException($"Category '{name}' already exists.");

            var category = new Category { Name = name };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return new CategoryDto(category.CategoryId, category.Name, 0);
        }

        public async Task<bool> DeleteAsync(int id)
        {
                    
            var category = 
                _context.Categories.
                Include(c => c.Products).
                FirstOrDefault(c => c.CategoryId == id);
            if (category is null)
                return false;

            if (category.Products.Count > 0)
                throw new BadRequestException("Cannot delete a category that has associated products.");
        
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return true;

        }

        public async Task<IEnumerable<CategoryDtos.CategoryDto>> GetAllAsync()
        {
                return await _context.Categories
                .AsNoTracking()
                .Select(c=> new CategoryDto (
                    c.CategoryId,
                    c.Name,
                    c.Products.Count
                    ))
                .ToListAsync();

        }

        public async Task<CategoryDtos.CategoryDto?> GetByIdAsync(int id)
        {
            return await _context.Categories 
            .AsNoTracking()
            .Where(c => c.CategoryId == id).Select(c => new CategoryDto(
                c.CategoryId,
                c.Name,
                c.Products.Count
                ))
            .FirstOrDefaultAsync();

        }

        public async Task<bool> UpdateAsync(int id, CategoryDtos.UpdateCategoryDto dto)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category is null)
                throw new NotFoundException($"Category with ID {id} not found.");
            
            var name = dto.Name.Trim();
            if (string.IsNullOrWhiteSpace(name))
                throw new BadRequestException("Category name is required.");

            var duplicate = await _context.Categories
            .AnyAsync(c => c.CategoryId != id && c.Name == name);
            if (duplicate)
                throw new ConflictException($"Category '{name}' already exists.");
        
            category.Name = name;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
