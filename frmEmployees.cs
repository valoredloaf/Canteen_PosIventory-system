using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Canteen_PosIventory_system.Data;
using Canteen_PosIventory_system.Managers;
using Canteen_PosIventory_system.Models;
using Canteen_PosIventory_system.Security;
using Canteen_PosIventory_system.UI;

namespace Canteen_PosIventory_system
{
    public partial class frmEmployees : Form
    {
        private readonly UserManager _userManager;
        private List<User> _users;

        public frmEmployees()
        {
            InitializeComponent();

            _userManager =
                new UserManager(new UserRepository());

            _users = new List<User>();

            ApplyStyle();

            Load += frmEmployees_Load;
            btn_add.Click += btn_add_Click;
            btn_delete.Click += btn_delete_Click;
            dataGridView1.SelectionChanged +=
                dataGridView1_SelectionChanged;
            txt_search.TextChanged +=
                txt_search_TextChanged;
        }

        private void ApplyStyle()
        {
            Text = "Employee Management";
            StartPosition =
                FormStartPosition.CenterScreen;
            BackColor = Color.White;

            pnl_employees.Dock = DockStyle.Fill;
            pnl_employees.BackColor = Color.White;
            pnl_employees.Padding = new Padding(20);

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            UiTheme.StyleCreateButton(btn_add);
            UiTheme.StyleDeleteButton(btn_delete);

            UiTheme.StyleGrid(dataGridView1);

            grp_empdetails.BackColor = Color.White;
            grp_empdetails.ForeColor = UiTheme.Maroon;

            lbl_prompt.BackColor = UiTheme.Maroon;
            lbl_prompt.ForeColor = Color.White;
        }

        private void frmEmployees_Load(
            object sender,
            EventArgs e)
        {
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            try
            {
                _users = _userManager.GetAll();
                BindEmployees(_users);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Employees could not be loaded.\n\n" +
                    ex.Message,
                    "Employees",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BindEmployees(
            List<User> users)
        {
            DataTable table = new DataTable();

            table.Columns.Add("UserId");
            table.Columns.Add("Username");
            table.Columns.Add("FullName");
            table.Columns.Add("Role");
            table.Columns.Add("Status");

            foreach (User user in users)
            {
                table.Rows.Add(
                    user.UserId,
                    user.Username,
                    user.FullName,
                    user.RoleName,
                    user.IsActive
                        ? "Active"
                        : "Inactive");
            }

            dataGridView1.DataSource = table;
            lbl_totalEmployees.Text =
                "Total Employees: " + users.Count;
        }

        private User GetSelectedUser()
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show(
                    "Select an employee first.",
                    "Employees",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return null;
            }

            int userId = Convert.ToInt32(
                dataGridView1.CurrentRow
                    .Cells["UserId"]
                    .Value);

            return _users.Find(user =>
                user.UserId == userId);
        }

        private void dataGridView1_SelectionChanged(
            object sender,
            EventArgs e)
        {
            User user = GetSelectedUserForDisplay();

            if (user == null)
            {
                return;
            }

            lbl_empName.Text =
                "Name: " + user.FullName;

            lbl_empDept.Text =
                "Role: " + user.RoleName;

            lbl_empPosition.Text =
                "Username: " + user.Username;

            lbl_hireDate.Text =
                "User ID: " + user.UserId;

            lbl_empStatus.Text =
                "Status: " +
                (user.IsActive ? "Active" : "Inactive");

            lbl_prompt.Text =
                "SELECTED: " + user.FullName;
        }

        private User GetSelectedUserForDisplay()
        {
            if (dataGridView1.CurrentRow == null)
            {
                return null;
            }

            int userId = Convert.ToInt32(
                dataGridView1.CurrentRow
                    .Cells["UserId"]
                    .Value);

            return _users.Find(user =>
                user.UserId == userId);
        }

        private void btn_add_Click(
            object sender,
            EventArgs e)
        {
            using (FrmCreateAccount form =
                new FrmCreateAccount())
            {
                if (form.ShowDialog(this) ==
                    DialogResult.OK)
                {
                    LoadEmployees();
                }
            }
        }

        private void btn_delete_Click(
            object sender,
            EventArgs e)
        {
            User user = GetSelectedUser();

            if (user == null)
            {
                return;
            }

            if (user.UserId ==
                Session.CurrentUser.UserId)
            {
                MessageBox.Show(
                    "You cannot deactivate your own account.",
                    "Employees",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult result = MessageBox.Show(
                "Deactivate " + user.FullName + "?",
                "Deactivate Employee",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _userManager.Deactivate(
                    user.UserId,
                    Session.CurrentUser);

                LoadEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Employees",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void txt_search_TextChanged(
            object sender,
            EventArgs e)
        {
            string search =
                txt_search.Text.Trim();

            if (search.Length == 0)
            {
                BindEmployees(_users);
                return;
            }

            List<User> filtered = _users.FindAll(user =>
                user.Username.IndexOf(
                    search,
                    StringComparison.OrdinalIgnoreCase) >= 0 ||
                user.FullName.IndexOf(
                    search,
                    StringComparison.OrdinalIgnoreCase) >= 0 ||
                user.RoleName.IndexOf(
                    search,
                    StringComparison.OrdinalIgnoreCase) >= 0);

            BindEmployees(filtered);
        }

        private void grp_empdetails_Enter(
            object sender,
            EventArgs e)
        {
        }
    }
}