using System.Drawing;
using System.Windows.Forms;
using FastServePOS.Helpers;

namespace FastServePOS.Forms
{
    public partial class CategoriesForm
    {
        private DataGridView gridCategories;
        private TextBox txtCategoryName;
        private CheckBox chkCategoryActive;
        private Button btnCategoryNew;
        private Button btnCategorySave;
        private Button btnCategoryDelete;

        private void InitializeComponent()
        {
            gridCategories = DataGridViewFactory.CreateReadOnlyGrid();
            txtCategoryName = new TextBox();
            chkCategoryActive = new CheckBox();
            btnCategoryNew = UiPalette.CreateSecondaryButton("New");
            btnCategorySave = UiPalette.CreatePrimaryButton("Save");
            btnCategoryDelete = UiPalette.CreateStatusButton("Delete", UiPalette.Danger);
            SuspendLayout();

            Text = "Categories";
            Load += CategoriesForm_Load;

            var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 650 };
            split.Panel1.BackColor = split.Panel2.BackColor = Color.White;
            split.Panel1.Padding = split.Panel2.Padding = new Padding(10);

            gridCategories.Dock = DockStyle.Fill;
            gridCategories.SelectionChanged += GridCategories_SelectionChanged;
            split.Panel1.Controls.Add(gridCategories);

            split.Panel2.Controls.Add(new Label { Text = "Category Name", Location = new Point(20, 20), AutoSize = true });
            txtCategoryName.Location = new Point(20, 40);
            txtCategoryName.Width = 240;
            split.Panel2.Controls.Add(txtCategoryName);
            chkCategoryActive.Text = "Active";
            chkCategoryActive.Location = new Point(20, 80);
            split.Panel2.Controls.Add(chkCategoryActive);
            btnCategoryNew.Location = new Point(20, 120);
            btnCategorySave.Location = new Point(110, 120);
            btnCategoryDelete.Location = new Point(200, 120);
            btnCategoryNew.Click += BtnCategoryNew_Click;
            btnCategorySave.Click += BtnCategorySave_Click;
            btnCategoryDelete.Click += BtnCategoryDelete_Click;
            split.Panel2.Controls.Add(btnCategoryNew);
            split.Panel2.Controls.Add(btnCategorySave);
            split.Panel2.Controls.Add(btnCategoryDelete);

            Controls.Add(split);
            ResumeLayout(false);
        }
    }
}
