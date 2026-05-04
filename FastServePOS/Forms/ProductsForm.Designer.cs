using System.Drawing;
using System.Windows.Forms;
using FastServePOS.Helpers;

namespace FastServePOS.Forms
{
    public partial class ProductsForm
    {
        private DataGridView gridProducts;
        private TextBox txtSearch;
        private TextBox txtName;
        private TextBox txtBarcode;
        private NumericUpDown numPrice;
        private NumericUpDown numVat;
        private ComboBox cboCategory;
        private CheckBox chkKitchen;
        private CheckBox chkActive;
        private Button btnNew;
        private Button btnSave;
        private Button btnDelete;

        private void InitializeComponent()
        {
            gridProducts = DataGridViewFactory.CreateReadOnlyGrid();
            txtSearch = new TextBox();
            txtName = new TextBox();
            txtBarcode = new TextBox();
            numPrice = new NumericUpDown();
            numVat = new NumericUpDown();
            cboCategory = new ComboBox();
            chkKitchen = new CheckBox();
            chkActive = new CheckBox();
            btnNew = UiPalette.CreateSecondaryButton("New");
            btnSave = UiPalette.CreatePrimaryButton("Save");
            btnDelete = UiPalette.CreateStatusButton("Delete", UiPalette.Danger);
            SuspendLayout();

            Text = "Products";
            Load += ProductsForm_Load;

            var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 700 };
            var left = split.Panel1;
            var right = split.Panel2;
            left.Padding = new Padding(10);
            right.Padding = new Padding(10);
            left.BackColor = right.BackColor = Color.White;

            var top = new Panel { Dock = DockStyle.Top, Height = 60 };
            top.Controls.Add(new Label { Text = "Search", Location = new Point(10, 10), AutoSize = true });
            txtSearch.Location = new Point(10, 30);
            txtSearch.Width = 250;
            txtSearch.TextChanged += TxtSearch_TextChanged;
            top.Controls.Add(txtSearch);

            gridProducts.Dock = DockStyle.Fill;
            gridProducts.SelectionChanged += GridProducts_SelectionChanged;
            left.Controls.Add(gridProducts);
            left.Controls.Add(top);

            var y = 20;
            AddLabel(right, "Name", ref y); txtName.Location = new Point(20, y); txtName.Width = 260; right.Controls.Add(txtName); y += 40;
            AddLabel(right, "Barcode", ref y); txtBarcode.Location = new Point(20, y); txtBarcode.Width = 260; right.Controls.Add(txtBarcode); y += 40;
            AddLabel(right, "Price", ref y); numPrice.Location = new Point(20, y); numPrice.Width = 120; numPrice.DecimalPlaces = 2; numPrice.Maximum = 9999; right.Controls.Add(numPrice); y += 40;
            AddLabel(right, "VAT %", ref y); numVat.Location = new Point(20, y); numVat.Width = 120; numVat.DecimalPlaces = 2; numVat.Maximum = 100; right.Controls.Add(numVat); y += 40;
            AddLabel(right, "Category", ref y); cboCategory.Location = new Point(20, y); cboCategory.Width = 260; cboCategory.DropDownStyle = ComboBoxStyle.DropDownList; right.Controls.Add(cboCategory); y += 40;
            chkKitchen.Text = "Send to kitchen"; chkKitchen.Location = new Point(20, y); right.Controls.Add(chkKitchen); y += 30;
            chkActive.Text = "Active"; chkActive.Location = new Point(20, y); right.Controls.Add(chkActive); y += 40;
            btnNew.Location = new Point(20, y); btnSave.Location = new Point(110, y); btnDelete.Location = new Point(200, y);
            btnNew.Click += BtnNew_Click; btnSave.Click += BtnSave_Click; btnDelete.Click += BtnDelete_Click;
            right.Controls.Add(btnNew); right.Controls.Add(btnSave); right.Controls.Add(btnDelete);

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
