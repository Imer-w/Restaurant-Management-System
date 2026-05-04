using System.Data;
using System.Data.SQLite;

namespace FastServePOS.Repositories
{
    public sealed class ReportRepository : BaseRepository
    {
        public DataTable GetSalesReport(string mode)
        {
            var sql = string.Empty;
            switch (mode)
            {
                case "Daily":
                    sql = @"SELECT date(ClosedAt) AS SaleDate, COUNT(*) AS Bills, SUM(Total) AS TotalSales
                            FROM Orders WHERE Status = 'Closed'
                            GROUP BY date(ClosedAt)
                            ORDER BY SaleDate DESC;";
                    break;
                case "Monthly":
                    sql = @"SELECT strftime('%Y', ClosedAt) AS [Year], strftime('%m', ClosedAt) AS [Month], COUNT(*) AS Bills, SUM(Total) AS TotalSales
                            FROM Orders WHERE Status = 'Closed'
                            GROUP BY strftime('%Y', ClosedAt), strftime('%m', ClosedAt)
                            ORDER BY [Year] DESC, [Month] DESC;";
                    break;
                case "BestSelling":
                    sql = @"SELECT p.Name AS ProductName, SUM(oi.Quantity) AS QtySold, SUM(oi.Quantity * oi.UnitPrice) AS GrossSales
                            FROM OrderItems oi
                            INNER JOIN Products p ON p.Id = oi.ProductId
                            INNER JOIN Orders o ON o.Id = oi.OrderId
                            WHERE o.Status = 'Closed'
                            GROUP BY p.Name
                            ORDER BY QtySold DESC
                            LIMIT 50;";
                    break;
                case "SalesByWaiter":
                    sql = @"SELECT IFNULL(e.Name, 'Unknown') AS Waiter, COUNT(*) AS Bills, SUM(o.Total) AS TotalSales
                            FROM Orders o
                            LEFT JOIN Employees e ON e.Id = o.WaiterEmployeeId
                            WHERE o.Status = 'Closed'
                            GROUP BY IFNULL(e.Name, 'Unknown')
                            ORDER BY TotalSales DESC;";
                    break;
                case "Cancelled":
                    sql = @"SELECT o.Id AS OrderId, t.Name AS TableName, IFNULL(e.Name, 'Unknown') AS Waiter, o.OrderDate AS OpenedAt, o.ClosedAt, o.Total
                            FROM Orders o
                            INNER JOIN RestaurantTables t ON t.Id = o.TableId
                            LEFT JOIN Employees e ON e.Id = o.WaiterEmployeeId
                            WHERE o.Status = 'Cancelled'
                            ORDER BY o.Id DESC;";
                    break;
                case "Vat":
                    sql = @"SELECT date(o.ClosedAt) AS VatDate,
                                   SUM(oi.Quantity * oi.UnitPrice) AS NetSales,
                                   SUM((oi.Quantity * oi.UnitPrice) * (oi.VatPercent / 100.0)) AS VatAmount
                            FROM OrderItems oi
                            INNER JOIN Orders o ON o.Id = oi.OrderId
                            WHERE o.Status = 'Closed'
                            GROUP BY date(o.ClosedAt)
                            ORDER BY VatDate DESC;";
                    break;
            }

            var table = new DataTable();
            using (var connection = CreateConnection())
            using (var command = new SQLiteCommand(sql, connection))
            using (var adapter = new SQLiteDataAdapter(command))
            {
                adapter.Fill(table);
            }

            return table;
        }
    }
}
