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
        private void ShowPage(UserControl page)
        {
            pnlContent.Controls.Clear();
            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);
        }
        private void viewStocksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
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
            ShowPage(new ucStocks());
        }

        private void viewSupplierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowPage(new ucViewSupplier());
        }

        private void viewEmployeesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var employees = new frmEmployees();
            employees.Show();
            this.Hide();
        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {
        }

        private void orderSupplyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowPage(new ucPurchaseSupply());
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void frmPOSDashboard_Load(object sender, EventArgs e)
        {
            ShowPage(new ucDashboard());
        }

        private void pOSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowPage(new ucDashboard());
        }

        private void salesReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowPage(new ucStocks());
        }

        private void viewProductsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowPage(new UCProduct());
        }
    }
}
