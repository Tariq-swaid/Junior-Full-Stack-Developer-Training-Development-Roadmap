using Microsoft.EntityFrameworkCore;
using OrderFulfillment.Api.Data;
using OrderFulfillment.Api.Data.Entities;
using OrderFulfillment.Api.DTOs;
using OrderFulfillment.Api.Exceptions;
using static OrderFulfillment.Api.DTOs.OrderDtos;

namespace OrderFulfillment.Api.Services
{
    public class OrderService(AppDbContext context) : IOrderService
        
    {
        private readonly AppDbContext _context = context;
        private static readonly HashSet<string> AllowedStatuses =
    [
        "Pending", "Processing", "Shipped", "Delivered", "Cancelled"
    ];
        public async Task<OrderDto> CreateAsync(CreateOrderDto dto)
        {
            if (dto.Items is null || dto.Items.Count() == 0)
                throw new BadHttpRequestException("Order must contain at least one item.");

            if (dto.Items.Any(i => i.Quantity <= 0))
                throw new BadHttpRequestException("Item quantity must be greater than zero.");

            if (dto.DiscountAmount < 0)
                throw new BadHttpRequestException("Discount amount cannot be negative.");

            // check if customer exists
            var customer = await _context.Customers.FindAsync(dto.CustomerId)
                ?? throw new NotFoundException($"Customer with ID {dto.CustomerId} was not found.");


            // Start a transaction to ensure atomicity of the order creation process
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var productIds = dto.Items.Select(i => i.ProductId).Distinct().ToList();
                var products = await _context.Products
                    .Where(p => productIds.Contains(p.ProductId))
                    .ToDictionaryAsync(p => p.ProductId);

                decimal itemsSubtotal = 0m;

                var order = new Order
                {
                    CustomerId = dto.CustomerId,
                    OrderDate = DateTime.UtcNow,
                    Status = "Pending",
                    ShippingCity = dto.ShippingCity.Trim(),
                    DiscountAmount = dto.DiscountAmount
                };

                foreach (var itemDto in dto.Items)
                {
                    if (!products.TryGetValue(itemDto.ProductId, out var product))
                        throw new NotFoundException($"Product with ID {itemDto.ProductId} was not found.");
                    
                    if (!product.IsActive)
                        throw new ConflictException($"Product '{product.Name}' is currently inactive.");

                    if (product.StockQuantity < itemDto.Quantity)
                        throw new BadRequestException(
                            $"Insufficient stock for '{product.Name}'. Available: {product.StockQuantity}, Requested: {itemDto.Quantity}.");

                    product.StockQuantity -= itemDto.Quantity;

                    var lineTotal = product.UnitPrice * itemDto.Quantity;
                    itemsSubtotal += lineTotal;

                    order.OrderItems.Add(new OrderItem
                    {
                        ProductId = product.ProductId,
                        Quantity = itemDto.Quantity,
                        UnitPrice = product.UnitPrice,
                        LineTotal = lineTotal
                    });
                }

                if (dto.DiscountAmount > itemsSubtotal)
                    throw new BadRequestException("Discount amount cannot exceed order subtotal.");

                order.TotalAmount = itemsSubtotal - dto.DiscountAmount;

                order.StatusHistory.Add(new OrderStatusHistory
                {
                    OldStatus = null,
                    NewStatus = "Pending",
                    ChangedAt = DateTime.UtcNow,
                    Notes = "Order created."
                });

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return await GetByIdAsync(order.OrderId)
                    ?? throw new InvalidOperationException("Order was created but could not be retrieved.");
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<OrderDtos.OrderDto>> GetAllAsync(string? status = null)
        {
                var query =  _context.Orders.AsNoTracking()
                .Include(o=> o.Customer).
                Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Include(o => o.StatusHistory)
                .AsQueryable();
            
            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(o => o.Status == status);
            
            return await query
            .OrderByDescending(o => o.OrderDate)
            .Select(o => MapToDto(o))
            .ToListAsync();
        }

        public async Task<OrderDto?> GetByIdAsync(int id)
        {
            var order = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Include(o => o.StatusHistory)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            return order is null ? null : MapToDto(order);
        }

        public async Task<bool> UpdateStatusAsync(int id, UpdateOrderStatusDto dto)
        {
            if (!AllowedStatuses.Contains(dto.NewStatus))
                throw new BadRequestException($"Invalid order status '{dto.NewStatus}'.");

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var order = await _context.Orders
                    .Include(o => o.OrderItems)
                    .FirstOrDefaultAsync(o => o.OrderId == id);

                if (order is null)
                    return false;

                if (order.Status == dto.NewStatus)
                    return true;

                var oldStatus = order.Status;

                if (dto.NewStatus == "Cancelled" && oldStatus != "Cancelled")
                {
                    var productIds = order.OrderItems.Select(i => i.ProductId).ToList();
                    var products = await _context.Products
                        .Where(p => productIds.Contains(p.ProductId))
                        .ToDictionaryAsync(p => p.ProductId);

                    foreach (var item in order.OrderItems)
                    {
                        if (products.TryGetValue(item.ProductId, out var product))
                            product.StockQuantity += item.Quantity;
                    }
                }

                order.Status = dto.NewStatus;

                _context.OrderStatusHistories.Add(new OrderStatusHistory
                {
                    OrderId = order.OrderId,
                    OldStatus = oldStatus,
                    NewStatus = dto.NewStatus,
                    ChangedAt = DateTime.UtcNow,
                    Notes = string.IsNullOrWhiteSpace(dto.Notes) ? "Status updated." : dto.Notes.Trim()
                });

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private static OrderDto MapToDto(Order o) => new(
        o.OrderId,
        o.CustomerId,
        o.Customer?.FullName ?? string.Empty,
        o.OrderDate,
        o.Status,
        o.ShippingCity,
        o.DiscountAmount,
        o.TotalAmount,
        o.OrderItems.Select(oi => new OrderItemDto(
            oi.OrderItemId,
            oi.ProductId,
            oi.Product?.Name ?? string.Empty,
            oi.Quantity,
            oi.UnitPrice,
            oi.LineTotal
        )).ToList(),
        o.StatusHistory
            .OrderBy(h => h.ChangedAt)
            .Select(h => new OrderStatusHistoryDto(
                h.HistoryId,
                h.OldStatus,
                h.NewStatus,
                h.ChangedAt,
                h.Notes
            )).ToList()
    );
    }
}
