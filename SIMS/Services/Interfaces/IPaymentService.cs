using SIMS.Models;

namespace SIMS.Services.Interfaces
{
    public interface IPaymentService
    {
        string CreateCheckoutSession(decimal amount, int saleId, string successUrl, string cancelUrl);
        PaymentResult ValidateCheckoutSession(string sessionId, decimal expectedAmount, int saleId);
        string GetCheckoutUrl(string sessionId);
        bool RefundPayment(string transactionId, decimal amount);
    }
}
