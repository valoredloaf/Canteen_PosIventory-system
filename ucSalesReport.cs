using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Canteen_PosIventory_system.Data;
using Canteen_PosIventory_system.Managers;
using Canteen_PosIventory_system.Models;
using Canteen_PosIventory_system.UI;

namespace Canteen_PosIventory_system
{
    public partial class ucSalesReport : UserControl
    {
        private readonly TransactionManager _transactions =
            new TransactionManager(new TransactionRepository());

        private DataTable _current;

        public ucSalesReport()
        {
            InitializeComponent();
            UiTheme.ApplyToForm(this);

            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker2.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Value = DateTime.Today.AddDays(-6);
            dateTimePicker2.Value = DateTime.Today;

            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new object[] { "Daily summary", "By product", "All transactions" });
            comboBox1.SelectedIndex = 0;

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;

            button1.Click += button1_Click;
            button2.Click += button2_Click;
            button2.Text = "Export CSV";

            Load += ucSalesReport_Load;
        }

        private void ucSalesReport_Load(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode ==
                System.ComponentModel.LicenseUsageMode.Designtime) return;
            Generate();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Generate();
        }

        private void Generate()
        {
            DateTime from = dateTimePicker1.Value.Date;
            DateTime to = dateTimePicker2.Value.Date;

            if (to < from)
            {
                MessageBox.Show("The 'To' date is before the 'From' date.", "Sales Report",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<Transaction> all;
            try
            {
                all = _transactions.GetByDate(from, to.AddDays(1).AddSeconds(-1));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load sales. Make sure MySQL is running.\n\n" + ex.Message,
                    "Sales Report", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Voided / refunded sales are not income, so totals only count Completed sales.
            List<Transaction> sales = all.Where(t => t.Status == "Completed").ToList();

            lblTotalGrossSales.Text = "Total Gross Sales: ₱" + sales.Sum(t => t.TotalAmount).ToString("N2");
            lblTotalTransactions.Text = "Total Transactions: " + sales.Count;
            lblTotalItemsSold.Text = "Total Items Sold: " + sales.Sum(t => t.Items.Sum(i => i.Quantity));

            string type = Convert.ToString(comboBox1.SelectedItem);
            DataTable table = new DataTable();

            if (type == "By product")
            {
                table.Columns.Add("Product");
                table.Columns.Add("Qty Sold");
                table.Columns.Add("Revenue");
                table.Columns.Add("Profit");

                foreach (var g in sales.SelectMany(t => t.Items)
                    .GroupBy(i => i.ProductName)
                    .OrderByDescending(g => g.Sum(i => i.LineTotal)))
                {
                    table.Rows.Add(g.Key, g.Sum(i => i.Quantity),
                        "₱" + g.Sum(i => i.LineTotal).ToString("N2"),
                        "₱" + g.Sum(i => (i.UnitPrice - i.CostPrice) * i.Quantity).ToString("N2"));
                }
            }
            else if (type == "All transactions")
            {
                table.Columns.Add("Receipt No.");
                table.Columns.Add("Date");
                table.Columns.Add("Items");
                table.Columns.Add("Total");
                table.Columns.Add("Status");

                foreach (Transaction t in all)
                {
                    table.Rows.Add(t.ReceiptNo, t.TransactionDate.ToString("yyyy-MM-dd HH:mm"),
                        t.Items.Sum(i => i.Quantity), "₱" + t.TotalAmount.ToString("N2"), t.Status);
                }
            }
            else
            {
                table.Columns.Add("Date");
                table.Columns.Add("Transactions");
                table.Columns.Add("Items Sold");
                table.Columns.Add("Gross Sales");
                table.Columns.Add("Profit");

                foreach (var g in sales.GroupBy(t => t.TransactionDate.Date).OrderBy(g => g.Key))
                {
                    table.Rows.Add(g.Key.ToString("yyyy-MM-dd"), g.Count(),
                        g.Sum(t => t.Items.Sum(i => i.Quantity)),
                        "₱" + g.Sum(t => t.TotalAmount).ToString("N2"),
                        "₱" + g.Sum(t => t.Items.Sum(i => (i.UnitPrice - i.CostPrice) * i.Quantity)).ToString("N2"));
                }
            }

            _current = table;
            dataGridView1.DataSource = table;
        }

        // "Export" button: saves what is shown in the grid as a CSV file (opens in Excel).
        private void button2_Click(object sender, EventArgs e)
        {
            if (_current == null || _current.Rows.Count == 0)
            {
                MessageBox.Show("Generate a report with at least one row first.", "Sales Report",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV file (*.csv)|*.csv";
                dialog.FileName = "sales-report-" + DateTime.Today.ToString("yyyyMMdd") + ".csv";

                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                StringBuilder sb = new StringBuilder();
                sb.AppendLine(string.Join(",", _current.Columns.Cast<DataColumn>().Select(c => Csv(c.ColumnName))));

                foreach (DataRow row in _current.Rows)
                {
                    sb.AppendLine(string.Join(",", row.ItemArray.Select(v => Csv(Convert.ToString(v)))));
                }

                sb.AppendLine();
                sb.AppendLine(Csv(lblTotalGrossSales.Text));
                sb.AppendLine(Csv(lblTotalTransactions.Text));
                sb.AppendLine(Csv(lblTotalItemsSold.Text));

                try
                {
                    File.WriteAllText(dialog.FileName, sb.ToString(), new UTF8Encoding(true));
                    MessageBox.Show("Report saved.", "Sales Report",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not save the file.\n\n" + ex.Message, "Sales Report",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static string Csv(string value)
        {
            value = value ?? "";
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void label8_Click(object sender, EventArgs e)
        {
        }
    }
}