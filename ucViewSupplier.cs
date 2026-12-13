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
        }

        private readonly SupplierManager _suppliers = new SupplierManager(new SupplierRepository());
        private List<Supplier> _all = new List<Supplier>();
        private readonly TextBox txtPhone = new TextBox();

        public ucViewSupplier()
        {
            InitializeComponent();

            // The designer made these read-only; editing needs them writable.
            txtName.ReadOnly = false;
            txtContact.ReadOnly = false;
            txtEmail.ReadOnly = false;
            txtAddress.ReadOnly = false;
            txtPhone.ReadOnly = false;

            ApplyUiStyle();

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
            btnAddSupplier.Visible = isAdmin;
            btnEditSupplier.Visible = isAdmin;
            btnDeleteSupplier.Visible = isAdmin;

            Load += ucViewSupplier_Load;
        }

        private void ucViewSupplier_Load(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode ==
                System.ComponentModel.LicenseUsageMode.Designtime) return;
            LoadSuppliers();
        }

        private void LoadSuppliers()
        {
            try
            {
                string text = textBox1.Text.Trim();
                _all = _suppliers.GetAll();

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
                        Address = s.Address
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
                Address = txtAddress.Text.Trim()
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
                UiTheme.Field("Phone", txtPhone, 140),
                UiTheme.Field("Email", UiTheme.FindInput(this, "Email"), 200),
                UiTheme.Field("Address", address, 280),
                UiTheme.FindButton(this, "Clear"));

            var actions = UiTheme.Row(
                UiTheme.FindButton(this, "Add"),
                UiTheme.FindButton(this, "Edit"),
                UiTheme.FindButton(this, "Delete"));

            UiTheme.BuildPage(this, "Suppliers", new Control[] { search, details, actions }, grid);
        }

        private void label6_Click(object sender, EventArgs e)
        {
        }
    }
}