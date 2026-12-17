using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Canteen_PosIventory_system.Data;
using Canteen_PosIventory_system.Managers;
using Canteen_PosIventory_system.Models;
using Canteen_PosIventory_system.Security;
using Canteen_PosIventory_system.UI;

namespace Canteen_PosIventory_system
{
    public partial class frmAddProduct : Form
    {
        private readonly ProductManager _productManager;
        private readonly SupplierManager _supplierManager;
        private readonly Product _editingProduct;
        private readonly int _originalCategoryId;
        private Supplier _presetSupplier;
        private bool _loading;

        // Added in code (the designer has no supplier / barcode rows).
        private readonly ComboBox cbSupplier = new ComboBox();
        private readonly Label lblSupplier = new Label();
        private readonly TextBox tbBarcode = new TextBox();
        private readonly Label lblBarcode = new Label();

        public frmAddProduct()
            : this((Product)null)
        {
        }

        // Opened from the Suppliers page: the supplier (and its category, if it has one) is preset.
        public frmAddProduct(Supplier supplier)
            : this((Product)null)
        {
            _presetSupplier = supplier;
        }

        public frmAddProduct(Product product)
        {
            InitializeComponent();

            _productManager =
                new ProductManager(new ProductRepository());

            _supplierManager =
                new SupplierManager(new SupplierRepository());

            _editingProduct = product;
            _originalCategoryId = product == null ? 0 : product.CategoryId;

            ApplyStyle();

            lblSupplier.Text = "Supplier:";
            lblSupplier.AutoSize = true;
            lblBarcode.Text = "Barcode:";
            lblBarcode.AutoSize = true;
            tbBarcode.MaxLength = 50;
            tbBarcode.BorderStyle = BorderStyle.FixedSingle;
            cbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            cbSupplier.FlatStyle = FlatStyle.Flat;

            addP.Controls.Add(lblSupplier);
            addP.Controls.Add(cbSupplier);
            addP.Controls.Add(lblBarcode);
            addP.Controls.Add(tbBarcode);

            // The product ID is generated, never typed.
            label1.Text = "Product ID:";
            tbPCode.ReadOnly = true;
            tbPCode.BackColor = Color.FromArgb(240, 240, 240);

            Load += frmAddProduct_Load;
            Shown += frmAddProduct_Shown;
            btnSaveItem.Click += btnSaveItem_Click;
            cbCategory.SelectedIndexChanged += cbCategory_SelectedIndexChanged;
            cbSupplier.SelectedIndexChanged += cbSupplier_SelectedIndexChanged;
        }

        // Choosing a supplier that has a category fills in that category (you can still change it).
        private void cbSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loading) return;

            Supplier supplier = cbSupplier.SelectedItem as Supplier;
            if (supplier != null && supplier.CategoryId > 0)
            {
                cbCategory.SelectedValue = supplier.CategoryId;
            }
        }

        // Two extra rows (Supplier, Barcode) go right under Category; everything below moves down.
        private void frmAddProduct_Shown(object sender, EventArgs e)
        {
            int step = tbThreshold.Top - cbCategory.Top;

            foreach (Control c in new Control[]
                { label4, tbThreshold, label2, tbUPrice, label3, tbCPrice, btnSaveItem })
            {
                c.Top += step * 2;
            }

            lblSupplier.Font = lbl_lname.Font;
            lblSupplier.ForeColor = lbl_lname.ForeColor;
            lblBarcode.Font = lbl_lname.Font;
            lblBarcode.ForeColor = lbl_lname.ForeColor;
            cbSupplier.Font = cbCategory.Font;
            tbBarcode.Font = tbItemName.Font;

            lblSupplier.Location = new Point(lbl_lname.Left, cbCategory.Top + step + 3);
            cbSupplier.Location = new Point(cbCategory.Left, cbCategory.Top + step);
            cbSupplier.Size = cbCategory.Size;

            lblBarcode.Location = new Point(lbl_lname.Left, cbCategory.Top + step * 2 + 3);
            tbBarcode.Location = new Point(cbCategory.Left, cbCategory.Top + step * 2);
            tbBarcode.Size = tbItemName.Size;

            addP.Height += step * 2;
            ClientSize = new Size(ClientSize.Width, ClientSize.Height + step * 2);
            CenterToParent();
        }

        private void cbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            ProductCategory category = cbCategory.SelectedItem as ProductCategory;
            if (category == null) return;

            // Existing product in the same category keeps its ID.
            if (_editingProduct != null && category.CategoryId == _originalCategoryId)
            {
                tbPCode.Text = _editingProduct.ProductCode;
                return;
            }

            try
            {
                tbPCode.Text = _productManager.PreviewCode(category.CategoryId);
            }
            catch
            {
                tbPCode.Text = "(generated when saved)";
            }
        }

        private void ApplyStyle()
        {
            Text = _editingProduct == null
                ? "Add Product"
                : "Edit Product";

            StartPosition =
                FormStartPosition.CenterParent;
            BackColor = Color.White;

            addP.BackColor = Color.White;

            lbl_createaccount.Text =
                _editingProduct == null
                    ? "Add New Product"
                    : "Edit Product";

            lbl_createaccount.BackColor =
                UiTheme.Maroon;
            lbl_createaccount.ForeColor =
                Color.White;
            lbl_createaccount.Font = new Font(
                "Segoe UI",
                13F,
                FontStyle.Bold);

            tbPCode.BorderStyle =
                BorderStyle.FixedSingle;
            tbItemName.BorderStyle =
                BorderStyle.FixedSingle;
            tbCPrice.BorderStyle =
                BorderStyle.FixedSingle;
            tbUPrice.BorderStyle =
                BorderStyle.FixedSingle;
            tbThreshold.BorderStyle =
                BorderStyle.FixedSingle;

            cbCategory.DropDownStyle =
                ComboBoxStyle.DropDownList;
            cbCategory.FlatStyle =
                FlatStyle.Flat;

            UiTheme.StyleCreateButton(btnSaveItem);

            btnSaveItem.Text =
                _editingProduct == null
                    ? "Save"
                    : "Update";
        }

        private void frmAddProduct_Load(
            object sender,
            EventArgs e)
        {
            _loading = true;

            try
            {
                cbCategory.DataSource =
                    _productManager.GetCategories();

                cbCategory.DisplayMember =
                    "CategoryName";

                cbCategory.ValueMember =
                    "CategoryId";

                cbSupplier.DataSource =
                    _supplierManager.GetAllOtherLast();

                cbSupplier.DisplayMember =
                    "Name";

                cbSupplier.ValueMember =
                    "SupplierId";

                cbSupplier.SelectedIndex = -1;

                if (_editingProduct != null)
                {
                    tbPCode.Text =
                        _editingProduct.ProductCode;

                    tbItemName.Text =
                        _editingProduct.Name;

                    tbUPrice.Text =
                        _editingProduct.UnitPrice
                            .ToString("0.00");

                    tbCPrice.Text =
                        _editingProduct.CostPrice
                            .ToString("0.00");

                    tbThreshold.Text =
                        _editingProduct.CriticalLevel
                            .ToString();

                    cbCategory.SelectedValue =
                        _editingProduct.CategoryId;

                    tbBarcode.Text =
                        _editingProduct.Barcode;

                    if (_editingProduct.SupplierId > 0)
                    {
                        cbSupplier.SelectedValue =
                            _editingProduct.SupplierId;
                    }
                }
                else
                {
                    cbCategory.SelectedIndex = -1;
                    tbPCode.Text = "(choose a category)";

                    if (_presetSupplier != null)
                    {
                        _loading = false;

                        cbSupplier.SelectedValue = _presetSupplier.SupplierId;
                        cbSupplier.Enabled = false;

                        if (_presetSupplier.CategoryId > 0)
                        {
                            cbCategory.SelectedValue = _presetSupplier.CategoryId;
                            cbCategory.Enabled = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Categories could not be loaded.\n\n" +
                    ex.Message,
                    "Product",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _loading = false;
            }
        }

        private void btnSaveItem_Click(
            object sender,
            EventArgs e)
        {
            if (Session.CurrentUser == null)
            {
                MessageBox.Show(
                    "You must be logged in.",
                    "Product",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                if (cbCategory.SelectedItem == null)
                {
                    throw new ArgumentException(
                        "Select a category.");
                }

                Supplier supplier =
                    cbSupplier.SelectedItem as Supplier;

                if (supplier == null)
                {
                    throw new ArgumentException(
                        "Select a supplier. Choose \"Other\" if the product comes from an outside source.");
                }

                decimal unitPrice =
                    ParseDecimal(
                        tbUPrice.Text,
                        "Unit price");

                decimal costPrice =
                    ParseDecimal(
                        tbCPrice.Text,
                        "Cost price");

                int criticalLevel =
                    ParseInteger(
                        tbThreshold.Text,
                        "Low stock threshold");

                ProductCategory category =
                    (ProductCategory)
                    cbCategory.SelectedItem;

                Product product =
                    _editingProduct ?? new Product();

                // New product, or the category changed: leave the ID blank so it is generated
                // from the category (BEV-009). Otherwise keep the existing ID.
                bool keepCode =
                    _editingProduct != null &&
                    category.CategoryId == _originalCategoryId;

                product.ProductCode =
                    keepCode ? _editingProduct.ProductCode : string.Empty;

                product.Name =
                    tbItemName.Text.Trim();

                product.CategoryId =
                    category.CategoryId;

                product.CategoryName =
                    category.CategoryName;

                product.UnitPrice =
                    unitPrice;

                product.CostPrice =
                    costPrice;

                product.CriticalLevel =
                    criticalLevel;

                product.SupplierId =
                    supplier.SupplierId;

                product.SupplierName =
                    supplier.Name;

                product.Barcode =
                    tbBarcode.Text.Trim();

                _productManager.Save(
                    product,
                    Session.CurrentUser);

                MessageBox.Show(
                    (_editingProduct == null
                        ? "Product added successfully."
                        : "Product updated successfully.") +
                    "\nProduct ID: " + product.ProductCode,
                    "Product",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Product",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "The product could not be saved.\n\n" +
                    ex.Message,
                    "Database error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static decimal ParseDecimal(
            string value,
            string fieldName)
        {
            decimal result;

            if (!decimal.TryParse(
                value,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out result) ||
                result < 0)
            {
                throw new ArgumentException(
                    fieldName +
                    " must be a valid non-negative number.");
            }

            return result;
        }

        private static int ParseInteger(
            string value,
            string fieldName)
        {
            int result;

            if (!int.TryParse(value, out result) ||
                result < 0)
            {
                throw new ArgumentException(
                    fieldName +
                    " must be a valid whole number.");
            }

            return result;
        }

        private void lbl_createaccount_Click(
            object sender,
            EventArgs e)
        {
        }

        private void lbl_password_Click(
            object sender,
            EventArgs e)
        {
        }

        private void tbWarning_TextChanged(
            object sender,
            EventArgs e)
        {
        }

        private void grp_createaccount_Enter(
            object sender,
            EventArgs e)
        {
        }
    }
}