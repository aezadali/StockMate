using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Sqlite;
using SIMS.Data;
using SIMS.Models;

using SIMS.Services.Interfaces;

namespace SIMS.Services
{
    public class AnalyticsService : IAnalyticsService
    {
        public AnalyticsData GetDashboardData(int days = 7, int lowStockThreshold = 10)
        {
            var data = new AnalyticsData();
            
            data.TopSellingProducts = GetTopSellingProducts(5);
            data.RevenueTrends = GetRevenueTrends(days);
            data.LowStockProducts = GetLowStockProducts(lowStockThreshold);
            data.PaymentMethodBreakdown = GetPaymentMethodBreakdown();

            return data;
        }

        private List<TopProduct> GetTopSellingProducts(int count)
        {
            var list = new List<TopProduct>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT ProductName, SUM(Quantity) as TotalQuantity, SUM(Quantity * UnitPrice) as TotalRevenue
                    FROM SaleItems
                    GROUP BY ProductName
                    ORDER BY TotalQuantity DESC
                    LIMIT @count";
                
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@count", count);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new TopProduct
                            {
                                ProductName = reader["ProductName"]?.ToString() ?? "Unknown",
                                TotalQuantity = Convert.ToInt32(reader["TotalQuantity"]),
                                TotalRevenue = Convert.ToDecimal(reader["TotalRevenue"])
                            });
                        }
                    }
                }
            }
            return list;
        }

        private List<RevenueTrend> GetRevenueTrends(int days)
        {
            var list = new List<RevenueTrend>();
            var startDate = DateTime.Today.AddDays(-(days - 1));
            
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT date(Date) as SaleDate, SUM(TotalAmount) as DailyRevenue
                    FROM Sales
                    WHERE Date >= @sd
                    GROUP BY date(Date)
                    ORDER BY date(Date) ASC";
                
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@sd", startDate.ToString("yyyy-MM-dd"));
                    using (var reader = cmd.ExecuteReader())
                    {
                        var results = new Dictionary<string, decimal>();
                        while (reader.Read())
                        {
                            results[reader["SaleDate"].ToString()!] = Convert.ToDecimal(reader["DailyRevenue"]);
                        }

                        // Fill in gaps for days with no sales
                        for (int i = 0; i < days; i++)
                        {
                            var date = startDate.AddDays(i);
                            var dateStr = date.ToString("yyyy-MM-dd");
                            list.Add(new RevenueTrend
                            {
                                Date = date,
                                DailyRevenue = results.ContainsKey(dateStr) ? results[dateStr] : 0
                            });
                        }
                    }
                }
            }
            return list;
        }

        private List<Product> GetLowStockProducts(int threshold)
        {
            var list = new List<Product>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Products WHERE StockQuantity < @t";
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@t", threshold);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Product
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Name = reader["Name"]?.ToString() ?? "",
                                SKU = reader["SKU"]?.ToString() ?? "",
                                Category = reader["Category"]?.ToString() ?? "",
                                Price = Convert.ToDecimal(reader["Price"]),
                                StockQuantity = Convert.ToInt32(reader["StockQuantity"])
                            });
                        }
                    }
                }
            }
            return list;
        }

        private List<PaymentMethodStats> GetPaymentMethodBreakdown()
        {
            var list = new List<PaymentMethodStats>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT PaymentMethod, COUNT(*) as Count, SUM(TotalAmount) as TotalAmount
                    FROM Sales
                    WHERE PaymentStatus = 'Completed' OR PaymentStatus = 'Pending'
                    GROUP BY PaymentMethod";
                
                using (var cmd = new SqliteCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var method = reader["PaymentMethod"]?.ToString() ?? "Other";
                            if (string.IsNullOrEmpty(method)) method = "Other";
                            
                            list.Add(new PaymentMethodStats
                            {
                                Method = method,
                                Count = Convert.ToInt32(reader["Count"]),
                                TotalAmount = Convert.ToDecimal(reader["TotalAmount"])
                            });
                        }
                    }
                }
            }

            decimal grandTotal = list.Sum(x => x.TotalAmount);
            if (grandTotal > 0)
            {
                foreach (var item in list)
                {
                    item.Percentage = (double)(item.TotalAmount / grandTotal) * 100;
                }
            }

            return list;
        }
    }
}
