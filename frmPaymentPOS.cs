using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Canteen_PosIventory_system.Data;
using Canteen_PosIventory_system.Managers;
using Canteen_PosIventory_system.Models;
using Canteen_PosIventory_system.UI;

namespace Canteen_PosIventory_system
{
    public partial class frmPaymentPOS : Form
    {
        private readonly Transaction _transaction;
        private readonly TransactionManager _transactionManager =
            new TransactionManager(new TransactionRepository());

        public frmPaymentPOS(Transaction transaction)
        {
            InitializeComponent();

            _transaction = transaction;

            ConfigureLayout();
            ApplyStyle();
            LoadTransaction();

            btnCancel.Click += btnCancel_Click;
            textBox2.TextChanged += textBox2_TextChanged;
        }

        private void ConfigureLayout()
        {
            Text = "Payment";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(520, 520);

            dataGridView1.Location = new Point(24, 76);
            dataGridView1.Size = new Size(472, 190);
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            label1.Location = new Point(24, 20);
            label1.Font = new Font(
                "Segoe UI",
                18F,
                FontStyle.Bold);

            label2.Location = new Point(24, 300);
            label3.Location = new Point(24, 345);
            label4.Location = new Point(24, 390);

            textBox1.Location = new Point(150, 296);
            textBox2.Location = new Point(150, 341);
            textBox3.Location = new Point(150, 386);

            textBox1.Width = 180;
            textBox2.Width = 180;
            textBox3.Width = 180;

            btnCancel.Location = new Point(270, 450);
            btnCancel.Size = new Size(105, 40);

            btnProceed.Location = new Point(391, 450);
            btnProceed.Size = new Size(105, 40);
        }

        private void ApplyStyle()
        {
            BackColor = Color.White;

            label1.Text = "Payment";
            label1.ForeColor = UiTheme.Maroon;

            label2.ForeColor = UiTheme.Black;
            label3.ForeColor = UiTheme.Black;
            label4.ForeColor = UiTheme.Black;

            textBox1.ReadOnly = true;
            textBox3.ReadOnly = true;

            textBox1.BackColor = UiTheme.LightMaroon;
            textBox3.BackColor = UiTheme.LightMaroon;
            textBox2.BackColor = Color.White;

            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox3.BorderStyle = BorderStyle.FixedSingle;

            UiTheme.StyleOutlineButton(btnCancel);
            UiTheme.StyleProceedButton(btnProceed);

            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor =
                UiTheme.Maroon;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;
        }

        private void LoadTransaction()
        {
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("Product", "Product");
            dataGridView1.Columns.Add("Quantity", "Qty");
            dataGridView1.Columns.Add("Price", "Price");
            dataGridView1.Columns.Add("Total", "Total");

            foreach (TransactionItem item in _transaction.Items)
            {
                dataGridView1.Rows.Add(
                    item.ProductName,
                    item.Quantity,
                    item.UnitPrice.ToString("₱#,##0.00"),
                    item.LineTotal.ToString("₱#,##0.00"));
            }

            textBox1.Text =
                _transaction.TotalAmount.ToString("₱#,##0.00");

            textBox2.Clear();
            textBox3.Clear();
        }

        private void textBox2_TextChanged(
            object sender,
            EventArgs e)
        {
            decimal paid;

            if (!decimal.TryParse(
                textBox2.Text,
                NumberStyles.Currency,
                CultureInfo.CurrentCulture,
                out paid))
            {
                textBox3.Clear();
                return;
            }

            decimal change = paid - _transaction.TotalAmount;

            textBox3.Text = change < 0
                ? "Insufficient"
                : change.ToString("₱#,##0.00");
        }

        private void btnProceed_Click(
            object sender,
            EventArgs e)
        {
            decimal amountPaid;

            if (!decimal.TryParse(
                textBox2.Text,
                NumberStyles.Currency,
                CultureInfo.CurrentCulture,
                out amountPaid))
            {
                MessageBox.Show(
                    "Enter a valid payment amount.",
                    "Payment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                textBox2.Focus();
                return;
            }

            if (amountPaid < _transaction.TotalAmount)
            {
                MessageBox.Show(
                    "Payment is less than the total amount.",
                    "Payment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                textBox2.Focus();
                return;
            }

            try
            {
                // Saves the sale, its items and the stock deduction in one go,
                // and sets the receipt number and amount paid on the transaction.
                _transactionManager.Checkout(_transaction, amountPaid);
            }
            catch (InvalidOperationException ex)
            {
                // e.g. not enough stock for an item
                MessageBox.Show(
                    ex.Message,
                    "Payment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "The sale could not be saved. Make sure MySQL is running in XAMPP.\n\n" + ex.Message,
                    "Database error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            using (frmPOSSummary summary =
                new frmPOSSummary(_transaction))
            {
                summary.ShowDialog(this);
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(
            object sender,
            EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void frmPaymentPOS_Load(
            object sender,
            EventArgs e)
        {
        }
    }
}