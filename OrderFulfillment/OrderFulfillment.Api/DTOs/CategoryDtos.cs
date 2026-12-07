using System.ComponentModel.DataAnnotations;

namespace OrderFulfillment.Api.DTOs
{
    public class CategoryDtos 
    {
        public record CategoryDto(

            [Required(ErrorMessage = "Category ID is required.")]
            int CategoryId,
            [StringLength(100, ErrorMessage = "Category name cannot exceed 100 characters.")]
            string Name,
           
            int ProductsCount
        );

        public record CreateCategoryDto(
            [Required(ErrorMessage = "Category name is required.")]
            string Name
            );

        public record UpdateCategoryDto(
            [Required(ErrorMessage = "Category name is required.")]
            [StringLength(100, ErrorMessage = "Category name cannot exceed 100 characters.")]
            string Name
            );
    }
}
