using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Canteen_PosIventory_system.Data;
using Canteen_PosIventory_system.Managers;
using Canteen_PosIventory_system.Models;
using Canteen_PosIventory_system.Security;
using Canteen_PosIventory_system.UI;

namespace Canteen_PosIventory_system
{
    public partial class frmStockOut : Form
    {
        private readonly InventoryManager _inventory = new InventoryManager(
            new StockRepository(), new ProductRepository(), new PurchaseOrderRepository());
        private readonly ProductManager _products = new ProductManager(new ProductRepository());

        public frmStockOut()
        {
            InitializeComponent();

            cbProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            tbCurrent.ReadOnly = true;
            nuQuantity.Minimum = 1;

            if (cbReason.Items.Count == 0)
            {
                cbReason.Items.AddRange(new object[]
                {
                    "Damaged", "Expired", "Spoiled", "Lost / missing", "Staff meal", "Other"
                });
            }

            UiTheme.ApplyToForm(this);
            lbl_createaccount.BackColor = UiTheme.Maroon;
            lbl_createaccount.ForeColor = Color.White;

            Load += frmStockOut_Load;
            cbProduct.SelectedIndexChanged += cbProduct_SelectedIndexChanged;
            btnSaveItem.Click += btnSaveItem_Click;
        }

        private void frmStockOut_Load(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode ==
                System.ComponentModel.LicenseUsageMode.Designtime) return;

            try
            {
                cbProduct.DisplayMember = "Name";
                cbProduct.DataSource = _products.GetAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load products.\n\n" + ex.Message, "Stock Out",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            Product product = cbProduct.SelectedItem as Product;
            if (product == null) return;

            tbCurrent.Text = product.StockQuantity.ToString();
            nuQuantity.Maximum = Math.Max(1, product.StockQuantity);
            nuQuantity.Value = 1;
        }

        private void btnSaveItem_Click(object sender, EventArgs e)
        {
            Product product = cbProduct.SelectedItem as Product;
            if (product == null)
            {
                MessageBox.Show("Choose a product first.", "Stock Out",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (product.StockQuantity <= 0)
            {
                MessageBox.Show(product.Name + " has no stock to remove.", "Stock Out",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string reason = cbReason.Text.Trim();
            if (reason.Length == 0)
            {
                MessageBox.Show("Choose or type a reason (damaged, expired, etc.).", "Stock Out",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int quantity = (int)nuQuantity.Value;

            try
            {
                _inventory.StockOut(product, quantity, reason, Session.CurrentUser);

                MessageBox.Show(
                    quantity + " x " + product.Name + " removed from stock.\nNew stock: " +
                    (product.StockQuantity - quantity),
                    "Stock Out", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Stock Out", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Stock Out", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Stock could not be saved. Make sure MySQL is running.\n\n" + ex.Message,
                    "Stock Out", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}