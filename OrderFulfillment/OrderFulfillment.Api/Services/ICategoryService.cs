using OrderFulfillment.Api.DTOs;

namespace OrderFulfillment.Api.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDtos.CategoryDto>> GetAllAsync();
        Task <CategoryDtos.CategoryDto?> GetByIdAsync(int id);
        Task <CategoryDtos.CategoryDto> CreateAsync(CategoryDtos.CreateCategoryDto dto);
        Task <bool> UpdateAsync(int id, CategoryDtos.UpdateCategoryDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
