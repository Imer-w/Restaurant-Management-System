using System.Drawing;
using System.Windows.Forms;
using FastServePOS.Helpers;

namespace FastServePOS.Forms
{
    public partial class SettingsForm
    {
        private TextBox txtCompanyName;
        private TextBox txtAddress;
        private TextBox txtPhone;
        private TextBox txtTaxNumber;
        private TextBox txtCurrency;
        private TextBox txtPrinter;
        private TextBox txtBackupFolder;
        private TextBox txtLanguage;
        private Button btnSaveSettings;
        private Button btnBackup;
        private Button btnRestore;

        private void InitializeComponent()
        {
            txtCompanyName = new TextBox();
            txtAddress = new TextBox();
            txtPhone = new TextBox();
            txtTaxNumber = new TextBox();
            txtCurrency = new TextBox();
            txtPrinter = new TextBox();
            txtBackupFolder = new TextBox();
            txtLanguage = new TextBox();
            btnSaveSettings = UiPalette.CreatePrimaryButton("Save Settings");
            btnBackup = UiPalette.CreateSecondaryButton("Backup Script");
            btnRestore = UiPalette.CreateSecondaryButton("Restore Script");
            SuspendLayout();

            Text = "Settings";
            Load += SettingsForm_Load;

            var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(20) };
            var y = 20;
            AddLabeledTextBox(panel, "Company Name", txtCompanyName, ref y);
            AddLabeledTextBox(panel, "Address", txtAddress, ref y);
            AddLabeledTextBox(panel, "Phone", txtPhone, ref y);
            AddLabeledTextBox(panel, "Tax Number", txtTaxNumber, ref y);
            AddLabeledTextBox(panel, "Currency", txtCurrency, ref y);
            AddLabeledTextBox(panel, "Printer Name", txtPrinter, ref y);
            AddLabeledTextBox(panel, "Backup Folder", txtBackupFolder, ref y);
            AddLabeledTextBox(panel, "Language Code", txtLanguage, ref y);
            btnSaveSettings.Location = new Point(20, y + 10);
            btnBackup.Location = new Point(170, y + 10);
            btnRestore.Location = new Point(320, y + 10);
            btnSaveSettings.Click += BtnSaveSettings_Click;
            btnBackup.Click += BtnBackup_Click;
            btnRestore.Click += BtnRestore_Click;
            panel.Controls.Add(btnSaveSettings);
            panel.Controls.Add(btnBackup);
            panel.Controls.Add(btnRestore);

            Controls.Add(panel);
            ResumeLayout(false);
        }

        private static void AddLabeledTextBox(Control parent, string label, TextBox textBox, ref int y)
        {
            parent.Controls.Add(new Label { Text = label, Location = new Point(20, y), AutoSize = true });
            textBox.Location = new Point(20, y + 20);
            textBox.Width = 450;
            parent.Controls.Add(textBox);
            y += 55;
        }
    }
}
