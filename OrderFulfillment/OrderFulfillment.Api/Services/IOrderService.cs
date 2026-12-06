using OrderFulfillment.Api.DTOs;
using static OrderFulfillment.Api.DTOs.OrderDtos;

namespace OrderFulfillment.Api.Services;

public interface IOrderService
{
    Task<IEnumerable<OrderDto>> GetAllAsync(string? status = null);
    Task<OrderDto?> GetByIdAsync(int id);
    Task<OrderDto> CreateAsync(CreateOrderDto dto);
    Task<bool> UpdateStatusAsync(int id, UpdateOrderStatusDto dto);
}