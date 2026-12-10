
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;

namespace OrdersData
{
    public static class ProductsRepository
    {
        private static readonly string DbPath =
            Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "orders.db"
            );

        private static string ConnectionString =>
            $"Data Source={DbPath}";

        static ProductsRepository()
        {
            InitializeDatabase();
        }

        private static void InitializeDatabase()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Products
                (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL COLLATE NOCASE UNIQUE
                );
            ";

            command.ExecuteNonQuery();

            command.CommandText = "SELECT COUNT(*) FROM Products;";

            long count = (long)command.ExecuteScalar()!;

            if (count == 0)
            {
                string[] products =
                {
                    "Ноутбук",
                    "Смартфон",
                    "Наушники",
                    "Клавиатура",
                    "Мышь",
                    "Монитор"
                };

                foreach (string product in products)
                    Add(product);
            }
        }

        public static List<string> GetAll()
        {
            var products = new List<string>();

            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText =
                "SELECT Name FROM Products ORDER BY Name;";

            using var reader = command.ExecuteReader();

            while (reader.Read())
                products.Add(reader.GetString(0));

            return products;
        }

        public static void Add(string name)
        {
            name = name.Trim();

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название товара не может быть пустым");

            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText =
                "INSERT INTO Products (Name) VALUES ($name);";

            command.Parameters.AddWithValue("$name", name);

            try
            {
                command.ExecuteNonQuery();
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                throw new ArgumentException("Такой товар уже существует");
            }
        }

        public static void Rename(string oldName, string newName)
        {
            newName = newName.Trim();

            if (string.IsNullOrWhiteSpace(newName))
                throw new ArgumentException("Название товара не может быть пустым");

            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                UPDATE Products
                SET Name = $newName
                WHERE Name = $oldName;
            ";

            command.Parameters.AddWithValue("$newName", newName);
            command.Parameters.AddWithValue("$oldName", oldName);

            try
            {
                command.ExecuteNonQuery();
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                throw new ArgumentException("Такой товар уже существует");
            }
        }

        public static void Delete(string name)
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();

            command.CommandText =
                "DELETE FROM Products WHERE Name = $name;";

            command.Parameters.AddWithValue("$name", name);
            command.ExecuteNonQuery();
        }
    }
}
