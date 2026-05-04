using System.IO;
using System.Threading.Tasks;
using FastServePOS.Repositories;

namespace FastServePOS.Services
{
    public sealed class BackupService
    {
        private readonly SettingsRepository _settingsRepository = new SettingsRepository();

        public Task<string> BackupDatabaseAsync(string databaseFilePath)
        {
            return Task.Run(() =>
            {
                var settings = _settingsRepository.GetSettings();
                var targetFolder = string.IsNullOrWhiteSpace(settings.BackupFolder)
                    ? Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Backups")
                    : settings.BackupFolder;
                Directory.CreateDirectory(targetFolder);
                var targetPath = Path.Combine(targetFolder, "FastServePOS_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".db");
                File.Copy(databaseFilePath, targetPath, true);
                return targetPath;
            });
        }
    }
}
