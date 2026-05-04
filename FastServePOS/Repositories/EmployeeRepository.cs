using System;
using System.Collections.Generic;
using FastServePOS.Helpers;
using FastServePOS.Models;

namespace FastServePOS.Repositories
{
    public sealed class EmployeeRepository : BaseRepository
    {
        public IList<Employee> GetAllEmployees()
        {
            var items = new List<Employee>();
            using (var connection = CreateConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
SELECT e.Id AS EmployeeId,
       u.Id AS UserId,
       e.Name AS FullName,
       u.Username,
       u.Password,
       u.PIN,
       IFNULL(u.RFID, '') AS RfidCardId,
       r.Name AS RoleName,
       IFNULL(e.Salary, 0) AS Salary,
       IFNULL(e.Shift, '') AS ShiftName,
       e.IsActive
FROM Employees e
INNER JOIN Users u ON u.Id = e.UserId
INNER JOIN Roles r ON r.Id = u.RoleId
ORDER BY e.Name;";
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new Employee
                        {
                            EmployeeId = ReadInt(reader, "EmployeeId"),
                            UserId = ReadInt(reader, "UserId"),
                            FullName = ReadString(reader, "FullName"),
                            Username = ReadString(reader, "Username"),
                            PasswordHash = ReadString(reader, "Password"),
                            PinCode = ReadString(reader, "PIN"),
                            RfidCardId = ReadString(reader, "RfidCardId"),
                            Role = (UserRole)Enum.Parse(typeof(UserRole), ReadString(reader, "RoleName")),
                            Salary = ReadDecimal(reader, "Salary"),
                            ShiftName = ReadString(reader, "ShiftName"),
                            IsActive = ReadBool(reader, "IsActive")
                        });
                    }
                }
            }

            return items;
        }

        public void Save(Employee employee, string plainPassword, string plainPin)
        {
            using (var connection = CreateConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    int roleId;
                    using (var roleCommand = connection.CreateCommand())
                    {
                        roleCommand.Transaction = transaction;
                        roleCommand.CommandText = "SELECT Id FROM Roles WHERE Name = @RoleName LIMIT 1;";
                        roleCommand.Parameters.AddWithValue("@RoleName", employee.Role.ToString());
                        roleId = Convert.ToInt32(roleCommand.ExecuteScalar());
                    }

                    if (employee.UserId == 0)
                    {
                        using (var userCommand = connection.CreateCommand())
                        {
                            userCommand.Transaction = transaction;
                            userCommand.CommandText = @"
INSERT INTO Users(Username, Password, RoleId, RFID, PIN)
VALUES(@Username, @Password, @RoleId, @RFID, @PIN);
SELECT last_insert_rowid();";
                            userCommand.Parameters.AddWithValue("@Username", employee.Username);
                            userCommand.Parameters.AddWithValue("@Password", SecurityHelper.HashPassword(plainPassword));
                            userCommand.Parameters.AddWithValue("@RoleId", roleId);
                            userCommand.Parameters.AddWithValue("@RFID", DbNullIfEmpty(employee.RfidCardId));
                            userCommand.Parameters.AddWithValue("@PIN", SecurityHelper.HashPassword(plainPin));
                            employee.UserId = Convert.ToInt32((long)userCommand.ExecuteScalar());
                        }

                        using (var employeeCommand = connection.CreateCommand())
                        {
                            employeeCommand.Transaction = transaction;
                            employeeCommand.CommandText = @"
INSERT INTO Employees(UserId, Name, RoleId, Salary, Shift, IsActive)
VALUES(@UserId, @Name, @RoleId, @Salary, @Shift, @IsActive);";
                            employeeCommand.Parameters.AddWithValue("@UserId", employee.UserId);
                            employeeCommand.Parameters.AddWithValue("@Name", employee.FullName);
                            employeeCommand.Parameters.AddWithValue("@RoleId", roleId);
                            employeeCommand.Parameters.AddWithValue("@Salary", employee.Salary);
                            employeeCommand.Parameters.AddWithValue("@Shift", DbNullIfEmpty(employee.ShiftName));
                            employeeCommand.Parameters.AddWithValue("@IsActive", employee.IsActive ? 1 : 0);
                            employeeCommand.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        using (var userCommand = connection.CreateCommand())
                        {
                            userCommand.Transaction = transaction;
                            userCommand.CommandText = @"
UPDATE Users
SET Username = @Username,
    RoleId = @RoleId,
    RFID = @RFID,
    Password = CASE WHEN @Password = '' THEN Password ELSE @Password END,
    PIN = CASE WHEN @PIN = '' THEN PIN ELSE @PIN END
WHERE Id = @Id;";
                            userCommand.Parameters.AddWithValue("@Id", employee.UserId);
                            userCommand.Parameters.AddWithValue("@Username", employee.Username);
                            userCommand.Parameters.AddWithValue("@RoleId", roleId);
                            userCommand.Parameters.AddWithValue("@RFID", DbNullIfEmpty(employee.RfidCardId));
                            userCommand.Parameters.AddWithValue("@Password", string.IsNullOrWhiteSpace(plainPassword) ? string.Empty : SecurityHelper.HashPassword(plainPassword));
                            userCommand.Parameters.AddWithValue("@PIN", string.IsNullOrWhiteSpace(plainPin) ? string.Empty : SecurityHelper.HashPassword(plainPin));
                            userCommand.ExecuteNonQuery();
                        }

                        using (var employeeCommand = connection.CreateCommand())
                        {
                            employeeCommand.Transaction = transaction;
                            employeeCommand.CommandText = @"
UPDATE Employees
SET Name = @Name,
    RoleId = @RoleId,
    Salary = @Salary,
    Shift = @Shift,
    IsActive = @IsActive
WHERE Id = @Id;";
                            employeeCommand.Parameters.AddWithValue("@Id", employee.EmployeeId);
                            employeeCommand.Parameters.AddWithValue("@Name", employee.FullName);
                            employeeCommand.Parameters.AddWithValue("@RoleId", roleId);
                            employeeCommand.Parameters.AddWithValue("@Salary", employee.Salary);
                            employeeCommand.Parameters.AddWithValue("@Shift", DbNullIfEmpty(employee.ShiftName));
                            employeeCommand.Parameters.AddWithValue("@IsActive", employee.IsActive ? 1 : 0);
                            employeeCommand.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
            }
        }

        public void Delete(Employee employee)
        {
            using (var connection = CreateConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    using (var employeeCommand = connection.CreateCommand())
                    {
                        employeeCommand.Transaction = transaction;
                        employeeCommand.CommandText = "DELETE FROM Employees WHERE Id = @Id;";
                        employeeCommand.Parameters.AddWithValue("@Id", employee.EmployeeId);
                        employeeCommand.ExecuteNonQuery();
                    }

                    using (var userCommand = connection.CreateCommand())
                    {
                        userCommand.Transaction = transaction;
                        userCommand.CommandText = "DELETE FROM Users WHERE Id = @Id;";
                        userCommand.Parameters.AddWithValue("@Id", employee.UserId);
                        userCommand.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
            }
        }
    }
}
