using System;
using System.Collections.Generic;
using Canteen_PosIventory_system.Data;
using Canteen_PosIventory_system.Models;

namespace Canteen_PosIventory_system.Managers
{
    public class SupplierManager
    {
        private readonly ISupplierRepository _suppliers;

        public SupplierManager(ISupplierRepository suppliers)
        {
            _suppliers = suppliers;
        }

        public List<Supplier> GetAll()
        {
            return _suppliers.GetAll();
        }

        public void Delete(int supplierId, User user)
        {
            if (!user.CanManageInventory)
            {
                throw new UnauthorizedAccessException("Only an admin can delete suppliers.");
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
                _suppliers.Add(supplier);
            }
            else
            {
                _suppliers.Update(supplier);
            }
        }
    }
}