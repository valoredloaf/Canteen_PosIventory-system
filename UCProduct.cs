using System;
using System.Collections.Generic;
using System.ComponentModel;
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
    /// <summary>One row of the inventory grid.</summary>
    public class ProductRow
    {
        public int ProductId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }

        [DisplayName("Unit Price")]
        public decimal UnitPrice { get; set; }

        public decimal Cost { get; set; }
        public int Stock { get; set; }

        [DisplayName("Critical Level")]
        public int CriticalLevel { get; set; }

        public string Status { get; set; }
    }

    public partial class UCProduct : UserControl
    {
        private readonly ProductManager _productManager =
            new ProductManager(new ProductRepository());

        public UCProduct()
        {
            InitializeComponent();
            ApplyUiStyle();

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.DataBindingComplete += dataGridView1_DataBindingComplete;

            btnSearchProduct.Click += delegate { LoadProducts(); };
            tbSearchProduct.KeyDown += tbSearchProduct_KeyDown;
        }

        private void UCProduct_Load(object sender, EventArgs e)
        {
            // Don't touch the database while the Visual Studio designer is drawing this control.
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }

            LoadProducts();
        }

        private void LoadProducts()
        {
            string text = tbSearchProduct.Text.Trim();

            try
            {
                List<Product> products = text.Length == 0
                    ? _productManager.GetAll()
                    : _productManager.Search(text);

                dataGridView1.DataSource = products
                    .Select(p => new ProductRow
                    {
                        ProductId = p.ProductId,
                        Code = p.ProductCode,
                        Name = p.Name,
                        Category = p.CategoryName,
                        UnitPrice = p.UnitPrice,
                        Cost = p.CostPrice,
                        Stock = p.StockQuantity,
                        CriticalLevel = p.CriticalLevel,
                        Status = p.StockQuantity <= 0 ? "Out of stock"
                               : p.IsLowStock ? "Low stock"
                               : "In stock"
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load products. Make sure MySQL is running in XAMPP.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tbSearchProduct_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoadProducts();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void dataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            // The id is only needed for editing, so keep it hidden.
            if (dataGridView1.Columns.Contains("ProductId"))
            {
                dataGridView1.Columns["ProductId"].Visible = false;
            }

            foreach (string name in new[] { "UnitPrice", "Cost" })
            {
                if (dataGridView1.Columns.Contains(name))
                {
                    dataGridView1.Columns[name].DefaultCellStyle.Format = "N2";
                }
            }

            // Highlight products that need restocking.
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                ProductRow item = row.DataBoundItem as ProductRow;

                if (item == null || item.Status == "In stock")
                {
                    continue;
                }

                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 235);
                row.DefaultCellStyle.ForeColor = Color.FromArgb(150, 0, 0);
            }
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            using (var addProduct = new frmAddProduct())
            {
                addProduct.ShowDialog(this);
            }

            // Show any product that was just added.
            LoadProducts();
        }

        private void btnModifyCategory_Click(object sender, EventArgs e)
        {
            var modifyCategory = new frmCategory();
            modifyCategory.Show();
        }

        private void ApplyUiStyle()
        {
            bool isCashier = Session.CurrentUser != null &&
                             Session.CurrentUser.RoleName == "Cashier";

            var restricted = new Control[]
                {
                    btnSearchProduct, btnModifyCategory,
                    btnAddProduct, btnEditProduct, btnDeleteProduct
                }
                .Where(c => isCashier && panel5.Contains(c))
                .ToList();

            var toolbar = UiTheme.Row(
                UiTheme.Field("Search product", tbSearchProduct, 360),
                btnSearchProduct,
                btnModifyCategory);

            var actions = UiTheme.Row(
                FlowDirection.RightToLeft,
                btnDeleteProduct,
                btnEditProduct,
                btnAddProduct);

            UiTheme.BuildPage(this, "Product Inventory", new Control[] { toolbar }, dataGridView1, actions);

            restricted.ForEach(c => c.Visible = false);
        }
    }
}