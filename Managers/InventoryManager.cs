using System;
using System.Collections.Generic;
using Canteen_PosIventory_system.Data;
using Canteen_PosIventory_system.Models;

namespace Canteen_PosIventory_system.Managers
{
    public class InventoryManager
    {
        private readonly IStockRepository _stock;
        private readonly IProductRepository _products;
        private readonly IPurchaseOrderRepository _orders;

        public InventoryManager(
            IStockRepository stock,
            IProductRepository products,
            IPurchaseOrderRepository orders)
        {
            _stock = stock;
            _products = products;
            _orders = orders;
        }

        public void StockIn(Product product, int quantity, int? supplierId, User user)
        {
            Move(product, "StockIn", quantity, null, supplierId, user);
        }

        public void StockOut(Product product, int quantity, string reason, User user)
        {
            if (string.IsNullOrWhiteSpace(reason))
            {
                throw new ArgumentException("A reason is required (damaged, expired, etc.).");
            }

            Move(product, "StockOut", -quantity, reason, null, user);
        }

        public void Adjust(Product product, int countedQuantity, string reason, User user)
        {
            if (countedQuantity < 0)
            {
                throw new ArgumentException("Counted quantity cannot be negative.");
            }

            Move(product, "Adjustment", countedQuantity - product.StockQuantity, reason, null, user);
        }

        public List<Product> GetLowStock()
        {
            return _products.GetLowStock();
        }

        public PurchaseOrder DraftPurchaseOrder(int supplierId, User user)
        {
            PurchaseOrder order = new PurchaseOrder
            {
                PoNumber = "PO-" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                SupplierId = supplierId,
                CreatedById = user.UserId,
                OrderDate = DateTime.Now
            };

            foreach (Product product in _products.GetLowStock())
            {
                order.Items.Add(new PurchaseOrderItem
                {
                    ProductId = product.ProductId,
                    ProductName = product.Name,
                    Quantity = Math.Max(1, product.CriticalLevel * 3 - product.StockQuantity),
                    UnitCost = product.CostPrice
                });
            }

            return order;
        }

        public int SavePurchaseOrder(PurchaseOrder order, User user)
        {
            if (!user.CanManageInventory)
            {
                throw new UnauthorizedAccessException("Only an admin can create purchase orders.");
            }

            if (order.Items.Count == 0)
            {
                throw new InvalidOperationException("The purchase order has no items.");
            }

            return _orders.Create(order);
        }

        public List<PurchaseOrder> GetPendingOrders()
        {
            return _orders.GetPending();
        }

        public void ReceiveOrder(int purchaseOrderId, User user)
        {
            if (!user.CanManageInventory)
            {
                throw new UnauthorizedAccessException("Only an admin can receive purchase orders.");
            }

            _orders.MarkReceived(purchaseOrderId, user.UserId);
        }

        private void Move(Product product, string type, int signedQuantity, string reason, int? supplierId, User user)
        {
            if (!user.CanManageInventory)
            {
                throw new UnauthorizedAccessException("Only an admin can change stock.");
            }

            if (signedQuantity == 0)
            {
                throw new ArgumentException("Quantity cannot be zero.");
            }

            if (product.StockQuantity + signedQuantity < 0)
            {
                throw new InvalidOperationException("Stock cannot go below zero.");
            }

            _stock.Record(new StockMovement
            {
                ProductId = product.ProductId,
                MovementType = type,
                Quantity = signedQuantity,
                Reason = reason,
                SupplierId = supplierId,
                UserId = user.UserId,
                MovementDate = DateTime.Now
            });
        }
    }
}