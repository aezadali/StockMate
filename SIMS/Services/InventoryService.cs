using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Sqlite;
using SIMS.Data;
using SIMS.Models;

using SIMS.Services.Interfaces;

namespace SIMS.Services
{
    public class InventoryService : IInventoryService
    {
        /// <summary>
        /// Gets all products with inventory status
        /// </summary>
        public List<InventoryItem> GetInventoryStatus()
        {
            var items = new List<InventoryItem>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT 
                        Id, Name, SKU, Category, Price, StockQuantity,
                        CASE 
                            WHEN StockQuantity = 0 THEN 'Out of Stock'
                            WHEN StockQuantity < 10 THEN 'Low Stock'
                            WHEN StockQuantity < 20 THEN 'Medium Stock'
                            ELSE 'In Stock'
                        END as StockStatus
                    FROM Products
                    ORDER BY StockQuantity ASC";

                using (var cmd = new SqliteCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            items.Add(new InventoryItem
                            {
                                ProductId = Convert.ToInt32(reader["Id"]),
                                ProductName = reader["Name"].ToString() ?? string.Empty,
                                SKU = reader["SKU"].ToString() ?? string.Empty,
                                Category = reader["Category"]?.ToString() ?? string.Empty,
                                Price = Convert.ToDecimal(reader["Price"]),
                                CurrentQuantity = Convert.ToInt32(reader["StockQuantity"]),
                                StockStatus = reader["StockStatus"].ToString() ?? "Unknown"
                            });
                        }
                    }
                }
            }

            return items;
        }

        /// <summary>
        /// Gets low stock items (quantity < 10)
        /// </summary>
        public List<InventoryItem> GetLowStockItems()
        {
            return GetInventoryStatus().Where(x => x.CurrentQuantity < 10).ToList();
        }

        /// <summary>
        /// Gets out of stock items
        /// </summary>
        public List<InventoryItem> GetOutOfStockItems()
        {
            return GetInventoryStatus().Where(x => x.CurrentQuantity == 0).ToList();
        }

        /// <summary>
        /// Adjusts inventory for a product (for restocking or corrections)
        /// </summary>
        public void AdjustInventory(int productId, int quantityChange, string reason)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Verify product exists and get current stock
                        int currentStock = 0;
                        string checkQuery = "SELECT StockQuantity FROM Products WHERE Id = @id";
                        using (var cmd = new SqliteCommand(checkQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", productId);
                            var result = cmd.ExecuteScalar();
                            if (result == null)
                                throw new InvalidOperationException($"Product ID {productId} not found");
                            currentStock = Convert.ToInt32(result);
                        }

                        int newStock = currentStock + quantityChange;
                        if (newStock < 0)
                            throw new InvalidOperationException($"Cannot reduce stock below zero. Current: {currentStock}, Change: {quantityChange}");

                        // Update stock
                        string updateQuery = "UPDATE Products SET StockQuantity = @stock WHERE Id = @id";
                        using (var cmd = new SqliteCommand(updateQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@stock", newStock);
                            cmd.Parameters.AddWithValue("@id", productId);
                            cmd.ExecuteNonQuery();
                        }

                        // Log inventory adjustment (table created during DB init)
                        string insertAdjustmentQuery = @"
                            INSERT INTO InventoryAdjustments (ProductId, QuantityChange, OldQuantity, NewQuantity, Reason, AdjustedAt)
                            VALUES (@pid, @change, @old, @new, @reason, @date)";
                        using (var cmd = new SqliteCommand(insertAdjustmentQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@pid", productId);
                            cmd.Parameters.AddWithValue("@change", quantityChange);
                            cmd.Parameters.AddWithValue("@old", currentStock);
                            cmd.Parameters.AddWithValue("@new", newStock);
                            cmd.Parameters.AddWithValue("@reason", reason);
                            cmd.Parameters.AddWithValue("@date", DateTime.Now);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Gets inventory adjustment history
        /// </summary>
        public List<InventoryAdjustmentRecord> GetAdjustmentHistory(int? productId = null, int limit = 100)
        {
            var records = new List<InventoryAdjustmentRecord>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();

                string query = @"
                    SELECT 
                        a.Id, a.ProductId, p.Name as ProductName, a.QuantityChange, 
                        a.OldQuantity, a.NewQuantity, a.Reason, a.AdjustedAt
                    FROM InventoryAdjustments a
                    JOIN Products p ON a.ProductId = p.Id
                    WHERE (@productId IS NULL OR a.ProductId = @productId)
                    ORDER BY a.AdjustedAt DESC
                    LIMIT @limit";

                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@productId", productId ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@limit", limit);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            records.Add(new InventoryAdjustmentRecord
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                ProductId = Convert.ToInt32(reader["ProductId"]),
                                ProductName = reader["ProductName"].ToString() ?? string.Empty,
                                QuantityChange = Convert.ToInt32(reader["QuantityChange"]),
                                OldQuantity = reader["OldQuantity"] != DBNull.Value ? Convert.ToInt32(reader["OldQuantity"]) : 0,
                                NewQuantity = reader["NewQuantity"] != DBNull.Value ? Convert.ToInt32(reader["NewQuantity"]) : 0,
                                Reason = reader["Reason"]?.ToString() ?? string.Empty,
                                AdjustedAt = Convert.ToDateTime(reader["AdjustedAt"])
                            });
                        }
                    }
                }
            }

            return records;
        }

        /// <summary>
        /// Gets inventory value report (total inventory cost)
        /// </summary>
        public InventoryValueReport GetInventoryValueReport()
        {
            var report = new InventoryValueReport();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT 
                        COUNT(*) as TotalProducts,
                        SUM(StockQuantity) as TotalQuantity,
                        SUM(StockQuantity * Price) as TotalValue,
                        AVG(Price) as AvgPrice,
                        MIN(Price) as MinPrice,
                        MAX(Price) as MaxPrice,
                        SUM(CASE WHEN StockQuantity = 0 THEN 1 ELSE 0 END) as OutOfStockCount,
                        SUM(CASE WHEN StockQuantity < 10 THEN 1 ELSE 0 END) as LowStockCount
                    FROM Products";

                using (var cmd = new SqliteCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            report.TotalProducts = Convert.ToInt32(reader["TotalProducts"]);
                            report.TotalQuantity = reader["TotalQuantity"] != DBNull.Value ? Convert.ToInt32(reader["TotalQuantity"]) : 0;
                            report.TotalInventoryValue = reader["TotalValue"] != DBNull.Value ? Convert.ToDecimal(reader["TotalValue"]) : 0;
                            report.AveragePrice = reader["AvgPrice"] != DBNull.Value ? Convert.ToDecimal(reader["AvgPrice"]) : 0;
                            report.MinPrice = reader["MinPrice"] != DBNull.Value ? Convert.ToDecimal(reader["MinPrice"]) : 0;
                            report.MaxPrice = reader["MaxPrice"] != DBNull.Value ? Convert.ToDecimal(reader["MaxPrice"]) : 0;
                            report.OutOfStockCount = Convert.ToInt32(reader["OutOfStockCount"]);
                            report.LowStockCount = Convert.ToInt32(reader["LowStockCount"]);
                        }
                    }
                }
            }

            return report;
        }

        /// <summary>
        /// Gets sales vs inventory trend for a product
        /// </summary>
        public List<ProductSalesTrend> GetSalesTrend(int productId, int daysBack = 30)
        {
            var trends = new List<ProductSalesTrend>();

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT 
                        DATE(s.Date) as SaleDate,
                        SUM(si.Quantity) as QuantitySold,
                        SUM(si.Quantity * si.UnitPrice) as Revenue
                    FROM SaleItems si
                    JOIN Sales s ON si.SaleId = s.Id
                    WHERE si.ProductId = @productId
                    AND s.Date >= datetime('now', '-' || @days || ' days')
                    GROUP BY DATE(s.Date)
                    ORDER BY SaleDate DESC";

                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@productId", productId);
                    cmd.Parameters.AddWithValue("@days", daysBack);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            trends.Add(new ProductSalesTrend
                            {
                                SaleDate = Convert.ToDateTime(reader["SaleDate"]),
                                QuantitySold = Convert.ToInt32(reader["QuantitySold"]),
                                Revenue = Convert.ToDecimal(reader["Revenue"])
                            });
                        }
                    }
                }
            }

            return trends;
        }
    }
}
