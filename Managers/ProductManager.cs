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

        /// <summary>Finds a product from a barcode scan (barcode or product ID).</summary>
        public Product FindByScan(string code)
        {
            return _products.GetByScan(code);
        }

        /// <summary>The product ID the next new product of this category will get, e.g. BEV-009.</summary>
        public string PreviewCode(int categoryId)
        {
            return _products.NextProductCode(categoryId);
        }

        public List<Product> Search(string text)
        {
            return _products.Search(text);
        }

        public List<Product> GetAll()
        {
            return _products.GetAll();
        }

        public List<Product> GetLowStock()
        {
            return _products.GetLowStock();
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

            if (string.IsNullOrWhiteSpace(product.Name))
            {
                throw new ArgumentException("Product name is required.");
            }

            if (product.CategoryId <= 0)
            {
                throw new ArgumentException("Select a category.");
            }

            // Product IDs are generated from the category (BEV-009). A blank code means "generate one".
            if (string.IsNullOrWhiteSpace(product.ProductCode))
            {
                product.ProductCode = _products.NextProductCode(product.CategoryId);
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

        public void AddCategory(
            ProductCategory category,
            User requestedBy)
        {
            if (!requestedBy.CanManageInventory)
            {
                throw new UnauthorizedAccessException(
                    "Only an administrator can add categories.");
            }

            if (category == null ||
                string.IsNullOrWhiteSpace(category.CategoryName))
            {
                throw new ArgumentException(
                    "Category name is required.");
            }

            category.CategoryName = category.CategoryName.Trim();

            _products.AddCategory(category);
        }

        public void UpdateCategory(
            ProductCategory category,
            User requestedBy)
        {
            if (!requestedBy.CanManageInventory)
            {
                throw new UnauthorizedAccessException(
                    "Only an administrator can edit categories.");
            }

            if (category == null ||
                category.CategoryId <= 0 ||
                string.IsNullOrWhiteSpace(category.CategoryName))
            {
                throw new ArgumentException(
                    "A valid category is required.");
            }

            category.CategoryName = category.CategoryName.Trim();

            _products.UpdateCategory(category);
        }

        public void DeleteCategory(
            int categoryId,
            User requestedBy)
        {
            if (!requestedBy.CanManageInventory)
            {
                throw new UnauthorizedAccessException(
                    "Only an administrator can delete categories.");
            }

            _products.DeleteCategory(categoryId);
        }

        public void Delete(
            int productId,
            User requestedBy)
        {
            if (requestedBy == null ||
                !requestedBy.CanManageInventory)
            {
                throw new UnauthorizedAccessException(
                    "Only administrators can delete products.");
            }

            if (productId <= 0)
            {
                throw new ArgumentException(
                    "A valid product is required.");
            }

            _products.Delete(productId);
        }
    }
}