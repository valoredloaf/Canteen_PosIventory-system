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
    public partial class frmAddCategory : Form
    {
        private readonly ProductManager _productManager;
        private readonly ProductCategory _category;

        public frmAddCategory()
            : this(null)
        {
        }

        public frmAddCategory(ProductCategory category)
        {
            InitializeComponent();

            _productManager =
                new ProductManager(new ProductRepository());

            _category = category;

            ApplyStyle();

            btnCancel.Click += btnCancel_Click;

            if (_category != null)
            {
                Text = "Edit Category";
                label1.Text = "Category Name:";
                tbCategory.Text = _category.CategoryName;
                btnSave.Text = "Update";
            }
        }

        private void ApplyStyle()
        {
            BackColor = Color.White;
            StartPosition = FormStartPosition.CenterParent;
            Text = _category == null
                ? "Add Category"
                : "Edit Category";

            label1.ForeColor = UiTheme.Black;
            tbCategory.BorderStyle = BorderStyle.FixedSingle;

            UiTheme.StyleCreateButton(btnSave);
            UiTheme.StyleOutlineButton(btnCancel);
        }

        private void btnSave_Click(
            object sender,
            EventArgs e)
        {
            if (Session.CurrentUser == null)
            {
                MessageBox.Show(
                    "You must be logged in.",
                    "Category",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                if (_category == null)
                {
                    _productManager.AddCategory(
                        new ProductCategory
                        {
                            CategoryName =
                                tbCategory.Text.Trim()
                        },
                        Session.CurrentUser);
                }
                else
                {
                    _category.CategoryName =
                        tbCategory.Text.Trim();

                    _productManager.UpdateCategory(
                        _category,
                        Session.CurrentUser);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Category",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnCancel_Click(
            object sender,
            EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
