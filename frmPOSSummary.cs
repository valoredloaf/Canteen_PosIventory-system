using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using System.Windows.Forms;
using Canteen_PosIventory_system.Models;
using Canteen_PosIventory_system.Security;
using Canteen_PosIventory_system.UI;

namespace Canteen_PosIventory_system
{
    public partial class frmPOSSummary : Form
    {
        private readonly Transaction _transaction;
        private readonly PrintDocument _printDocument =
            new PrintDocument();

        private Button _btnPrint;

        public frmPOSSummary()
        {
            InitializeComponent();

            ConfigureReceiptUi();

            _printDocument.PrintPage += printDocument_PrintPage;
        }

        public frmPOSSummary(Transaction transaction)
            : this()
        {
            _transaction = transaction;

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
                    item.ProductName.PadRight(20) +
                    " x" +
                    item.Quantity.ToString().PadLeft(3) +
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

        private void ConfigureReceiptUi()
        {
            Text = "Receipt";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(400, 610);
            BackColor = Color.White;

            UiTheme.ApplyToForm(this);

            label1.AutoSize = false;
            label1.Location = new Point(24, 18);
            label1.Size = new Size(352, 36);
            label1.Text = "UMVC CANTEEN";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Font = new Font(
                "Segoe UI",
                17F,
                FontStyle.Bold);
            label1.ForeColor = UiTheme.Maroon;

            label2.AutoSize = false;
            label2.Location = new Point(24, 55);
            label2.Size = new Size(352, 26);
            label2.Text = "ORDER SUMMARY";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            label2.Font = new Font(
                "Segoe UI",
                10F,
                FontStyle.Bold);
            label2.ForeColor = UiTheme.Black;

            txtDateSummary.AutoSize = false;
            txtDateSummary.Location = new Point(24, 82);
            txtDateSummary.Size = new Size(352, 24);
            txtDateSummary.TextAlign = ContentAlignment.MiddleCenter;
            txtDateSummary.ForeColor = Color.FromArgb(80, 80, 80);

            label3.Location = new Point(28, 122);
            label4.Location = new Point(28, 158);
            label3.Font = new Font(
                "Segoe UI",
                9.5F,
                FontStyle.Bold);
            label4.Font = new Font(
                "Segoe UI",
                9.5F,
                FontStyle.Bold);

            txtReceiptNo.Location = new Point(130, 118);
            txtCashier.Location = new Point(130, 154);
            txtReceiptNo.Size = new Size(235, 27);
            txtCashier.Size = new Size(235, 27);

            txtReceiptNo.BackColor = UiTheme.LightMaroon;
            txtCashier.BackColor = UiTheme.LightMaroon;
            txtReceiptNo.ForeColor = UiTheme.Black;
            txtCashier.ForeColor = UiTheme.Black;

            label5.AutoSize = false;
            label5.Location = new Point(28, 193);
            label5.Size = new Size(337, 2);
            label5.Text = string.Empty;
            label5.BackColor = UiTheme.Maroon;

            label6.Location = new Point(28, 215);
            label6.Font = new Font(
                "Segoe UI",
                9.5F,
                FontStyle.Bold);
            label6.Text = "ITEMS";

            txtItem.Location = new Point(28, 242);
            txtItem.Size = new Size(337, 125);
            txtItem.ReadOnly = true;
            txtItem.Multiline = true;
            txtItem.ScrollBars = RichTextBoxScrollBars.Vertical;
            txtItem.BorderStyle = BorderStyle.FixedSingle;
            txtItem.BackColor = Color.White;
            txtItem.Font = new Font(
                "Consolas",
                9F,
                FontStyle.Regular);

            label7.Location = new Point(28, 385);
            label8.Location = new Point(28, 420);
            label9.Location = new Point(28, 455);

            label7.Font = new Font(
                "Segoe UI",
                9.5F,
                FontStyle.Bold);
            label8.Font = new Font(
                "Segoe UI",
                9.5F,
                FontStyle.Bold);
            label9.Font = new Font(
                "Segoe UI",
                9.5F,
                FontStyle.Bold);

            txtTotal.Location = new Point(130, 381);
            txtPaid.Location = new Point(130, 416);
            txtChange.Location = new Point(130, 451);

            txtTotal.Size = new Size(235, 27);
            txtPaid.Size = new Size(235, 27);
            txtChange.Size = new Size(235, 27);

            txtTotal.BackColor = UiTheme.LightMaroon;
            txtPaid.BackColor = Color.White;
            txtChange.BackColor = UiTheme.LightMaroon;

            txtTotal.ForeColor = UiTheme.Maroon;
            txtPaid.ForeColor = UiTheme.Black;
            txtChange.ForeColor = UiTheme.Maroon;

            label10.AutoSize = false;
            label10.Location = new Point(28, 492);
            label10.Size = new Size(337, 30);
            label10.Text = "Thank you for your purchase!";
            label10.TextAlign = ContentAlignment.MiddleCenter;
            label10.Font = new Font(
                "Segoe UI",
                10F,
                FontStyle.Italic);
            label10.ForeColor = UiTheme.Maroon;

            btnClose.Text = "Close";
            btnClose.Location = new Point(225, 550);
            btnClose.Size = new Size(140, 38);
            UiTheme.StyleOutlineButton(btnClose);

            _btnPrint = new Button
            {
                Name = "btnPrintReceipt",
                Text = "Print Receipt",
                Location = new Point(28, 550),
                Size = new Size(180, 38),
                TabIndex = 0
            };

            Controls.Add(_btnPrint);
            UiTheme.StyleProceedButton(_btnPrint);

            _btnPrint.Click += btnPrintReceipt_Click;
        }

        private void btnPrintReceipt_Click(
            object sender,
            EventArgs e)
        {
            using (PrintPreviewDialog preview =
                new PrintPreviewDialog())
            {
                preview.Document = _printDocument;
                preview.Width = 900;
                preview.Height = 700;
                preview.ShowDialog(this);
            }
        }

        private void printDocument_PrintPage(
            object sender,
            PrintPageEventArgs e)
        {
            if (_transaction == null)
            {
                e.HasMorePages = false;
                return;
            }

            using (Font titleFont = new Font(
                "Consolas",
                14F,
                FontStyle.Bold))
            using (Font bodyFont = new Font(
                "Consolas",
                9F,
                FontStyle.Regular))
            using (Font boldFont = new Font(
                "Consolas",
                9F,
                FontStyle.Bold))
            {
                float y = 40;
                float left = 40;

                e.Graphics.DrawString(
                    "UMVC CANTEEN",
                    titleFont,
                    Brushes.Black,
                    left,
                    y);

                y += 30;

                e.Graphics.DrawString(
                    "RECEIPT",
                    boldFont,
                    Brushes.Black,
                    left,
                    y);

                y += 25;

                e.Graphics.DrawString(
                    "Receipt No.: " + _transaction.ReceiptNo,
                    bodyFont,
                    Brushes.Black,
                    left,
                    y);

                y += 20;

                e.Graphics.DrawString(
                    "Date: " +
                    _transaction.TransactionDate.ToString(
                        "yyyy-MM-dd hh:mm tt"),
                    bodyFont,
                    Brushes.Black,
                    left,
                    y);

                y += 20;

                e.Graphics.DrawString(
                    "Cashier: " +
                    (Session.CurrentUser == null
                        ? "Unknown"
                        : Session.CurrentUser.FullName),
                    bodyFont,
                    Brushes.Black,
                    left,
                    y);

                y += 28;

                e.Graphics.DrawLine(
                    Pens.Black,
                    left,
                    y,
                    500,
                    y);

                y += 12;

                foreach (TransactionItem item in _transaction.Items)
                {
                    string itemLine =
                        item.ProductName +
                        " x" +
                        item.Quantity +
                        "  ₱" +
                        item.LineTotal.ToString("N2");

                    e.Graphics.DrawString(
                        itemLine,
                        bodyFont,
                        Brushes.Black,
                        left,
                        y);

                    y += 20;
                }

                y += 10;

                e.Graphics.DrawLine(
                    Pens.Black,
                    left,
                    y,
                    500,
                    y);

                y += 20;

                e.Graphics.DrawString(
                    "TOTAL:  ₱" +
                    _transaction.TotalAmount.ToString("N2"),
                    boldFont,
                    Brushes.Black,
                    left,
                    y);

                y += 22;

                e.Graphics.DrawString(
                    "PAID:   ₱" +
                    _transaction.AmountPaid.ToString("N2"),
                    bodyFont,
                    Brushes.Black,
                    left,
                    y);

                y += 22;

                e.Graphics.DrawString(
                    "CHANGE: ₱" +
                    _transaction.ChangeAmount.ToString("N2"),
                    bodyFont,
                    Brushes.Black,
                    left,
                    y);

                y += 35;

                e.Graphics.DrawString(
                    "Thank you!",
                    bodyFont,
                    Brushes.Black,
                    left,
                    y);
            }

            e.HasMorePages = false;
        }

        private void btnClose_Click(
            object sender,
            EventArgs e)
        {
            Close();
        }
    }
}
