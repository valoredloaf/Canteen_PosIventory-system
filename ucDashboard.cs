using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Canteen_PosIventory_system.UI;

namespace Canteen_PosIventory_system
{
    public partial class ucDashboard : UserControl
    {
        public ucDashboard()
        {
            InitializeComponent();

            ConfigureLayout();
            ApplyStyle();

            Resize += ucDashboard_Resize;
        }

        private void ConfigureLayout()
        {
            Dock = DockStyle.Fill;
            BackColor = Color.White;

            panel1.Dock = DockStyle.Top;
            panel1.Height = 72;

            flowLayoutPanel1.Dock = DockStyle.Top;
            flowLayoutPanel1.Height = 130;
            flowLayoutPanel1.WrapContents = false;
            flowLayoutPanel1.AutoScroll = false;
            flowLayoutPanel1.Padding = new Padding(16, 14, 16, 10);

            panel2.Dock = DockStyle.Top;
            panel2.Height = 64;

            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Padding = new Padding(16, 12, 16, 16);

            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.RowCount = 1;

            tableLayoutPanel1.ColumnStyles.Clear();
            tableLayoutPanel1.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50F));

            tableLayoutPanel1.RowStyles.Clear();
            tableLayoutPanel1.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            chart1.Dock = DockStyle.Fill;
            chart2.Dock = DockStyle.Fill;

            groupBox1.Height = 100;
            groupBox2.Height = 100;
            groupBox3.Height = 100;

            btnRefresh.Text = "Refresh";
            btnViewSales.Text = "View Sales";
            btnViewStocks.Text = "View Inventory";
            btnViewReport.Text = "View Report";

            cbDays.DropDownStyle =
                ComboBoxStyle.DropDownList;

            if (cbDays.Items.Count == 0)
            {
                cbDays.Items.Add("7 days");
                cbDays.Items.Add("30 days");
                cbDays.Items.Add("90 days");
            }

            if (cbDays.SelectedIndex < 0)
            {
                cbDays.SelectedIndex = 0;
            }

            LayoutCards();
            LayoutFilterBar();
        }

        private void ApplyStyle()
        {
            panel1.BackColor = UiTheme.Maroon;
            label1.BackColor = UiTheme.Maroon;
            label1.ForeColor = Color.White;
            label1.Font = new Font(
                "Segoe UI",
                17F,
                FontStyle.Bold);
            label1.TextAlign =
                ContentAlignment.MiddleLeft;
            label1.Padding = new Padding(20, 0, 0, 0);

            btnRefresh.BackColor = Color.White;
            btnRefresh.ForeColor = UiTheme.Maroon;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Font = new Font(
                "Segoe UI",
                9F,
                FontStyle.Bold);
            btnRefresh.Cursor = Cursors.Hand;

            flowLayoutPanel1.BackColor =
                Color.FromArgb(248, 248, 248);

            StyleCard(groupBox1);
            StyleCard(groupBox2);
            StyleCard(groupBox3);

            txtSales.ForeColor = UiTheme.Black;
            txtStock.ForeColor = UiTheme.Black;
            label2.ForeColor = UiTheme.Black;

            StyleNeutralButton(btnViewSales);
            StyleNeutralButton(btnViewStocks);
            StyleNeutralButton(btnViewReport);

            panel2.BackColor = Color.White;
            label3.ForeColor = UiTheme.Black;
            label4.ForeColor = UiTheme.Black;

            cbDays.BackColor = Color.White;
            cbDays.ForeColor = UiTheme.Black;
            cbDays.FlatStyle = FlatStyle.Flat;

            StyleChart(chart1, "Sales");
            StyleChart(chart2, "Top Products");
        }

        private void StyleCard(GroupBox card)
        {
            card.BackColor = Color.White;
            card.ForeColor = UiTheme.Maroon;
            card.Font = new Font(
                "Segoe UI",
                10F,
                FontStyle.Bold);
            card.Padding = new Padding(12, 10, 12, 8);
        }

        private void StyleNeutralButton(Button button)
        {
            button.BackColor = Color.FromArgb(105, 105, 105);
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font(
                "Segoe UI",
                9F,
                FontStyle.Bold);
            button.Cursor = Cursors.Hand;
        }

        private void StyleChart(
            Chart chart,
            string title)
        {
            chart.BackColor = Color.White;
            chart.BorderlineColor = UiTheme.Border;
            chart.BorderlineDashStyle =
                ChartDashStyle.Solid;
            chart.BorderlineWidth = 1;

            chart.Titles.Clear();
            chart.Titles.Add(title);
            chart.Titles[0].ForeColor = UiTheme.Maroon;
            chart.Titles[0].Font = new Font(
                "Segoe UI",
                11F,
                FontStyle.Bold);

            chart.Legends[0].BackColor = Color.White;
            chart.Legends[0].ForeColor = UiTheme.Black;
            chart.Legends[0].Font = new Font(
                "Segoe UI",
                9F);

            ChartArea area = chart.ChartAreas[0];
            area.BackColor = Color.White;
            area.AxisX.LineColor = UiTheme.Border;
            area.AxisY.LineColor = UiTheme.Border;
            area.AxisX.LabelStyle.ForeColor = UiTheme.Black;
            area.AxisY.LabelStyle.ForeColor = UiTheme.Black;
            area.AxisX.MajorGrid.LineColor =
                Color.FromArgb(238, 238, 238);
            area.AxisY.MajorGrid.LineColor =
                Color.FromArgb(238, 238, 238);

            if (chart.Series.Count > 0)
            {
                chart.Series[0].Color = UiTheme.Maroon;
                chart.Series[0].BorderColor =
                    UiTheme.DarkMaroon;
            }
        }

        private void LayoutCards()
        {
            int availableWidth =
                flowLayoutPanel1.ClientSize.Width - 32;

            int cardWidth =
                Math.Max(220, (availableWidth - 32) / 3);

            groupBox1.Width = cardWidth;
            groupBox2.Width = cardWidth;
            groupBox3.Width = cardWidth;

            btnViewSales.Location = new Point(
                groupBox1.ClientSize.Width -
                btnViewSales.Width -
                12,
                45);

            btnViewStocks.Location = new Point(
                groupBox2.ClientSize.Width -
                btnViewStocks.Width -
                12,
                45);

            txtSales.Location = new Point(14, 45);
            txtStock.Location = new Point(14, 45);
            label2.Location = new Point(14, 45);
        }

        private void LayoutFilterBar()
        {
            label3.Location = new Point(20, 20);
            cbDays.Location = new Point(
                label3.Right + 12,
                16);

            label4.Location = new Point(
                cbDays.Right + 80,
                20);

            btnViewReport.Location = new Point(
                panel2.ClientSize.Width -
                btnViewReport.Width -
                20,
                16);
        }

        private void ucDashboard_Resize(
            object sender,
            EventArgs e)
        {
            LayoutCards();
            LayoutFilterBar();
        }

        private void button2_Click(
            object sender,
            EventArgs e)
        {
        }

        private void chart2_Click(
            object sender,
            EventArgs e)
        {
        }
    }
}
