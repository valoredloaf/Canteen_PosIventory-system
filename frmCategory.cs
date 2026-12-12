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
    public partial class frmCategory : Form
    {
        private readonly ProductManager _productManager;
        private List<ProductCategory> _categories;

        public frmCategory()
        {
            InitializeComponent();

            _productManager =
                new ProductManager(new ProductRepository());

            ApplyStyle();

            Load += frmCategory_Load;
            btnEditCategory.Click += btnEditCategory_Click;
            button2.Click += btnDeleteCategory_Click;
        }

        private void ApplyStyle()
        {
            Text = "Category Management";
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;

            panel1.BackColor = UiTheme.Maroon;
            label1.BackColor = UiTheme.Maroon;
            label1.ForeColor = Color.White;
            label1.Font = new Font(
                "Segoe UI",
                13F,
                FontStyle.Bold);

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            UiTheme.StyleCreateButton(btnAddCategory);
            UiTheme.StyleModifyButton(btnEditCategory);
            UiTheme.StyleDeleteButton(button2);
        }

        private void frmCategory_Load(
            object sender,
            EventArgs e)
        {
            LoadCategories();
        }

        private void LoadCategories()
        {
            try
            {
                _categories =
                    _productManager.GetCategories();

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = _categories;

                if (dataGridView1.Columns["CategoryId"] != null)
                {
                    dataGridView1.Columns["CategoryId"]
                        .HeaderText = "ID";
                }

                if (dataGridView1.Columns["CategoryName"] != null)
                {
                    dataGridView1.Columns["CategoryName"]
                        .HeaderText = "Category";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Category",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnAddCategory_Click(
            object sender,
            EventArgs e)
        {
            using (frmAddCategory form =
                new frmAddCategory())
            {
                if (form.ShowDialog(this) ==
                    DialogResult.OK)
                {
                    LoadCategories();
                }
            }
        }

        private void btnEditCategory_Click(
            object sender,
            EventArgs e)
        {
            ProductCategory category =
                GetSelectedCategory();

            if (category == null)
            {
                return;
            }

            using (frmAddCategory form =
                new frmAddCategory(category))
            {
                if (form.ShowDialog(this) ==
                    DialogResult.OK)
                {
                    LoadCategories();
                }
            }
        }

        private void btnDeleteCategory_Click(
            object sender,
            EventArgs e)
        {
            ProductCategory category =
                GetSelectedCategory();

            if (category == null ||
                Session.CurrentUser == null)
            {
                return;
            }

            DialogResult result = MessageBox.Show(
                "Delete category '" +
                category.CategoryName + "'?",
                "Delete Category",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _productManager.DeleteCategory(
                    category.CategoryId,
                    Session.CurrentUser);

                LoadCategories();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "The category may still be assigned " +
                    "to one or more products.\n\n" +
                    ex.Message,
                    "Category",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private ProductCategory GetSelectedCategory()
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show(
                    "Select a category first.",
                    "Category",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return null;
            }

            return dataGridView1.CurrentRow.DataBoundItem
                as ProductCategory;
        }
    }
}
