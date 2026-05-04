using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FastServePOS.Helpers;
using FastServePOS.Models;
using FastServePOS.Repositories;
using FastServePOS.Services;

namespace FastServePOS.Forms
{
    public partial class POSForm : BaseForm
    {
        private readonly POSService _posService = new POSService();
        private readonly CategoryRepository _categoryRepository = new CategoryRepository();
        private readonly BindingList<OrderItem> _orderItems = new BindingList<OrderItem>();
        private Order _currentOrder;
        private RestaurantTable _selectedTable;
        private IList<RestaurantTable> _tables;

        public POSForm()
        {
            InitializeComponent();
            gridProducts.AutoGenerateColumns = true;
            gridOrder.AutoGenerateColumns = true;
            gridOrder.DataSource = _orderItems;
        }

        private async void POSForm_Load(object sender, EventArgs e)
        {
            await LoadLookupsAsync();
            await LoadTablesAsync();
            await LoadProductsAsync();
        }

        private async System.Threading.Tasks.Task LoadLookupsAsync()
        {
            var halls = await _posService.GetHallsAsync();
            cboHallFilter.DataSource = halls.ToList();
            cboHallFilter.DisplayMember = "HallName";
            cboHallFilter.ValueMember = "HallId";

            var categories = _categoryRepository.GetAll().ToList();
            categories.Insert(0, new Category { CategoryId = 0, CategoryName = "All Categories", IsActive = true });
            cboCategory.DataSource = categories;
            cboCategory.DisplayMember = "CategoryName";
            cboCategory.ValueMember = "CategoryId";

            cboComment.Items.Clear();
            cboComment.Items.AddRange(new object[] { "no salad", "spicy", "extra sauce" });
            if (cboComment.Items.Count > 0) cboComment.SelectedIndex = 0;
        }

        private async System.Threading.Tasks.Task LoadTablesAsync()
        {
            var hallId = cboHallFilter.SelectedValue is int ? (int)cboHallFilter.SelectedValue : (int?)null;
            _tables = await _posService.GetTablesAsync(hallId);
            flowTables.Controls.Clear();

            foreach (var table in _tables)
            {
                var button = new Button();
                button.Width = 115;
                button.Height = 75;
                button.Text = table.TableName + Environment.NewLine + table.Status;
                button.Tag = table;
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.ForeColor = Color.White;
                button.Margin = new Padding(8);
                button.BackColor = GetStatusColor(table.Status);
                button.Click += TableButton_Click;
                flowTables.Controls.Add(button);
            }
        }

        private async System.Threading.Tasks.Task LoadProductsAsync()
        {
            var categoryId = cboCategory.SelectedValue is int && (int)cboCategory.SelectedValue > 0 ? (int?)cboCategory.SelectedValue : null;
            gridProducts.DataSource = await _posService.GetProductsAsync(txtSearch.Text.Trim(), categoryId);
        }

        private static Color GetStatusColor(TableStatus status)
        {
            if (status == TableStatus.Busy) return UiPalette.Danger;
            if (status == TableStatus.Reserved) return UiPalette.Warning;
            if (status == TableStatus.WaitingBill) return UiPalette.Accent;
            return UiPalette.Success;
        }

        private async void TableButton_Click(object sender, EventArgs e)
        {
            var table = (RestaurantTable)((Control)sender).Tag;
            _selectedTable = table;
            lblSelectedTable.Text = "Selected Table: " + table.TableName + " (" + table.HallName + ")";

            var order = await _posService.GetOpenOrderByTableAsync(table.TableId);
            _currentOrder = order ?? new Order
            {
                TableId = table.TableId,
                TableName = table.TableName,
                WaiterEmployeeId = AppSession.Current != null ? AppSession.Current.EmployeeId : 1,
                WaiterName = AppSession.Current != null ? AppSession.Current.FullName : string.Empty,
                Status = OrderStatus.Open,
                OpenedAt = DateTime.Now
            };

            _orderItems.Clear();
            foreach (var item in _currentOrder.Items)
            {
                _orderItems.Add(item);
            }

            txtOrderNotes.Text = _currentOrder.Notes;
            numDiscount.Value = _currentOrder.DiscountAmount;
            RefreshTotals();
        }

        private void BtnAddItem_Click(object sender, EventArgs e)
        {
            var product = gridProducts.CurrentRow != null ? gridProducts.CurrentRow.DataBoundItem as Product : null;
            if (_selectedTable == null)
            {
                ShowError("Please select a table first.");
                return;
            }

            if (product == null)
            {
                ShowError("Please select a product.");
                return;
            }

            var existing = _orderItems.FirstOrDefault(x => x.ProductId == product.ProductId && string.IsNullOrWhiteSpace(x.ItemNote));
            if (existing != null)
            {
                existing.Quantity += 1;
            }
            else
            {
                _orderItems.Add(new OrderItem
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    Quantity = 1,
                    UnitPrice = product.UnitPrice,
                    VatPercent = product.VatPercent,
                    SendToKitchen = product.SendToKitchen,
                    KitchenStatus = KitchenStatus.New
                });
            }

            gridOrder.Refresh();
            RefreshTotals();
        }

        private void BtnRemoveItem_Click(object sender, EventArgs e)
        {
            var item = gridOrder.CurrentRow != null ? gridOrder.CurrentRow.DataBoundItem as OrderItem : null;
            if (item == null) return;
            _orderItems.Remove(item);
            RefreshTotals();
        }

        private void BtnQtyUp_Click(object sender, EventArgs e)
        {
            var item = gridOrder.CurrentRow != null ? gridOrder.CurrentRow.DataBoundItem as OrderItem : null;
            if (item == null) return;
            item.Quantity += 1;
            gridOrder.Refresh();
            RefreshTotals();
        }

        private void BtnQtyDown_Click(object sender, EventArgs e)
        {
            var item = gridOrder.CurrentRow != null ? gridOrder.CurrentRow.DataBoundItem as OrderItem : null;
            if (item == null) return;
            if (item.Quantity > 1) item.Quantity -= 1;
            gridOrder.Refresh();
            RefreshTotals();
        }

        private void BtnAddComment_Click(object sender, EventArgs e)
        {
            var item = gridOrder.CurrentRow != null ? gridOrder.CurrentRow.DataBoundItem as OrderItem : null;
            if (item == null) return;
            item.ItemNote = Convert.ToString(cboComment.Text);
            gridOrder.Refresh();
        }

        private void RefreshTotals()
        {
            if (_currentOrder == null)
            {
                return;
            }

            _currentOrder.Items.Clear();
            foreach (var item in _orderItems) _currentOrder.Items.Add(item);
            _currentOrder.DiscountAmount = numDiscount.Value;
            _currentOrder.Notes = txtOrderNotes.Text.Trim();
            _posService.Recalculate(_currentOrder);

            lblSubtotal.Text = _currentOrder.Subtotal.ToString("N2");
            lblVat.Text = _currentOrder.VatAmount.ToString("N2");
            lblTotal.Text = _currentOrder.TotalAmount.ToString("N2");
        }

        private async void BtnSaveOrder_Click(object sender, EventArgs e)
        {
            await SaveCurrentOrderAsync(OrderStatus.Open);
        }

        private async void BtnHoldOrder_Click(object sender, EventArgs e)
        {
            await SaveCurrentOrderAsync(OrderStatus.Held);
        }

        private async System.Threading.Tasks.Task SaveCurrentOrderAsync(OrderStatus status)
        {
            if (_selectedTable == null || _currentOrder == null || !_orderItems.Any())
            {
                ShowError("Select a table and add products before saving.");
                return;
            }

            _currentOrder.Status = status;
            RefreshTotals();
            await _posService.SaveOrderAsync(_currentOrder);
            ShowInfo("Order saved successfully.");
            await LoadTablesAsync();
        }

        private async void BtnPayCash_Click(object sender, EventArgs e)
        {
            await PayAndPrintAsync(PaymentMethod.Cash);
        }

        private async void BtnPayCard_Click(object sender, EventArgs e)
        {
            await PayAndPrintAsync(PaymentMethod.Card);
        }

        private async System.Threading.Tasks.Task PayAndPrintAsync(PaymentMethod paymentMethod)
        {
            if (_currentOrder == null || _orderItems.Count == 0)
            {
                ShowError("No active order to pay.");
                return;
            }

            if (_currentOrder.OrderId == 0)
            {
                await SaveCurrentOrderAsync(OrderStatus.Ready);
            }

            _currentOrder.Status = OrderStatus.Closed;
            RefreshTotals();
            await _posService.CloseOrderAsync(_currentOrder, paymentMethod);
            _posService.PrintReceipt(_currentOrder);
            ShowInfo("Payment completed and receipt sent to printer.");
            _orderItems.Clear();
            _currentOrder = null;
            _selectedTable = null;
            lblSelectedTable.Text = "Selected Table: none";
            txtOrderNotes.Clear();
            numDiscount.Value = 0;
            RefreshTotals();
            await LoadTablesAsync();
        }

        private void BtnPrintPreview_Click(object sender, EventArgs e)
        {
            if (_currentOrder == null)
            {
                ShowError("Open an order first.");
                return;
            }

            RefreshTotals();
            MessageBox.Show(_posService.BuildReceiptText(_currentOrder), "Receipt Preview");
        }

        private async void CboHallFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsHandleCreated) await LoadTablesAsync();
        }

        private async void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            if (IsHandleCreated) await LoadProductsAsync();
        }

        private async void CboCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsHandleCreated) await LoadProductsAsync();
        }

        private void NumDiscount_ValueChanged(object sender, EventArgs e)
        {
            RefreshTotals();
        }
    }
}
