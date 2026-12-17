using System;
using System.Collections.Generic;
using Canteen_PosIventory_system.Models;

namespace Canteen_PosIventory_system.Data
{
    public interface IUserRepository
    {
        User GetByUsername(string username);
        List<User> GetAll();
        void Add(User user, string roleName);
        void SetActive(int userId, bool isActive);
    }

    public interface IProductRepository
    {
        Product GetByCode(string code);
        Product GetByScan(string code);
        string NextProductCode(int categoryId);
        List<Product> Search(string text);
        List<Product> GetAll();
        List<Product> GetLowStock();
        List<ProductCategory> GetCategories();
        void Add(Product product);
        void Update(Product product);
        void AddCategory(ProductCategory category);
        void UpdateCategory(ProductCategory category);
        void DeleteCategory(int categoryId);
        void Delete(int productId);
    }

    public interface ITransactionRepository
    {
        int Save(Transaction transaction);
        void Void(int transactionId, int approvedById, string reason);
        List<Transaction> GetByDate(DateTime from, DateTime to);
    }

    public interface IStockRepository
    {
        void Record(StockMovement movement);
    }

    public interface ISupplierRepository
    {
        List<Supplier> GetAll();
        void Add(Supplier supplier);
        void Update(Supplier supplier);
        void Delete(int supplierId);
    }

    public interface IPurchaseOrderRepository
    {
        int Create(PurchaseOrder purchaseOrder);
        List<PurchaseOrder> GetPending();
        void MarkReceived(int purchaseOrderId, int userId);
    }
}