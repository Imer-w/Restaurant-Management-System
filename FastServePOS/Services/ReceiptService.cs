using System;
using System.Linq;
using System.Text;
using FastServePOS.Models;
using FastServePOS.Repositories;

namespace FastServePOS.Services
{
    public sealed class ReceiptService
    {
        private readonly SettingsRepository _settingsRepository;

        public ReceiptService(SettingsRepository settingsRepository)
        {
            _settingsRepository = settingsRepository;
        }

        public string BuildReceipt(Order order, AppSettings settings, string cashierName)
        {
            if (settings == null)
            {
                settings = _settingsRepository.GetSettings();
            }

            var builder = new StringBuilder();
            builder.AppendLine(settings.CompanyName);
            builder.AppendLine(settings.Address);
            builder.AppendLine("Phone: " + settings.Phone);
            builder.AppendLine("Tax No: " + settings.TaxNumber);
            builder.AppendLine(new string('-', 38));
            builder.AppendLine("Receipt");
            builder.AppendLine("Date: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            builder.AppendLine("Table: " + order.TableName);
            builder.AppendLine("Cashier: " + cashierName);
            builder.AppendLine(new string('-', 38));

            foreach (var item in order.Items)
            {
                builder.AppendLine(item.ProductName);
                builder.AppendLine(string.Format("{0,4} x {1,8:N2}   VAT {2,5:N2}%", item.Quantity, item.UnitPrice, item.VatPercent));
                if (!string.IsNullOrWhiteSpace(item.ItemNote))
                {
                    builder.AppendLine("  * " + item.ItemNote);
                }
            }

            builder.AppendLine(new string('-', 38));
            builder.AppendLine(string.Format("Subtotal: {0,20:N2} {1}", order.Subtotal, settings.Currency));
            builder.AppendLine(string.Format("VAT:      {0,20:N2} {1}", order.VatAmount, settings.Currency));
            builder.AppendLine(string.Format("Discount: {0,20:N2} {1}", order.DiscountAmount, settings.Currency));
            builder.AppendLine(string.Format("TOTAL:    {0,20:N2} {1}", order.TotalAmount, settings.Currency));
            builder.AppendLine(new string('-', 38));
            builder.AppendLine("Items: " + order.Items.Count + " / Qty: " + order.Items.Sum(x => x.Quantity).ToString("N0"));
            builder.AppendLine("Thank you for your visit.");
            return builder.ToString();
        }
    }
}
