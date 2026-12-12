using System;
using System.Text;
using System.Windows.Forms;
using Canteen_PosIventory_system.Models;
using Canteen_PosIventory_system.Security;

namespace Canteen_PosIventory_system
{
    public partial class frmPOSSummary : Form
    {
        public frmPOSSummary()
        {
            InitializeComponent();
        }

        public frmPOSSummary(Transaction transaction)
            : this()
        {
            txtDateSummary.Text =
                transaction.TransactionDate.ToString(
                    "MM/dd/yyyy hh:mm tt");

            txtReceiptNo.Text = transaction.ReceiptNo;

            txtCashier.Text =
                Session.CurrentUser == null
                    ? "Unknown"
                    : Session.CurrentUser.FullName;

            StringBuilder items = new StringBuilder();

            foreach (TransactionItem item in transaction.Items)
            {
                items.AppendLine(
                    item.ProductName +
                    " x" +
                    item.Quantity +
                    "  ₱" +
                    item.LineTotal.ToString("N2"));
            }

            txtItem.Text = items.ToString();
            txtTotal.Text =
                "₱" + transaction.TotalAmount.ToString("N2");
            txtPaid.Text =
                "₱" + transaction.AmountPaid.ToString("N2");
            txtChange.Text =
                "₱" + transaction.ChangeAmount.ToString("N2");
        }

        private void btnClose_Click(
            object sender,
            EventArgs e)
        {
            Close();
        }
    }
}
