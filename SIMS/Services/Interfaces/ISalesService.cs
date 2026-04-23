using System.Collections.Generic;
using SIMS.Models;

namespace SIMS.Services.Interfaces
{
    public interface ISalesService
    {
        void ProcessSale(Sale sale, List<SaleItem> items, Models.PaymentResult? paymentResult = null);
        List<Sale> GetAllSales();
    }
}
