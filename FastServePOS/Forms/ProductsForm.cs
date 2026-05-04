using System;
using System.Linq;
using FastServePOS.Models;
using FastServePOS.Repositories;

namespace FastServePOS.Forms
{
    public partial class ProductsForm : BaseForm
    {
        private readonly ProductRepository _productRepository = new ProductRepository();
        private readonly CategoryRepository _categoryRepository = new CategoryRepository();
        private Product _selectedProduct;

        public ProductsForm()
        {
            InitializeComponent();
        }

        private void ProductsForm_Load(object sender, EventArgs e)
        {
            LoadLookups();
            LoadProducts();
        }

        private void LoadLookups()
        {
            cboCategory.DataSource = _categoryRepository.GetAll().ToList();
            cboCategory.DisplayMember = "CategoryName";
            cboCategory.ValueMember = "CategoryId";
        }

        private void LoadProducts()
        {
            gridProducts.DataSource = _productRepository.GetAll(txtSearch.Text.Trim(), null, false);
        }

        private void GridProducts_SelectionChanged(object sender, EventArgs e)
        {
            _selectedProduct = gridProducts.CurrentRow != null ? gridProducts.CurrentRow.DataBoundItem as Product : null;
            if (_selectedProduct == null) return;
            txtName.Text = _selectedProduct.ProductName;
            txtBarcode.Text = _selectedProduct.Barcode;
            numPrice.Value = _selectedProduct.UnitPrice;
            numVat.Value = _selectedProduct.VatPercent;
            cboCategory.SelectedValue = _selectedProduct.CategoryId;
            chkKitchen.Checked = _selectedProduct.SendToKitchen;
            chkActive.Checked = _selectedProduct.IsActive;
        }

        private void BtnNew_Click(object sender, EventArgs e)
        {
            _selectedProduct = null;
            txtName.Clear();
            txtBarcode.Clear();
            numPrice.Value = 0;
            numVat.Value = 18;
            chkKitchen.Checked = true;
            chkActive.Checked = true;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            var product = _selectedProduct ?? new Product();
            product.ProductName = txtName.Text.Trim();
            product.Barcode = txtBarcode.Text.Trim();
            product.UnitPrice = numPrice.Value;
            product.VatPercent = numVat.Value;
            product.CategoryId = (int)cboCategory.SelectedValue;
            product.SendToKitchen = chkKitchen.Checked;
            product.IsActive = chkActive.Checked;
            if (_selectedProduct != null) product.ProductId = _selectedProduct.ProductId;
            _productRepository.Save(product);
            LoadProducts();
            ShowInfo("Product saved.");
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedProduct == null) return;
            _productRepository.Delete(_selectedProduct.ProductId);
            LoadProducts();
            BtnNew_Click(sender, e);
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadProducts();
        }
    }
}
