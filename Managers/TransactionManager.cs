using System;
using System.Collections.Generic;
using System.Linq;
using Canteen_PosIventory_system.Data;
using Canteen_PosIventory_system.Models;

namespace Canteen_PosIventory_system.Managers
{
    public class TransactionManager
    {
        private readonly ITransactionRepository _transactions;

        public TransactionManager(ITransactionRepository transactions)
        {
            _transactions = transactions;
        }

        public Transaction NewTransaction(User cashier)
        {
            if (!cashier.CanProcessSales)
            {
                throw new UnauthorizedAccessException("You cannot process sales.");
            }

            return new Transaction
            {
                CashierId = cashier.UserId,
                TransactionDate = DateTime.Now
            };
        }

        public void AddItem(Transaction transaction, Product product, int quantity = 1)
        {
            if (quantity <= 0)
            {
                throw new ArgumentException("Quantity must be at least 1.");
            }

            TransactionItem line = transaction.Items
                .FirstOrDefault(item => item.ProductId == product.ProductId);

            int alreadyInCart = line == null ? 0 : line.Quantity;

            if (alreadyInCart + quantity > product.StockQuantity)
            {
                throw new InvalidOperationException(
                    product.Name + ": only " + product.StockQuantity + " in stock.");
            }

            if (line == null)
            {
                transaction.Items.Add(new TransactionItem
                {
                    ProductId = product.ProductId,
                    ProductName = product.Name,
                    Quantity = quantity,
                    UnitPrice = product.UnitPrice,
                    CostPrice = product.CostPrice
                });
            }
            else
            {
                line.Quantity += quantity;
            }
        }

        public void RemoveItem(Transaction transaction, int productId)
        {
            transaction.Items.RemoveAll(item => item.ProductId == productId);
        }

        public Transaction Checkout(Transaction transaction, decimal amountPaid)
        {
            if (transaction.Items.Count == 0)
            {
                throw new InvalidOperationException("The cart is empty.");
            }

            if (amountPaid < transaction.TotalAmount)
            {
                throw new InvalidOperationException("Payment is less than the total.");
            }

            transaction.AmountPaid = amountPaid;
            transaction.ReceiptNo = "R" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
            transaction.TransactionId = _transactions.Save(transaction);

            return transaction;
        }

        public void Void(int transactionId, User approver, string reason)
        {
            if (!approver.CanApproveVoids)
            {
                throw new UnauthorizedAccessException("Admin approval is required to void a sale.");
            }

            if (string.IsNullOrWhiteSpace(reason))
            {
                throw new ArgumentException("A reason is required.");
            }

            _transactions.Void(transactionId, approver.UserId, reason);
        }

        public List<Transaction> GetByDate(DateTime from, DateTime to)
        {
            return _transactions.GetByDate(from, to);
        }
    }
}