using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Canteen_PosIventory_system.Models
{
    public class PurchaseOrder
    {
        public int PurchaseOrderId { get; set; }
        public string PoNumber { get; set; }
        public int SupplierId { get; set; }
        public int CreatedById { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = "Pending";

        public List<PurchaseOrderItem> Items { get; } = new List<PurchaseOrderItem>();
    }
}