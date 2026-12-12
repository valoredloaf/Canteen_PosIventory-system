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
        private readonly Product _editingProduct;

        public frmAddProduct()
            : this(null)
        {
        }

        public frmAddProduct(Product product)
        {
            InitializeComponent();

            _productManager =
                new ProductManager(new ProductRepository());

            _editingProduct = product;

            ApplyStyle();

            Load += frmAddProduct_Load;
            btnSaveItem.Click += btnSaveItem_Click;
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
            try
            {
                cbCategory.DataSource =
                    _productManager.GetCategories();

                cbCategory.DisplayMember =
                    "CategoryName";

                cbCategory.ValueMember =
                    "CategoryId";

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
                }
                else
                {
                    cbCategory.SelectedIndex = -1;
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

                product.ProductCode =
                    tbPCode.Text.Trim();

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

                _productManager.Save(
                    product,
                    Session.CurrentUser);

                MessageBox.Show(
                    _editingProduct == null
                        ? "Product added successfully."
                        : "Product updated successfully.",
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
