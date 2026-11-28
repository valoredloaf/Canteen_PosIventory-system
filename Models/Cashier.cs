using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Canteen_PosIventory_system.Models
{
    public class Cashier : User
    {
        public override string RoleName { get { return "Cashier"; } }
        public override bool CanManageUsers { get { return false; } }
        public override bool CanProcessSales { get { return true; } }
        public override bool CanManageInventory { get { return false; } }
        public override bool CanApproveVoids { get { return false; } }
        public override bool CanViewReports { get { return false; } }
        public override bool CanAdjustPrices { get { return false; } }
    }
}