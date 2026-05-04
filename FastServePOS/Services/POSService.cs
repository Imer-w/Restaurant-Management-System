using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FastServePOS.Helpers;
using FastServePOS.Models;
using FastServePOS.Repositories;

namespace FastServePOS.Services
{
    public sealed class POSService
    {
        private readonly ProductRepository _productRepository = new ProductRepository();
        private readonly TableRepository _tableRepository = new TableRepository();
        private readonly OrderRepository _orderRepository = new OrderRepository();
        private readonly SettingsRepository _settingsRepository = new SettingsRepository();

        public Task<IList<RestaurantTable>> GetTablesAsync(int? hallId)
        {
            return Task.Run(() => _tableRepository.GetTables(hallId));
        }

        public Task<IList<Hall>> GetHallsAsync()
        {
            return Task.Run(() => _tableRepository.GetHalls());
        }

        public Task<IList<Product>> GetProductsAsync(string searchText, int? categoryId)
        {
            return Task.Run(() => _productRepository.GetAll(searchText, categoryId, true));
        }

        public Task<Order> GetOpenOrderByTableAsync(int tableId)
        {
            return Task.Run(() => _orderRepository.GetOpenOrderByTable(tableId));
        }

        public void Recalculate(Order order)
        {
            var subtotal = order.Items.Sum(item => item.Quantity * item.UnitPrice - item.DiscountAmount);
            var vat = order.Items.Sum(item => ((item.Quantity * item.UnitPrice) - item.DiscountAmount) * (item.VatPercent / 100M));
            order.Subtotal = Math.Round(subtotal, 2);
            order.VatAmount = Math.Round(vat, 2);
            order.TotalAmount = Math.Round(order.Subtotal + order.VatAmount - order.DiscountAmount, 2);
        }

        public Task SaveOrderAsync(Order order)
        {
            return Task.Run(() =>
            {
                Recalculate(order);
                _orderRepository.SaveOrder(order);
                AppLogger.Log("SaveOrder", "Order " + order.OrderId + " saved for table " + order.TableName);
            });
        }

        public Task CloseOrderAsync(Order order, PaymentMethod paymentMethod)
        {
            return Task.Run(() =>
            {
                Recalculate(order);
                var payment = new Payment
                {
                    OrderId = order.OrderId,
                    PaymentMethod = paymentMethod,
                    Amount = order.TotalAmount,
                    CashierEmployeeId = AppSession.Current != null ? AppSession.Current.EmployeeId : order.WaiterEmployeeId
                };
                _orderRepository.CloseOrder(order.OrderId, payment, "RC-" + DateTime.Now.ToString("yyyyMMddHHmmss"));
                AppLogger.Log("CloseOrder", "Order " + order.OrderId + " paid");
            });
        }

        public string BuildReceiptText(Order order)
        {
            var settings = _settingsRepository.GetSettings();
            var receiptService = new ReceiptService(_settingsRepository);
            return receiptService.BuildReceipt(order, settings, AppSession.Current != null ? AppSession.Current.FullName : order.WaiterName);
        }

        public void PrintReceipt(Order order)
        {
            var settings = _settingsRepository.GetSettings();
            var printer = new PrinterHelper(BuildReceiptText(order));
            printer.Print(settings.PrinterName);
        }
    }
}
