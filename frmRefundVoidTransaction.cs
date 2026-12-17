using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Canteen_PosIventory_system.Data;
using Canteen_PosIventory_system.Managers;
using Canteen_PosIventory_system.Models;
using Canteen_PosIventory_system.Security;
using Canteen_PosIventory_system.UI;

namespace Canteen_PosIventory_system
{
    public partial class frmRefundVoidTransaction : Form
    {
        private class TransactionRow
        {
            public int TransactionId { get; set; }

            [System.ComponentModel.DisplayName("Receipt No.")]
            public string ReceiptNo { get; set; }

            [System.ComponentModel.DisplayName("Date")]
            public string TransactionDate { get; set; }

            [System.ComponentModel.DisplayName("Total")]
            public string Total { get; set; }

            public string Status { get; set; }

            [System.ComponentModel.DisplayName("Items")]
            public string Items { get; set; }
        }

        private readonly TransactionManager _transactions =
            new TransactionManager(new TransactionRepository());

        private List<Transaction> _loadedTransactions =
            new List<Transaction>();

        private Transaction _found;

        public frmRefundVoidTransaction()
        {
            InitializeComponent();

            ConfigureLayout();

            // Refund only. Voiding an unpaid order is done inside the POS (Void Order / Void Item).
            cbCategory.Items.Clear();
            cbCategory.Items.Add("Refund");
            cbCategory.SelectedIndex = 0;
            cbCategory.Visible = false;
            label3.Visible = false;

            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new object[]
            {
                "Wrong item",
                "Customer changed mind",
                "Cashier error",
                "Damaged item",
                "Other"
            });

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoGenerateColumns = true;

            UiTheme.ApplyToForm(this);
            UiTheme.StyleProceedButton(btnSearch);
            UiTheme.StyleDeleteButton(btnSave);

            Text = "Refund";
            btnSave.Text = "Refund";

            lbl_createaccount.BackColor = UiTheme.Maroon;
            lbl_createaccount.ForeColor = Color.White;
            lbl_createaccount.Text = "Select a transaction";
            lbl_createaccount.TextAlign = ContentAlignment.MiddleCenter;
            lbl_createaccount.AutoEllipsis = true;

            AcceptButton = btnSearch;

            btnSearch.Click += btnSearch_Click;
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
            Load += frmRefundVoidTransaction_Load;
        }

        private void ConfigureLayout()
        {
            ClientSize = new Size(760, 560);
            MinimumSize = new Size(760, 560);

            addP.Dock = DockStyle.Fill;

            lbl_createaccount.Location = new Point(0, 0);
            lbl_createaccount.Size = new Size(720, 42);

            label5.Location = new Point(24, 62);
            label5.Text = "Receipt No.:";

            tbReceiptNo.Location = new Point(125, 58);
            tbReceiptNo.Size = new Size(250, 30);

            btnSearch.Location = new Point(390, 57);
            btnSearch.Size = new Size(105, 34);

            dataGridView1.Location = new Point(24, 105);
            dataGridView1.Size = new Size(690, 265);
            dataGridView1.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Left |
                AnchorStyles.Right;

            label3.Location = new Point(24, 395);
            label3.Text = "Action:";

            cbCategory.Location = new Point(90, 391);
            cbCategory.Size = new Size(210, 30);

            label1.Location = new Point(24, 395);
            label1.Text = "Reason:";

            comboBox1.Location = new Point(100, 391);
            comboBox1.Size = new Size(340, 30);

            btnSave.Location = new Point(300, 455);
            btnSave.Size = new Size(140, 42);
        }

        private void frmRefundVoidTransaction_Load(object sender, EventArgs e)
        {
            LoadTransactions(string.Empty);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadTransactions(tbReceiptNo.Text.Trim());
        }

        private void LoadTransactions(string searchText)
        {
            try
            {
                _found = null;
                _loadedTransactions = _transactions.GetByDate(
                    DateTime.Today.AddYears(-1),
                    DateTime.Now.AddDays(1));

                List<Transaction> filtered = _loadedTransactions;

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    filtered = _loadedTransactions
                        .Where(t =>
                            t.ReceiptNo.IndexOf(
                                searchText,
                                StringComparison.OrdinalIgnoreCase) >= 0)
                        .ToList();
                }

                dataGridView1.DataSource = filtered
                    .Select(CreateTransactionRow)
                    .ToList();

                ConfigureGridColumns();

                lbl_createaccount.Text =
                    filtered.Count + " transaction(s) found. Select a receipt.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load transactions. Make sure MySQL is running.\n\n" +
                    ex.Message,
                    "Transactions",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private TransactionRow CreateTransactionRow(Transaction transaction)
        {
            return new TransactionRow
            {
                TransactionId = transaction.TransactionId,
                ReceiptNo = transaction.ReceiptNo,
                TransactionDate =
                    transaction.TransactionDate.ToString("yyyy-MM-dd hh:mm tt"),
                Total = "₱" + transaction.TotalAmount.ToString("N2"),
                Status = transaction.Status,
                Items = string.Join(
                    ", ",
                    transaction.Items.Select(item =>
                        item.ProductName + " x" + item.Quantity))
            };
        }

        private void ConfigureGridColumns()
        {
            if (dataGridView1.Columns["TransactionId"] != null)
            {
                dataGridView1.Columns["TransactionId"].Visible = false;
            }

            if (dataGridView1.Columns["ReceiptNo"] != null)
            {
                dataGridView1.Columns["ReceiptNo"].Width = 135;
            }

            if (dataGridView1.Columns["TransactionDate"] != null)
            {
                dataGridView1.Columns["TransactionDate"].Width = 170;
            }

            if (dataGridView1.Columns["Total"] != null)
            {
                dataGridView1.Columns["Total"].Width = 100;
            }

            if (dataGridView1.Columns["Status"] != null)
            {
                dataGridView1.Columns["Status"].Width = 100;
            }

            if (dataGridView1.Columns["Items"] != null)
            {
                dataGridView1.Columns["Items"].AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill;
            }

            dataGridView1.ClearSelection();
        }

        private void dataGridView1_SelectionChanged(
            object sender,
            EventArgs e)
        {
            if (dataGridView1.CurrentRow == null ||
                dataGridView1.CurrentRow.DataBoundItem == null)
            {
                return;
            }

            TransactionRow selected =
                dataGridView1.CurrentRow.DataBoundItem as TransactionRow;

            if (selected == null)
            {
                return;
            }

            _found = _loadedTransactions.FirstOrDefault(
                transaction =>
                    transaction.TransactionId == selected.TransactionId);

            if (_found == null)
            {
                return;
            }

            lbl_createaccount.Text =
                "Selected: Receipt " + _found.ReceiptNo +
                " | Total: ₱" + _found.TotalAmount.ToString("N2") +
                " | Status: " + _found.Status;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_found == null)
            {
                MessageBox.Show(
                    "Select a receipt from the transaction list first.",
                    "Refund",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (_found.Status != "Completed")
            {
                MessageBox.Show(
                    "This transaction is already " + _found.Status + ".",
                    "Refund",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string reason = comboBox1.Text.Trim();

            if (reason.Length == 0)
            {
                MessageBox.Show(
                    "Choose a reason.",
                    "Refund",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string action = "Refund";

            if (MessageBox.Show(
                    action + " receipt " + _found.ReceiptNo +
                    " for ₱" + _found.TotalAmount.ToString("N2") +
                    "?\nThe items will be returned to stock.",
                    "Confirm " + action,
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            User approver;

            using (frmAdminApproval approval = new frmAdminApproval())
            {
                if (approval.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                approver = approval.Approver;
            }

            try
            {
                string text = action == "Refund"
                    ? "Refund: " + reason
                    : reason;

                _transactions.Void(
                    _found.TransactionId,
                    approver,
                    text);

                MessageBox.Show(
                    action + " completed. Stock was restored.",
                    "Refund",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Not allowed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Refund",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not save. Make sure MySQL is running.\n\n" +
                    ex.Message,
                    "Refund",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}