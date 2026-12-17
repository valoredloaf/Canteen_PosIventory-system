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
    public partial class ucViewSupplier : UserControl
    {
        private class SupplierRow
        {
            public int SupplierId { get; set; }
            public string Name { get; set; }
            [System.ComponentModel.DisplayName("Contact Person")]
            public string ContactPerson { get; set; }
            public string Phone { get; set; }
            public string Email { get; set; }
            public string Address { get; set; }
            public int CategoryId { get; set; }
            public string Category { get; set; }
        }

        private class ProductListRow
        {
            public int ProductId { get; set; }
            [System.ComponentModel.DisplayName("Product ID")]
            public string ProductCode { get; set; }
            public string Name { get; set; }
            public string Category { get; set; }
            public string Price { get; set; }
            public string Cost { get; set; }
            public int Stock { get; set; }
        }

        private readonly SupplierManager _suppliers = new SupplierManager(new SupplierRepository());
        private List<Supplier> _all = new List<Supplier>();
        private readonly TextBox txtPhone = new TextBox();

        // Category the supplier provides, and the "products supplied" list (built in code).
        private readonly ComboBox cbSupplierCategory = new ComboBox();
        private readonly ProductManager _productManager = new ProductManager(new ProductRepository());
        private readonly DataGridView gridProducts = new DataGridView();
        private readonly Label lblProducts = new Label();
        private readonly Button btnAddSupplierProduct = new Button();
        private List<Product> _allProducts = new List<Product>();

        public ucViewSupplier()
        {
            InitializeComponent();

            // The designer made these read-only; editing needs them writable.
            txtName.ReadOnly = false;
            txtContact.ReadOnly = false;
            txtEmail.ReadOnly = false;
            txtAddress.ReadOnly = false;
            txtPhone.ReadOnly = false;

            cbSupplierCategory.DropDownStyle = ComboBoxStyle.DropDownList;

            ApplyUiStyle();

            gridProducts.ReadOnly = true;
            gridProducts.AllowUserToAddRows = false;
            gridProducts.MultiSelect = false;
            gridProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridProducts.DataBindingComplete += gridProducts_DataBindingComplete;
            gridProducts.CellDoubleClick += gridProducts_CellDoubleClick;
            btnAddSupplierProduct.Click += btnAddSupplierProduct_Click;

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.DataBindingComplete += dataGridView1_DataBindingComplete;
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;

            btnSearchSupplier.Click += delegate { LoadSuppliers(); };
            textBox1.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { LoadSuppliers(); e.SuppressKeyPress = true; }
            };
            btnEditSupplier.Click += btnEditSupplier_Click;
            btnDeleteSupplier.Click += btnDeleteSupplier_Click;
            btnClearSupplier.Click += btnClearSupplier_Click;

            bool isAdmin = Session.CurrentUser != null && Session.CurrentUser.CanManageInventory;
            btnAddSupplierProduct.Visible = isAdmin;
            btnAddSupplier.Visible = isAdmin;
            btnEditSupplier.Visible = isAdmin;
            btnDeleteSupplier.Visible = isAdmin;

            Load += ucViewSupplier_Load;
        }

        private void ucViewSupplier_Load(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode ==
                System.ComponentModel.LicenseUsageMode.Designtime) return;
            LoadCategories();
            LoadSuppliers();
        }

        private void LoadCategories()
        {
            try
            {
                List<ProductCategory> categories = _productManager.GetCategories();
                categories.Insert(0, new ProductCategory { CategoryId = 0, CategoryName = "(Any category)" });

                cbSupplierCategory.DisplayMember = "CategoryName";
                cbSupplierCategory.ValueMember = "CategoryId";
                cbSupplierCategory.DataSource = categories;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load categories.\n\n" + ex.Message, "Suppliers",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSuppliers()
        {
            try
            {
                string text = textBox1.Text.Trim();
                _all = _suppliers.GetAll();
                _allProducts = _productManager.GetAll();

                dataGridView1.DataSource = _all
                    .Where(s => text.Length == 0 ||
                        Contains(s.Name, text) || Contains(s.ContactPerson, text) || Contains(s.Phone, text) ||
                        Contains(s.Email, text) || Contains(s.Address, text))
                    .Select(s => new SupplierRow
                    {
                        SupplierId = s.SupplierId,
                        Name = s.Name,
                        ContactPerson = s.ContactPerson,
                        Phone = s.Phone,
                        Email = s.Email,
                        Address = s.Address,
                        CategoryId = s.CategoryId,
                        Category = string.IsNullOrEmpty(s.CategoryName) ? "(Any)" : s.CategoryName
                    }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load suppliers. Make sure MySQL is running.\n\n" + ex.Message,
                    "Suppliers", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static bool Contains(string value, string text)
        {
            return value != null && value.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void dataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dataGridView1.Columns.Contains("SupplierId"))
            {
                dataGridView1.Columns["SupplierId"].Visible = false;
            }
        }

        private SupplierRow SelectedRow()
        {
            return dataGridView1.CurrentRow == null
                ? null
                : dataGridView1.CurrentRow.DataBoundItem as SupplierRow;
        }

        // Clicking a row copies it into the Name / Contact / Email / Address boxes.
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            SupplierRow row = SelectedRow();
            if (row == null) return;

            txtName.Text = row.Name;
            txtContact.Text = row.ContactPerson;
            txtPhone.Text = row.Phone;
            txtEmail.Text = row.Email;
            txtAddress.Text = row.Address;
            cbSupplierCategory.SelectedValue = row.CategoryId;

            ShowSupplierProducts(row);
        }

        // ---------- products supplied by the selected supplier ----------
        private void ShowSupplierProducts(SupplierRow row)
        {
            Supplier supplier = _all.FirstOrDefault(s => s.SupplierId == row.SupplierId);
            bool isOther = SupplierManager.IsOther(supplier);

            List<ProductListRow> rows = _allProducts
                .Where(p => p.SupplierId == row.SupplierId || (p.SupplierId == 0 && isOther))
                .OrderBy(p => p.Name)
                .Select(p => new ProductListRow
                {
                    ProductId = p.ProductId,
                    ProductCode = p.ProductCode,
                    Name = p.Name,
                    Category = p.CategoryName,
                    Price = "\u20B1" + p.UnitPrice.ToString("N2"),
                    Cost = "\u20B1" + p.CostPrice.ToString("N2"),
                    Stock = p.StockQuantity
                }).ToList();

            lblProducts.Text = "Products supplied by " + row.Name + " (" + rows.Count + ")" +
                (row.CategoryId > 0 ? "   |   Category: " + row.Category : "");
            gridProducts.DataSource = rows;
        }

        private void gridProducts_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (gridProducts.Columns.Contains("ProductId"))
            {
                gridProducts.Columns["ProductId"].Visible = false;
            }
        }

        // Double-click a product to edit it (change its supplier, price, ...).
        private void gridProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || Session.CurrentUser == null || !Session.CurrentUser.CanManageInventory) return;

            ProductListRow row = gridProducts.Rows[e.RowIndex].DataBoundItem as ProductListRow;
            Product product = row == null ? null : _allProducts.FirstOrDefault(p => p.ProductId == row.ProductId);
            if (product == null) return;

            using (frmAddProduct form = new frmAddProduct(product))
            {
                form.ShowDialog(this);
            }

            LoadSuppliers();
        }

        // New product for the selected supplier: supplier and its category are already filled in.
        private void btnAddSupplierProduct_Click(object sender, EventArgs e)
        {
            SupplierRow row = SelectedRow();
            Supplier supplier = row == null ? null : _all.FirstOrDefault(s => s.SupplierId == row.SupplierId);

            if (supplier == null)
            {
                MessageBox.Show("Select a supplier in the list first.", "Suppliers",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (frmAddProduct form = new frmAddProduct(supplier))
            {
                form.ShowDialog(this);
            }

            LoadSuppliers();
        }

        private void btnAddSupplier_Click(object sender, EventArgs e)
        {
            using (frmAddSupplier form = new frmAddSupplier())
            {
                form.ShowDialog(this);
            }

            LoadSuppliers();
        }

        private void btnEditSupplier_Click(object sender, EventArgs e)
        {
            SupplierRow row = SelectedRow();
            if (row == null)
            {
                MessageBox.Show("Select a supplier in the list first.", "Suppliers",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Supplier supplier = new Supplier
            {
                SupplierId = row.SupplierId,
                Name = txtName.Text.Trim(),
                ContactPerson = txtContact.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                CategoryId = cbSupplierCategory.SelectedValue is int ? (int)cbSupplierCategory.SelectedValue : 0
            };

            try
            {
                _suppliers.Save(supplier, Session.CurrentUser);
                LoadSuppliers();
                MessageBox.Show("Supplier updated.", "Suppliers",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Suppliers", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save. Make sure MySQL is running.\n\n" + ex.Message,
                    "Suppliers", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteSupplier_Click(object sender, EventArgs e)
        {
            SupplierRow row = SelectedRow();
            if (row == null)
            {
                MessageBox.Show("Select a supplier in the list first.", "Suppliers",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Delete supplier \"" + row.Name + "\"?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _suppliers.Delete(row.SupplierId, Session.CurrentUser);
                LoadSuppliers();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Suppliers", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete. Make sure MySQL is running.\n\n" + ex.Message,
                    "Suppliers", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearSupplier_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtContact.Clear();
            txtPhone.Clear();
            cbSupplierCategory.SelectedIndex = 0;
            txtEmail.Clear();
            txtAddress.Clear();
            textBox1.Clear();
            LoadSuppliers();
        }

        private void ApplyUiStyle()
        {
            var grid = UiTheme.All(this).OfType<DataGridView>().First();
            var address = UiTheme.FindInput(this, "Address");

            var search = UiTheme.Row(
                UiTheme.Field("Search", UiTheme.FindInput(this, "Search"), 360),
                UiTheme.FindButton(this, "Search"));

            var details = UiTheme.Row(
                UiTheme.Field("Name", UiTheme.FindInput(this, "Name"), 200),
                UiTheme.Field("Contact", UiTheme.FindInput(this, "Contact"), 160),
                UiTheme.Field("Phone", txtPhone, 130),
                UiTheme.Field("Category", cbSupplierCategory, 150),
                UiTheme.Field("Email", UiTheme.FindInput(this, "Email"), 180),
                UiTheme.Field("Address", address, 240),
                UiTheme.FindButton(this, "Clear"));

            var actions = UiTheme.Row(
                UiTheme.FindButton(this, "Add"),
                UiTheme.FindButton(this, "Edit"),
                UiTheme.FindButton(this, "Delete"));

            UiTheme.BuildPage(this, "Suppliers", new Control[] { search, details, actions }, grid,
                BuildProductsPanel());
        }

        // Bottom panel: the products the selected supplier provides.
        private Control BuildProductsPanel()
        {
            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                Height = 260,
                Margin = new Padding(16, 0, 16, 16),
                BackColor = Color.White
            };

            Panel bar = new Panel { Dock = DockStyle.Top, Height = 42 };

            lblProducts.Text = "Products supplied (select a supplier)";
            lblProducts.AutoSize = false;
            lblProducts.Dock = DockStyle.Fill;
            lblProducts.TextAlign = ContentAlignment.MiddleLeft;
            lblProducts.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblProducts.ForeColor = UiTheme.Maroon;

            btnAddSupplierProduct.Text = "Add Product";
            btnAddSupplierProduct.Dock = DockStyle.Right;
            btnAddSupplierProduct.Width = 150;
            UiTheme.StyleCreateButton(btnAddSupplierProduct);

            bar.Controls.Add(lblProducts);
            bar.Controls.Add(btnAddSupplierProduct);

            UiTheme.StyleGrid(gridProducts);
            gridProducts.Dock = DockStyle.Fill;

            // Fill control first, then the top bar, so the grid takes the remaining space.
            panel.Controls.Add(gridProducts);
            panel.Controls.Add(bar);

            return panel;
        }

        private void label6_Click(object sender, EventArgs e)
        {
        }
    }
}