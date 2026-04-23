using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using SIMS.Data;
using SIMS.Models;

using SIMS.Services.Interfaces;

namespace SIMS.Services
{
    public class SalesService : ISalesService
    {
        public void ProcessSale(Sale sale, List<SaleItem> items, Models.PaymentResult? paymentResult = null)
        {
            if (items == null || items.Count == 0) throw new ArgumentException("Cannot process an empty sale.");

            // Validate payment if provided
            if (paymentResult != null && !paymentResult.Success)
                throw new InvalidOperationException("Cannot process sale with failed payment. Payment must be successful.");

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Create Sale Record with Payment Info
                        string saleQuery = @"
                            INSERT INTO Sales (Date, TotalAmount, SoldByUserId, PaymentStatus, StripeTransactionId, PaymentMethod) 
                            VALUES (@d, @t, @u, @ps, @tid, @pm); 
                            SELECT last_insert_rowid();";
                        
                        long saleId;
                        using (var cmd = new SqliteCommand(saleQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@d", sale.Date);
                            cmd.Parameters.AddWithValue("@t", sale.TotalAmount);
                            cmd.Parameters.AddWithValue("@u", sale.SoldByUserId);
                            cmd.Parameters.AddWithValue("@ps", paymentResult?.Success == true ? "Completed" : "Pending");
                            cmd.Parameters.AddWithValue("@tid", paymentResult?.TransactionId ?? (object)DBNull.Value);
                            cmd.Parameters.AddWithValue("@pm", paymentResult?.PaymentMethod ?? (object)DBNull.Value);
                            
                            var result = cmd.ExecuteScalar();
                            saleId = result != null ? Convert.ToInt64(result) : 0;
                        }

                        // 2. Create Payment Record (if payment info provided)
                        if (paymentResult != null)
                        {
                            string paymentQuery = @"
                                INSERT INTO Payments (SaleId, Amount, Currency, PaymentMethod, StripeTransactionId, PaymentStatus, CompletedAt) 
                                VALUES (@sid, @amt, 'PKR', @pm, @tid, @ps, @ca);";
                            
                            using (var cmd = new SqliteCommand(paymentQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@sid", saleId);
                                cmd.Parameters.AddWithValue("@amt", sale.TotalAmount);
                                cmd.Parameters.AddWithValue("@pm", paymentResult.PaymentMethod);
                                cmd.Parameters.AddWithValue("@tid", paymentResult.TransactionId);
                                cmd.Parameters.AddWithValue("@ps", paymentResult.Success ? "Completed" : "Failed");
                                cmd.Parameters.AddWithValue("@ca", paymentResult.Success ? DateTime.Now : DBNull.Value);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // 3. Add Sale Items and Decrease Stock
                        foreach (var item in items)
                        {
                            // Check Stock First
                            int currentStock = 0;
                            string checkStockQuery = "SELECT StockQuantity FROM Products WHERE Id = @pid";
                            using (var cmd = new SqliteCommand(checkStockQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@pid", item.ProductId);
                                var result = cmd.ExecuteScalar();
                                if (result != null) currentStock = Convert.ToInt32(result);
                                else throw new Exception($"Product with ID {item.ProductId} not found.");
                            }

                            if (currentStock < item.Quantity)
                            {
                                throw new InvalidOperationException($"Insufficient stock for product '{item.ProductName}'. Available: {currentStock}, Requested: {item.Quantity}");
                            }

                            string itemQuery = "INSERT INTO SaleItems (SaleId, ProductId, ProductName, Quantity, UnitPrice) VALUES (@sid, @pid, @pn, @q, @up)";
                            using (var cmd = new SqliteCommand(itemQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@sid", saleId);
                                cmd.Parameters.AddWithValue("@pid", item.ProductId);
                                cmd.Parameters.AddWithValue("@pn", item.ProductName);
                                cmd.Parameters.AddWithValue("@q", item.Quantity);
                                cmd.Parameters.AddWithValue("@up", item.UnitPrice);
                                cmd.ExecuteNonQuery();
                            }

                            // Decrease Stock
                            string stockQuery = "UPDATE Products SET StockQuantity = StockQuantity - @q WHERE Id = @pid";
                            using (var cmd = new SqliteCommand(stockQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@q", item.Quantity);
                                cmd.Parameters.AddWithValue("@pid", item.ProductId);
                                cmd.ExecuteNonQuery();
                            }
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

        public List<Sale> GetAllSales()
        {
            var list = new List<Sale>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Sales ORDER BY Date DESC";
                using (var cmd = new SqliteCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Sale
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Date = Convert.ToDateTime(reader["Date"]),
                            TotalAmount = Convert.ToDecimal(reader["TotalAmount"]),
                            SoldByUserId = Convert.ToInt32(reader["SoldByUserId"]),
                            PaymentStatus = reader["PaymentStatus"]?.ToString() ?? "",
                            StripeTransactionId = reader["StripeTransactionId"]?.ToString() ?? "",
                            PaymentMethod = reader["PaymentMethod"]?.ToString() ?? ""
                        });
                    }
                }
            }
            return list;
        }
    }
}
