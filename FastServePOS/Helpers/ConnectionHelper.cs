using System;
using System.Configuration;
using System.Data.SQLite;
using System.IO;
using System.Reflection;

namespace FastServePOS.Helpers
{
    public static class ConnectionHelper
    {
        public static string ConnectionString
        {
            get
            {
                var builder = new SQLiteConnectionStringBuilder(ConfigurationManager.ConnectionStrings["FastServePOS"].ConnectionString);
                if (!Path.IsPathRooted(builder.DataSource))
                {
                    builder.DataSource = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, builder.DataSource);
                }

                return builder.ConnectionString;
            }
        }

        public static SQLiteConnection CreateConnection()
        {
            return new SQLiteConnection(ConnectionString);
        }

        public static void InitializeDatabase()
        {
            var builder = new SQLiteConnectionStringBuilder(ConnectionString);
            var dataSource = builder.DataSource;
            if (!Path.IsPathRooted(dataSource))
            {
                dataSource = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, dataSource);
            }

            var directory = Path.GetDirectoryName(dataSource);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            if (!File.Exists(dataSource))
            {
                SQLiteConnection.CreateFile(dataSource);
            }

            using (var connection = new SQLiteConnection("Data Source=" + dataSource + ";Version=3;"))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "PRAGMA foreign_keys = ON;";
                    command.ExecuteNonQuery();
                }

                var sqlPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database", "FastServePOS.sql");
                if (!File.Exists(sqlPath))
                {
                    sqlPath = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? AppDomain.CurrentDomain.BaseDirectory, "Database", "FastServePOS.sql");
                }

                if (File.Exists(sqlPath))
                {
                    var script = File.ReadAllText(sqlPath);
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = script;
                        command.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
