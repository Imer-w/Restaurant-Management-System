namespace FastServePOS.Models
{
    public sealed class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Barcode { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal VatPercent { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public bool SendToKitchen { get; set; }
        public bool IsActive { get; set; }
    }
}
