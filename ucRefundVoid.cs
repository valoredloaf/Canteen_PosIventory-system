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
    /// <summary>History of voided / refunded sales, with a receipt search.</summary>
    public partial class ucRefundVoid : UserControl
    {
        private class HistoryRow
        {
            [System.ComponentModel.DisplayName("Receipt No.")]
            public string Receipt { get; set; }
            public string Date { get; set; }
            public string Total { get; set; }
            public string Status { get; set; }
        }

        private readonly TransactionManager _transactions =
            new TransactionManager(new TransactionRepository());

        public ucRefundVoid()
        {
            InitializeComponent();
            label1.Text = "Refund History";

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            UiTheme.Apply(this);

            btnSearch.Click += delegate { LoadHistory(); };
            textBox1.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { LoadHistory(); e.SuppressKeyPress = true; }
            };
            Load += ucRefundVoid_Load;
        }

        private void ucRefundVoid_Load(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode ==
                System.ComponentModel.LicenseUsageMode.Designtime) return;
            LoadHistory();
        }

        private void LoadHistory()
        {
            try
            {
                string text = textBox1.Text.Trim();

                dataGridView1.DataSource = _transactions
                    .GetByDate(DateTime.Today.AddYears(-1), DateTime.Now.AddDays(1))
                    .Where(t => t.Status != "Completed")
                    .Where(t => text.Length == 0 ||
                        t.ReceiptNo.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
                    .Select(t => new HistoryRow
                    {
                        Receipt = t.ReceiptNo,
                        Date = t.TransactionDate.ToString("yyyy-MM-dd HH:mm"),
                        Total = "₱" + t.TotalAmount.ToString("N2"),
                        Status = t.Status
                    }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load history. Make sure MySQL is running.\n\n" + ex.Message,
                    "Refund History", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}