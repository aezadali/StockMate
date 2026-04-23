using System;

namespace SIMS.Models
{
    public class Sale
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public decimal TotalAmount { get; set; }
        public int SoldByUserId { get; set; }
        public string PaymentStatus { get; set; } = "Pending"; // 'Pending', 'Completed', 'Failed'
        public string? StripeTransactionId { get; set; }
        public string? PaymentMethod { get; set; } // 'CreditCard', 'PayPal'
    }
}
