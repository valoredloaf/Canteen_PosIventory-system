using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Canteen_PosIventory_system.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductCode { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal CostPrice { get; set; }
        public int StockQuantity { get; set; }
        public int CriticalLevel { get; set; }
        public string ImagePath { get; set; }

        // Who supplies this product. 0 = not linked (treated as "Other").
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }

        // Optional barcode (e.g. EAN-13 printed on the package) for the POS scanner.
        public string Barcode { get; set; }

        public bool IsLowStock
        {
            get { return StockQuantity <= CriticalLevel; }
        }
    }
}