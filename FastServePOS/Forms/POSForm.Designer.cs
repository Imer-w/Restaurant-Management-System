using System.Drawing;
using System.Windows.Forms;
using FastServePOS.Helpers;

namespace FastServePOS.Forms
{
    public partial class POSForm
    {
        private ComboBox cboHallFilter;
        private FlowLayoutPanel flowTables;
        private TextBox txtSearch;
        private ComboBox cboCategory;
        private DataGridView gridProducts;
        private DataGridView gridOrder;
        private Button btnAddItem;
        private Button btnRemoveItem;
        private Button btnQtyUp;
        private Button btnQtyDown;
        private ComboBox cboComment;
        private Button btnAddComment;
        private TextBox txtOrderNotes;
        private NumericUpDown numDiscount;
        private Label lblSelectedTable;
        private Label lblSubtotal;
        private Label lblVat;
        private Label lblTotal;
        private Button btnSaveOrder;
        private Button btnHoldOrder;
        private Button btnPayCash;
        private Button btnPayCard;
        private Button btnPrintPreview;

        private void InitializeComponent()
        {
            cboHallFilter = new ComboBox();
            flowTables = new FlowLayoutPanel();
            txtSearch = new TextBox();
            cboCategory = new ComboBox();
            gridProducts = DataGridViewFactory.CreateReadOnlyGrid();
            gridOrder = DataGridViewFactory.CreateReadOnlyGrid();
            btnAddItem = UiPalette.CreatePrimaryButton("Add Item");
            btnRemoveItem = UiPalette.CreateStatusButton("Remove", UiPalette.Danger);
            btnQtyUp = UiPalette.CreateSecondaryButton("Qty +");
            btnQtyDown = UiPalette.CreateSecondaryButton("Qty -");
            cboComment = new ComboBox();
            btnAddComment = UiPalette.CreateSecondaryButton("Add Comment");
            txtOrderNotes = new TextBox();
            numDiscount = new NumericUpDown();
            lblSelectedTable = new Label();
            lblSubtotal = new Label();
            lblVat = new Label();
            lblTotal = new Label();
            btnSaveOrder = UiPalette.CreatePrimaryButton("Save Order");
            btnHoldOrder = UiPalette.CreateSecondaryButton("Hold");
            btnPayCash = UiPalette.CreateStatusButton("Pay Cash", UiPalette.Success);
            btnPayCard = UiPalette.CreateStatusButton("Pay Card", UiPalette.Accent);
            btnPrintPreview = UiPalette.CreateSecondaryButton("Receipt Preview");
            SuspendLayout();

            Text = "POS";
            Load += POSForm_Load;

            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2, Padding = new Padding(15) };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));

            var leftPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(10) };
            leftPanel.Controls.Add(flowTables);
            leftPanel.Controls.Add(cboHallFilter);
            leftPanel.Controls.Add(CreateHeader("Restaurant Tables"));

            cboHallFilter.Dock = DockStyle.Top;
            cboHallFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHallFilter.SelectedIndexChanged += CboHallFilter_SelectedIndexChanged;

            flowTables.Dock = DockStyle.Fill;
            flowTables.AutoScroll = true;
            flowTables.Padding = new Padding(8);

            var centerPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(10) };
            var productTop = new Panel { Dock = DockStyle.Top, Height = 70 };
            txtSearch.Width = 180;
            txtSearch.Location = new Point(10, 35);
            txtSearch.TextChanged += TxtSearch_TextChanged;
            cboCategory.Width = 180;
            cboCategory.Location = new Point(200, 35);
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.SelectedIndexChanged += CboCategory_SelectedIndexChanged;
            btnAddItem.Location = new Point(390, 30);
            btnAddItem.Width = 120;
            btnAddItem.Click += BtnAddItem_Click;
            productTop.Controls.Add(CreateInlineLabel("Search", 10, 10));
            productTop.Controls.Add(txtSearch);
            productTop.Controls.Add(CreateInlineLabel("Category", 200, 10));
            productTop.Controls.Add(cboCategory);
            productTop.Controls.Add(btnAddItem);
            gridProducts.Dock = DockStyle.Fill;
            centerPanel.Controls.Add(gridProducts);
            centerPanel.Controls.Add(productTop);
            centerPanel.Controls.Add(CreateHeader("Products"));

            var rightPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(10) };
            lblSelectedTable.Text = "Selected Table: none";
            lblSelectedTable.Dock = DockStyle.Top;
            lblSelectedTable.Height = 30;
            lblSelectedTable.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            var actions = new Panel { Dock = DockStyle.Bottom, Height = 220 };
            btnQtyUp.Location = new Point(10, 10);
            btnQtyDown.Location = new Point(120, 10);
            btnRemoveItem.Location = new Point(230, 10);
            btnQtyUp.Click += BtnQtyUp_Click;
            btnQtyDown.Click += BtnQtyDown_Click;
            btnRemoveItem.Click += BtnRemoveItem_Click;

            cboComment.Location = new Point(10, 55);
            cboComment.Width = 170;
            btnAddComment.Location = new Point(190, 50);
            btnAddComment.Click += BtnAddComment_Click;

            txtOrderNotes.Location = new Point(10, 95);
            txtOrderNotes.Width = 320;
            txtOrderNotes.Height = 40;
            txtOrderNotes.Multiline = true;

            numDiscount.Location = new Point(340, 98);
            numDiscount.Width = 90;
            numDiscount.DecimalPlaces = 2;
            numDiscount.Maximum = 9999;
            numDiscount.ValueChanged += NumDiscount_ValueChanged;

            var totalsPanel = new Panel { Location = new Point(10, 145), Width = 430, Height = 70 };
            totalsPanel.Controls.Add(CreateInlineLabel("Subtotal", 0, 0));
            totalsPanel.Controls.Add(CreateValueLabel(ref lblSubtotal, 90, 0));
            totalsPanel.Controls.Add(CreateInlineLabel("VAT", 0, 22));
            totalsPanel.Controls.Add(CreateValueLabel(ref lblVat, 90, 22));
            totalsPanel.Controls.Add(CreateInlineLabel("Total", 0, 44));
            totalsPanel.Controls.Add(CreateValueLabel(ref lblTotal, 90, 44, true));

            btnSaveOrder.Location = new Point(450, 10);
            btnHoldOrder.Location = new Point(450, 55);
            btnPayCash.Location = new Point(450, 100);
            btnPayCard.Location = new Point(450, 145);
            btnPrintPreview.Location = new Point(450, 190);
            btnSaveOrder.Click += BtnSaveOrder_Click;
            btnHoldOrder.Click += BtnHoldOrder_Click;
            btnPayCash.Click += BtnPayCash_Click;
            btnPayCard.Click += BtnPayCard_Click;
            btnPrintPreview.Click += BtnPrintPreview_Click;

            actions.Controls.Add(btnQtyUp);
            actions.Controls.Add(btnQtyDown);
            actions.Controls.Add(btnRemoveItem);
            actions.Controls.Add(cboComment);
            actions.Controls.Add(btnAddComment);
            actions.Controls.Add(txtOrderNotes);
            actions.Controls.Add(numDiscount);
            actions.Controls.Add(CreateInlineLabel("Discount", 340, 78));
            actions.Controls.Add(totalsPanel);
            actions.Controls.Add(btnSaveOrder);
            actions.Controls.Add(btnHoldOrder);
            actions.Controls.Add(btnPayCash);
            actions.Controls.Add(btnPayCard);
            actions.Controls.Add(btnPrintPreview);

            gridOrder.Dock = DockStyle.Fill;
            rightPanel.Controls.Add(gridOrder);
            rightPanel.Controls.Add(actions);
            rightPanel.Controls.Add(lblSelectedTable);
            rightPanel.Controls.Add(CreateHeader("Current Order"));

            root.Controls.Add(leftPanel, 0, 0);
            root.SetRowSpan(leftPanel, 2);
            root.Controls.Add(centerPanel, 1, 0);
            root.SetRowSpan(centerPanel, 2);
            root.Controls.Add(rightPanel, 2, 0);
            root.SetRowSpan(rightPanel, 2);

            Controls.Add(root);
            ResumeLayout(false);
        }

        private static Control CreateHeader(string title)
        {
            return new Label { Text = title, Dock = DockStyle.Top, Height = 28, Font = new Font("Segoe UI", 11F, FontStyle.Bold) };
        }

        private static Label CreateInlineLabel(string text, int x, int y)
        {
            return new Label { Text = text, Location = new Point(x, y), AutoSize = true };
        }

        private static Label CreateValueLabel(ref Label target, int x, int y, bool bold = false)
        {
            target = new Label { Location = new Point(x, y), AutoSize = true, Font = new Font("Segoe UI", 10F, bold ? FontStyle.Bold : FontStyle.Regular), Text = "0.00" };
            return target;
        }
    }
}
