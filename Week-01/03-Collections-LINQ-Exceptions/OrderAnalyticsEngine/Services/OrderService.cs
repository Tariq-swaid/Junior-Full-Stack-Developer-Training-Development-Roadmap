using OrderAnalyticsEngine.Exceptions;
using OrderAnalyticsEngine.Models;


namespace OrderAnalyticsEngine.Services
{
    public class OrderService
    {
        private readonly List<Order> _orders = []; // List to store all orders
        private readonly Dictionary<int, Order> _ordersById = []; // Dictionary to store orders by their ID for quick lookup
        private readonly Queue<Order> _pendingQueue = []; // Queue to store pending orders

        private readonly HashSet<string> _supportedCities = new(StringComparer.OrdinalIgnoreCase)
    {
        "Amman",
        "Irbid",
        "Zarqa",
        "Aqaba"
    };


        private readonly Dictionary<string, decimal> _promoCodes = new(StringComparer.OrdinalIgnoreCase)
        {
            ["SAVE10"] = 0.10m,
            ["VIP15"] = 0.15m,
            ["WELCOME20"] = 0.20m
        };

        private int _nextOrderId = 1001; // Starting order ID

        public OrderService()
        {
            SeedInitialOrders();
        }

        public IReadOnlyList<Order> Orders => _orders.AsReadOnly();
        public IReadOnlyCollection<string> SupportedCities => _supportedCities;
        public IReadOnlyDictionary<string, decimal> PromoCodes => _promoCodes;
        public int PendingQueueCount => _pendingQueue.Count;


        public Order CreateOrder(string customerName, string city, decimal subtotal, string? promoCode = null)
        {
            if (string.IsNullOrWhiteSpace(customerName))
            {
                throw new InvalidOrderOperationException("Customer name cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(city) || !_supportedCities.Contains(city.Trim()))
            {
                string allowed = string.Join(", ", _supportedCities);
                throw new InvalidOrderOperationException($"City '{city}' is not supported. Allowed cities: {allowed}.");
            }

            if (subtotal <= 0)
            {
                throw new InvalidOrderOperationException("Subtotal must be greater than zero.");
            }

            decimal discountRate = 0m;
            string? normalizedPromo = null;

            if (!string.IsNullOrWhiteSpace(promoCode))
            {
                normalizedPromo = promoCode.Trim();
                if (!_promoCodes.TryGetValue(normalizedPromo, out discountRate))
                {
                    throw new InvalidPromoCodeException(normalizedPromo);
                }
            }

            decimal discountAmount = Math.Round(subtotal * discountRate, 2);
            string formattedCity = NormalizeCityName(city.Trim());

            var order = new Order
            {
                OrderId = _nextOrderId++,
                CustomerName = customerName.Trim(),
                City = formattedCity,
                Subtotal = subtotal,
                DiscountAmount = discountAmount,
                Status = OrderStatus.Pending,
                CreatedAtUTC = DateTime.UtcNow
            };

            _orders.Add(order);
            _ordersById[order.OrderId] = order;
            _pendingQueue.Enqueue(order);

            return order;
        }


        public Order ProcessNextPendingOrder()
        {
            if (_pendingQueue.Count == 0)
            {
                throw new InvalidOrderOperationException("No pending orders in the queue to process.");
            }

            Order nextOrder = _pendingQueue.Dequeue();

            while (nextOrder.Status != OrderStatus.Pending && _pendingQueue.Count > 0)
            {
                nextOrder = _pendingQueue.Dequeue();
            }

            if (nextOrder.Status != OrderStatus.Pending)
            {
                throw new InvalidOrderOperationException("No active pending orders left in the queue.");
            }

            nextOrder.Status = OrderStatus.Completed;
            return nextOrder;
        }

        public Order CancelOrder(int orderId)
        {
            if (!_ordersById.TryGetValue(orderId, out Order? order))
            {
                throw new OrderNotFoundException(orderId);
            }

            if (order.Status == OrderStatus.Completed)
            {
                throw new InvalidOrderOperationException($"Order #{orderId} is already completed and cannot be cancelled.");
            }

            if (order.Status == OrderStatus.Cancelled)
            {
                throw new InvalidOrderOperationException($"Order #{orderId} is already cancelled.");
            }

            order.Status = OrderStatus.Cancelled;
            return order;
        }

        public Order GetOrderById(int orderId)
        {
            if (!_ordersById.TryGetValue(orderId, out Order? order))
            {
                throw new OrderNotFoundException(orderId);
            }

            return order;
        }

        private string NormalizeCityName(string city)
        {
            foreach (string supported in _supportedCities)
            {
                if (string.Equals(supported, city, StringComparison.OrdinalIgnoreCase))
                {
                    return supported;
                }
            }

            return city;
        }


        private void SeedInitialOrders()
        {
            var o1 = new Order
            {
                OrderId = _nextOrderId++,
                CustomerName = "Tariq Swaid",
                City = "Amman",
                Subtotal = 120.00m,
                DiscountAmount = 12.00m,
                Status = OrderStatus.Completed,
                CreatedAtUTC = DateTime.UtcNow.AddHours(-5)
            };

            var o2 = new Order
            {
                OrderId = _nextOrderId++,
                CustomerName = "Lina Haddad",
                City = "Irbid",
                Subtotal = 65.00m,
                DiscountAmount = 0.00m,
                Status = OrderStatus.Completed,
                CreatedAtUTC = DateTime.UtcNow.AddHours(-4)
            };

            var o3 = new Order
            {
                OrderId = _nextOrderId++,
                CustomerName = "Omar Mansour",
                City = "Amman",
                Subtotal = 200.00m,
                DiscountAmount = 40.00m,
                Status = OrderStatus.Completed,
                CreatedAtUTC = DateTime.UtcNow.AddHours(-3)
            };

            var o4 = new Order
            {
                OrderId = _nextOrderId++,
                CustomerName = "Sara Al-Khatib",
                City = "Zarqa",
                Subtotal = 45.00m,
                DiscountAmount = 0.00m,
                Status = OrderStatus.Cancelled,
                CreatedAtUTC = DateTime.UtcNow.AddHours(-2)
            };

            var o5 = new Order
            {
                OrderId = _nextOrderId++,
                CustomerName = "Zaid Nabulsi",
                City = "Aqaba",
                Subtotal = 150.00m,
                DiscountAmount = 22.50m,
                Status = OrderStatus.Pending,
                CreatedAtUTC = DateTime.UtcNow.AddHours(-1)
            };

            var o6 = new Order
            {
                OrderId = _nextOrderId++,
                CustomerName = "Noor Saleh",
                City = "Amman",
                Subtotal = 80.00m,
                DiscountAmount = 0.00m,
                Status = OrderStatus.Pending,
                CreatedAtUTC = DateTime.UtcNow.AddMinutes(-30)
            };

            foreach (Order item in new[] { o1, o2, o3, o4, o5, o6 })
            {
                _orders.Add(item);
                _ordersById[item.OrderId] = item;

                if (item.Status == OrderStatus.Pending)
                {
                    _pendingQueue.Enqueue(item);
                }
            }

        }




    }
}
