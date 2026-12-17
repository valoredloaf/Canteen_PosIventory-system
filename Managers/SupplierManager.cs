using System;
using System.Collections.Generic;
using Canteen_PosIventory_system.Data;
using Canteen_PosIventory_system.Models;

namespace Canteen_PosIventory_system.Managers
{
    public class SupplierManager
    {
        /// <summary>
        /// Name of the built-in supplier used for products that come from an outside source
        /// (not one of the registered suppliers).
        /// </summary>
        public const string OtherName = "Other";

        private readonly ISupplierRepository _suppliers;

        public SupplierManager(ISupplierRepository suppliers)
        {
            _suppliers = suppliers;
        }

        public List<Supplier> GetAll()
        {
            return _suppliers.GetAll();
        }

        /// <summary>All suppliers with the built-in "Other" entry last.</summary>
        public List<Supplier> GetAllOtherLast()
        {
            List<Supplier> list = _suppliers.GetAll();
            list.Sort((a, b) =>
            {
                bool aOther = IsOther(a);
                bool bOther = IsOther(b);
                if (aOther != bOther) return aOther ? 1 : -1;
                return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
            });
            return list;
        }

        public static bool IsOther(Supplier supplier)
        {
            return supplier != null &&
                   string.Equals(supplier.Name, OtherName, StringComparison.OrdinalIgnoreCase);
        }

        public void Delete(int supplierId, User user)
        {
            if (!user.CanManageInventory)
            {
                throw new UnauthorizedAccessException("Only an admin can delete suppliers.");
            }

            Supplier existing = _suppliers.GetAll().Find(s => s.SupplierId == supplierId);
            if (IsOther(existing))
            {
                throw new InvalidOperationException(
                    "\"Other\" is built in (products from outside sources) and can't be deleted.");
            }

            _suppliers.Delete(supplierId);
        }

        public void Save(Supplier supplier, User user)
        {
            if (!user.CanManageInventory)
            {
                throw new UnauthorizedAccessException("Only an admin can edit suppliers.");
            }

            if (string.IsNullOrWhiteSpace(supplier.Name))
            {
                throw new ArgumentException("Supplier name is required.");
            }

            if (supplier.SupplierId == 0)
            {
                if (string.Equals(supplier.Name.Trim(), OtherName, StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException("\"Other\" already exists as a built-in supplier.");
                }

                _suppliers.Add(supplier);
            }
            else
            {
                Supplier existing = _suppliers.GetAll().Find(s => s.SupplierId == supplier.SupplierId);
                if (IsOther(existing))
                {
                    throw new InvalidOperationException("The built-in \"Other\" supplier can't be edited.");
                }

                _suppliers.Update(supplier);
            }
        }
    }
}