using System.Drawing;
using System.Windows.Forms;
using FastServePOS.Helpers;

namespace FastServePOS.Forms
{
    public partial class MainForm
    {
        private Panel panelSidebar;
        private Panel panelHeader;
        private Panel panelContent;
        private Label lblCurrentUser;
        private Button btnDashboard;
        private Button btnPos;
        private Button btnKitchen;
        private Button btnProducts;
        private Button btnCategories;
        private Button btnEmployees;
        private Button btnTables;
        private Button btnReports;
        private Button btnSettings;
        private Button btnLogout;

        private void InitializeComponent()
        {
            panelSidebar = new Panel();
            panelHeader = new Panel();
            panelContent = new Panel();
            lblCurrentUser = new Label();
            btnDashboard = UiPalette.CreatePrimaryButton("Dashboard");
            btnPos = UiPalette.CreateSecondaryButton("POS");
            btnKitchen = UiPalette.CreateSecondaryButton("Kitchen");
            btnProducts = UiPalette.CreateSecondaryButton("Products");
            btnCategories = UiPalette.CreateSecondaryButton("Categories");
            btnEmployees = UiPalette.CreateSecondaryButton("Employees");
            btnTables = UiPalette.CreateSecondaryButton("Tables");
            btnReports = UiPalette.CreateSecondaryButton("Reports");
            btnSettings = UiPalette.CreateSecondaryButton("Settings");
            btnLogout = UiPalette.CreateStatusButton("Logout", UiPalette.Danger);
            SuspendLayout();

            Text = "FastServe POS";
            WindowState = FormWindowState.Maximized;
            Load += MainForm_Load;

            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Width = 200;
            panelSidebar.BackColor = UiPalette.PrimaryDark;
            panelSidebar.Padding = new Padding(15);

            panelHeader.Dock = DockStyle.Top;
            panelHeader.Height = 50;
            panelHeader.BackColor = Color.White;

            panelContent.Dock = DockStyle.Fill;
            panelContent.BackColor = UiPalette.Surface;

            lblCurrentUser.AutoSize = true;
            lblCurrentUser.Location = new Point(20, 17);
            lblCurrentUser.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            panelHeader.Controls.Add(lblCurrentUser);

            var buttons = new[] { btnDashboard, btnPos, btnKitchen, btnProducts, btnCategories, btnEmployees, btnTables, btnReports, btnSettings, btnLogout };
            var top = 20;
            foreach (var button in buttons)
            {
                button.Width = 160;
                button.Location = new Point(20, top);
                top += 45;
                panelSidebar.Controls.Add(button);
            }

            btnDashboard.Click += BtnDashboard_Click;
            btnPos.Click += BtnPos_Click;
            btnKitchen.Click += BtnKitchen_Click;
            btnProducts.Click += BtnProducts_Click;
            btnCategories.Click += BtnCategories_Click;
            btnEmployees.Click += BtnEmployees_Click;
            btnTables.Click += BtnTables_Click;
            btnReports.Click += BtnReports_Click;
            btnSettings.Click += BtnSettings_Click;
            btnLogout.Click += BtnLogout_Click;

            Controls.Add(panelContent);
            Controls.Add(panelHeader);
            Controls.Add(panelSidebar);
            ResumeLayout(false);
        }
    }
}
