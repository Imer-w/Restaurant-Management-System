using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using FastServePOS.Services;

namespace FastServePOS.Forms
{
    public partial class ReportsForm : BaseForm
    {
        private readonly ReportService _reportService = new ReportService();

        public ReportsForm()
        {
            InitializeComponent();
        }

        private async void ReportsForm_Load(object sender, EventArgs e)
        {
            cboReportType.Items.AddRange(new object[] { "Daily", "Monthly", "BestSelling", "SalesByWaiter", "Cancelled", "Vat" });
            cboReportType.SelectedIndex = 0;
            await LoadReportAsync();
        }

        private async System.Threading.Tasks.Task LoadReportAsync()
        {
            gridReports.DataSource = await _reportService.GetReportAsync(Convert.ToString(cboReportType.SelectedItem));
        }

        private async void BtnLoadReport_Click(object sender, EventArgs e)
        {
            await LoadReportAsync();
        }

        private void BtnExportCsv_Click(object sender, EventArgs e)
        {
            var table = gridReports.DataSource as DataTable;
            if (table == null || table.Rows.Count == 0)
            {
                ShowError("Nothing to export.");
                return;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV files|*.csv";
                dialog.FileName = "report_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";
                if (dialog.ShowDialog() != System.Windows.Forms.DialogResult.OK) return;

                var builder = new StringBuilder();
                for (var i = 0; i < table.Columns.Count; i++)
                {
                    builder.Append(table.Columns[i].ColumnName);
                    if (i < table.Columns.Count - 1) builder.Append(",");
                }
                builder.AppendLine();

                foreach (DataRow row in table.Rows)
                {
                    for (var i = 0; i < table.Columns.Count; i++)
                    {
                        builder.Append(row[i]);
                        if (i < table.Columns.Count - 1) builder.Append(",");
                    }
                    builder.AppendLine();
                }

                File.WriteAllText(dialog.FileName, builder.ToString());
                ShowInfo("CSV exported successfully.");
            }
        }
    }
}
