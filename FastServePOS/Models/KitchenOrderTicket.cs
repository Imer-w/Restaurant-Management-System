using System;

namespace FastServePOS.Models
{
    public sealed class KitchenOrderTicket
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public string TableName { get; set; }
        public string ProductName { get; set; }
        public decimal Quantity { get; set; }
        public string WaiterName { get; set; }
        public string ItemNote { get; set; }
        public KitchenStatus KitchenStatus { get; set; }
        public DateTime OpenedAt { get; set; }
    }
}
