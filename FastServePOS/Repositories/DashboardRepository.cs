using FastServePOS.Models;

namespace FastServePOS.Repositories
{
    public sealed class DashboardRepository : BaseRepository
    {
        public DashboardSummary GetSummary()
        {
            var summary = new DashboardSummary();
            using (var connection = CreateConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
SELECT
    IFNULL((SELECT SUM(Total) FROM Orders WHERE date(ClosedAt) = date('now') AND Status = 'Closed'), 0) AS DailySales,
    IFNULL((SELECT COUNT(*) FROM RestaurantTables WHERE Status <> 'Free' AND IsActive = 1), 0) AS OpenTables,
    IFNULL((SELECT COUNT(*) FROM Orders WHERE Status IN ('Open', 'Held', 'SentToKitchen', 'Ready')), 0) AS ActiveOrders,
    IFNULL((SELECT COUNT(*) FROM Employees WHERE IsActive = 1), 0) AS EmployeesOnline,
    IFNULL((SELECT COUNT(*) FROM OrderItems WHERE SendToKitchen = 1 AND KitchenStatus IN ('New', 'Cooking')), 0) AS PendingKitchenOrders;";
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        summary.DailySales = ReadDecimal(reader, "DailySales");
                        summary.OpenTables = ReadInt(reader, "OpenTables");
                        summary.ActiveOrders = ReadInt(reader, "ActiveOrders");
                        summary.EmployeesOnline = ReadInt(reader, "EmployeesOnline");
                        summary.PendingKitchenOrders = ReadInt(reader, "PendingKitchenOrders");
                    }
                }
            }

            return summary;
        }
    }
}
