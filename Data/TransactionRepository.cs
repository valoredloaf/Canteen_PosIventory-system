using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Canteen_PosIventory_system.Models;

namespace Canteen_PosIventory_system.Data
{
    /// <summary>
    /// Saves, voids and reads sales. Every change that touches several tables
    /// (sale + items + stock) runs inside one SQL transaction, so a failure
    /// never leaves the database half-updated.
    /// </summary>
    public class TransactionRepository : ITransactionRepository
    {
        public int Save(Transaction transaction)
        {
            using (MySqlConnection connection = Database.CreateConnection())
            {
                connection.Open();

                using (MySqlTransaction tx = connection.BeginTransaction())
                {
                    try
                    {
                        int transactionId = InsertTransaction(connection, tx, transaction);

                        foreach (TransactionItem item in transaction.Items)
                        {
                            DeductStock(connection, tx, item);
                            InsertItem(connection, tx, transactionId, item);
                            InsertMovement(connection, tx, item.ProductId, "Sale", -item.Quantity,
                                "Sale " + transaction.ReceiptNo, transaction.CashierId,
                                transaction.TransactionDate);
                        }

                        tx.Commit();
                        return transactionId;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public void Void(int transactionId, int approvedById, string reason)
        {
            using (MySqlConnection connection = Database.CreateConnection())
            {
                connection.Open();

                using (MySqlTransaction tx = connection.BeginTransaction())
                {
                    try
                    {
                        // Lock the row so the same sale can't be voided twice at once.
                        object status;
                        using (MySqlCommand command = new MySqlCommand(
                            "SELECT Status FROM transactions WHERE TransactionId = @id FOR UPDATE",
                            connection, tx))
                        {
                            command.Parameters.AddWithValue("@id", transactionId);
                            status = command.ExecuteScalar();
                        }

                        if (status == null)
                        {
                            throw new InvalidOperationException("Transaction not found.");
                        }

                        if (Convert.ToString(status) != "Completed")
                        {
                            throw new InvalidOperationException("This transaction was already voided or refunded.");
                        }

                        // Read the items first, then close the reader before updating.
                        List<int[]> lines = new List<int[]>();
                        using (MySqlCommand command = new MySqlCommand(
                            "SELECT ProductId, Quantity FROM transactionitems WHERE TransactionId = @id",
                            connection, tx))
                        {
                            command.Parameters.AddWithValue("@id", transactionId);

                            using (MySqlDataReader reader = command.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    lines.Add(new int[]
                                    {
                                        Convert.ToInt32(reader["ProductId"]),
                                        Convert.ToInt32(reader["Quantity"])
                                    });
                                }
                            }
                        }

                        DateTime now = DateTime.Now;

                        foreach (int[] line in lines)
                        {
                            using (MySqlCommand command = new MySqlCommand(
                                "UPDATE products SET StockQuantity = StockQuantity + @qty WHERE ProductId = @product",
                                connection, tx))
                            {
                                command.Parameters.AddWithValue("@qty", line[1]);
                                command.Parameters.AddWithValue("@product", line[0]);
                                command.ExecuteNonQuery();
                            }

                            InsertMovement(connection, tx, line[0], "Void", line[1],
                                "Void: " + reason, approvedById, now);
                        }

                        using (MySqlCommand command = new MySqlCommand(
                            "UPDATE transactions SET Status = @status, VoidedById = @by, " +
                            "VoidReason = @reason, VoidDate = @date WHERE TransactionId = @id",
                            connection, tx))
                        {
                            command.Parameters.AddWithValue("@status",
                                reason.StartsWith("Refund:") ? "Refunded" : "Voided");
                            command.Parameters.AddWithValue("@by", approvedById);
                            command.Parameters.AddWithValue("@reason", reason);
                            command.Parameters.AddWithValue("@date", now);
                            command.Parameters.AddWithValue("@id", transactionId);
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

        public List<Transaction> GetByDate(DateTime from, DateTime to)
        {
            List<Transaction> result = new List<Transaction>();
            Dictionary<int, Transaction> byId = new Dictionary<int, Transaction>();

            using (MySqlConnection connection = Database.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(
                "SELECT t.TransactionId, t.ReceiptNo, t.CashierId, t.TransactionDate, t.AmountPaid, t.Status, " +
                "i.ProductId, p.Name, i.Quantity, i.UnitPrice, i.CostPrice " +
                "FROM transactions t " +
                "LEFT JOIN transactionitems i ON i.TransactionId = t.TransactionId " +
                "LEFT JOIN products p ON p.ProductId = i.ProductId " +
                "WHERE t.TransactionDate >= @from AND t.TransactionDate <= @to " +
                "ORDER BY t.TransactionDate DESC, t.TransactionId DESC", connection))
            {
                command.Parameters.AddWithValue("@from", from);
                command.Parameters.AddWithValue("@to", to);
                connection.Open();

                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["TransactionId"]);
                        Transaction transaction;

                        if (!byId.TryGetValue(id, out transaction))
                        {
                            transaction = new Transaction
                            {
                                TransactionId = id,
                                ReceiptNo = Convert.ToString(reader["ReceiptNo"]),
                                CashierId = Convert.ToInt32(reader["CashierId"]),
                                TransactionDate = Convert.ToDateTime(reader["TransactionDate"]),
                                AmountPaid = Convert.ToDecimal(reader["AmountPaid"]),
                                Status = Convert.ToString(reader["Status"])
                            };

                            byId.Add(id, transaction);
                            result.Add(transaction);
                        }

                        // LEFT JOIN: a sale with no items would give NULL here.
                        if (reader["ProductId"] != DBNull.Value)
                        {
                            transaction.Items.Add(new TransactionItem
                            {
                                ProductId = Convert.ToInt32(reader["ProductId"]),
                                ProductName = Convert.ToString(reader["Name"]),
                                Quantity = Convert.ToInt32(reader["Quantity"]),
                                UnitPrice = Convert.ToDecimal(reader["UnitPrice"]),
                                CostPrice = Convert.ToDecimal(reader["CostPrice"])
                            });
                        }
                    }
                }
            }

            return result;
        }

        // ----- helpers (all run inside the caller's SQL transaction) -----

        private static int InsertTransaction(MySqlConnection connection, MySqlTransaction tx, Transaction transaction)
        {
            using (MySqlCommand command = new MySqlCommand(
                "INSERT INTO transactions (ReceiptNo, CashierId, TransactionDate, AmountPaid, Status) " +
                "VALUES (@receipt, @cashier, @date, @paid, @status)", connection, tx))
            {
                command.Parameters.AddWithValue("@receipt", transaction.ReceiptNo);
                command.Parameters.AddWithValue("@cashier", transaction.CashierId);
                command.Parameters.AddWithValue("@date", transaction.TransactionDate);
                command.Parameters.AddWithValue("@paid", transaction.AmountPaid);
                command.Parameters.AddWithValue("@status", transaction.Status);
                command.ExecuteNonQuery();

                return (int)command.LastInsertedId;
            }
        }

        private static void DeductStock(MySqlConnection connection, MySqlTransaction tx, TransactionItem item)
        {
            // The WHERE clause refuses the update if there isn't enough stock,
            // so stock can never go negative even if two cashiers sell at once.
            using (MySqlCommand command = new MySqlCommand(
                "UPDATE products SET StockQuantity = StockQuantity - @qty " +
                "WHERE ProductId = @product AND StockQuantity >= @qty", connection, tx))
            {
                command.Parameters.AddWithValue("@qty", item.Quantity);
                command.Parameters.AddWithValue("@product", item.ProductId);

                if (command.ExecuteNonQuery() == 0)
                {
                    throw new InvalidOperationException(
                        (item.ProductName ?? "A product") + " does not have enough stock.");
                }
            }
        }

        private static void InsertItem(MySqlConnection connection, MySqlTransaction tx, int transactionId, TransactionItem item)
        {
            using (MySqlCommand command = new MySqlCommand(
                "INSERT INTO transactionitems (TransactionId, ProductId, Quantity, UnitPrice, CostPrice) " +
                "VALUES (@transaction, @product, @qty, @price, @cost)", connection, tx))
            {
                command.Parameters.AddWithValue("@transaction", transactionId);
                command.Parameters.AddWithValue("@product", item.ProductId);
                command.Parameters.AddWithValue("@qty", item.Quantity);
                command.Parameters.AddWithValue("@price", item.UnitPrice);
                command.Parameters.AddWithValue("@cost", item.CostPrice);
                command.ExecuteNonQuery();
            }
        }

        private static void InsertMovement(MySqlConnection connection, MySqlTransaction tx, int productId,
            string type, int quantity, string reason, int userId, DateTime date)
        {
            using (MySqlCommand command = new MySqlCommand(
                "INSERT INTO stockmovements (ProductId, MovementType, Quantity, Reason, UserId, MovementDate) " +
                "VALUES (@product, @type, @qty, @reason, @user, @date)", connection, tx))
            {
                command.Parameters.AddWithValue("@product", productId);
                command.Parameters.AddWithValue("@type", type);
                command.Parameters.AddWithValue("@qty", quantity);
                command.Parameters.AddWithValue("@reason", reason);
                command.Parameters.AddWithValue("@user", userId);
                command.Parameters.AddWithValue("@date", date);
                command.ExecuteNonQuery();
            }
        }
    }
}
