using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Canteen_PosIventory_system.Models
{
    public class StockMovement
    {
        public int StockMovementId { get; set; }
        public int ProductId { get; set; }
        public string MovementType { get; set; }
        public int Quantity { get; set; }
        public string Reason { get; set; }
        public int? SupplierId { get; set; }
        public int UserId { get; set; }
        public DateTime MovementDate { get; set; }
    }
}