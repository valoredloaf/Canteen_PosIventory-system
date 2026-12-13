using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using MySql.Data.MySqlClient;
using Canteen_PosIventory_system.Data;
using Canteen_PosIventory_system.Managers;
using Canteen_PosIventory_system.Models;
using Canteen_PosIventory_system.UI;

namespace Canteen_PosIventory_system
{
    public partial class ucDashboard : UserControl
    {
        private static readonly Color PageColor = Color.FromArgb(245, 245, 247);
        private static readonly Color Muted = Color.FromArgb(110, 110, 115);

        private readonly ProductManager _productManager =
    new ProductManager(new ProductRepository());

private readonly TransactionRepository _transactionRepository =
    new TransactionRepository();

        public ucDashboard()
        {
            InitializeComponent();

            ConfigureDays();
            BuildLayout();

            btnRefresh.Click += btnRefresh_Click;
            cbDays.SelectedIndexChanged += cbDays_SelectedIndexChanged;
            btnViewSales.Click += btnViewSales_Click;
            btnViewReport.Click += btnViewReport_Click;

            LoadDashboard();
        }

        private void ConfigureDays()
        {
            cbDays.DropDownStyle = ComboBoxStyle.DropDownList;

            if (cbDays.Items.Count == 0)
            {
                cbDays.Items.AddRange(new object[] { "7 days", "30 days", "90 days" });
            }

            if (cbDays.SelectedIndex < 0)
            {
                cbDays.SelectedIndex = 0;
            }
        }

        private void BuildLayout()
        {
            Control[] oldControls = Controls.Cast<Control>().ToArray();
            SuspendLayout();

            Dock = DockStyle.Fill;
            BackColor = PageColor;

            TableLayoutPanel page = Grid(1, 4);
            page.BackColor = PageColor;
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 144F));
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            page.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            page.Controls.Add(BuildHeader(), 0, 0);
            page.Controls.Add(BuildCards(), 0, 1);
            page.Controls.Add(BuildFilterBar(), 0, 2);
            page.Controls.Add(BuildCharts(), 0, 3);

            Controls.Add(page);

            foreach (Control old in oldControls)
            {
                Controls.Remove(old);
            }

            ResumeLayout(true);
        }

        private static TableLayoutPanel Grid(int columns, int rows)
        {
            TableLayoutPanel grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = columns,
                RowCount = rows,
                Margin = Padding.Empty
            };

            if (columns == 1)
            {
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            }

            return grid;
        }

        private Control BuildHeader()
        {
            TableLayoutPanel header = Grid(2, 1);
            header.BackColor = UiTheme.Maroon;
            header.Padding = new Padding(24, 0, 24, 0);
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            header.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            label1.Text = "UMVC Canteen Dashboard";
            label1.AutoSize = false;
            label1.Dock = DockStyle.Fill;
            label1.BackColor = UiTheme.Maroon;
            label1.ForeColor = Color.White;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.TextAlign = ContentAlignment.MiddleLeft;
            label1.Padding = Padding.Empty;

            UiTheme.StyleHeaderButton(btnRefresh);
            PrepareButton(btnRefresh, "Refresh");

            header.Controls.Add(label1, 0, 0);
            header.Controls.Add(btnRefresh, 1, 0);
            return header;
        }

        private Control BuildCards()
        {
            TableLayoutPanel cards = Grid(3, 1);
            cards.Padding = new Padding(16, 16, 16, 0);
            cards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            for (int i = 0; i < 3; i++)
            {
                cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            }

            cards.Controls.Add(BuildCard("Today's Sales", txtSales, btnViewSales, "View Sales"), 0, 0);
            cards.Controls.Add(BuildCard("Low Stock Products", txtStock, btnViewStocks, "View Inventory"), 1, 0);
            cards.Controls.Add(BuildCard("Pending Orders", label2, null, null), 2, 0);
            return cards;
        }

        private Control BuildCard(string title, Control value, Button button, string buttonText)
        {
            TableLayoutPanel card = Grid(2, 2);
            card.BackColor = Color.White;
            card.Margin = new Padding(8);
            card.Padding = new Padding(20, 14, 16, 14);
            card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            card.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            card.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            card.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            card.Paint += PaintCard;
            card.Resize += delegate { card.Invalidate(); };

            Label heading = new Label
            {
                Text = title,
                Dock = DockStyle.Fill,
                ForeColor = Muted,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Margin = Padding.Empty
            };
            card.Controls.Add(heading, 0, 0);
            card.SetColumnSpan(heading, 2);

            value.AutoSize = false;
            value.Dock = DockStyle.Fill;
            value.BackColor = Color.White;
            value.ForeColor = UiTheme.Black;
            value.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            value.Margin = Padding.Empty;

            if (value is Label valueLabel)
            {
                valueLabel.TextAlign = ContentAlignment.MiddleLeft;
            }

            if (value is TextBoxBase valueBox)
            {
                valueBox.BorderStyle = BorderStyle.None;
                valueBox.ReadOnly = true;
                valueBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                valueBox.Dock = DockStyle.None;
            }

            card.Controls.Add(value, 0, 1);

            if (button != null)
            {
                UiTheme.StyleOutlineButton(button);
                PrepareButton(button, buttonText);
                card.Controls.Add(button, 1, 1);
            }

            return card;
        }

        private static void PaintCard(object sender, PaintEventArgs e)
        {
            Control card = (Control)sender;

            ControlPaint.DrawBorder(e.Graphics, card.ClientRectangle, UiTheme.Border, ButtonBorderStyle.Solid);

            using (SolidBrush accent = new SolidBrush(UiTheme.Maroon))
            {
                e.Graphics.FillRectangle(accent, 0, 0, 5, card.Height);
            }
        }

        private static void PrepareButton(Button button, string text)
        {
            button.Text = text;
            button.Dock = DockStyle.None;
            button.AutoSize = false;
            button.Size = new Size(130, 36);
            button.Anchor = AnchorStyles.Right;
            button.Margin = Padding.Empty;
        }

        private Control BuildFilterBar()
        {
            TableLayoutPanel bar = Grid(4, 1);
            bar.Padding = new Padding(24, 8, 24, 0);
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            bar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            label3.Text = "Show sales from last";
            label3.AutoSize = true;
            label3.Anchor = AnchorStyles.Left;
            label3.ForeColor = UiTheme.Black;
            label3.Font = new Font("Segoe UI", 11F);

            cbDays.Anchor = AnchorStyles.Left;
            cbDays.Width = 140;
            cbDays.Font = new Font("Segoe UI", 11F);
            cbDays.BackColor = Color.White;
            cbDays.FlatStyle = FlatStyle.Flat;

            UiTheme.StyleButton(btnViewReport);
            PrepareButton(btnViewReport, "View Report");

            bar.Controls.Add(label3, 0, 0);
            bar.Controls.Add(cbDays, 1, 0);
            bar.Controls.Add(btnViewReport, 3, 0);
            return bar;
        }

        private Control BuildCharts()
        {
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.BackColor = PageColor;
            tableLayoutPanel1.Margin = Padding.Empty;
            tableLayoutPanel1.Padding = new Padding(16, 0, 16, 16);

            StyleChart(chart1, "Sales", "No sales yet");
            StyleChart(chart2, "Top Products", "No products sold yet");
            return tableLayoutPanel1;
        }

        private static void StyleChart(Chart chart, string title, string emptyText)
        {
            chart.Dock = DockStyle.Fill;
            chart.Margin = new Padding(8);
            chart.BackColor = Color.White;
            chart.BorderlineColor = UiTheme.Border;
            chart.BorderlineDashStyle = ChartDashStyle.Solid;
            chart.BorderlineWidth = 1;

            chart.Titles.Clear();
            Title heading = chart.Titles.Add(title);
            heading.Alignment = ContentAlignment.TopLeft;
            heading.ForeColor = UiTheme.Black;
            heading.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            foreach (Legend legend in chart.Legends)
            {
                legend.Enabled = false;
            }

            ChartArea area = chart.ChartAreas[0];
            area.BackColor = Color.White;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.MajorTickMark.Enabled = false;
            area.AxisY.MajorTickMark.Enabled = false;
            area.AxisX.LineColor = UiTheme.Border;
            area.AxisY.LineWidth = 0;
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(238, 238, 238);
            area.AxisX.LabelStyle.ForeColor = Muted;
            area.AxisY.LabelStyle.ForeColor = Muted;

            foreach (Series series in chart.Series)
            {
                series.Color = UiTheme.Maroon;
            }

            chart.Paint += (sender, e) =>
            {
                if (chart.Series.Any(series => series.Points.Count > 0))
                {
                    return;
                }

                using (Font font = new Font("Segoe UI", 11F))
                {
                    TextRenderer.DrawText(
                        e.Graphics,
                        emptyText,
                        font,
                        chart.ClientRectangle,
                        Muted,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            };
        }

        private void btnRefresh_Click(
    object sender,
    EventArgs e)
{
    LoadDashboard();
}

private void cbDays_SelectedIndexChanged(
    object sender,
    EventArgs e)
{
    LoadDashboard();
}

private void btnViewSales_Click(
    object sender,
    EventArgs e)
{
    frmPOSDashboard dashboard =
        FindForm() as frmPOSDashboard;

    if (dashboard != null)
    {
        dashboard.ShowPage(new ucSalesReport());
    }
}

private void btnViewReport_Click(
    object sender,
    EventArgs e)
{
    frmPOSDashboard dashboard =
        FindForm() as frmPOSDashboard;

    if (dashboard != null)
    {
        dashboard.ShowPage(new ucSalesReport());
    }
}

private void button2_Click(
    object sender,
    EventArgs e)
{
    frmPOSDashboard dashboard =
        FindForm() as frmPOSDashboard;

    if (dashboard != null)
    {
        dashboard.ShowPage(new UCProduct());
    }
}

        private void LoadDashboard()
        {
            try
            {
                int days = GetSelectedDays();

                DateTime from =
                    DateTime.Today.AddDays(-(days - 1));

                DateTime to =
                    DateTime.Today.AddDays(1).AddTicks(-1);

                List<Transaction> transactions =
                    _transactionRepository.GetByDate(from, to);

                List<Transaction> completedTransactions =
                    transactions
                        .Where(transaction =>
                            string.Equals(
                                transaction.Status,
                                "Completed",
                                StringComparison.OrdinalIgnoreCase))
                        .ToList();

                List<Product> lowStockProducts =
                    _productManager.GetLowStock();

                decimal todaySales =
                    completedTransactions
                        .Where(transaction =>
                            transaction.TransactionDate.Date ==
                            DateTime.Today)
                        .Sum(transaction => transaction.TotalAmount);

                txtSales.Text = todaySales == 0
                    ? "₱0.00"
                    : "₱" + todaySales.ToString("N2");

                txtStock.Text = lowStockProducts.Count == 0
                    ? "No low-stock products"
                    : lowStockProducts.Count + " product(s)";

                label2.Text = GetPendingOrderCount() == 0
                    ? "No pending orders"
                    : GetPendingOrderCount() + " pending order(s)";

                LoadSalesChart(completedTransactions);
                LoadTopProductsChart(completedTransactions);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "The dashboard could not load its data.\n\n" +
                    ex.Message,
                    "Dashboard",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private int GetSelectedDays()
        {
            if (cbDays.SelectedItem == null)
            {
                return 7;
            }

            string value = cbDays.SelectedItem.ToString();

            if (value.StartsWith("30"))
            {
                return 30;
            }

            if (value.StartsWith("90"))
            {
                return 90;
            }

            return 7;
        }

        private int GetPendingOrderCount()
        {
            using (MySqlConnection connection =
                Database.CreateConnection())
            using (MySqlCommand command = new MySqlCommand(
                "SELECT COUNT(*) FROM purchaseorders " +
                "WHERE Status = 'Pending'",
                connection))
            {
                connection.Open();

                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        private void LoadSalesChart(
            List<Transaction> transactions)
        {
            Series series = chart1.Series[0];
            series.Points.Clear();
            series.ChartType = SeriesChartType.Column;
            series.Name = "Sales";

            var salesByDate = transactions
                .GroupBy(transaction =>
                    transaction.TransactionDate.Date)
                .OrderBy(group => group.Key);

            foreach (var group in salesByDate)
            {
                decimal total = group.Sum(
                    transaction => transaction.TotalAmount);

                series.Points.AddXY(
                    group.Key.ToString("MM/dd"),
                    total);
            }
        }

        private void LoadTopProductsChart(
            List<Transaction> transactions)
        {
            Series series = chart2.Series[0];
            series.Points.Clear();
            series.ChartType = SeriesChartType.Bar;
            series.Name = "Products";

            var products = transactions
                .SelectMany(transaction => transaction.Items)
                .GroupBy(item => item.ProductName)
                .Select(group => new
                {
                    Name = group.Key,
                    Quantity = group.Sum(item => item.Quantity)
                })
                .OrderByDescending(item => item.Quantity)
                .Take(5)
                .OrderBy(item => item.Quantity);

            foreach (var product in products)
            {
                series.Points.AddXY(
                    product.Name,
                    product.Quantity);
            }
        }
    }
}