using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using MySql.Data.MySqlClient;
using Canteen_PosIventory_system.Models;

namespace Canteen_PosIventory_system.Data
{
    public class ProductRepository : IProductRepository
    {
        private const string SelectSql =
            "SELECT p.ProductId, p.ProductCode, p.Name, p.Description, p.CategoryId, " +
            "c.CategoryName, p.UnitPrice, p.CostPrice, p.StockQuantity, p.CriticalLevel, p.ImagePath, " +
            "p.Barcode, p.SupplierId, COALESCE(s.Name, 'Other') AS SupplierName " +
            "FROM products p " +
            "JOIN productcategories c ON c.CategoryId = p.CategoryId " +
            "LEFT JOIN suppliers s ON s.SupplierId = p.SupplierId " +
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

        /// <summary>
        /// Finds a product from a scanned / typed code: the barcode first, then the product ID
        /// (BEV-009, also accepted as BEV009).
        /// </summary>
        public Product GetByScan(string code)
        {
            code = (code ?? "").Trim();
            if (code.Length == 0) return null;

            List<Product> list = Query(
                SelectSql +
                "AND (p.Barcode = @code OR REPLACE(p.ProductCode, '-', '') = @plain) " +
                "ORDER BY (p.Barcode = @code) DESC LIMIT 1",
                new MySqlParameter("@code", code),
                new MySqlParameter("@plain", code.Replace("-", "").ToUpperInvariant()));

            return list.Count > 0 ? list[0] : null;
        }

        /// <summary>
        /// Next product ID for a category, e.g. BEV-009. The letters come from the codes already
        /// used in that category (or from the category name if it has none); the number is the
        /// highest number used with that prefix + 1. Inactive products are counted so IDs are never reused.
        /// </summary>
        public string NextProductCode(int categoryId)
        {
            string categoryName = null;
            List<string> categoryCodes = new List<string>();
            List<string> allCodes = new List<string>();

            using (MySqlConnection connection = GetConnection())
            {
                using (MySqlCommand command = new MySqlCommand(
                    "SELECT CategoryName FROM productcategories WHERE CategoryId = @id", connection))
                {
                    command.Parameters.AddWithValue("@id", categoryId);
                    object value = command.ExecuteScalar();
                    categoryName = value == null ? null : Convert.ToString(value);
                }

                using (MySqlCommand command = new MySqlCommand(
                    "SELECT ProductCode, CategoryId FROM products", connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string code = Convert.ToString(reader["ProductCode"]);
                        allCodes.Add(code);

                        if (Convert.ToInt32(reader["CategoryId"]) == categoryId)
                        {
                            categoryCodes.Add(code);
                        }
                    }
                }
            }

            string prefix = null;

            foreach (string code in categoryCodes)
            {
                Match m = Regex.Match(code, @"^([A-Za-z]+)-?\d+$");
                if (m.Success)
                {
                    prefix = m.Groups[1].Value.ToUpperInvariant();
                    break;
                }
            }

            if (prefix == null)
            {
                prefix = PrefixFromName(categoryName);
            }

            int max = 0;
            Regex numbered = new Regex("^" + Regex.Escape(prefix) + @"-?(\d+)$", RegexOptions.IgnoreCase);

            foreach (string code in allCodes)
            {
                Match m = numbered.Match(code);
                int number;
                if (m.Success && int.TryParse(m.Groups[1].Value, out number) && number > max)
                {
                    max = number;
                }
            }

            return prefix + "-" + (max + 1).ToString("000");
        }

        private static string PrefixFromName(string name)
        {
            string letters = Regex.Replace(name ?? "", "[^A-Za-z]", "").ToUpperInvariant();
            if (letters.Length == 0) return "PRD";
            return letters.Length > 3 ? letters.Substring(0, 3) : letters;
        }

        public List<Product> Search(string text)
        {
            return Query(
                SelectSql + "AND (p.Name LIKE @text OR p.ProductCode LIKE @text OR p.Barcode LIKE @text) ORDER BY p.Name",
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
                "StockQuantity, CriticalLevel, ImagePath, SupplierId, Barcode) " +
                "VALUES (@code, @name, @desc, @cat, @price, @cost, @stock, @critical, @image, @supplier, @barcode)",
                product);
        }

        public void Update(Product product)
        {
            Execute(
                "UPDATE products SET ProductCode=@code, Name=@name, Description=@desc, CategoryId=@cat, " +
                "UnitPrice=@price, CostPrice=@cost, CriticalLevel=@critical, ImagePath=@image, " +
                "SupplierId=@supplier, Barcode=@barcode " +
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
                command.Parameters.AddWithValue("@supplier",
                    product.SupplierId > 0 ? (object)product.SupplierId : DBNull.Value);
                command.Parameters.AddWithValue("@barcode",
                    string.IsNullOrWhiteSpace(product.Barcode) ? DBNull.Value : (object)product.Barcode.Trim());

                try
                {
                    command.ExecuteNonQuery();
                }
                catch (MySqlException ex) when (ex.Number == 1062)
                {
                    throw new ArgumentException(
                        "That product ID or barcode is already used by another product.");
                }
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
                            ImagePath = reader["ImagePath"] as string,
                            Barcode = reader["Barcode"] as string,
                            SupplierId = reader["SupplierId"] == DBNull.Value
                                ? 0
                                : Convert.ToInt32(reader["SupplierId"]),
                            SupplierName = Convert.ToString(reader["SupplierName"])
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