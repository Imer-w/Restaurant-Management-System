using System.Drawing;
using System.Windows.Forms;

namespace FastServePOS.Forms
{
    public partial class DashboardForm
    {
        private Label lblSalesValue;
        private Label lblTablesValue;
        private Label lblOrdersValue;
        private Label lblEmployeesValue;
        private Label lblKitchenValue;

        private void InitializeComponent()
        {
            SuspendLayout();
            Text = "Dashboard";
            Load += DashboardForm_Load;

            var layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 3;
            layout.RowCount = 2;
            layout.Padding = new Padding(20);
            for (var i = 0; i < 3; i++) layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            for (var i = 0; i < 2; i++) layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            lblSalesValue = AddCard(layout, 0, 0, "Today Sales");
            lblTablesValue = AddCard(layout, 1, 0, "Open Tables");
            lblOrdersValue = AddCard(layout, 2, 0, "Active Orders");
            lblEmployeesValue = AddCard(layout, 0, 1, "Employees Online");
            lblKitchenValue = AddCard(layout, 1, 1, "Kitchen Pending");
            AddCard(layout, 2, 1, "Status").Text = "Ready";

            Controls.Add(layout);
            ResumeLayout(false);
        }

        private static Label AddCard(TableLayoutPanel layout, int column, int row, string title)
        {
            var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(10) };
            var labelTitle = new Label { Text = title, Dock = DockStyle.Top, Height = 30, ForeColor = Color.DimGray, Padding = new Padding(15, 12, 0, 0) };
            var labelValue = new Label { Text = "0", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 24F, FontStyle.Bold), Padding = new Padding(15, 20, 0, 0) };
            panel.Controls.Add(labelValue);
            panel.Controls.Add(labelTitle);
            layout.Controls.Add(panel, column, row);
            return labelValue;
        }
    }
}
