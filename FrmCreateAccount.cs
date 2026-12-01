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
        }
    }
}
