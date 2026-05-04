using System;
using System.Linq;
using FastServePOS.Models;
using FastServePOS.Repositories;

namespace FastServePOS.Forms
{
    public partial class EmployeesForm : BaseForm
    {
        private readonly EmployeeRepository _employeeRepository = new EmployeeRepository();
        private Employee _selectedEmployee;

        public EmployeesForm()
        {
            InitializeComponent();
        }

        private void EmployeesForm_Load(object sender, EventArgs e)
        {
            cboRole.DataSource = Enum.GetValues(typeof(UserRole));
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            gridEmployees.DataSource = _employeeRepository.GetAllEmployees();
        }

        private void GridEmployees_SelectionChanged(object sender, EventArgs e)
        {
            _selectedEmployee = gridEmployees.CurrentRow != null ? gridEmployees.CurrentRow.DataBoundItem as Employee : null;
            if (_selectedEmployee == null) return;
            txtFullName.Text = _selectedEmployee.FullName;
            txtUsername.Text = _selectedEmployee.Username;
            txtPin.Text = string.Empty;
            txtPassword.Text = string.Empty;
            txtRfid.Text = _selectedEmployee.RfidCardId;
            cboRole.SelectedItem = _selectedEmployee.Role;
            numSalary.Value = _selectedEmployee.Salary;
            txtShift.Text = _selectedEmployee.ShiftName;
            chkEmployeeActive.Checked = _selectedEmployee.IsActive;
        }

        private void BtnEmployeeNew_Click(object sender, EventArgs e)
        {
            _selectedEmployee = null;
            txtFullName.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtPin.Clear();
            txtRfid.Clear();
            txtShift.Clear();
            numSalary.Value = 0;
            chkEmployeeActive.Checked = true;
        }

        private void BtnEmployeeSave_Click(object sender, EventArgs e)
        {
            var employee = _selectedEmployee ?? new Employee();
            employee.FullName = txtFullName.Text.Trim();
            employee.Username = txtUsername.Text.Trim();
            employee.RfidCardId = txtRfid.Text.Trim();
            employee.Role = (UserRole)cboRole.SelectedItem;
            employee.Salary = numSalary.Value;
            employee.ShiftName = txtShift.Text.Trim();
            employee.IsActive = chkEmployeeActive.Checked;
            if (_selectedEmployee != null)
            {
                employee.EmployeeId = _selectedEmployee.EmployeeId;
                employee.UserId = _selectedEmployee.UserId;
            }

            _employeeRepository.Save(employee, txtPassword.Text.Trim(), txtPin.Text.Trim());
            LoadEmployees();
        }

        private void BtnEmployeeDelete_Click(object sender, EventArgs e)
        {
            if (_selectedEmployee == null) return;
            _employeeRepository.Delete(_selectedEmployee);
            LoadEmployees();
            BtnEmployeeNew_Click(sender, e);
        }
    }
}
