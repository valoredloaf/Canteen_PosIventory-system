using System.Drawing;
using System.Windows.Forms;

namespace Canteen_PosIventory_system
{
    public partial class frmPOS : Form
    {
        public frmPOS()
        {
            InitializeComponent();
        }

        private void btnCheckout_Click(object sender, System.EventArgs e)
        {
            var paymentForm = new frmPaymentPOS();
            paymentForm.Show();
        }

        private void btnVoidRefund_Click(object sender, System.EventArgs e)
        {
            var refundvoid  = new frmRefundVoidTransaction();
            refundvoid.Show();
        }
    }
}