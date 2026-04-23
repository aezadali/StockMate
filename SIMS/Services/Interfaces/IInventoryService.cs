using System.Collections.Generic;
using SIMS.Models;

namespace SIMS.Services.Interfaces
{
    public interface IInventoryService
    {
        List<InventoryItem> GetInventoryStatus();
        List<InventoryItem> GetLowStockItems();
        List<InventoryItem> GetOutOfStockItems();
        void AdjustInventory(int productId, int quantityChange, string reason);
        List<InventoryAdjustmentRecord> GetAdjustmentHistory(int? productId = null, int limit = 100);
        InventoryValueReport GetInventoryValueReport();
        List<ProductSalesTrend> GetSalesTrend(int productId, int daysBack = 30);
    }
}
