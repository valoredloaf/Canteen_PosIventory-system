using System.Windows.Forms;
using Canteen_PosIventory_system.Security;
using Canteen_PosIventory_system.UI;

namespace Canteen_PosIventory_system
{
    public partial class frmPOSDashboard : Form
    {
        public frmPOSDashboard()
        {
            InitializeComponent();
            ConfigureDashboardMenu();
            UiTheme.Apply(this);

            menuStrip1.Width = 220;
        }

        private bool IsCashier
        {
            get
            {
                return Session.CurrentUser != null &&
                       Session.CurrentUser.RoleName == "Cashier";
            }
        }

        private void ConfigureDashboardMenu()
        {
            if (!pOSToolStripMenuItem.HasDropDownItems)
            {
                return;
            }

            ToolStripMenuItem overview = new ToolStripMenuItem("Overview");
            overview.Click += delegate { ShowPage(new ucDashboard()); };
            pOSToolStripMenuItem.DropDownItems.Insert(0, overview);
        }

        private void ConfigureAccess()
        {
            if (!IsCashier)
            {
                BuildAdminSidebar();
                return;
            }

            pOSToolStripMenuItem.Visible = false;
            salesReportToolStripMenuItem.Visible = false;
            transactionHistoryToolStripMenuItem.Visible = false;
            viewEmployeeToolStripMenuItem.Visible = false;

            supplierToolStripMenuItem.Visible = false;
            stockInToolStripMenuItem.Visible = false;
            stockOutToolStripMenuItem.Visible = false;

            iNVENTORYToolStripMenuItem.Visible = true;
            inventoryToolStripMenuItem1.Visible = true;
            viewProductsToolStripMenuItem.Visible = true;
        }

        // Admin sidebar: every feature is one click away (no hidden dropdowns).
        private void BuildAdminSidebar()
        {
            menuStrip1.Items.Clear();

            AddSideItem("Dashboard", delegate { ShowPage(new ucDashboard()); });
            AddSideItem("POS", delegate { OpenPos(); });
            AddSideItem("Inventory", delegate { ShowPage(new UCProduct()); });
            AddSideItem("Stock In", stockInToolStripMenuItem_Click);
            AddSideItem("Stock Out", stockOutToolStripMenuItem_Click);
            AddSideItem("Suppliers", delegate { ShowPage(new ucViewSupplier()); });
            AddSideItem("Purchase Supply", delegate { ShowPage(new ucPurchaseSupply()); });
            AddSideItem("Transactions", delegate { ShowPage(new ucTransaction()); });
            AddSideItem("Sales Report", delegate { ShowPage(new ucSalesReport()); });
            AddSideItem("Refund / Void", delegate { ShowPage(new ucRefundVoid()); });
            AddSideItem("Employees", delegate
            {
                viewEmployeeToolStripMenuItem_Click(this, System.EventArgs.Empty);
            });
            AddSideItem("Logout", delegate { Logout(); });
        }

        private void Logout()
        {
            if (MessageBox.Show("Log out?", "Logout", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            Session.End();
            Application.Restart();   // back to the login screen
        }

        private void AddSideItem(string text, System.EventHandler onClick)
        {
            ToolStripMenuItem item = new ToolStripMenuItem(text);
            item.Font = supplierToolStripMenuItem.Font;
            item.BackColor = UiTheme.Maroon;
            item.ForeColor = System.Drawing.Color.White;
            item.Padding = new Padding(10);
            item.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            item.Click += onClick;
            menuStrip1.Items.Add(item);
        }

        public void ShowPage(UserControl page)
        {
            pnlContent.Controls.Clear();
            page.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(page);
        }

        private void frmPOSDashboard_Load(object sender, System.EventArgs e)
        {
            ConfigureAccess();

            if (IsCashier)
            {
                BeginInvoke((MethodInvoker)delegate
                {
                    OpenPos();
                });

                return;
            }

            ShowPage(new ucDashboard());
        }

        private void OpenPos()
        {
            if (Session.CurrentUser == null ||
                !Session.CurrentUser.CanProcessSales)
            {
                MessageBox.Show(
                    "You do not have permission to access the POS.",
                    "Access denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            frmPOS pos = new frmPOS();

            pos.FormClosed += delegate
            {
                if (IsCashier)
                {
                    // Cashiers only use the POS: leaving it logs them out.
                    Session.End();
                    Application.Restart();
                    return;
                }

                Show();
                ShowPage(new ucDashboard());
            };

            Hide();
            pos.Show();
        }

        private void iNVENTORYToolStripMenuItem_Click(
            object sender,
            System.EventArgs e)
        {
            OpenPos();
        }

        private void viewProductsToolStripMenuItem_Click(
            object sender,
            System.EventArgs e)
        {
            ShowPage(new UCProduct());
        }

        private void viewStocksToolStripMenuItem_Click_1(object sender, System.EventArgs e)
        {
            ShowPage(new UCProduct());
        }

        private void pOSToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            if (sender == pOSToolStripMenuItem && !pOSToolStripMenuItem.HasDropDownItems)
            {
                ShowPage(new ucDashboard());
            }
        }

        private void salesReportToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            ShowPage(new ucSalesReport());
        }

        private void transactionHistoryToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            ShowPage(new ucTransaction());
        }

        private void viewSupplierToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            ShowPage(new ucViewSupplier());
        }

        private void orderSupplyToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            ShowPage(new ucPurchaseSupply());
        }

        private void viewEmployeesToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            ShowPage(new ucRefundVoid());
        }

        private void inventoryToolStripMenuItem1_Click(object sender, System.EventArgs e)
        {
        }

        private void stockInToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            if (!IsCashier)
            {
                frmStockIn stockIn = new frmStockIn();
                stockIn.Show();
            }
        }

        private void stockOutToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            if (!IsCashier)
            {
                frmStockOut stockOut = new frmStockOut();
                stockOut.Show();
            }
        }

        private void viewEmployeeToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
            if (Session.CurrentUser == null ||
                !Session.CurrentUser.CanManageUsers)
            {
                MessageBox.Show(
                    "Only administrators can manage employees.",
                    "Access denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            frmEmployees employee = new frmEmployees();
            employee.Show();
        }

        private void viewStocksToolStripMenuItem_Click(object sender, System.EventArgs e)
        {
        }

        private void menuStrip1_ItemClicked(
            object sender,
            ToolStripItemClickedEventArgs e)
        {
        }

        private void pnlContent_Paint(
            object sender,
            PaintEventArgs e)
        {
        }
    }
}