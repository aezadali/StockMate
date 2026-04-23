using System;

namespace SIMS.Models
{
    public class PaymentRequest
    {
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "PKR";
        public string PaymentMethodId { get; set; } = string.Empty; // Stripe token from payment form
        public int SaleId { get; set; }
    }

    public class PaymentResult
    {
        public bool Success { get; set; }
        public string TransactionId { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty; // 'CreditCard' or 'PayPal'
        public string? ErrorMessage { get; set; }
    }
}
