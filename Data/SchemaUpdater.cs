using System;
using MySql.Data.MySqlClient;

namespace Canteen_PosIventory_system.Data
{
    /// <summary>
    /// Brings an older umvc_canteen database up to date when the app starts, so nobody has to
    /// run SQL by hand. Every step checks first, so running it again changes nothing.
    ///
    /// Adds:  products.SupplierId, products.Barcode, suppliers.CategoryId, the built-in "Other" supplier,
    ///        and dashed product IDs (BEV001 becomes BEV-001).
    /// </summary>
    public static class SchemaUpdater
    {
        /// <summary>Returns null when everything is fine, otherwise a message to show.</summary>
        public static string Run()
        {
            try
            {
                using (MySqlConnection connection = Database.CreateConnection())
                {
                    connection.Open();

                    EnsureOtherSupplier(connection);

                    if (!ColumnExists(connection, "products", "SupplierId"))
                    {
                        AddSupplierColumn(connection);
                    }

                    if (!ColumnExists(connection, "products", "Barcode"))
                    {
                        Run(connection, "ALTER TABLE products ADD COLUMN Barcode VARCHAR(50) NULL AFTER ProductCode");
                        Run(connection, "ALTER TABLE products ADD UNIQUE KEY uq_products_barcode (Barcode)");
                    }

                    if (!ColumnExists(connection, "suppliers", "CategoryId"))
                    {
                        AddSupplierCategory(connection);
                    }

                    // BEV001 -> BEV-001 (only codes that are letters followed by digits, without a dash)
                    Run(connection,
                        "UPDATE products " +
                        "SET ProductCode = CONCAT(" +
                        "REGEXP_REPLACE(ProductCode, '[0-9]+$', ''), '-', " +
                        "REGEXP_REPLACE(ProductCode, '^[A-Za-z]+', '')) " +
                        "WHERE ProductCode REGEXP '^[A-Za-z]+[0-9]+$'");
                }

                return null;
            }
            catch (Exception ex)
            {
                return "The database could not be updated.\n" +
                       "Make sure MySQL is running in XAMPP, then restart the app.\n\n" + ex.Message;
            }
        }

        private static void EnsureOtherSupplier(MySqlConnection connection)
        {
            Run(connection,
                "INSERT INTO suppliers (Name, ContactPerson, Address) " +
                "SELECT 'Other', NULL, 'Products from outside sources (not a registered supplier)' " +
                "FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM suppliers WHERE Name = 'Other')");
        }

        private static void AddSupplierCategory(MySqlConnection connection)
        {
            Run(connection, "ALTER TABLE suppliers ADD COLUMN CategoryId INT NULL");

            // Starting categories for the sample suppliers; an admin can change them on the Suppliers page.
            Run(connection,
                "UPDATE suppliers s " +
                "JOIN productcategories c ON c.CategoryName = CASE s.Name " +
                "  WHEN 'Davao Beverage Trading' THEN 'Beverages' " +
                "  WHEN 'Campus School Supplies' THEN 'School Supplies' " +
                "  WHEN 'Mindanao Food Distributors' THEN 'Meals' END " +
                "SET s.CategoryId = c.CategoryId");

            Run(connection,
                "ALTER TABLE suppliers ADD CONSTRAINT fk_suppliers_category " +
                "FOREIGN KEY (CategoryId) REFERENCES productcategories (CategoryId) ON DELETE SET NULL");
        }

        private static void AddSupplierColumn(MySqlConnection connection)
        {
            Run(connection, "ALTER TABLE products ADD COLUMN SupplierId INT NULL AFTER CategoryId");

            // Sensible starting suppliers for the sample data; an admin can change any of them
            // in Inventory > Edit.
            Run(connection,
                "UPDATE products p " +
                "JOIN productcategories c ON c.CategoryId = p.CategoryId " +
                "JOIN suppliers s ON s.Name = CASE c.CategoryName " +
                "  WHEN 'Beverages' THEN 'Davao Beverage Trading' " +
                "  WHEN 'School Supplies' THEN 'Campus School Supplies' " +
                "  WHEN 'Meals' THEN 'Mindanao Food Distributors' " +
                "  WHEN 'Snacks' THEN 'Mindanao Food Distributors' " +
                "  WHEN 'Desserts' THEN 'Mindanao Food Distributors' END " +
                "SET p.SupplierId = s.SupplierId WHERE p.SupplierId IS NULL");

            // Anything left has no registered supplier = "Other".
            Run(connection,
                "UPDATE products SET SupplierId = (SELECT SupplierId FROM suppliers WHERE Name = 'Other' LIMIT 1) " +
                "WHERE SupplierId IS NULL");

            Run(connection,
                "ALTER TABLE products ADD CONSTRAINT fk_products_supplier " +
                "FOREIGN KEY (SupplierId) REFERENCES suppliers (SupplierId)");
        }

        private static bool ColumnExists(MySqlConnection connection, string table, string column)
        {
            using (MySqlCommand command = new MySqlCommand(
                "SELECT COUNT(*) FROM information_schema.COLUMNS " +
                "WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = @t AND COLUMN_NAME = @c", connection))
            {
                command.Parameters.AddWithValue("@t", table);
                command.Parameters.AddWithValue("@c", column);
                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }

        private static void Run(MySqlConnection connection, string sql)
        {
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                command.ExecuteNonQuery();
            }
        }
    }
}