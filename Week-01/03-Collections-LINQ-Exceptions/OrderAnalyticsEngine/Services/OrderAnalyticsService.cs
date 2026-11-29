using OrderAnalyticsEngine.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderAnalyticsEngine.Services
{
    public record SalesSummary(
    int TotalOrdersCount,
    int CompletedOrdersCount,
    int PendingOrdersCount,
    int CancelledOrdersCount,
    decimal TotalRevenue,
    decimal AverageCompletedOrderValue,
    decimal HighestOrderTotal
);

    public record CitySalesReport(
        string City,
        int CompletedOrdersCount,
        decimal TotalSales
    );
 
    
    public class OrderAnalyticsService
    {
        public SalesSummary GetSalesSummary(IEnumerable<Order> orders)
        {

            List<Order> orderList = new List<Order>(orders);
            List<Order> completedOrders = orderList.Where(o => o.Status == OrderStatus.Completed).ToList();

            int completedCount = completedOrders.Count;
            int pendingCount = orderList.Count(o => o.Status == OrderStatus.Pending);
            int cancelledCount = orderList.Count(o => o.Status == OrderStatus.Cancelled);

            decimal totalRevenue = completedOrders.Sum(o => o.Total);
            decimal averageCompleted = completedCount > 0
                        ? Math.Round(completedOrders.Average(o => o.Total), 2)
                        : 0m;
            decimal highestTotal = orderList.Count > 0
                ? orderList.Max(o => o.Total)
                : 0m;

            return new SalesSummary(
                TotalOrdersCount: orderList.Count,
                CompletedOrdersCount: completedCount,
                PendingOrdersCount: pendingCount,
                CancelledOrdersCount: cancelledCount,
                TotalRevenue: totalRevenue,
                AverageCompletedOrderValue: averageCompleted,
                HighestOrderTotal: highestTotal
            );
        }


        public List<CitySalesReport> GetSalesByCity(IEnumerable<Order> orders)
        { 
            return orders
                .Where(o=> o.Status== OrderStatus.Completed)
                .GroupBy(o => o.City ?? "Unknown")
                .Select(g=> new CitySalesReport(
                    City: g.Key,
                    CompletedOrdersCount: g.Count(),
                    TotalSales: g.Sum(o => o.Total)
                ))
                .OrderByDescending(c => c.TotalSales)
                .ToList();

        }


        public List<Order> GetHighValueOrders(IEnumerable<Order> orders, decimal minimumTotal)
        {
            return orders
                .Where(o => o.Total >= minimumTotal)
                .OrderByDescending(o => o.Total)
                .ToList();
        }

        public List<Order> GetOrdersSortedByDateDescending(IEnumerable<Order> orders)
        {
            return orders
                .OrderByDescending(o => o.CreatedAtUTC)
                .ToList();
        }
    }
}
