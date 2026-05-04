using System.Drawing;
using System.Windows.Forms;
using FastServePOS.Helpers;

namespace FastServePOS.Forms
{
    public partial class KitchenForm
    {
        private DataGridView gridKitchen;
        private ComboBox cboStatus;
        private Button btnUpdateStatus;

        private void InitializeComponent()
        {
            gridKitchen = DataGridViewFactory.CreateReadOnlyGrid();
            cboStatus = new ComboBox();
            btnUpdateStatus = UiPalette.CreatePrimaryButton("Update Status");
            SuspendLayout();

            Text = "Kitchen Display";
            Load += KitchenForm_Load;

            var top = new Panel { Dock = DockStyle.Top, Height = 65, BackColor = Color.White, Padding = new Padding(10) };
            top.Controls.Add(new Label { Text = "Kitchen Status", Location = new Point(10, 10), AutoSize = true });
            cboStatus.Location = new Point(10, 30);
            cboStatus.Width = 180;
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            btnUpdateStatus.Location = new Point(210, 25);
            btnUpdateStatus.Click += BtnUpdateStatus_Click;
            top.Controls.Add(cboStatus);
            top.Controls.Add(btnUpdateStatus);

            gridKitchen.Dock = DockStyle.Fill;
            Controls.Add(gridKitchen);
            Controls.Add(top);
            ResumeLayout(false);
        }
    }
}
