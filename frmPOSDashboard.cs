using System;
using System.Windows.Forms;

namespace Canteen_PosIventory_system
{
    public partial class frmPOSDashboard : Form
    {
        public frmPOSDashboard()
        {
            InitializeComponent();
        }

        private void viewStocksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var inventory = new FrmInventory();
            inventory.ShowDialog();
        }

        private void iNVENTORYToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var pos = new frmPOS();

            pos.FormClosed += delegate
            {
                Show();
            };

            Hide();
            pos.Show();
        }

        private void viewStocksToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            var inventory = new FrmInventory();
            inventory.Show();
            this.Hide();
        }

        private void viewSupplierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var supplier = new frmSupplier();
            supplier.Show();
            this.Hide();
        }

        private void viewEmployeesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var employees = new frmEmployees();
            employees.Show();
            this.Hide();
        }
    }
}
