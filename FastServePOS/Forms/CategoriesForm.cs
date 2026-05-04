using System;
using FastServePOS.Models;
using FastServePOS.Repositories;

namespace FastServePOS.Forms
{
    public partial class CategoriesForm : BaseForm
    {
        private readonly CategoryRepository _categoryRepository = new CategoryRepository();
        private Category _selectedCategory;

        public CategoriesForm()
        {
            InitializeComponent();
        }

        private void CategoriesForm_Load(object sender, EventArgs e)
        {
            LoadCategories();
        }

        private void LoadCategories()
        {
            gridCategories.DataSource = _categoryRepository.GetAll();
        }

        private void GridCategories_SelectionChanged(object sender, EventArgs e)
        {
            _selectedCategory = gridCategories.CurrentRow != null ? gridCategories.CurrentRow.DataBoundItem as Category : null;
            if (_selectedCategory == null) return;
            txtCategoryName.Text = _selectedCategory.CategoryName;
            chkCategoryActive.Checked = _selectedCategory.IsActive;
        }

        private void BtnCategoryNew_Click(object sender, EventArgs e)
        {
            _selectedCategory = null;
            txtCategoryName.Clear();
            chkCategoryActive.Checked = true;
        }

        private void BtnCategorySave_Click(object sender, EventArgs e)
        {
            var category = _selectedCategory ?? new Category();
            category.CategoryName = txtCategoryName.Text.Trim();
            category.IsActive = chkCategoryActive.Checked;
            if (_selectedCategory != null) category.CategoryId = _selectedCategory.CategoryId;
            _categoryRepository.Save(category);
            LoadCategories();
        }

        private void BtnCategoryDelete_Click(object sender, EventArgs e)
        {
            if (_selectedCategory == null) return;
            _categoryRepository.Delete(_selectedCategory.CategoryId);
            LoadCategories();
            BtnCategoryNew_Click(sender, e);
        }
    }
}
