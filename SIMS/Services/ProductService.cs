using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using SIMS.Data;
using SIMS.Models;

using SIMS.Services.Interfaces;

namespace SIMS.Services
{
    public class ProductService : IProductService
    {
        public List<Product> GetAllProducts()
        {
            var list = new List<Product>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Products";
                using (var cmd = new SqliteCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Product
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"]?.ToString() ?? string.Empty,
                            SKU = reader["SKU"]?.ToString() ?? string.Empty,
                            Category = reader["Category"]?.ToString() ?? string.Empty,
                            Price = Convert.ToDecimal(reader["Price"]),
                            StockQuantity = Convert.ToInt32(reader["StockQuantity"])
                        });
                    }
                }
            }
            return list;
        }

        public void AddProduct(Product p)
        {
            if (string.IsNullOrWhiteSpace(p.Name)) throw new ArgumentException("Product Name is required.");
            if (string.IsNullOrWhiteSpace(p.SKU)) throw new ArgumentException("SKU is required.");
            if (p.Price < 0) throw new ArgumentException("Price cannot be negative.");
            if (p.StockQuantity < 0) throw new ArgumentException("Stock Quantity cannot be negative.");

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO Products (Name, SKU, Category, Price, StockQuantity) VALUES (@n, @s, @c, @p, @q)";
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@n", p.Name);
                    cmd.Parameters.AddWithValue("@s", p.SKU);
                    cmd.Parameters.AddWithValue("@c", p.Category ?? ""); // Handle null category
                    cmd.Parameters.AddWithValue("@p", p.Price);
                    cmd.Parameters.AddWithValue("@q", p.StockQuantity);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateProduct(Product p)
        {
            if (string.IsNullOrWhiteSpace(p.Name)) throw new ArgumentException("Product Name is required.");
            if (string.IsNullOrWhiteSpace(p.SKU)) throw new ArgumentException("SKU is required.");
            if (p.Price < 0) throw new ArgumentException("Price cannot be negative.");
            if (p.StockQuantity < 0) throw new ArgumentException("Stock Quantity cannot be negative.");

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "UPDATE Products SET Name=@n, SKU=@s, Category=@c, Price=@p, StockQuantity=@q WHERE Id=@id";
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@n", p.Name);
                    cmd.Parameters.AddWithValue("@s", p.SKU);
                    cmd.Parameters.AddWithValue("@c", p.Category ?? "");
                    cmd.Parameters.AddWithValue("@p", p.Price);
                    cmd.Parameters.AddWithValue("@q", p.StockQuantity);
                    cmd.Parameters.AddWithValue("@id", p.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteProduct(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM Products WHERE Id = @id";
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
