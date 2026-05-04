using System;
using System.Windows.Forms;
using FastServePOS.Helpers;
using FastServePOS.Models;

namespace FastServePOS.Forms
{
    public partial class MainForm : BaseForm
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblCurrentUser.Text = AppSession.Current == null
                ? "No active user"
                : AppSession.Current.FullName + " | " + AppSession.Current.Role;

            ApplyPermissions();
            OpenChild(new DashboardForm());
        }

        private void ApplyPermissions()
        {
            var role = AppSession.Current != null ? AppSession.Current.Role : UserRole.Waiter;

            btnProducts.Visible = role == UserRole.Admin || role == UserRole.Manager;
            btnCategories.Visible = role == UserRole.Admin || role == UserRole.Manager;
            btnEmployees.Visible = role == UserRole.Admin || role == UserRole.Manager;
            btnTables.Visible = role == UserRole.Admin || role == UserRole.Manager;
            btnSettings.Visible = role == UserRole.Admin || role == UserRole.Manager;
            btnReports.Visible = role != UserRole.Kitchen;
            btnDashboard.Visible = role != UserRole.Kitchen;
            btnPos.Visible = role != UserRole.Kitchen;
            btnKitchen.Visible = true;
        }

        private void OpenChild(Form form)
        {
            panelContent.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            panelContent.Controls.Add(form);
            form.Show();
        }

        private void BtnDashboard_Click(object sender, EventArgs e) { OpenChild(new DashboardForm()); }
        private void BtnPos_Click(object sender, EventArgs e) { OpenChild(new POSForm()); }
        private void BtnKitchen_Click(object sender, EventArgs e) { OpenChild(new KitchenForm()); }
        private void BtnProducts_Click(object sender, EventArgs e) { OpenChild(new ProductsForm()); }
        private void BtnCategories_Click(object sender, EventArgs e) { OpenChild(new CategoriesForm()); }
        private void BtnEmployees_Click(object sender, EventArgs e) { OpenChild(new EmployeesForm()); }
        private void BtnTables_Click(object sender, EventArgs e) { OpenChild(new TablesForm()); }
        private void BtnReports_Click(object sender, EventArgs e) { OpenChild(new ReportsForm()); }
        private void BtnSettings_Click(object sender, EventArgs e) { OpenChild(new SettingsForm()); }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            AppLogger.Log("Logout", "User logged out");
            AppSession.Current = null;
            Close();
        }
    }
}
