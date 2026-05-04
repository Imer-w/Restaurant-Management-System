namespace FastServePOS.Models
{
    public sealed class OrderItem
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal VatPercent { get; set; }
        public decimal DiscountAmount { get; set; }
        public string ItemNote { get; set; }
        public KitchenStatus KitchenStatus { get; set; }
        public bool SendToKitchen { get; set; }
        public decimal LineTotal
        {
            get { return (Quantity * UnitPrice) - DiscountAmount; }
        }
    }
}
