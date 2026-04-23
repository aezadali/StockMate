using System;
using System.Collections.Generic;
using Stripe;
using Stripe.Checkout;
using SIMS.Helpers;
using SIMS.Models;

using SIMS.Services.Interfaces;

namespace SIMS.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly string _stripeSecretKey;

        public PaymentService()
        {
            try
            {
                ConfigHelper.LoadConfiguration();
                
                // Check if keys are configured
                if (!ConfigHelper.IsStripeConfigured())
                {
                    throw new InvalidOperationException(
                        "Stripe API keys not configured. Please update appsettings.json with your Stripe keys from https://dashboard.stripe.com/apikeys");
                }

                _stripeSecretKey = ConfigHelper.GetStripeSecretKey();
                StripeConfiguration.ApiKey = _stripeSecretKey;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to initialize PaymentService. Ensure Stripe keys are configured in appsettings.json", ex);
            }
        }

        /// <summary>
        /// Creates a Stripe Checkout Session for payment
        /// </summary>
        public string CreateCheckoutSession(decimal amount, int saleId, string successUrl, string cancelUrl)
        {
            try
            {
                ValidatePaymentAmount(amount);

                var sessionOptions = new SessionCreateOptions
                {
                    PaymentMethodTypes = new List<string> { "card", "paypal" },
                    LineItems = new List<SessionLineItemOptions>
                    {
                        new SessionLineItemOptions
                        {
                            PriceData = new SessionLineItemPriceDataOptions
                            {
                                UnitAmount = (long)(amount * 100), // Stripe expects amount in cents
                                Currency = "pkr",
                                ProductData = new SessionLineItemPriceDataProductDataOptions
                                {
                                    Name = $"Sales Order #{saleId}",
                                    Description = "StockMate Point of Sale Transaction"
                                }
                            },
                            Quantity = 1
                        }
                    },
                    Mode = "payment",
                    SuccessUrl = successUrl,
                    CancelUrl = cancelUrl,
                    Metadata = new Dictionary<string, string>
                    {
                        { "SaleId", saleId.ToString() }
                    }
                };

                var service = new SessionService();
                var session = service.Create(sessionOptions);

                return session.Id;
            }
            catch (StripeException ex)
            {
                throw new InvalidOperationException($"Failed to create Stripe checkout session: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Unexpected error creating checkout session: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Retrieves and validates a Stripe Checkout Session
        /// </summary>
        public PaymentResult ValidateCheckoutSession(string sessionId, decimal expectedAmount, int saleId)
        {
            try
            {
                var service = new SessionService();
                var session = service.Get(sessionId);

                if (session == null)
                    return new PaymentResult
                    {
                        Success = false,
                        ErrorMessage = "Session not found"
                    };

                if (session.PaymentStatus != "paid")
                    return new PaymentResult
                    {
                        Success = false,
                        ErrorMessage = $"Payment status is {session.PaymentStatus}, expected 'paid'"
                    };

                // Verify amount matches
                long sessionAmount = session.AmountTotal ?? 0;
                long expectedCents = (long)(expectedAmount * 100);
                if (sessionAmount != expectedCents)
                    return new PaymentResult
                    {
                        Success = false,
                        ErrorMessage = $"Amount mismatch. Expected {expectedAmount} PKR, got {sessionAmount / 100m} PKR"
                    };

                // Determine payment method (card or paypal)
                string paymentMethod = "CreditCard"; // Default
                if (session.PaymentMethodTypes?.Count > 0 && session.PaymentMethodTypes[0] == "paypal")
                    paymentMethod = "PayPal";

                // Extract payment intent ID (Stripe transaction ID)
                string transactionId = session.PaymentIntentId ?? session.Id;

                return new PaymentResult
                {
                    Success = true,
                    TransactionId = transactionId,
                    PaymentMethod = paymentMethod
                };
            }
            catch (StripeException ex)
            {
                return new PaymentResult
                {
                    Success = false,
                    ErrorMessage = $"Stripe error: {ex.Message}"
                };
            }
            catch (Exception ex)
            {
                return new PaymentResult
                {
                    Success = false,
                    ErrorMessage = $"Unexpected error validating session: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Generates the Stripe Checkout URL (hosted payment page)
        /// </summary>
        public string GetCheckoutUrl(string sessionId)
        {
            return $"https://checkout.stripe.com/pay/{sessionId}";
        }

        /// <summary>
        /// Validates payment amount is positive and reasonable
        /// </summary>
        private void ValidatePaymentAmount(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Payment amount must be greater than zero");

            if (amount > 999999.99m)
                throw new ArgumentException("Payment amount exceeds maximum allowed");
        }

        /// <summary>
        /// Mock refund for demonstration (requires additional setup for production)
        /// </summary>
        public bool RefundPayment(string transactionId, decimal amount)
        {
            try
            {
                var refundOptions = new RefundCreateOptions
                {
                    PaymentIntent = transactionId,
                    Amount = (long)(amount * 100)
                };

                var service = new RefundService();
                var refund = service.Create(refundOptions);

                return refund.Status == "succeeded";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Refund failed: {ex.Message}");
                return false;
            }
        }
    }
}
