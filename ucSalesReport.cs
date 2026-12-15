using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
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

            ConfigureLayout();
            UiTheme.ApplyToForm(this);

            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker2.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Value = DateTime.Today.AddDays(-6);
            dateTimePicker2.Value = DateTime.Today;

            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new object[]
            {
                "Daily summary",
                "By product",
                "All transactions"
            });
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
            ConfigureLayout();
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

        private void ConfigureLayout()
        {
            Dock = DockStyle.Fill;
            BackColor = Color.White;
            Padding = new Padding(24);

            label1.Text = "Sales Report";
            label1.Location = new Point(24, 18);
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.ForeColor = UiTheme.Maroon;

            label2.Location = new Point(24, 66);
            label3.Location = new Point(190, 66);
            label4.Location = new Point(356, 66);

            dateTimePicker1.Location = new Point(24, 92);
            dateTimePicker1.Size = new Size(145, 30);

            dateTimePicker2.Location = new Point(190, 92);
            dateTimePicker2.Size = new Size(145, 30);

            comboBox1.Location = new Point(356, 92);
            comboBox1.Size = new Size(165, 30);

            button1.Location = new Point(545, 90);
            button1.Size = new Size(145, 36);
            button1.Text = "Generate";

            button2.Location = new Point(700, 90);
            button2.Size = new Size(125, 36);
            button2.Text = "Export CSV";

            panel1.Location = new Point(24, 145);
            panel1.Size = new Size(245, 58);
            panel1.BackColor = UiTheme.LightMaroon;

            panel2.Location = new Point(285, 145);
            panel2.Size = new Size(245, 58);
            panel2.BackColor = UiTheme.LightMaroon;

            panel3.Location = new Point(546, 145);
            panel3.Size = new Size(245, 58);
            panel3.BackColor = UiTheme.LightMaroon;

            lblTotalGrossSales.Dock = DockStyle.Fill;
            lblTotalTransactions.Dock = DockStyle.Fill;
            lblTotalItemsSold.Dock = DockStyle.Fill;

            lblTotalGrossSales.Padding = new Padding(12, 0, 0, 0);
            lblTotalTransactions.Padding = new Padding(12, 0, 0, 0);
            lblTotalItemsSold.Padding = new Padding(12, 0, 0, 0);

            lblTotalGrossSales.TextAlign = ContentAlignment.MiddleLeft;
            lblTotalTransactions.TextAlign = ContentAlignment.MiddleLeft;
            lblTotalItemsSold.TextAlign = ContentAlignment.MiddleLeft;

            lblTotalGrossSales.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalTransactions.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalItemsSold.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            dataGridView1.Location = new Point(24, 225);
            dataGridView1.Size = new Size(
                Math.Max(500, ClientSize.Width - 48),
                Math.Max(250, ClientSize.Height - 250));

            dataGridView1.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            UiTheme.StyleProceedButton(button1);
            UiTheme.StyleProceedButton(button2);
            UiTheme.StyleGrid(dataGridView1);
        }
    }
}