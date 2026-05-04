using System;
using FastServePOS.Services;

namespace FastServePOS.Forms
{
    public partial class DashboardForm : BaseForm
    {
        private readonly DashboardService _dashboardService = new DashboardService();

        public DashboardForm()
        {
            InitializeComponent();
        }

        private async void DashboardForm_Load(object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        private async System.Threading.Tasks.Task LoadDataAsync()
        {
            var summary = await _dashboardService.GetSummaryAsync();
            lblSalesValue.Text = summary.DailySales.ToString("N2");
            lblTablesValue.Text = summary.OpenTables.ToString();
            lblOrdersValue.Text = summary.ActiveOrders.ToString();
            lblEmployeesValue.Text = summary.EmployeesOnline.ToString();
            lblKitchenValue.Text = summary.PendingKitchenOrders.ToString();
        }
    }
}
