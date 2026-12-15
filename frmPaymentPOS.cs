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
        private Panel _calculatorPanel;

        public frmPaymentPOS(Transaction transaction)
        {
            InitializeComponent();

            _transaction = transaction;

            ConfigureLayout();
            ConfigureCalculator();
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
            ClientSize = new Size(740, 620);
            BackColor = Color.White;

            label1.Text = "Payment";
            label1.Location = new Point(24, 18);
            label1.Size = new Size(692, 38);
            label1.TextAlign = ContentAlignment.MiddleLeft;
            label1.Font = new Font(
                "Segoe UI",
                18F,
                FontStyle.Bold);

            dataGridView1.Location = new Point(24, 76);
            dataGridView1.Size = new Size(692, 190);
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            label2.Location = new Point(24, 310);
            label3.Location = new Point(24, 365);
            label4.Location = new Point(24, 420);

            textBox1.Location = new Point(150, 306);
            textBox2.Location = new Point(150, 361);
            textBox3.Location = new Point(150, 416);

            textBox1.Size = new Size(220, 32);
            textBox2.Size = new Size(220, 32);
            textBox3.Size = new Size(220, 32);

            _calculatorPanel = new Panel
            {
                Name = "calculatorPanel",
                Location = new Point(400, 295),
                Size = new Size(316, 235),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(10)
            };

            btnCancel.Location = new Point(480, 550);
            btnCancel.Size = new Size(105, 40);

            btnProceed.Location = new Point(600, 550);
            btnProceed.Size = new Size(105, 40);
        }

        private void ApplyStyle()
        {
            BackColor = Color.White;

            label1.ForeColor = UiTheme.Maroon;

            label2.ForeColor = UiTheme.Black;
            label3.ForeColor = UiTheme.Black;
            label4.ForeColor = UiTheme.Black;

            textBox1.ReadOnly = true;
            textBox3.ReadOnly = true;

            textBox1.BackColor = UiTheme.LightMaroon;
            textBox2.BackColor = Color.White;
            textBox3.BackColor = UiTheme.LightMaroon;

            textBox1.ForeColor = UiTheme.Black;
            textBox2.ForeColor = UiTheme.Black;
            textBox3.ForeColor = UiTheme.Maroon;

            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox3.BorderStyle = BorderStyle.FixedSingle;

            textBox1.Font = new Font(
                "Segoe UI",
                11F,
                FontStyle.Bold);

            textBox2.Font = new Font(
                "Segoe UI",
                11F,
                FontStyle.Bold);

            textBox3.Font = new Font(
                "Segoe UI",
                11F,
                FontStyle.Bold);

            UiTheme.StyleOutlineButton(btnCancel);
            UiTheme.StyleProceedButton(btnProceed);

            UiTheme.StyleGrid(dataGridView1);

            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dataGridView1.DefaultCellStyle.SelectionBackColor =
                UiTheme.LightMaroon;

            dataGridView1.DefaultCellStyle.SelectionForeColor =
                UiTheme.Black;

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

        private void ConfigureCalculator()
        {
            Label calculatorTitle = new Label
            {
                Dock = DockStyle.Top,
                Height = 38,
                Text = "Cash Calculator",
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font(
                    "Segoe UI",
                    11F,
                    FontStyle.Bold),
                ForeColor = UiTheme.Maroon,
                BackColor = UiTheme.LightMaroon
            };

            TableLayoutPanel keypad = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 4,
                Padding = new Padding(4),
                BackColor = Color.White
            };

            for (int column = 0; column < 4; column++)
            {
                keypad.ColumnStyles.Add(
                    new ColumnStyle(
                        SizeType.Percent,
                        25F));
            }

            for (int row = 0; row < 4; row++)
            {
                keypad.RowStyles.Add(
                    new RowStyle(
                        SizeType.Percent,
                        25F));
            }

            string[,] keys =
            {
                { "7", "8", "9", "C" },
                { "4", "5", "6", "⌫" },
                { "1", "2", "3", "00" },
                { "0", ".", "", "" }
            };

            for (int row = 0; row < keys.GetLength(0); row++)
            {
                for (int column = 0;
                     column < keys.GetLength(1);
                     column++)
                {
                    string key = keys[row, column];

                    if (string.IsNullOrEmpty(key))
                    {
                        continue;
                    }

                    Button button = new Button
                    {
                        Text = key,
                        Dock = DockStyle.Fill,
                        Margin = new Padding(4),
                        Tag = key
                    };

                    if (key == "C" || key == "⌫")
                    {
                        UiTheme.StyleDeleteButton(button);
                    }
                    else
                    {
                        UiTheme.StyleProceedButton(button);
                    }

                    button.Click += calculatorButton_Click;
                    keypad.Controls.Add(button, column, row);
                }
            }

            _calculatorPanel.Controls.Add(keypad);
            _calculatorPanel.Controls.Add(calculatorTitle);
            Controls.Add(_calculatorPanel);

            textBox2.ReadOnly = true;
            textBox2.TextAlign = HorizontalAlignment.Right;
            textBox2.Font = new Font(
                "Segoe UI",
                11F,
                FontStyle.Bold);
        }

        private void calculatorButton_Click(
            object sender,
            EventArgs e)
        {
            Button button = (Button)sender;
            string key = Convert.ToString(button.Tag);

            if (key == "C")
            {
                textBox2.Clear();
                return;
            }

            if (key == "⌫")
            {
                if (textBox2.Text.Length > 0)
                {
                    textBox2.Text =
                        textBox2.Text.Substring(
                            0,
                            textBox2.Text.Length - 1);

                    textBox2.SelectionStart =
                        textBox2.Text.Length;
                }

                return;
            }

            if (key == "." &&
                textBox2.Text.Contains("."))
            {
                return;
            }

            textBox2.AppendText(key);
        }
    }
}