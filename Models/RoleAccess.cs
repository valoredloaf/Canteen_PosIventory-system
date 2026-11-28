using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Canteen_PosIventory_system.Models
{
    public static class RoleAccess
    {
        public static User Create(string roleName)
        {
            switch (roleName)
            {
                case "Admin":
                    return new Admin();
                case "Cashier":
                    return new Cashier();
                default:
                    throw new ArgumentException("Unknown role: " + roleName);
            }
        }
    }
}