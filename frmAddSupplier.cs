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
    public partial class frmAddSupplier : Form
    {
        private readonly SupplierManager _suppliers = new SupplierManager(new SupplierRepository());

        private TextBox tbPhone;
        private Label lblPhone;
        private ComboBox cbCategory;
        private Label lblCategory;

        public frmAddSupplier()
        {
            InitializeComponent();

            // The designer was made for a person's name; a supplier has a company name + a contact.
            lbl_fname.Text = "Supplier Name";
            lbl_lname.Text = "Contact Person";

            // The designer has no phone box; we add one in code (positioned in Shown).
            tbPhone = new TextBox { Width = tbLname.Width };
            lblPhone = new Label { Text = "Phone", AutoSize = true };
            grp_createaccount.Controls.Add(lblPhone);
            grp_createaccount.Controls.Add(tbPhone);

            // Category this supplier provides (products added for it go in this category).
            cbCategory = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = tbLname.Width };
            lblCategory = new Label { Text = "Category", AutoSize = true };
            grp_createaccount.Controls.Add(lblCategory);
            grp_createaccount.Controls.Add(cbCategory);

            UiTheme.ApplyToForm(this);
            lbl_createaccount.BackColor = UiTheme.Maroon;
            lbl_createaccount.ForeColor = Color.White;

            btnSave.Click += btnSave_Click;
            Load += frmAddSupplier_Load;
            Shown += frmAddSupplier_Shown;
        }

        private void frmAddSupplier_Load(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode ==
                System.ComponentModel.LicenseUsageMode.Designtime) return;

            try
            {
                List<ProductCategory> categories = new ProductManager(new ProductRepository()).GetCategories();
                categories.Insert(0, new ProductCategory { CategoryId = 0, CategoryName = "(Any category)" });

                cbCategory.DisplayMember = "CategoryName";
                cbCategory.ValueMember = "CategoryId";
                cbCategory.DataSource = categories;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Categories could not be loaded.\n\n" + ex.Message, "Add Supplier",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmAddSupplier_Shown(object sender, EventArgs e)
        {
            // Slot "Phone" and "Category" in under Contact Person; push Email, Address and Save down two rows.
            int step = tbEmail.Top - tbLname.Top;

            lblPhone.Font = lbl_lname.Font;
            lblPhone.ForeColor = lbl_lname.ForeColor;
            tbPhone.Font = tbLname.Font;
            tbPhone.Size = tbLname.Size;
            tbPhone.Location = new Point(tbLname.Left, tbEmail.Top);
            lblPhone.Location = new Point(lbl_lname.Left, lbl_password.Top);

            lblCategory.Font = lbl_lname.Font;
            lblCategory.ForeColor = lbl_lname.ForeColor;
            cbCategory.Font = tbLname.Font;
            cbCategory.Size = tbLname.Size;
            cbCategory.Location = new Point(tbLname.Left, tbEmail.Top + step);
            lblCategory.Location = new Point(lbl_lname.Left, lbl_password.Top + step);

            foreach (Control c in new Control[] { tbEmail, lbl_password, tbAddress, lbl_confirmpass, btnSave })
            {
                c.Top += step * 2;
            }

            grp_createaccount.Height += step * 2;
            ClientSize = new Size(ClientSize.Width, ClientSize.Height + step * 2);
            CenterToParent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Supplier supplier = new Supplier
            {
                Name = tbFname.Text.Trim(),
                ContactPerson = tbLname.Text.Trim(),
                Phone = tbPhone.Text.Trim(),
                CategoryId = cbCategory.SelectedValue is int ? (int)cbCategory.SelectedValue : 0,
                Email = tbEmail.Text.Trim(),
                Address = tbAddress.Text.Trim()
            };

            try
            {
                _suppliers.Save(supplier, Session.CurrentUser);

                MessageBox.Show("Supplier saved.", "Add Supplier",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Add Supplier", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save. Make sure MySQL is running.\n\n" + ex.Message,
                    "Add Supplier", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}