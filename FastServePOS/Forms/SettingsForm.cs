using System;
using System.IO;
using FastServePOS.Models;
using FastServePOS.Repositories;
using FastServePOS.Services;

namespace FastServePOS.Forms
{
    public partial class SettingsForm : BaseForm
    {
        private readonly SettingsRepository _settingsRepository = new SettingsRepository();
        private readonly BackupService _backupService = new BackupService();

        public SettingsForm()
        {
            InitializeComponent();
        }

        private void SettingsForm_Load(object sender, EventArgs e)
        {
            var settings = _settingsRepository.GetSettings();
            txtCompanyName.Text = settings.CompanyName;
            txtAddress.Text = settings.Address;
            txtPhone.Text = settings.Phone;
            txtTaxNumber.Text = settings.TaxNumber;
            txtCurrency.Text = settings.Currency;
            txtPrinter.Text = settings.PrinterName;
            txtBackupFolder.Text = settings.BackupFolder;
            txtLanguage.Text = settings.LanguageCode;
        }

        private void BtnSaveSettings_Click(object sender, EventArgs e)
        {
            _settingsRepository.Save(new AppSettings
            {
                CompanyName = txtCompanyName.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                TaxNumber = txtTaxNumber.Text.Trim(),
                Currency = txtCurrency.Text.Trim(),
                PrinterName = txtPrinter.Text.Trim(),
                BackupFolder = txtBackupFolder.Text.Trim(),
                LanguageCode = txtLanguage.Text.Trim()
            });
            ShowInfo("Settings saved.");
        }

        private async void BtnBackup_Click(object sender, EventArgs e)
        {
            var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "FastServePOS.db");
            if (!File.Exists(dbPath))
            {
                ShowError("SQLite database file was not found.");
                return;
            }

            var backupPath = await _backupService.BackupDatabaseAsync(dbPath);
            ShowInfo("Backup created: " + backupPath);
        }

        private void BtnRestore_Click(object sender, EventArgs e)
        {
            using (var dialog = new System.Windows.Forms.OpenFileDialog())
            {
                dialog.Filter = "SQLite database|*.db";
                if (dialog.ShowDialog() != System.Windows.Forms.DialogResult.OK) return;
                var target = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "FastServePOS.db");
                File.Copy(dialog.FileName, target, true);
                ShowInfo("SQLite database restored successfully.");
            }
        }
    }
}
