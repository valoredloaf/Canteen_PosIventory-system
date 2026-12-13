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
        private class ItemRow
        {
            public string Product { get; set; }
            public int Quantity { get; set; }
            [System.ComponentModel.DisplayName("Unit Price")]
            public string UnitPrice { get; set; }
            [System.ComponentModel.DisplayName("Line Total")]
            public string LineTotal { get; set; }
        }

        private readonly TransactionManager _transactions =
            new TransactionManager(new TransactionRepository());

        private Transaction _found;

        public frmRefundVoidTransaction()
        {
            InitializeComponent();

            cbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCategory.Items.Clear();
            cbCategory.Items.AddRange(new object[] { "Void", "Refund" });
            cbCategory.SelectedIndex = 0;

            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new object[]
            {
                "Wrong item", "Customer changed mind", "Cashier error", "Damaged item", "Other"
            });

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            UiTheme.ApplyToForm(this);
            lbl_createaccount.BackColor = UiTheme.Maroon;
            lbl_createaccount.ForeColor = Color.White;

            AcceptButton = btnSearch;
            btnSearch.Click += btnSearch_Click;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            _found = null;
            dataGridView1.DataSource = null;

            string receipt = tbReceiptNo.Text.Trim();
            if (receipt.Length == 0)
            {
                MessageBox.Show("Type a receipt number.", "Search", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            try
            {
                List<Transaction> all = _transactions.GetByDate(DateTime.Today.AddYears(-1),
                    DateTime.Now.AddDays(1));

                _found = all.FirstOrDefault(t =>
                    string.Equals(t.ReceiptNo, receipt, StringComparison.OrdinalIgnoreCase));

                if (_found == null)
                {
                    List<Transaction> partial = all.Where(t =>
                        t.ReceiptNo.IndexOf(receipt, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
                    if (partial.Count == 1) _found = partial[0];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not search. Make sure MySQL is running.\n\n" + ex.Message,
                    "Search", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_found == null)
            {
                MessageBox.Show("No single transaction matches that receipt number.", "Search",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            dataGridView1.DataSource = _found.Items.Select(i => new ItemRow
            {
                Product = i.ProductName,
                Quantity = i.Quantity,
                UnitPrice = "₱" + i.UnitPrice.ToString("N2"),
                LineTotal = "₱" + i.LineTotal.ToString("N2")
            }).ToList();

            Text = "Refund/Void - " + _found.ReceiptNo + "  (Total ₱" +
                _found.TotalAmount.ToString("N2") + ", " + _found.Status + ")";

            if (_found.Status != "Completed")
            {
                MessageBox.Show("This transaction is already " + _found.Status + ".", "Search",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_found == null)
            {
                MessageBox.Show("Search for a receipt first.", "Refund/Void",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_found.Status != "Completed")
            {
                MessageBox.Show("This transaction is already " + _found.Status + ".", "Refund/Void",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string reason = comboBox1.Text.Trim();
            if (reason.Length == 0)
            {
                MessageBox.Show("Choose or type a reason.", "Refund/Void",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string action = Convert.ToString(cbCategory.SelectedItem);

            if (MessageBox.Show(
                    action + " receipt " + _found.ReceiptNo + " (₱" + _found.TotalAmount.ToString("N2") +
                    ")?\nThe items will be returned to stock.",
                    "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            User approver;
            using (frmAdminApproval approval = new frmAdminApproval())
            {
                if (approval.ShowDialog(this) != DialogResult.OK) return;
                approver = approval.Approver;
            }

            try
            {
                // "Refund: " prefix makes TransactionRepository set the status to Refunded.
                string text = action == "Refund" ? "Refund: " + reason : reason;
                _transactions.Void(_found.TransactionId, approver, text);

                MessageBox.Show(action + " completed. Stock was restored.", "Refund/Void",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Refund/Void", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save. Make sure MySQL is running.\n\n" + ex.Message,
                    "Refund/Void", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}