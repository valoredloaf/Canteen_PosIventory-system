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
    /// <summary>
    /// Asks for an admin's username and password. On success, DialogResult is OK
    /// and Approver holds the admin who approved.
    /// </summary>
    public partial class frmAdminApproval : Form
    {
        private readonly UserManager _users = new UserManager(new UserRepository());

        public User Approver { get; private set; }

        public frmAdminApproval()
        {
            InitializeComponent();
            tbPassword.UseSystemPasswordChar = true;
            AcceptButton = btnProceed;
            UiTheme.ApplyToForm(this);
        }

        private void btnProceed_Click(object sender, EventArgs e)
        {
            string username = tbUname.Text.Trim();

            if (username.Length == 0 || tbPassword.Text.Length == 0)
            {
                MessageBox.Show("Enter the admin username and password.", "Admin Authorization",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                User user = _users.Login(username, tbPassword.Text);

                if (user == null || !user.CanApproveVoids)
                {
                    MessageBox.Show("Wrong credentials, or this account cannot approve voids/refunds.",
                        "Admin Authorization", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tbPassword.Clear();
                    return;
                }

                Approver = user;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not check the account. Make sure MySQL is running.\n\n" + ex.Message,
                    "Admin Authorization", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}