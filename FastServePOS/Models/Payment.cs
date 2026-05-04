using System;

namespace FastServePOS.Models
{
    public sealed class Payment
    {
        public int PaymentId { get; set; }
        public int OrderId { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaidAt { get; set; }
        public int CashierEmployeeId { get; set; }
    }
}
