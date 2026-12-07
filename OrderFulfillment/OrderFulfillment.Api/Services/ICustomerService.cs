using static OrderFulfillment.Api.DTOs.Customers;

namespace OrderFulfillment.Api.Services
{
    public interface ICustomerService
    {
         Task<IEnumerable<CustomerDto>> GetAllAsync(string ? serach = null);
        Task<CustomerDto?> GetByIdAsync(int id);
        Task <CustomerDto> CreateAsync(CreateCustomerDto dto);
        Task <bool> UpdateAsync(int id, UpdateCustomerDto dto);
        Task<bool> DeleteAsync(int id);

    }
}
