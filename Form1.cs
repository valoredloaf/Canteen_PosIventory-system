using System;
using System.Windows.Forms;
using Canteen_PosIventory_system.Data;
using Canteen_PosIventory_system.Managers;
using Canteen_PosIventory_system.Models;
using Canteen_PosIventory_system.Security;
using Canteen_PosIventory_system.UI;

namespace Canteen_PosIventory_system
{
    public partial class Login : Form
    {
        private readonly UserManager _userManager;

        public Login()
        {
            InitializeComponent();
            UiTheme.Apply(this);

            _userManager = new UserManager(new UserRepository());

            // Hide the password while typing, and let Enter trigger the login button.
            tbPassword.UseSystemPasswordChar = true;
            AcceptButton = btnLogin;
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void btn_createaccount_Click(object sender, EventArgs e)
        {
            using (FrmCreateAccount createAccount = new FrmCreateAccount())
            {
                if (createAccount.ShowDialog(this) == DialogResult.OK)
                {
                    // Pre-fill the new username so they only have to type the password.
                    tbUname.Text = createAccount.CreatedUsername;
                    tbPassword.Clear();
                    tbPassword.Focus();
                }
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = tbUname.Text.Trim();
            string password = tbPassword.Text;

            if (username.Length == 0 || password.Length == 0)
            {
                MessageBox.Show("Please enter your username and password.",
                    "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            User user;

            try
            {
                user = _userManager.Login(username, password);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not reach the database. Make sure MySQL is running in XAMPP.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (user == null)
            {
                MessageBox.Show("Invalid username or password.",
                    "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbPassword.Clear();
                tbPassword.Focus();
                return;
            }

            Session.Start(user);

            var dashboard = new frmPOSDashboard();
            dashboard.FormClosed += delegate { Application.Exit(); };
            dashboard.Show();

            tbPassword.Clear();
            Hide();
        }
    }
}
