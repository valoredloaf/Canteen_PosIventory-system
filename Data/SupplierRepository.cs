using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Canteen_PosIventory_system.Models;

namespace Canteen_PosIventory_system.Data
{
    public class SupplierRepository : ISupplierRepository
    {
        public List<Supplier> GetAll()
        {
            List<Supplier> list = new List<Supplier>();

            using (MySqlConnection connection = Database.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(
                "SELECT SupplierId, Name, ContactPerson, Phone, Email, Address " +
                "FROM suppliers ORDER BY Name", connection))
            {
                connection.Open();

                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Supplier
                        {
                            SupplierId = Convert.ToInt32(reader["SupplierId"]),
                            Name = Convert.ToString(reader["Name"]),
                            ContactPerson = reader["ContactPerson"] as string,
                            Phone = reader["Phone"] as string,
                            Email = reader["Email"] as string,
                            Address = reader["Address"] as string
                        });
                    }
                }
            }

            return list;
        }

        public void Add(Supplier supplier)
        {
            Execute(
                "INSERT INTO suppliers (Name, ContactPerson, Phone, Email, Address) " +
                "VALUES (@name, @contact, @phone, @email, @address)",
                supplier);
        }

        public void Update(Supplier supplier)
        {
            Execute(
                "UPDATE suppliers SET Name=@name, ContactPerson=@contact, Phone=@phone, " +
                "Email=@email, Address=@address WHERE SupplierId=@id",
                supplier);
        }

        public void Delete(int supplierId)
        {
            try
            {
                using (MySqlConnection connection = Database.CreateConnection())
                using (MySqlCommand command = new MySqlCommand(
                    "DELETE FROM suppliers WHERE SupplierId = @id", connection))
                {
                    command.Parameters.AddWithValue("@id", supplierId);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                // Foreign key: the supplier is used by purchase orders / stock history.
                throw new InvalidOperationException(
                    "This supplier is used by existing purchase orders or stock records, so it can't be deleted.");
            }
        }

        private static void Execute(string sql, Supplier supplier)
        {
            using (MySqlConnection connection = Database.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", supplier.SupplierId);
                command.Parameters.AddWithValue("@name", supplier.Name);
                command.Parameters.AddWithValue("@contact", (object)supplier.ContactPerson ?? DBNull.Value);
                command.Parameters.AddWithValue("@phone", (object)supplier.Phone ?? DBNull.Value);
                command.Parameters.AddWithValue("@email", (object)supplier.Email ?? DBNull.Value);
                command.Parameters.AddWithValue("@address", (object)supplier.Address ?? DBNull.Value);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}
