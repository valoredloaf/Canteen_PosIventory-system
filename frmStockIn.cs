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
    public partial class frmStockIn : Form
    {
        private readonly InventoryManager _inventory = new InventoryManager(
            new StockRepository(), new ProductRepository(), new PurchaseOrderRepository());
        private readonly ProductManager _products = new ProductManager(new ProductRepository());
        private readonly SupplierManager _suppliers = new SupplierManager(new SupplierRepository());

        // The designer has no quantity box, so we add one in code.
        private NumericUpDown nuQuantity;
        private Label lblQuantity;

        public frmStockIn()
        {
            InitializeComponent();

            // Quantity box is added in code (the designer has none). It is positioned in
            // frmStockIn_Shown, after Windows has scaled the form, so it can't end up hidden.
            nuQuantity = new NumericUpDown
            {
                Minimum = 1,
                Maximum = 100000,
                Value = 1,
                Width = 93
            };
            lblQuantity = new Label { Text = "Quantity:", AutoSize = true };
            grp_createaccount.Controls.Add(lblQuantity);
            grp_createaccount.Controls.Add(nuQuantity);

            cbProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;

            UiTheme.ApplyToForm(this);
            lbl_createaccount.BackColor = UiTheme.Maroon;
            lbl_createaccount.ForeColor = Color.White;

            Load += frmStockIn_Load;
            Shown += frmStockIn_Shown;
            cbProduct.SelectedIndexChanged += cbProduct_SelectedIndexChanged;
            btnSaveItem.Click += btnSaveItem_Click;
        }

        private void frmStockIn_Shown(object sender, EventArgs e)
        {
            // Put "Quantity" just under the Unit Price row, lined up with it.
            lblQuantity.Font = label2.Font;
            lblQuantity.ForeColor = label2.ForeColor;
            nuQuantity.Font = tbUPrice.Font;

            int gap = 14;
            lblQuantity.Location = new Point(label2.Left, tbUPrice.Bottom + gap + 3);
            nuQuantity.Location = new Point(tbUPrice.Left, tbUPrice.Bottom + gap);
            lblQuantity.BringToFront();
            nuQuantity.BringToFront();

            // Make room: move Save below the new row if it would overlap, and grow the form.
            int needed = nuQuantity.Bottom + gap;
            if (btnSaveItem.Top < needed)
            {
                int shift = needed - btnSaveItem.Top;
                btnSaveItem.Top += shift;
                grp_createaccount.Height += shift;
                ClientSize = new Size(ClientSize.Width, ClientSize.Height + shift);
            }
        }

        private void frmStockIn_Load(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode ==
                System.ComponentModel.LicenseUsageMode.Designtime) return;

            try
            {
                cbProduct.DisplayMember = "Name";
                cbProduct.DataSource = _products.GetAll();

                List<Supplier> suppliers = _suppliers.GetAll();
                suppliers.Insert(0, new Supplier { SupplierId = 0, Name = "(No supplier)" });
                cbSupplier.DisplayMember = "Name";
                cbSupplier.DataSource = suppliers;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load products.\n\n" + ex.Message, "Stock In",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            Product product = cbProduct.SelectedItem as Product;
            if (product == null) return;

            tbUPrice.Text = product.UnitPrice.ToString("0.00");
            tbCPrice.Text = product.CostPrice.ToString("0.00");
            tbWarning.Text = product.CriticalLevel.ToString();
        }

        private void btnSaveItem_Click(object sender, EventArgs e)
        {
            Product product = cbProduct.SelectedItem as Product;
            if (product == null)
            {
                MessageBox.Show("Choose a product first.", "Stock In",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal unitPrice, costPrice;
            int critical;

            if (!decimal.TryParse(tbUPrice.Text, out unitPrice) ||
                !decimal.TryParse(tbCPrice.Text, out costPrice) ||
                !int.TryParse(tbWarning.Text, out critical))
            {
                MessageBox.Show("Unit price, cost price and low stock threshold must be numbers.",
                    "Stock In", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int quantity = (int)nuQuantity.Value;
            Supplier supplier = cbSupplier.SelectedItem as Supplier;
            int? supplierId = (supplier != null && supplier.SupplierId > 0)
                ? supplier.SupplierId
                : (int?)null;

            try
            {
                _inventory.StockIn(product, quantity, supplierId, Session.CurrentUser);

                // Price / threshold only saved if the admin changed them.
                if (unitPrice != product.UnitPrice || costPrice != product.CostPrice ||
                    critical != product.CriticalLevel)
                {
                    product.UnitPrice = unitPrice;
                    product.CostPrice = costPrice;
                    product.CriticalLevel = critical;
                    _products.Save(product, Session.CurrentUser);
                }

                MessageBox.Show(
                    quantity + " x " + product.Name + " added to stock.\nNew stock: " +
                    (product.StockQuantity + quantity),
                    "Stock In", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Stock In", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Stock could not be saved. Make sure MySQL is running.\n\n" + ex.Message,
                    "Stock In", MessageBoxButtons.OK, MessageBoxIcon.Error);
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