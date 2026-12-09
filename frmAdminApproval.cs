using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Canteen_PosIventory_system
{
    public partial class frmAdminApproval : Form
    {
        public frmAdminApproval()
        {
            InitializeComponent();
        }

        private void btnProceed_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Admin approval granted. Proceeding with the action.", "Transaction Approved", MessageBoxButtons.OK);
            this.Close();
        }
    }
}
