using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Canteen_PosIventory_system.Models;

namespace Canteen_PosIventory_system.Data
{
    public class ProductRepository : IProductRepository
    {
        private const string SelectSql =
            "SELECT p.ProductId, p.ProductCode, p.Name, p.Description, p.CategoryId, " +
            "c.CategoryName, p.UnitPrice, p.CostPrice, p.StockQuantity, p.CriticalLevel, p.ImagePath " +
            "FROM products p " +
            "JOIN productcategories c ON c.CategoryId = p.CategoryId " +
            "WHERE p.IsActive = 1 ";

        private MySqlConnection GetConnection()
        {
            MySqlConnection connection = Database.CreateConnection();
            connection.Open();
            return connection;
        }

        public Product GetByCode(string code)
        {
            List<Product> list = Query(SelectSql + "AND p.ProductCode = @code",
                new MySqlParameter("@code", code));

            return list.Count > 0 ? list[0] : null;
        }

        public List<Product> Search(string text)
        {
            return Query(
                SelectSql + "AND (p.Name LIKE @text OR p.ProductCode LIKE @text) ORDER BY p.Name",
                new MySqlParameter("@text", "%" + text + "%"));
        }

        public List<Product> GetAll()
        {
            return Query(SelectSql + "ORDER BY p.Name");
        }

        public List<Product> GetLowStock()
        {
            return Query(SelectSql + "AND p.StockQuantity <= p.CriticalLevel ORDER BY p.StockQuantity");
        }

        public List<ProductCategory> GetCategories()
        {
            List<ProductCategory> list = new List<ProductCategory>();

            using (MySqlConnection connection = GetConnection())
            using (MySqlCommand command = new MySqlCommand(
                "SELECT CategoryId, CategoryName " +
                "FROM productcategories " +
                "ORDER BY CategoryName", connection))
            using (MySqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add(new ProductCategory
                    {
                        CategoryId = reader.GetInt32("CategoryId"),
                        CategoryName = reader.GetString("CategoryName")
                    });
                }
            }

            return list;
        }

        public void Add(Product product)
        {
            Execute(
                "INSERT INTO products (ProductCode, Name, Description, CategoryId, UnitPrice, CostPrice, " +
                "StockQuantity, CriticalLevel, ImagePath) " +
                "VALUES (@code, @name, @desc, @cat, @price, @cost, @stock, @critical, @image)",
                product);
        }

        public void Update(Product product)
        {
            Execute(
                "UPDATE products SET ProductCode=@code, Name=@name, Description=@desc, CategoryId=@cat, " +
                "UnitPrice=@price, CostPrice=@cost, CriticalLevel=@critical, ImagePath=@image " +
                "WHERE ProductId=@id",
                product);
        }

        private void Execute(string sql, Product product)
        {
            using (MySqlConnection connection = GetConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", product.ProductId);
                command.Parameters.AddWithValue("@code", product.ProductCode);
                command.Parameters.AddWithValue("@name", product.Name);
                command.Parameters.AddWithValue("@desc", (object)product.Description ?? DBNull.Value);
                command.Parameters.AddWithValue("@cat", product.CategoryId);
                command.Parameters.AddWithValue("@price", product.UnitPrice);
                command.Parameters.AddWithValue("@cost", product.CostPrice);
                command.Parameters.AddWithValue("@stock", product.StockQuantity);
                command.Parameters.AddWithValue("@critical", product.CriticalLevel);
                command.Parameters.AddWithValue("@image", (object)product.ImagePath ?? DBNull.Value);
                command.ExecuteNonQuery();
            }
        }

        private List<Product> Query(string sql, params MySqlParameter[] parameters)
        {
            List<Product> list = new List<Product>();

            using (MySqlConnection connection = GetConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddRange(parameters);

                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Product
                        {
                            ProductId = reader.GetInt32("ProductId"),
                            ProductCode = reader.GetString("ProductCode"),
                            Name = reader.GetString("Name"),
                            Description = reader["Description"] as string,
                            CategoryId = reader.GetInt32("CategoryId"),
                            CategoryName = reader.GetString("CategoryName"),
                            UnitPrice = reader.GetDecimal("UnitPrice"),
                            CostPrice = reader.GetDecimal("CostPrice"),
                            StockQuantity = reader.GetInt32("StockQuantity"),
                            CriticalLevel = reader.GetInt32("CriticalLevel"),
                            ImagePath = reader["ImagePath"] as string
                        });
                    }
                }
            }

            return list;
        }

        public void AddCategory(ProductCategory category)
        {
            using (MySqlConnection connection = GetConnection())
            using (MySqlCommand command = new MySqlCommand(
                "INSERT INTO productcategories (CategoryName) " +
                "VALUES (@name)",
                connection))
            {
                command.Parameters.AddWithValue(
                    "@name",
                    category.CategoryName);

                command.ExecuteNonQuery();
            }
        }

        public void UpdateCategory(ProductCategory category)
        {
            using (MySqlConnection connection = GetConnection())
            using (MySqlCommand command = new MySqlCommand(
                "UPDATE productcategories " +
                "SET CategoryName = @name " +
                "WHERE CategoryId = @id",
                connection))
            {
                command.Parameters.AddWithValue(
                    "@id",
                    category.CategoryId);

                command.Parameters.AddWithValue(
                    "@name",
                    category.CategoryName);

                command.ExecuteNonQuery();
            }
        }

        public void DeleteCategory(int categoryId)
        {
            using (MySqlConnection connection = GetConnection())
            using (MySqlCommand command = new MySqlCommand(
                "DELETE FROM productcategories " +
                "WHERE CategoryId = @id",
                connection))
            {
                command.Parameters.AddWithValue("@id", categoryId);
                command.ExecuteNonQuery();
            }
        }

        public void Delete(int productId)
        {
            using (MySqlConnection connection = GetConnection())
            using (MySqlCommand command = new MySqlCommand(
                "UPDATE products " +
                "SET IsActive = 0 " +
                "WHERE ProductId = @id",
                connection))
            {
                command.Parameters.AddWithValue(
                    "@id",
                    productId);

                command.ExecuteNonQuery();
            }
        }
    }
}