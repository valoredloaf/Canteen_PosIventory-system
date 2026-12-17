using System;
using System.Drawing;
using System.Windows.Forms;
using Canteen_PosIventory_system.Data;
using Canteen_PosIventory_system.Managers;
using Canteen_PosIventory_system.Models;
using Canteen_PosIventory_system.Security;
using Canteen_PosIventory_system.UI;

namespace Canteen_PosIventory_system
{
    public partial class frmStockIn : Form
    {
        private readonly InventoryManager _inventory = new InventoryManager(
            new StockRepository(),
            new ProductRepository(),
            new PurchaseOrderRepository());

        private readonly ProductManager _products =
            new ProductManager(new ProductRepository());

        public frmStockIn()
        {
            InitializeComponent();

            cbProduct.DropDownStyle = ComboBoxStyle.DropDownList;

            nuQuant.Minimum = 1;
            nuQuant.Maximum = 100000;
            nuQuant.Value = 1;

            UiTheme.ApplyToForm(this);
            UiTheme.StyleCreateButton(btnSaveItem);

            lbl_createaccount.BackColor = UiTheme.Maroon;
            lbl_createaccount.ForeColor = Color.White;

            Load += frmStockIn_Load;
            btnSaveItem.Click += btnSaveItem_Click;
        }

        private void frmStockIn_Load(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode ==
                System.ComponentModel.LicenseUsageMode.Designtime)
            {
                return;
            }

            try
            {
                cbProduct.DisplayMember = "Name";
                cbProduct.DataSource = _products.GetAll();
                cbProduct.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load products.\n\n" + ex.Message,
                    "Stock In",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnSaveItem_Click(object sender, EventArgs e)
        {
            Product product = cbProduct.SelectedItem as Product;

            if (product == null)
            {
                MessageBox.Show(
                    "Choose a product first.",
                    "Stock In",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int quantity = (int)nuQuant.Value;

            try
            {
                // Stock only comes in from the product's own supplier ("Other" = outside source).
                int? supplierId = product.SupplierId > 0
                    ? product.SupplierId
                    : (int?)null;

                _inventory.StockIn(
                    product,
                    quantity,
                    supplierId,
                    Session.CurrentUser);

                MessageBox.Show(
                    quantity + " x " + product.Name +
                    " added to stock.\nSupplier: " + product.SupplierName +
                    "\nNew stock: " +
                    (product.StockQuantity + quantity),
                    "Stock In",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Not allowed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Stock In",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Stock could not be saved. Make sure MySQL is running.\n\n" +
                    ex.Message,
                    "Stock In",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void lbl_createaccount_Click(object sender, EventArgs e)
        {
        }

        private void grp_createaccount_Enter(object sender, EventArgs e)
        {
        }
    }
}