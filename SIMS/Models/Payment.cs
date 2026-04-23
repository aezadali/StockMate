using System;

namespace SIMS.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public int SaleId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "PKR";
        public string PaymentMethod { get; set; } = string.Empty; // 'CreditCard' or 'PayPal'
        public string StripeTransactionId { get; set; } = string.Empty;
        public string PaymentStatus { get; set; } = "Pending"; // 'Pending', 'Completed', 'Failed'
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? CompletedAt { get; set; }
    }
}
