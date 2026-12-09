using System;
using System.Windows.Forms;
using Canteen_PosIventory_system.Data;
using Canteen_PosIventory_system.Managers;

namespace Canteen_PosIventory_system
{
    public partial class FrmCreateAccount : Form
    {
        private readonly UserManager _userManager;

        /// <summary>The username that was just created (used to pre-fill the login form).</summary>
        public string CreatedUsername { get; private set; }

        public FrmCreateAccount()
        {
            InitializeComponent();

            _userManager = new UserManager(new UserRepository());

            // Hide the passwords while typing, and let Enter press the button.
            txt_password.UseSystemPasswordChar = true;
            txt_confirmpass.UseSystemPasswordChar = true;
            AcceptButton = btn_signin;
        }

        private void btn_signin_Click(object sender, EventArgs e)
        {
            try
            {
                _userManager.Register(
                    txt_fname.Text,
                    txt_mname.Text,
                    txt_lname.Text,
                    txt_username.Text,
                    txt_password.Text,
                    txt_confirmpass.Text);
            }
            catch (ArgumentException ex)
            {
                // Validation problem (missing field, short password, mismatch...).
                MessageBox.Show(ex.Message, "Create account",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (InvalidOperationException ex)
            {
                // Username already taken.
                MessageBox.Show(ex.Message, "Create account",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_username.Focus();
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the account. Make sure MySQL is running in XAMPP.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            CreatedUsername = txt_username.Text.Trim();

            MessageBox.Show("Account created! You can now log in.", "Create account",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            txt_fname.Clear();
            txt_mname.Clear();
            txt_lname.Clear();
            txt_username.Clear();
            txt_password.Clear();
            txt_confirmpass.Clear();
        }

        private void txt_lname_TextChanged(object sender, EventArgs e)
        {

        }

        private void grp_createaccount_Enter(object sender, EventArgs e)
        {

        }

        private void lbl_lname_Click(object sender, EventArgs e)
        {

        }

        private void txt_mname_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbl_fname_Click(object sender, EventArgs e)
        {

        }

        private void lbl_mname_Click(object sender, EventArgs e)
        {

        }

        private void lbl_username_Click(object sender, EventArgs e)
        {

        }

        private void lbl_password_Click(object sender, EventArgs e)
        {

        }

        private void lbl_confirmpass_Click(object sender, EventArgs e)
        {

        }

        private void txt_confirmpass_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_password_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_username_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_fname_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
