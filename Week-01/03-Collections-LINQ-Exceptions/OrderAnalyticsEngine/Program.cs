


using OrderAnalyticsEngine.Exceptions;
using OrderAnalyticsEngine.Models;
using OrderAnalyticsEngine.Services;

internal class Program
{
    private static void Main(string[] args)
    {
        var orderService = new OrderService();
        var analyticsService = new OrderAnalyticsService();

        WriteColoredLine("=== Order & Sales Analytics Engine ===", ConsoleColor.Cyan);

        while (true)
        {
            Console.WriteLine("\nMain Menu:");
            Console.WriteLine("1. Add New Order");
            Console.WriteLine("2. Process Next Pending Order (Queue)");
            Console.WriteLine("3. Cancel Order");
            Console.WriteLine("4. View Sales & LINQ Analytics");
            Console.WriteLine("5. View All Orders");
            Console.WriteLine("6. Exit");
            Console.Write("Select option (1-6): ");

            string? choice = Console.ReadLine()?.Trim();

            try
            {
                switch (choice)
                {
                    case "1":
                        HandleAddOrder(orderService);
                        break;
                    case "2":
                        HandleProcessNextOrder(orderService);
                        break;
                    case "3":
                        HandleCancelOrder(orderService);
                        break;
                    case "4":
                        HandleViewAnalytics(orderService, analyticsService);
                        break;
                    case "5":
                        HandleViewAllOrders(orderService, analyticsService);
                        break;
                    case "6":
                        WriteColoredLine("Exiting Order Analytics Engine. Goodbye!", ConsoleColor.Cyan);
                        return;
                    default:
                        WriteColoredLine("Invalid option. Please choose between 1 and 6.", ConsoleColor.Red);
                        break;
                }
            }
            catch (DomainException ex)
            {
                WriteColoredLine($"\n[Domain Error] {ex.Message}", ConsoleColor.Red);
            }
            catch (FormatException)
            {
                WriteColoredLine("\n[Input Error] Invalid number format. Please enter a valid number.", ConsoleColor.Red);
            }
            catch (OverflowException)
            {
                WriteColoredLine("\n[Input Error] The number entered is too large or too small.", ConsoleColor.Red);
            }
        }
    }

    private static void HandleCancelOrder(OrderService orderService)
    {
        Console.WriteLine("\n--- Cancel Order ---", ConsoleColor.Yellow);
        Console.Write("Enter Order ID to cancel: ");
        string? idInput = Console.ReadLine();

        if (!int.TryParse(idInput, out int orderId))
        {
            throw new FormatException();
        }

        Order cancelled = orderService.CancelOrder(orderId);
        WriteColoredLine($"Order #{cancelled.OrderId} has been {cancelled.Status}.", ConsoleColor.Green);

    }

    private static void HandleAddOrder(OrderService orderService)
    {
        Console.WriteLine("\n--- Add New Order ---", ConsoleColor.Yellow);
        Console.WriteLine($"Supported Cities: {string.Join(", ", orderService.SupportedCities)}");
        Console.WriteLine($"Available Promo Codes: {string.Join(", ", orderService.PromoCodes.Keys)} (or leave blank)");
        Console.Write("Customer Name: ");
        string? customerName = Console.ReadLine()?.Trim();
        Console.Write("City: ");
        string city = Console.ReadLine() ?? string.Empty;
        
        Console.Write("Subtotal (JOD): ");
        string? subtotalInput = Console.ReadLine();
        if (!decimal.TryParse(subtotalInput, out decimal subtotal))
        {
            throw new FormatException();
        }

        Console.Write("Promo Code (optional): ");
        string? promoCode = Console.ReadLine();
        Order created = orderService.CreateOrder(customerName!, city, subtotal, promoCode);
        
        WriteColoredLine(
            $"\nOrder #{created.OrderId} created for {created.CustomerName} ({created.City}) | " +
            $"Subtotal: {created.Subtotal:F2} | Discount: {created.DiscountAmount:F2} | " +
            $"Total: {created.Total:F2} JOD | Queue count: {orderService.PendingQueueCount}",
            ConsoleColor.Green);
    }

    private static void HandleProcessNextOrder(OrderService orderService)
    {
        Console.WriteLine("\n--- Process Next Pending Order ---");
        Order processed = orderService.ProcessNextPendingOrder();

        WriteColoredLine(
            $"Order #{processed.OrderId} ({processed.CustomerName}) is now {processed.Status}. " +
            $"Remaining in queue: {orderService.PendingQueueCount}",
            ConsoleColor.Green);
    }

    private static void HandleViewAnalytics(OrderService orderService, OrderAnalyticsService analyticsService)
    {
        IReadOnlyList<Order> orders = orderService.Orders;
        SalesSummary summary = analyticsService.GetSalesSummary(orders);
        List<CitySalesReport> cityReports = analyticsService.GetSalesByCity(orders);
        List<Order> highValueOrders = analyticsService.GetHighValueOrders(orders, minimumTotal: 100m);

        Console.WriteLine("\n=== Sales & LINQ Analytics ===");
        Console.WriteLine($"Total Orders:     {summary.TotalOrdersCount}");
        Console.WriteLine($"Completed Orders: {summary.CompletedOrdersCount}");
        Console.WriteLine($"Pending Orders:   {summary.PendingOrdersCount} (Queue size: {orderService.PendingQueueCount})");
        Console.WriteLine($"Cancelled Orders: {summary.CancelledOrdersCount}");
        WriteColoredLine($"Total Revenue:    {summary.TotalRevenue:F2} JOD", ConsoleColor.Green);
        Console.WriteLine($"Avg Completed:    {summary.AverageCompletedOrderValue:F2} JOD");
        Console.WriteLine($"Highest Order:    {summary.HighestOrderTotal:F2} JOD");

        Console.WriteLine("\n--- Completed Sales by City (GroupBy) ---");
        if (cityReports.Count == 0)
        {
            Console.WriteLine("No completed sales yet.");
        }
        else
        {
            foreach (CitySalesReport report in cityReports)
            {
                Console.WriteLine($"- {report.City,-10} | Orders: {report.CompletedOrdersCount} | Total Sales: {report.TotalSales:F2} JOD");
            }
        }

        Console.WriteLine("\n--- High-Value Orders (>= 100.00 JOD, Where + OrderByDescending) ---");
        if (highValueOrders.Count == 0)
        {
            Console.WriteLine("No orders above 100.00 JOD.");
        }
        else
        {
            foreach (Order order in highValueOrders)
            {
                Console.WriteLine($"- #{order.OrderId} | {order.CustomerName} ({order.City}) | Total: {order.Total:F2} JOD | Status: {order.Status}");
            }
        }
    }

    private static void HandleViewAllOrders(OrderService orderService, OrderAnalyticsService analyticsService)
    {
        List<Order> sortedOrders = analyticsService.GetOrdersSortedByDateDescending(orderService.Orders);

        Console.WriteLine("\n--- All Orders (Newest First) ---");
        foreach (Order order in sortedOrders)
        {
            ConsoleColor statusColor = order.Status switch
            {
                OrderStatus.Completed => ConsoleColor.Green,
                OrderStatus.Cancelled => ConsoleColor.Red,
                _ => ConsoleColor.Yellow
            };

            Console.Write($"#{order.OrderId} | {order.CustomerName,-15} | {order.City,-8} | Total: {order.Total,6:F2} JOD | ");
            WriteColoredLine(order.Status.ToString(), statusColor);
        }
    }
    private static void WriteColoredLine(string text, ConsoleColor color)
    {
        ConsoleColor previous = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ForegroundColor = previous;
    }

}
    
