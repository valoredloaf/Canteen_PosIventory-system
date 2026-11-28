using System;
using System.Collections.Generic;
using Canteen_PosIventory_system.Data;
using Canteen_PosIventory_system.Models;

namespace Canteen_PosIventory_system.Managers
{
    public class ProductManager
    {
        private readonly IProductRepository _products;

        public ProductManager(IProductRepository products)
        {
            _products = products;
        }

        public Product FindByCode(string code)
        {
            return _products.GetByCode(code);
        }

        public List<Product> Search(string text)
        {
            return _products.Search(text);
        }

        public List<Product> GetAll()
        {
            return _products.GetAll();
        }

        public List<ProductCategory> GetCategories()
        {
            return _products.GetCategories();
        }

        public void Save(Product product, User user)
        {
            if (!user.CanManageInventory)
            {
                throw new UnauthorizedAccessException("Only an admin can edit products.");
            }

            if (string.IsNullOrWhiteSpace(product.ProductCode) ||
                string.IsNullOrWhiteSpace(product.Name))
            {
                throw new ArgumentException("Product code and name are required.");
            }

            if (product.UnitPrice < 0 || product.CostPrice < 0)
            {
                throw new ArgumentException("Prices cannot be negative.");
            }

            if (product.CriticalLevel < 0)
            {
                throw new ArgumentException("Critical level cannot be negative.");
            }

            if (product.ProductId == 0)
            {
                _products.Add(product);
            }
            else
            {
                _products.Update(product);
            }
        }
    }
}