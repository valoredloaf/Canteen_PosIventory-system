using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Canteen_PosIventory_system.Data;
using Canteen_PosIventory_system.Managers;
using Canteen_PosIventory_system.Models;
using Canteen_PosIventory_system.Security;
using Canteen_PosIventory_system.UI;

namespace Canteen_PosIventory_system
{
    public partial class UCProduct : UserControl
    {
        private readonly ProductManager _productManager;
        private List<Product> _products;

        public UCProduct()
        {
            InitializeComponent();

            _productManager =
                new ProductManager(new ProductRepository());

            _products = new List<Product>();

            ApplyUiStyle();

            Load += UCProduct_Load;
            btnEditProduct.Click += btnEditProduct_Click;
            btnSearchProduct.Click += btnSearchProduct_Click;
            tbSearchProduct.TextChanged +=
                tbSearchProduct_TextChanged;

            if (Session.CurrentUser != null &&
                Session.CurrentUser.RoleName == "Cashier")
            {
                panel5.Visible = false;

                btnModifyCategory.Enabled = false;
                btnModifyCategory.Visible = false;
            }
        }

        private void UCProduct_Load(
            object sender,
            EventArgs e)
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                string search =
                    tbSearchProduct.Text.Trim();

                _products = string.IsNullOrWhiteSpace(search)
                    ? _productManager.GetAll()
                    : _productManager.Search(search);

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = _products;

                HideUnnecessaryColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Products could not be loaded.\n\n" +
                    ex.Message,
                    "Products",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void HideUnnecessaryColumns()
        {
            HideColumn("ProductId");
            HideColumn("Description");
            HideColumn("CategoryId");
            HideColumn("CostPrice");
            HideColumn("ImagePath");
            HideColumn("IsLowStock");
            HideColumn("SupplierId");

            SetHeader("ProductCode", "Product ID");
            SetHeader("SupplierName", "Supplier");
            SetHeader("CategoryName", "Category");
            SetHeader("UnitPrice", "Price");
            SetHeader("StockQuantity", "Stock");
            SetHeader("CriticalLevel", "Critical Level");

            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void HideColumn(string name)
        {
            if (dataGridView1.Columns[name] != null)
            {
                dataGridView1.Columns[name].Visible = false;
            }
        }

        private void SetHeader(
            string name,
            string header)
        {
            if (dataGridView1.Columns[name] != null)
            {
                dataGridView1.Columns[name].HeaderText =
                    header;
            }
        }

        private Product GetSelectedProduct()
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show(
                    "Select a product first.",
                    "Products",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return null;
            }

            return dataGridView1.CurrentRow.DataBoundItem as Product;
        }

        private void btnEditProduct_Click(
            object sender,
            EventArgs e)
        {
            if (Session.CurrentUser == null ||
                !Session.CurrentUser.CanManageInventory)
            {
                MessageBox.Show(
                    "Only administrators can edit products.",
                    "Access denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            Product product =
                GetSelectedProduct();

            if (product == null)
            {
                return;
            }

            using (frmAddProduct form =
                new frmAddProduct(product))
            {
                if (form.ShowDialog(this) ==
                    DialogResult.OK)
                {
                    LoadProducts();
                }
            }
        }

        private void btnAddProduct_Click(
            object sender,
            EventArgs e)
        {
            using (frmAddProduct form =
                new frmAddProduct())
            {
                if (form.ShowDialog(this) ==
                    DialogResult.OK)
                {
                    LoadProducts();
                }
            }
        }

        private void btnSearchProduct_Click(
            object sender,
            EventArgs e)
        {
            LoadProducts();
        }

        private void tbSearchProduct_TextChanged(
            object sender,
            EventArgs e)
        {
            LoadProducts();
        }

        private void btnModifyCategory_Click(
            object sender,
            EventArgs e)
        {
            if (Session.CurrentUser == null ||
                !Session.CurrentUser.CanManageInventory)
            {
                MessageBox.Show(
                    "Only administrators can modify categories.",
                    "Access denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using (frmCategory form = new frmCategory())
            {
                form.ShowDialog(this);
            }
        }

        private void ApplyUiStyle()
        {
            BackColor = Color.White;

            panel1.BackColor = UiTheme.Maroon;
            label1.BackColor = UiTheme.Maroon;
            label1.ForeColor = Color.White;
            label1.Font = new Font(
                "Segoe UI",
                14F,
                FontStyle.Bold);
            label1.Text = "Product Inventory";
            label1.TextAlign =
                ContentAlignment.MiddleLeft;
            label1.Padding = new Padding(16, 0, 0, 0);

            panel2.BackColor = Color.WhiteSmoke;

            btnSearchProduct.Text = "Search";
            UiTheme.StyleProceedButton(
                btnSearchProduct);

            UiTheme.StyleModifyButton(
                btnModifyCategory);

            UiTheme.StyleCreateButton(
                btnAddProduct);

            UiTheme.StyleModifyButton(
                btnEditProduct);

            UiTheme.StyleDeleteButton(
                btnDeleteProduct);

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.RowHeadersVisible = false;

            UiTheme.StyleGrid(dataGridView1);
        }

        private void btnDeleteProduct_Click(
            object sender,
            EventArgs e)
        {
            if (Session.CurrentUser == null ||
                !Session.CurrentUser.CanManageInventory)
            {
                MessageBox.Show(
                    "Only administrators can delete products.",
                    "Access denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            Product product = GetSelectedProduct();

            if (product == null)
            {
                return;
            }

            DialogResult result = MessageBox.Show(
                "Delete '" + product.Name + "'?",
                "Delete Product",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _productManager.Delete(
                    product.ProductId,
                    Session.CurrentUser);

                MessageBox.Show(
                    "Product deleted successfully.",
                    "Product",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "The product could not be deleted.\n\n" +
                    ex.Message,
                    "Product",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}