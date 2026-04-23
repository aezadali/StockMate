using System;

namespace SIMS.Models
{
    public class InventoryItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int CurrentQuantity { get; set; }
        public string StockStatus { get; set; } = string.Empty; // "In Stock", "Low Stock", "Out of Stock"
    }

    public class InventoryAdjustmentRecord
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int QuantityChange { get; set; }
        public int OldQuantity { get; set; }
        public int NewQuantity { get; set; }
        public string Reason { get; set; } = string.Empty;
        public DateTime AdjustedAt { get; set; }
    }

    public class InventoryValueReport
    {
        public int TotalProducts { get; set; }
        public int TotalQuantity { get; set; }
        public decimal TotalInventoryValue { get; set; }
        public decimal AveragePrice { get; set; }
        public decimal MinPrice { get; set; }
        public decimal MaxPrice { get; set; }
        public int OutOfStockCount { get; set; }
        public int LowStockCount { get; set; }
    }

    public class ProductSalesTrend
    {
        public DateTime SaleDate { get; set; }
        public int QuantitySold { get; set; }
        public decimal Revenue { get; set; }
    }
}
