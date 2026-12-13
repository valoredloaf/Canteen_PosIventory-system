using System;
using MySql.Data.MySqlClient;
using Canteen_PosIventory_system.Models;

namespace Canteen_PosIventory_system.Data
{
    /// <summary>
    /// Saves a stock movement and updates the product's stock in ONE SQL transaction,
    /// so the movement log and the stock number can never disagree.
    /// </summary>
    public class StockRepository : IStockRepository
    {
        public void Record(StockMovement movement)
        {
            using (MySqlConnection connection = Database.CreateConnection())
            {
                connection.Open();

                using (MySqlTransaction tx = connection.BeginTransaction())
                {
                    try
                    {
                        // The "+ @qty >= 0" check stops stock from going below zero
                        // even if two people change it at the same moment.
                        using (MySqlCommand command = new MySqlCommand(
                            "UPDATE products SET StockQuantity = StockQuantity + @qty " +
                            "WHERE ProductId = @product AND StockQuantity + @qty >= 0",
                            connection, tx))
                        {
                            command.Parameters.AddWithValue("@qty", movement.Quantity);
                            command.Parameters.AddWithValue("@product", movement.ProductId);

                            if (command.ExecuteNonQuery() == 0)
                            {
                                throw new InvalidOperationException(
                                    "Stock cannot go below zero (or the product no longer exists).");
                            }
                        }

                        using (MySqlCommand command = new MySqlCommand(
                            "INSERT INTO stockmovements " +
                            "(ProductId, MovementType, Quantity, Reason, SupplierId, UserId, MovementDate) " +
                            "VALUES (@product, @type, @qty, @reason, @supplier, @user, @date)",
                            connection, tx))
                        {
                            command.Parameters.AddWithValue("@product", movement.ProductId);
                            command.Parameters.AddWithValue("@type", movement.MovementType);
                            command.Parameters.AddWithValue("@qty", movement.Quantity);
                            command.Parameters.AddWithValue("@reason", (object)movement.Reason ?? DBNull.Value);
                            command.Parameters.AddWithValue("@supplier", (object)movement.SupplierId ?? DBNull.Value);
                            command.Parameters.AddWithValue("@user", movement.UserId);
                            command.Parameters.AddWithValue("@date", movement.MovementDate);
                            command.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
