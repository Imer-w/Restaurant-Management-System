using System;
using System.Windows.Forms;
using FastServePOS.Models;
using FastServePOS.Services;

namespace FastServePOS.Forms
{
    public partial class KitchenForm : BaseForm
    {
        private readonly KitchenService _kitchenService = new KitchenService();
        private readonly Timer _timer = new Timer();

        public KitchenForm()
        {
            InitializeComponent();
            _timer.Interval = 2000;
            _timer.Tick += async delegate { await LoadTicketsAsync(); };
        }

        private async void KitchenForm_Load(object sender, EventArgs e)
        {
            cboStatus.DataSource = Enum.GetValues(typeof(KitchenStatus));
            await LoadTicketsAsync();
            _timer.Start();
        }

        private async System.Threading.Tasks.Task LoadTicketsAsync()
        {
            gridKitchen.DataSource = await _kitchenService.GetTicketsAsync();
        }

        private async void BtnUpdateStatus_Click(object sender, EventArgs e)
        {
            var ticket = gridKitchen.CurrentRow != null ? gridKitchen.CurrentRow.DataBoundItem as KitchenOrderTicket : null;
            if (ticket == null) return;
            await _kitchenService.UpdateStatusAsync(ticket.OrderItemId, (KitchenStatus)cboStatus.SelectedItem);
            await LoadTicketsAsync();
        }
    }
}
