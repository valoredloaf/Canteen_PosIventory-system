using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using Canteen_PosIventory_system.Models;

namespace Canteen_PosIventory_system.Data
{
    public class PurchaseOrderRepository : IPurchaseOrderRepository
    {
        public int Create(PurchaseOrder order)
        {
            using (MySqlConnection connection = Database.CreateConnection())
            {
                connection.Open();

                using (MySqlTransaction tx = connection.BeginTransaction())
                {
                    try
                    {
                        long id;

                        using (MySqlCommand command = new MySqlCommand(
                            "INSERT INTO purchaseorders (PoNumber, SupplierId, CreatedById, OrderDate, Status) " +
                            "VALUES (@po, @supplier, @user, @date, 'Pending')", connection, tx))
                        {
                            command.Parameters.AddWithValue("@po", order.PoNumber);
                            command.Parameters.AddWithValue("@supplier", order.SupplierId);
                            command.Parameters.AddWithValue("@user", order.CreatedById);
                            command.Parameters.AddWithValue("@date", order.OrderDate);
                            command.ExecuteNonQuery();
                            id = command.LastInsertedId;
                        }

                        foreach (PurchaseOrderItem item in order.Items)
                        {
                            using (MySqlCommand command = new MySqlCommand(
                                "INSERT INTO purchaseorderitems (PurchaseOrderId, ProductId, Quantity, UnitCost) " +
                                "VALUES (@po, @product, @qty, @cost)", connection, tx))
                            {
                                command.Parameters.AddWithValue("@po", id);
                                command.Parameters.AddWithValue("@product", item.ProductId);
                                command.Parameters.AddWithValue("@qty", item.Quantity);
                                command.Parameters.AddWithValue("@cost", item.UnitCost);
                                command.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                        order.PurchaseOrderId = (int)id;
                        return (int)id;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public List<PurchaseOrder> GetPending()
        {
            List<PurchaseOrder> list = new List<PurchaseOrder>();
            Dictionary<int, PurchaseOrder> byId = new Dictionary<int, PurchaseOrder>();

            using (MySqlConnection connection = Database.CreateConnection())
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(
                    "SELECT PurchaseOrderId, PoNumber, SupplierId, CreatedById, OrderDate, Status " +
                    "FROM purchaseorders WHERE Status = 'Pending' ORDER BY OrderDate DESC", connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        PurchaseOrder order = new PurchaseOrder
                        {
                            PurchaseOrderId = Convert.ToInt32(reader["PurchaseOrderId"]),
                            PoNumber = Convert.ToString(reader["PoNumber"]),
                            SupplierId = Convert.ToInt32(reader["SupplierId"]),
                            CreatedById = Convert.ToInt32(reader["CreatedById"]),
                            OrderDate = Convert.ToDateTime(reader["OrderDate"]),
                            Status = Convert.ToString(reader["Status"])
                        };

                        list.Add(order);
                        byId.Add(order.PurchaseOrderId, order);
                    }
                }

                using (MySqlCommand command = new MySqlCommand(
                    "SELECT i.PurchaseOrderId, i.ProductId, p.Name, i.Quantity, i.UnitCost " +
                    "FROM purchaseorderitems i " +
                    "JOIN purchaseorders o ON o.PurchaseOrderId = i.PurchaseOrderId " +
                    "JOIN products p ON p.ProductId = i.ProductId " +
                    "WHERE o.Status = 'Pending'", connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        PurchaseOrder order;

                        if (byId.TryGetValue(Convert.ToInt32(reader["PurchaseOrderId"]), out order))
                        {
                            order.Items.Add(new PurchaseOrderItem
                            {
                                ProductId = Convert.ToInt32(reader["ProductId"]),
                                ProductName = Convert.ToString(reader["Name"]),
                                Quantity = Convert.ToInt32(reader["Quantity"]),
                                UnitCost = Convert.ToDecimal(reader["UnitCost"])
                            });
                        }
                    }
                }
            }

            return list;
        }

        /// <summary>
        /// Marks the order Received and adds every item to stock (with StockIn movements),
        /// all in one SQL transaction.
        /// </summary>
        public void MarkReceived(int purchaseOrderId, int userId)
        {
            using (MySqlConnection connection = Database.CreateConnection())
            {
                connection.Open();

                using (MySqlTransaction tx = connection.BeginTransaction())
                {
                    try
                    {
                        string status;
                        int supplierId;

                        using (MySqlCommand command = new MySqlCommand(
                            "SELECT Status, SupplierId FROM purchaseorders " +
                            "WHERE PurchaseOrderId = @id FOR UPDATE", connection, tx))
                        {
                            command.Parameters.AddWithValue("@id", purchaseOrderId);

                            using (MySqlDataReader reader = command.ExecuteReader())
                            {
                                if (!reader.Read())
                                {
                                    throw new InvalidOperationException("Purchase order not found.");
                                }

                                status = Convert.ToString(reader["Status"]);
                                supplierId = Convert.ToInt32(reader["SupplierId"]);
                            }
                        }

                        if (status != "Pending")
                        {
                            throw new InvalidOperationException("Only a pending order can be received.");
                        }

                        List<int[]> lines = new List<int[]>();

                        using (MySqlCommand command = new MySqlCommand(
                            "SELECT ProductId, Quantity FROM purchaseorderitems WHERE PurchaseOrderId = @id",
                            connection, tx))
                        {
                            command.Parameters.AddWithValue("@id", purchaseOrderId);

                            using (MySqlDataReader reader = command.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    lines.Add(new[]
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

                            using (MySqlCommand command = new MySqlCommand(
                                "INSERT INTO stockmovements " +
                                "(ProductId, MovementType, Quantity, Reason, SupplierId, UserId, MovementDate) " +
                                "VALUES (@product, 'StockIn', @qty, @reason, @supplier, @user, @date)",
                                connection, tx))
                            {
                                command.Parameters.AddWithValue("@product", line[0]);
                                command.Parameters.AddWithValue("@qty", line[1]);
                                command.Parameters.AddWithValue("@reason", "Purchase order received");
                                command.Parameters.AddWithValue("@supplier", supplierId);
                                command.Parameters.AddWithValue("@user", userId);
                                command.Parameters.AddWithValue("@date", now);
                                command.ExecuteNonQuery();
                            }
                        }

                        using (MySqlCommand command = new MySqlCommand(
                            "UPDATE purchaseorders SET Status = 'Received', ReceivedById = @user, " +
                            "ReceivedDate = @date WHERE PurchaseOrderId = @id", connection, tx))
                        {
                            command.Parameters.AddWithValue("@user", userId);
                            command.Parameters.AddWithValue("@date", now);
                            command.Parameters.AddWithValue("@id", purchaseOrderId);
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
