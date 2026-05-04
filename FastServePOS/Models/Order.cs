using System;
using System.Collections.Generic;

namespace FastServePOS.Models
{
    public sealed class Order
    {
        public Order()
        {
            Items = new List<OrderItem>();
        }

        public int OrderId { get; set; }
        public int TableId { get; set; }
        public string TableName { get; set; }
        public int WaiterEmployeeId { get; set; }
        public string WaiterName { get; set; }
        public DateTime OpenedAt { get; set; }
        public DateTime? ClosedAt { get; set; }
        public OrderStatus Status { get; set; }
        public decimal DiscountAmount { get; set; }
        public string Notes { get; set; }
        public List<OrderItem> Items { get; private set; }
        public decimal Subtotal { get; set; }
        public decimal VatAmount { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
