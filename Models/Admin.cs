using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Canteen_PosIventory_system.Models
{
    public class Admin : User
    {
        public override string RoleName { get { return "Admin"; } }
        public override bool CanManageUsers { get { return true; } }
        public override bool CanProcessSales { get { return true; } }
        public override bool CanManageInventory { get { return true; } }
        public override bool CanApproveVoids { get { return true; } }
        public override bool CanViewReports { get { return true; } }
        public override bool CanAdjustPrices { get { return true; } }
    }
}