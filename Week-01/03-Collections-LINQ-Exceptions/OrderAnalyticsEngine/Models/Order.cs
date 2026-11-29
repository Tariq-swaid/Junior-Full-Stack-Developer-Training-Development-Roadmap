using System;
using System.Collections.Generic;
using System.Text;

namespace OrderAnalyticsEngine.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public string? CustomerName { get; set; }
        public OrderStatus Status { get; set; }
        public  string? City { get; set; }
        public decimal Subtotal { get; set; }   
        public decimal Total => Subtotal - DiscountAmount;
        public decimal DiscountAmount { get; set; }

        public DateTime CreatedAtUTC { get; set; }


    }
}
