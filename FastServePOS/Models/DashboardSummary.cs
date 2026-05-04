namespace FastServePOS.Models
{
    public sealed class DashboardSummary
    {
        public decimal DailySales { get; set; }
        public int OpenTables { get; set; }
        public int ActiveOrders { get; set; }
        public int EmployeesOnline { get; set; }
        public int PendingKitchenOrders { get; set; }
    }
}
