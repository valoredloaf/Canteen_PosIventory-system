using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Canteen_PosIventory_system.Data;
using Canteen_PosIventory_system.Models;
using Canteen_PosIventory_system.UI;

namespace Canteen_PosIventory_system
{
    public partial class ucTransaction : UserControl
    {
        private readonly TransactionRepository _repository;
        private List<Transaction> _transactions;

        public ucTransaction()
        {
            InitializeComponent();

            _repository = new TransactionRepository();
            _transactions = new List<Transaction>();

            ConfigureLayout();
            ApplyStyle();
            ConfigureFilters();

            Load += ucTransaction_Load;
            button1.Click += button1_Click;
            button2.Click += button2_Click;
            button3.Click += button3_Click;
            dateTimePicker1.ValueChanged += filterChanged;
            comboBox1.SelectedIndexChanged += filterChanged;
        }

        private void ConfigureLayout()
        {
            Dock = DockStyle.Fill;
            BackColor = Color.White;

            label1.Text = "Transaction History";
            label1.Font = new Font(
                "Segoe UI",
                16F,
                FontStyle.Bold);

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.RowHeadersVisible = false;

            dataGridView1.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            dataGridView1.Location = new Point(18, 206);
            dataGridView1.Size = new Size(
                Math.Max(500, ClientSize.Width - 36),
                Math.Max(250, ClientSize.Height - 224));
        }

        private void ApplyStyle()
        {
            label1.ForeColor = UiTheme.Maroon;

            label2.ForeColor = UiTheme.Black;
            label3.ForeColor = UiTheme.Black;
            label4.ForeColor = UiTheme.Black;

            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.BackColor = Color.White;

            comboBox1.FlatStyle = FlatStyle.Flat;
            comboBox1.BackColor = Color.White;

            UiTheme.StyleProceedButton(button1);
            UiTheme.StyleOutlineButton(button2);
            UiTheme.StyleProceedButton(button3);

            // Reprinting and voiding require separate authorization.
            button4.Visible = false;

            UiTheme.StyleGrid(dataGridView1);
        }

        private void ConfigureFilters()
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("All");
            comboBox1.Items.Add("Completed");
            comboBox1.Items.Add("Voided");
            comboBox1.SelectedIndex = 0;

            dateTimePicker1.Value = DateTime.Today;
            textBox1.Clear();

            button1.Text = "Search";
            button2.Text = "Reset";
            button3.Text = "View Details";
        }

        private void ucTransaction_Load(
            object sender,
            EventArgs e)
        {
            LoadTransactions();
        }

        private void LoadTransactions()
        {
            try
            {
                DateTime from = dateTimePicker1.Value.Date;
                DateTime to = from
                    .AddDays(1)
                    .AddMilliseconds(-1);

                _transactions = _repository.GetByDate(
                    from,
                    to);

                string searchText =
                    textBox1.Text.Trim();

                string status =
                    comboBox1.SelectedItem == null
                        ? "All"
                        : comboBox1.SelectedItem.ToString();

                IEnumerable<Transaction> filtered =
                    _transactions;

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    filtered = filtered.Where(transaction =>
                        (transaction.ReceiptNo ?? "")
                            .IndexOf(
                                searchText,
                                StringComparison.OrdinalIgnoreCase) >= 0 ||
                        transaction.CashierId.ToString()
                            .IndexOf(
                                searchText,
                                StringComparison.OrdinalIgnoreCase) >= 0);
                }

                if (status != "All")
                {
                    filtered = filtered.Where(transaction =>
                        string.Equals(
                            transaction.Status,
                            status,
                            StringComparison.OrdinalIgnoreCase));
                }

                BindTransactions(filtered.ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Transaction history could not be loaded.\n\n" +
                    ex.Message,
                    "Transaction History",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BindTransactions(
            List<Transaction> transactions)
        {
            DataTable table = new DataTable();

            table.Columns.Add("TransactionId");
            table.Columns.Add("ReceiptNo");
            table.Columns.Add("Date");
            table.Columns.Add("CashierId");
            table.Columns.Add("Status");
            table.Columns.Add("Total", typeof(decimal));
            table.Columns.Add("Paid", typeof(decimal));
            table.Columns.Add("Change", typeof(decimal));

            foreach (Transaction transaction in transactions)
            {
                table.Rows.Add(
                    transaction.TransactionId,
                    transaction.ReceiptNo,
                    transaction.TransactionDate.ToString(
                        "MM/dd/yyyy hh:mm tt"),
                    transaction.CashierId,
                    transaction.Status,
                    transaction.TotalAmount,
                    transaction.AmountPaid,
                    transaction.ChangeAmount);
            }

            dataGridView1.DataSource = table;

            if (dataGridView1.Columns.Count == 0)
            {
                return;
            }

            dataGridView1.Columns["TransactionId"]
                .HeaderText = "ID";

            dataGridView1.Columns["ReceiptNo"]
                .HeaderText = "Receipt No.";

            dataGridView1.Columns["CashierId"]
                .HeaderText = "Cashier";

            dataGridView1.Columns["Total"]
                .DefaultCellStyle.Format = "₱#,##0.00";

            dataGridView1.Columns["Paid"]
                .DefaultCellStyle.Format = "₱#,##0.00";

            dataGridView1.Columns["Change"]
                .DefaultCellStyle.Format = "₱#,##0.00";

            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void button1_Click(
            object sender,
            EventArgs e)
        {
            LoadTransactions();
        }

        private void button2_Click(
            object sender,
            EventArgs e)
        {
            dateTimePicker1.Value = DateTime.Today;
            textBox1.Clear();
            comboBox1.SelectedIndex = 0;

            LoadTransactions();
        }

        private void button3_Click(
            object sender,
            EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show(
                    "Select a transaction first.",
                    "Transaction History",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            int transactionId =
                Convert.ToInt32(
                    dataGridView1.CurrentRow
                        .Cells["TransactionId"]
                        .Value);

            Transaction transaction =
                _transactions.FirstOrDefault(item =>
                    item.TransactionId == transactionId);

            if (transaction == null)
            {
                MessageBox.Show(
                    "Transaction details could not be found.",
                    "Transaction History",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            StringBuilder details = new StringBuilder();

            details.AppendLine(
                "Receipt: " + transaction.ReceiptNo);
            details.AppendLine(
                "Date: " +
                transaction.TransactionDate.ToString(
                    "MM/dd/yyyy hh:mm tt"));
            details.AppendLine(
                "Cashier ID: " + transaction.CashierId);
            details.AppendLine(
                "Status: " + transaction.Status);
            details.AppendLine();
            details.AppendLine("Items:");

            foreach (TransactionItem item in transaction.Items)
            {
                details.AppendLine(
                    item.ProductName +
                    " x" +
                    item.Quantity +
                    "  ₱" +
                    item.LineTotal.ToString("N2"));
            }

            details.AppendLine();
            details.AppendLine(
                "Total: ₱" +
                transaction.TotalAmount.ToString("N2"));
            details.AppendLine(
                "Paid: ₱" +
                transaction.AmountPaid.ToString("N2"));
            details.AppendLine(
                "Change: ₱" +
                transaction.ChangeAmount.ToString("N2"));

            MessageBox.Show(
                details.ToString(),
                "Transaction Details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void filterChanged(
            object sender,
            EventArgs e)
        {
            if (IsHandleCreated)
            {
                LoadTransactions();
            }
        }

        private void label1_Click(
            object sender,
            EventArgs e)
        {
        }

        private void label4_Click(
            object sender,
            EventArgs e)
        {
        }
    }
}