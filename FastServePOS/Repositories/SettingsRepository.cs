using FastServePOS.Models;

namespace FastServePOS.Repositories
{
    public sealed class SettingsRepository : BaseRepository
    {
        public AppSettings GetSettings()
        {
            var settings = new AppSettings
            {
                CompanyName = GetValue("CompanyName", "FastServe POS"),
                Address = GetValue("Address", string.Empty),
                Phone = GetValue("Phone", string.Empty),
                TaxNumber = GetValue("TaxNumber", string.Empty),
                Currency = GetValue("Currency", "EUR"),
                LogoPath = GetValue("LogoPath", string.Empty),
                PrinterName = GetValue("PrinterName", string.Empty),
                BackupFolder = GetValue("BackupFolder", string.Empty),
                LanguageCode = GetValue("LanguageCode", "en-US")
            };
            return settings;
        }

        public void Save(AppSettings settings)
        {
            SaveValue("CompanyName", settings.CompanyName);
            SaveValue("Address", settings.Address);
            SaveValue("Phone", settings.Phone);
            SaveValue("TaxNumber", settings.TaxNumber);
            SaveValue("Currency", settings.Currency);
            SaveValue("LogoPath", settings.LogoPath);
            SaveValue("PrinterName", settings.PrinterName);
            SaveValue("BackupFolder", settings.BackupFolder);
            SaveValue("LanguageCode", settings.LanguageCode);
        }

        private string GetValue(string key, string defaultValue)
        {
            using (var connection = CreateConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "SELECT Value FROM Settings WHERE Key = @Key LIMIT 1;";
                command.Parameters.AddWithValue("@Key", key);
                connection.Open();
                var result = command.ExecuteScalar();
                return result == null || result == System.DBNull.Value ? defaultValue : System.Convert.ToString(result);
            }
        }

        private void SaveValue(string key, string value)
        {
            using (var connection = CreateConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
INSERT INTO Settings(Key, Value)
VALUES(@Key, @Value)
ON CONFLICT(Key) DO UPDATE SET Value = excluded.Value;";
                command.Parameters.AddWithValue("@Key", key);
                command.Parameters.AddWithValue("@Value", DbNullIfEmpty(value));
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}
