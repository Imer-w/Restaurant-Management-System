using System.Collections.Generic;
using FastServePOS.Models;

namespace FastServePOS.Repositories
{
    public sealed class TableRepository : BaseRepository
    {
        public IList<Hall> GetHalls()
        {
            var halls = new List<Hall>();
            using (var connection = CreateConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "SELECT Id AS HallId, Name AS HallName, IsActive FROM Halls ORDER BY Name;";
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        halls.Add(new Hall
                        {
                            HallId = ReadInt(reader, "HallId"),
                            HallName = ReadString(reader, "HallName"),
                            IsActive = ReadBool(reader, "IsActive")
                        });
                    }
                }
            }

            return halls;
        }

        public IList<RestaurantTable> GetTables(int? hallId)
        {
            var items = new List<RestaurantTable>();
            using (var connection = CreateConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
SELECT t.Id AS TableId,
       t.HallId,
       IFNULL(h.Name, 'Main Hall') AS HallName,
       t.Name AS TableName,
       IFNULL(t.Capacity, 4) AS Capacity,
       t.Status AS StatusName,
       t.IsActive
FROM RestaurantTables t
LEFT JOIN Halls h ON h.Id = t.HallId
WHERE (@HallId IS NULL OR t.HallId = @HallId)
ORDER BY HallName, t.Name;";
                command.Parameters.AddWithValue("@HallId", (object)hallId ?? System.DBNull.Value);
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new RestaurantTable
                        {
                            TableId = ReadInt(reader, "TableId"),
                            HallId = ReadInt(reader, "HallId"),
                            HallName = ReadString(reader, "HallName"),
                            TableName = ReadString(reader, "TableName"),
                            Capacity = ReadInt(reader, "Capacity"),
                            Status = (TableStatus)System.Enum.Parse(typeof(TableStatus), ReadString(reader, "StatusName")),
                            IsActive = ReadBool(reader, "IsActive")
                        });
                    }
                }
            }

            return items;
        }

        public void SaveHall(Hall hall)
        {
            using (var connection = CreateConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = hall.HallId == 0
                    ? "INSERT INTO Halls(Name, IsActive) VALUES(@Name, @IsActive);"
                    : "UPDATE Halls SET Name = @Name, IsActive = @IsActive WHERE Id = @Id;";
                command.Parameters.AddWithValue("@Id", hall.HallId);
                command.Parameters.AddWithValue("@Name", hall.HallName);
                command.Parameters.AddWithValue("@IsActive", hall.IsActive ? 1 : 0);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void SaveTable(RestaurantTable table)
        {
            using (var connection = CreateConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = table.TableId == 0
                    ? @"INSERT INTO RestaurantTables(HallId, Name, Capacity, Status, IsActive)
                        VALUES(@HallId, @Name, @Capacity, @Status, @IsActive);"
                    : @"UPDATE RestaurantTables
                        SET HallId = @HallId,
                            Name = @Name,
                            Capacity = @Capacity,
                            Status = @Status,
                            IsActive = @IsActive
                        WHERE Id = @Id;";
                command.Parameters.AddWithValue("@Id", table.TableId);
                command.Parameters.AddWithValue("@HallId", table.HallId);
                command.Parameters.AddWithValue("@Name", table.TableName);
                command.Parameters.AddWithValue("@Capacity", table.Capacity);
                command.Parameters.AddWithValue("@Status", table.Status.ToString());
                command.Parameters.AddWithValue("@IsActive", table.IsActive ? 1 : 0);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void DeleteHall(int hallId)
        {
            using (var connection = CreateConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "DELETE FROM Halls WHERE Id = @Id;";
                command.Parameters.AddWithValue("@Id", hallId);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void DeleteTable(int tableId)
        {
            using (var connection = CreateConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "DELETE FROM RestaurantTables WHERE Id = @Id;";
                command.Parameters.AddWithValue("@Id", tableId);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void UpdateTableStatus(int tableId, TableStatus status)
        {
            using (var connection = CreateConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "UPDATE RestaurantTables SET Status = @Status WHERE Id = @Id;";
                command.Parameters.AddWithValue("@Status", status.ToString());
                command.Parameters.AddWithValue("@Id", tableId);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}
