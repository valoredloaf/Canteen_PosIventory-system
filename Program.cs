using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Canteen_PosIventory_system
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Update an older database (new product columns, "Other" supplier) before login.
            string problem = Canteen_PosIventory_system.Data.SchemaUpdater.Run();
            if (problem != null)
            {
                MessageBox.Show(problem, "Database", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            Application.Run(new Login());
        }
    }
}