using System;
using Microsoft.Data.Sqlite;
using System.IO;

namespace SIMS.Data
{
    public static class DatabaseHelper
    {
        public static string DbSchema = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SIMS_DB.sqlite");
        public static string ConnectionString = $"Data Source={DbSchema};";

        public static void InitializeDatabase()
        {
            // Ensure the directory exists if we were putting it in a subfolder, 
            // but for BaseDirectory it's fine.
            if (!File.Exists(DbSchema))
            {
                // File will be created by SQLite on Open
            }

            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();

                string createUsersTable = @"
                    CREATE TABLE IF NOT EXISTS Users (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Username TEXT UNIQUE NOT NULL,
                        Password TEXT NOT NULL,
                        Role TEXT NOT NULL
                    );";

                string createProductsTable = @"
                    CREATE TABLE IF NOT EXISTS Products (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        SKU TEXT UNIQUE NOT NULL,
                        Category TEXT,
                        Price DECIMAL(10,2) NOT NULL,
                        StockQuantity INTEGER NOT NULL
                    );";

                string createSalesTable = @"
                    CREATE TABLE IF NOT EXISTS Sales (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Date DATETIME NOT NULL,
                        TotalAmount DECIMAL(10,2) NOT NULL,
                        SoldByUserId INTEGER NOT NULL,
                        PaymentStatus TEXT DEFAULT 'Pending',
                        StripeTransactionId TEXT,
                        PaymentMethod TEXT
                    );";

                string createSaleItemsTable = @"
                    CREATE TABLE IF NOT EXISTS SaleItems (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        SaleId INTEGER NOT NULL,
                        ProductId INTEGER NOT NULL,
                        ProductName TEXT,
                        Quantity INTEGER NOT NULL,
                        UnitPrice DECIMAL(10,2) NOT NULL,
                        FOREIGN KEY(SaleId) REFERENCES Sales(Id),
                        FOREIGN KEY(ProductId) REFERENCES Products(Id)
                    );";

                string createPaymentsTable = @"
                    CREATE TABLE IF NOT EXISTS Payments (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        SaleId INTEGER NOT NULL,
                        Amount DECIMAL(10,2) NOT NULL,
                        Currency TEXT DEFAULT 'PKR',
                        PaymentMethod TEXT,
                        StripeTransactionId TEXT UNIQUE,
                        PaymentStatus TEXT DEFAULT 'Pending',
                        CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
                        CompletedAt DATETIME,
                        FOREIGN KEY(SaleId) REFERENCES Sales(Id)
                    );";

                string createInventoryAdjustmentsTable = @"
                    CREATE TABLE IF NOT EXISTS InventoryAdjustments (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        ProductId INTEGER NOT NULL,
                        QuantityChange INTEGER NOT NULL,
                        OldQuantity INTEGER,
                        NewQuantity INTEGER,
                        Reason TEXT,
                        AdjustedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
                        FOREIGN KEY(ProductId) REFERENCES Products(Id)
                    );";

                // Seed Default Admin and Shopkeeper
                string seedUsers = @"
                    INSERT OR IGNORE INTO Users (Id, Username, Password, Role) VALUES (1, 'admin', 'admin123', 'Admin');
                    INSERT OR IGNORE INTO Users (Id, Username, Password, Role) VALUES (2, 'shopkeeper', '1234', 'Shopkeeper');
                ";

                ExecuteQuery(connection, createUsersTable);
                ExecuteQuery(connection, createProductsTable);
                ExecuteQuery(connection, createSalesTable);
                ExecuteQuery(connection, createSaleItemsTable);
                ExecuteQuery(connection, createPaymentsTable);
                ExecuteQuery(connection, createInventoryAdjustmentsTable);
                ExecuteQuery(connection, seedUsers);
            }
        }

        private static void ExecuteQuery(SqliteConnection connection, string query)
        {
            using (var command = new SqliteCommand(query, connection))
            {
                command.ExecuteNonQuery();
            }
        }

        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(ConnectionString);
        }
    }
}
