using System;
using FastServePOS.Models;

namespace FastServePOS.Repositories
{
    public sealed class AuthRepository : BaseRepository
    {
        public UserSession LoginByUsername(string username)
        {
            using (var connection = CreateConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
SELECT u.Id AS UserId,
       e.Id AS EmployeeId,
       COALESCE(e.Name, u.Username) AS FullName,
       u.Username,
       r.Name AS RoleName,
       IFNULL(e.Shift, '') AS ShiftName
FROM Users u
LEFT JOIN Employees e ON e.UserId = u.Id
LEFT JOIN Roles r ON r.Id = u.RoleId
WHERE u.Username = @Username
LIMIT 1;";
                command.Parameters.AddWithValue("@Username", username);
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return MapSession(reader);
                }
            }
        }

        public string GetPasswordHash(string username)
        {
            return GetScalarString("SELECT Password FROM Users WHERE Username = @Value LIMIT 1;", username);
        }

        public string GetPinHash(string username)
        {
            return GetScalarString("SELECT PIN FROM Users WHERE Username = @Value LIMIT 1;", username);
        }

        public UserSession LoginByPin(string pinHash)
        {
            using (var connection = CreateConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
SELECT u.Id AS UserId,
       e.Id AS EmployeeId,
       COALESCE(e.Name, u.Username) AS FullName,
       u.Username,
       r.Name AS RoleName,
       IFNULL(e.Shift, '') AS ShiftName
FROM Users u
LEFT JOIN Employees e ON e.UserId = u.Id
LEFT JOIN Roles r ON r.Id = u.RoleId
WHERE u.PIN = @PIN
LIMIT 1;";
                command.Parameters.AddWithValue("@PIN", pinHash);
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return MapSession(reader);
                }
            }
        }

        public UserSession LoginByRfid(string rfidCardId)
        {
            using (var connection = CreateConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
SELECT u.Id AS UserId,
       e.Id AS EmployeeId,
       COALESCE(e.Name, u.Username) AS FullName,
       u.Username,
       r.Name AS RoleName,
       IFNULL(e.Shift, '') AS ShiftName
FROM Users u
LEFT JOIN Employees e ON e.UserId = u.Id
LEFT JOIN Roles r ON r.Id = u.RoleId
WHERE u.RFID = @RFID
LIMIT 1;";
                command.Parameters.AddWithValue("@RFID", rfidCardId);
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return MapSession(reader);
                }
            }
        }

        private string GetScalarString(string sql, string value)
        {
            using (var connection = CreateConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = sql;
                command.Parameters.AddWithValue("@Value", value);
                connection.Open();
                var result = command.ExecuteScalar();
                return result == null || result == DBNull.Value ? string.Empty : Convert.ToString(result);
            }
        }

        private static UserSession MapSession(System.Data.IDataRecord reader)
        {
            return new UserSession
            {
                UserId = Convert.ToInt32(reader["UserId"]),
                EmployeeId = reader["EmployeeId"] == DBNull.Value ? 0 : Convert.ToInt32(reader["EmployeeId"]),
                FullName = Convert.ToString(reader["FullName"]),
                Username = Convert.ToString(reader["Username"]),
                ShiftName = Convert.ToString(reader["ShiftName"]),
                Role = (UserRole)Enum.Parse(typeof(UserRole), Convert.ToString(reader["RoleName"])),
                LoginTime = DateTime.Now
            };
        }
    }
}
