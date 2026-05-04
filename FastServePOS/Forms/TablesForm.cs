using System;
using System.Linq;
using FastServePOS.Models;
using FastServePOS.Repositories;

namespace FastServePOS.Forms
{
    public partial class TablesForm : BaseForm
    {
        private readonly TableRepository _tableRepository = new TableRepository();
        private Hall _selectedHall;
        private RestaurantTable _selectedTable;

        public TablesForm()
        {
            InitializeComponent();
        }

        private void TablesForm_Load(object sender, EventArgs e)
        {
            cboTableStatus.DataSource = Enum.GetValues(typeof(TableStatus));
            LoadHalls();
            LoadTables();
        }

        private void LoadHalls()
        {
            var halls = _tableRepository.GetHalls().ToList();
            gridHalls.DataSource = halls;
            cboHall.DataSource = halls.ToList();
            cboHall.DisplayMember = "HallName";
            cboHall.ValueMember = "HallId";
        }

        private void LoadTables()
        {
            gridTables.DataSource = _tableRepository.GetTables(null);
        }

        private void GridHalls_SelectionChanged(object sender, EventArgs e)
        {
            _selectedHall = gridHalls.CurrentRow != null ? gridHalls.CurrentRow.DataBoundItem as Hall : null;
            if (_selectedHall == null) return;
            txtHallName.Text = _selectedHall.HallName;
            chkHallActive.Checked = _selectedHall.IsActive;
        }

        private void GridTables_SelectionChanged(object sender, EventArgs e)
        {
            _selectedTable = gridTables.CurrentRow != null ? gridTables.CurrentRow.DataBoundItem as RestaurantTable : null;
            if (_selectedTable == null) return;
            txtTableName.Text = _selectedTable.TableName;
            numCapacity.Value = _selectedTable.Capacity;
            cboHall.SelectedValue = _selectedTable.HallId;
            cboTableStatus.SelectedItem = _selectedTable.Status;
            chkTableActive.Checked = _selectedTable.IsActive;
        }

        private void BtnHallSave_Click(object sender, EventArgs e)
        {
            var hall = _selectedHall ?? new Hall();
            hall.HallName = txtHallName.Text.Trim();
            hall.IsActive = chkHallActive.Checked;
            if (_selectedHall != null) hall.HallId = _selectedHall.HallId;
            _tableRepository.SaveHall(hall);
            LoadHalls();
        }

        private void BtnHallDelete_Click(object sender, EventArgs e)
        {
            if (_selectedHall == null) return;
            _tableRepository.DeleteHall(_selectedHall.HallId);
            LoadHalls();
        }

        private void BtnTableSave_Click(object sender, EventArgs e)
        {
            var table = _selectedTable ?? new RestaurantTable();
            table.TableName = txtTableName.Text.Trim();
            table.HallId = (int)cboHall.SelectedValue;
            table.Capacity = (int)numCapacity.Value;
            table.Status = (TableStatus)cboTableStatus.SelectedItem;
            table.IsActive = chkTableActive.Checked;
            if (_selectedTable != null) table.TableId = _selectedTable.TableId;
            _tableRepository.SaveTable(table);
            LoadTables();
        }

        private void BtnTableDelete_Click(object sender, EventArgs e)
        {
            if (_selectedTable == null) return;
            _tableRepository.DeleteTable(_selectedTable.TableId);
            LoadTables();
        }
    }
}
