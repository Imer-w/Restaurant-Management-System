namespace FastServePOS.Models
{
    public sealed class RestaurantTable
    {
        public int TableId { get; set; }
        public int HallId { get; set; }
        public string HallName { get; set; }
        public string TableName { get; set; }
        public int Capacity { get; set; }
        public TableStatus Status { get; set; }
        public bool IsActive { get; set; }
        public string StatusText
        {
            get { return Status.ToString(); }
        }
    }
}
