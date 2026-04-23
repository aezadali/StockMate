using System;
using System.Collections.Generic;

namespace SIMS.Models
{
    public class TopProduct
    {
        public string ProductName { get; set; } = string.Empty;
        public int TotalQuantity { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class RevenueTrend
    {
        public DateTime Date { get; set; }
        public decimal DailyRevenue { get; set; }
    }

    public class PaymentMethodStats
    {
        public string Method { get; set; } = string.Empty;
        public int Count { get; set; }
        public decimal TotalAmount { get; set; }
        public double Percentage { get; set; }
    }

    public class AnalyticsData
    {
        public List<TopProduct> TopSellingProducts { get; set; } = new();
        public List<RevenueTrend> RevenueTrends { get; set; } = new();
        public List<Product> LowStockProducts { get; set; } = new();
        public List<PaymentMethodStats> PaymentMethodBreakdown { get; set; } = new();
    }
}
