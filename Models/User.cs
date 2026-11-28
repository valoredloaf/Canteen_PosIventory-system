using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Canteen_PosIventory_system.Models
{
    public abstract class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string PasswordHash { get; set; }
        public bool IsActive { get; set; } = true;

        public abstract string RoleName { get; }
        public abstract bool CanManageUsers { get; }
        public abstract bool CanProcessSales { get; }
        public abstract bool CanManageInventory { get; }
        public abstract bool CanApproveVoids { get; }
        public abstract bool CanViewReports { get; }
        public abstract bool CanAdjustPrices { get; }
    }
}
