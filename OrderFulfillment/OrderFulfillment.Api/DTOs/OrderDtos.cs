namespace OrderFulfillment.Api.DTOs
{
    public class OrderDtos
    {
        public record CreateOrderItemDto(int ProductId, int Quantity);
        public record CreateOrderDto (int CustomerId, IEnumerable<CreateOrderItemDto> Items, string ShippingCity,decimal UnitPrice, decimal DiscountAmount);

        public record OrderItemDto(int OrderItemId, int ProductId, string Name, int Quantity, decimal UnitPrice, decimal LineTotal);

    public record OrderStatusHistoryDto(
    int HistoryId,
    string? OldStatus,
    string NewStatus,
    DateTime ChangedAt,
    string? Notes
);


        public record OrderDto(
            int OrderId,
            int CustomerId,
            string CustomerName,
            DateTime OrderDate,
            string Status,
            string ShippingCity,
            decimal DiscountAmount,
            decimal TotalAmount,
            List<OrderItemDto> Items,
            List<OrderStatusHistoryDto> History
        );

    public record UpdateOrderStatusDto(
    string NewStatus,
    string? Notes
);
    }
}
