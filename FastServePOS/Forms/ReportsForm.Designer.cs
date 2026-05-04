using System.Drawing;
using System.Windows.Forms;
using FastServePOS.Helpers;

namespace FastServePOS.Forms
{
    public partial class ReportsForm
    {
        private ComboBox cboReportType;
        private Button btnLoadReport;
        private Button btnExportCsv;
        private DataGridView gridReports;

        private void InitializeComponent()
        {
            cboReportType = new ComboBox();
            btnLoadReport = UiPalette.CreatePrimaryButton("Load Report");
            btnExportCsv = UiPalette.CreateSecondaryButton("Export CSV");
            gridReports = DataGridViewFactory.CreateReadOnlyGrid();
            SuspendLayout();

            Text = "Reports";
            Load += ReportsForm_Load;

            var top = new Panel { Dock = DockStyle.Top, Height = 65, BackColor = Color.White, Padding = new Padding(10) };
            top.Controls.Add(new Label { Text = "Report Type", Location = new Point(10, 10), AutoSize = true });
            cboReportType.Location = new Point(10, 30);
            cboReportType.Width = 180;
            cboReportType.DropDownStyle = ComboBoxStyle.DropDownList;
            btnLoadReport.Location = new Point(210, 25);
            btnExportCsv.Location = new Point(340, 25);
            btnLoadReport.Click += BtnLoadReport_Click;
            btnExportCsv.Click += BtnExportCsv_Click;
            top.Controls.Add(cboReportType);
            top.Controls.Add(btnLoadReport);
            top.Controls.Add(btnExportCsv);

            gridReports.Dock = DockStyle.Fill;
            Controls.Add(gridReports);
            Controls.Add(top);
            ResumeLayout(false);
        }
    }
}
