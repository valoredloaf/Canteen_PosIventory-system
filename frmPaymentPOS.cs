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
    public partial class frmPaymentPOS : Form
    {
        public frmPaymentPOS()
        {
            InitializeComponent();
        }

        private void frmPaymentPOS_Load(object sender, EventArgs e)
        {

        }

        private void btnProceed_Click(object sender, EventArgs e)
        {
            var receiptForm = new frmPOSSummary();
            receiptForm.Show();
            this.Close();
        }
    }
}
