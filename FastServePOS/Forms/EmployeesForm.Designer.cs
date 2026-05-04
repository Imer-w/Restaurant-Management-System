using System.Drawing;
using System.Windows.Forms;
using FastServePOS.Helpers;

namespace FastServePOS.Forms
{
    public partial class EmployeesForm
    {
        private DataGridView gridEmployees;
        private TextBox txtFullName;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtPin;
        private TextBox txtRfid;
        private ComboBox cboRole;
        private NumericUpDown numSalary;
        private TextBox txtShift;
        private CheckBox chkEmployeeActive;
        private Button btnEmployeeNew;
        private Button btnEmployeeSave;
        private Button btnEmployeeDelete;

        private void InitializeComponent()
        {
            gridEmployees = DataGridViewFactory.CreateReadOnlyGrid();
            txtFullName = new TextBox();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            txtPin = new TextBox();
            txtRfid = new TextBox();
            cboRole = new ComboBox();
            numSalary = new NumericUpDown();
            txtShift = new TextBox();
            chkEmployeeActive = new CheckBox();
            btnEmployeeNew = UiPalette.CreateSecondaryButton("New");
            btnEmployeeSave = UiPalette.CreatePrimaryButton("Save");
            btnEmployeeDelete = UiPalette.CreateStatusButton("Delete", UiPalette.Danger);
            SuspendLayout();

            Text = "Employees";
            Load += EmployeesForm_Load;

            var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 700 };
            split.Panel1.BackColor = split.Panel2.BackColor = Color.White;
            split.Panel1.Padding = split.Panel2.Padding = new Padding(10);

            gridEmployees.Dock = DockStyle.Fill;
            gridEmployees.SelectionChanged += GridEmployees_SelectionChanged;
            split.Panel1.Controls.Add(gridEmployees);

            var y = 20;
            AddLabel(split.Panel2, "Full Name", ref y); txtFullName.Location = new Point(20, y); txtFullName.Width = 260; split.Panel2.Controls.Add(txtFullName); y += 40;
            AddLabel(split.Panel2, "Username", ref y); txtUsername.Location = new Point(20, y); txtUsername.Width = 260; split.Panel2.Controls.Add(txtUsername); y += 40;
            AddLabel(split.Panel2, "Password", ref y); txtPassword.Location = new Point(20, y); txtPassword.Width = 260; txtPassword.PasswordChar = '*'; split.Panel2.Controls.Add(txtPassword); y += 40;
            AddLabel(split.Panel2, "PIN", ref y); txtPin.Location = new Point(20, y); txtPin.Width = 140; txtPin.PasswordChar = '*'; split.Panel2.Controls.Add(txtPin); y += 40;
            AddLabel(split.Panel2, "RFID Card", ref y); txtRfid.Location = new Point(20, y); txtRfid.Width = 260; split.Panel2.Controls.Add(txtRfid); y += 40;
            AddLabel(split.Panel2, "Role", ref y); cboRole.Location = new Point(20, y); cboRole.Width = 180; cboRole.DropDownStyle = ComboBoxStyle.DropDownList; split.Panel2.Controls.Add(cboRole); y += 40;
            AddLabel(split.Panel2, "Salary", ref y); numSalary.Location = new Point(20, y); numSalary.Width = 120; numSalary.DecimalPlaces = 2; numSalary.Maximum = 100000; split.Panel2.Controls.Add(numSalary); y += 40;
            AddLabel(split.Panel2, "Shift", ref y); txtShift.Location = new Point(20, y); txtShift.Width = 260; split.Panel2.Controls.Add(txtShift); y += 40;
            chkEmployeeActive.Text = "Active"; chkEmployeeActive.Location = new Point(20, y); split.Panel2.Controls.Add(chkEmployeeActive); y += 40;
            btnEmployeeNew.Location = new Point(20, y); btnEmployeeSave.Location = new Point(110, y); btnEmployeeDelete.Location = new Point(200, y);
            btnEmployeeNew.Click += BtnEmployeeNew_Click; btnEmployeeSave.Click += BtnEmployeeSave_Click; btnEmployeeDelete.Click += BtnEmployeeDelete_Click;
            split.Panel2.Controls.Add(btnEmployeeNew); split.Panel2.Controls.Add(btnEmployeeSave); split.Panel2.Controls.Add(btnEmployeeDelete);

            Controls.Add(split);
            ResumeLayout(false);
        }

        private static void AddLabel(Control parent, string text, ref int y)
        {
            parent.Controls.Add(new Label { Text = text, Location = new Point(20, y), AutoSize = true });
            y += 18;
        }
    }
}
