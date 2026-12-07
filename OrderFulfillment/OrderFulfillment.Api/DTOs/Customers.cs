using System.ComponentModel.DataAnnotations;

namespace OrderFulfillment.Api.DTOs
{
    public class Customers
    {
    public record CustomerDto(
        [Required(ErrorMessage = "Customer ID is required.")]
        int CustomerId,
        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
        string FullName,
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        string Email,
        [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters.")]
        string Phone,
        [StringLength(100, ErrorMessage = "City cannot exceed 100 characters.")]
        string City,
    DateTime CreatedAt
);


    public record CreateCustomerDto(
    [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
        string FullName,
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        string Email,
        [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters.")]
        string Phone,
        [StringLength(100, ErrorMessage = "City cannot exceed 100 characters.")]
        string City
);

        public record UpdateCustomerDto(
            [Required(ErrorMessage = "Full name is required.")]
            [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
            string FullName,
            [EmailAddress(ErrorMessage = "Invalid email address.")]
            string Email,
            [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters.")]
            string Phone,
            [StringLength(100, ErrorMessage = "City cannot exceed 100 characters.")]
            string City
        );

    }
}
