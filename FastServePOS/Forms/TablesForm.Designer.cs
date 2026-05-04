using System.Drawing;
using System.Windows.Forms;
using FastServePOS.Helpers;

namespace FastServePOS.Forms
{
    public partial class TablesForm
    {
        private DataGridView gridHalls;
        private DataGridView gridTables;
        private TextBox txtHallName;
        private CheckBox chkHallActive;
        private Button btnHallSave;
        private Button btnHallDelete;
        private TextBox txtTableName;
        private ComboBox cboHall;
        private NumericUpDown numCapacity;
        private ComboBox cboTableStatus;
        private CheckBox chkTableActive;
        private Button btnTableSave;
        private Button btnTableDelete;

        private void InitializeComponent()
        {
            gridHalls = DataGridViewFactory.CreateReadOnlyGrid();
            gridTables = DataGridViewFactory.CreateReadOnlyGrid();
            txtHallName = new TextBox();
            chkHallActive = new CheckBox();
            btnHallSave = UiPalette.CreatePrimaryButton("Save Hall");
            btnHallDelete = UiPalette.CreateStatusButton("Delete Hall", UiPalette.Danger);
            txtTableName = new TextBox();
            cboHall = new ComboBox();
            numCapacity = new NumericUpDown();
            cboTableStatus = new ComboBox();
            chkTableActive = new CheckBox();
            btnTableSave = UiPalette.CreatePrimaryButton("Save Table");
            btnTableDelete = UiPalette.CreateStatusButton("Delete Table", UiPalette.Danger);
            SuspendLayout();

            Text = "Tables & Halls";
            Load += TablesForm_Load;

            var tabs = new TabControl { Dock = DockStyle.Fill };
            var hallsTab = new TabPage("Halls");
            var tablesTab = new TabPage("Tables");
            tabs.TabPages.Add(hallsTab);
            tabs.TabPages.Add(tablesTab);

            var hallsSplit = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 650 };
            hallsSplit.Panel1.BackColor = hallsSplit.Panel2.BackColor = Color.White;
            hallsSplit.Panel1.Padding = hallsSplit.Panel2.Padding = new Padding(10);
            gridHalls.Dock = DockStyle.Fill;
            gridHalls.SelectionChanged += GridHalls_SelectionChanged;
            hallsSplit.Panel1.Controls.Add(gridHalls);
            hallsSplit.Panel2.Controls.Add(new Label { Text = "Hall Name", Location = new Point(20, 20), AutoSize = true });
            txtHallName.Location = new Point(20, 40); txtHallName.Width = 220;
            chkHallActive.Text = "Active"; chkHallActive.Location = new Point(20, 80);
            btnHallSave.Location = new Point(20, 120); btnHallDelete.Location = new Point(130, 120);
            btnHallSave.Click += BtnHallSave_Click; btnHallDelete.Click += BtnHallDelete_Click;
            hallsSplit.Panel2.Controls.Add(txtHallName); hallsSplit.Panel2.Controls.Add(chkHallActive); hallsSplit.Panel2.Controls.Add(btnHallSave); hallsSplit.Panel2.Controls.Add(btnHallDelete);
            hallsTab.Controls.Add(hallsSplit);

            var tablesSplit = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 650 };
            tablesSplit.Panel1.BackColor = tablesSplit.Panel2.BackColor = Color.White;
            tablesSplit.Panel1.Padding = tablesSplit.Panel2.Padding = new Padding(10);
            gridTables.Dock = DockStyle.Fill;
            gridTables.SelectionChanged += GridTables_SelectionChanged;
            tablesSplit.Panel1.Controls.Add(gridTables);

            tablesSplit.Panel2.Controls.Add(new Label { Text = "Table Name", Location = new Point(20, 20), AutoSize = true });
            txtTableName.Location = new Point(20, 40); txtTableName.Width = 220;
            tablesSplit.Panel2.Controls.Add(txtTableName);
            tablesSplit.Panel2.Controls.Add(new Label { Text = "Hall", Location = new Point(20, 80), AutoSize = true });
            cboHall.Location = new Point(20, 100); cboHall.Width = 220; cboHall.DropDownStyle = ComboBoxStyle.DropDownList;
            tablesSplit.Panel2.Controls.Add(cboHall);
            tablesSplit.Panel2.Controls.Add(new Label { Text = "Capacity", Location = new Point(20, 140), AutoSize = true });
            numCapacity.Location = new Point(20, 160); numCapacity.Width = 120; numCapacity.Maximum = 100;
            tablesSplit.Panel2.Controls.Add(numCapacity);
            tablesSplit.Panel2.Controls.Add(new Label { Text = "Status", Location = new Point(20, 200), AutoSize = true });
            cboTableStatus.Location = new Point(20, 220); cboTableStatus.Width = 220; cboTableStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            tablesSplit.Panel2.Controls.Add(cboTableStatus);
            chkTableActive.Text = "Active"; chkTableActive.Location = new Point(20, 260);
            tablesSplit.Panel2.Controls.Add(chkTableActive);
            btnTableSave.Location = new Point(20, 300); btnTableDelete.Location = new Point(130, 300);
            btnTableSave.Click += BtnTableSave_Click; btnTableDelete.Click += BtnTableDelete_Click;
            tablesSplit.Panel2.Controls.Add(btnTableSave); tablesSplit.Panel2.Controls.Add(btnTableDelete);
            tablesTab.Controls.Add(tablesSplit);

            Controls.Add(tabs);
            ResumeLayout(false);
        }
    }
}
