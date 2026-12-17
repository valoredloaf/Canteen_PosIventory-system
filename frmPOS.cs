using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Windows.Forms;
using Canteen_PosIventory_system.Data;
using Canteen_PosIventory_system.Devices;
using Canteen_PosIventory_system.Managers;
using Canteen_PosIventory_system.Models;
using Canteen_PosIventory_system.UI;
using Canteen_PosIventory_system.Security;

namespace Canteen_PosIventory_system
{
    public partial class frmPOS : Form
    {
        private readonly ProductManager _productManager;
        private List<Product> _products;
        private int? _selectedCategoryId;
        private Label lblTotal;
        private Button _returnButton;

        // Cart buttons (+, -, Void Item) and barcode input, built in code.
        private Button btnQtyMinus;
        private Button btnQtyPlus;
        private Button btnVoidItem;
        private TextBox tbBarcode;
        private Label lblBarcode;
        private Label lblScanStatus;
        private BarcodeScanner _scanner;

        public frmPOS()
        {
            InitializeComponent();

            _productManager =
                new ProductManager(new ProductRepository());

            _products = new List<Product>();

            ConfigureReturnButton();
            ConfigureLayout();
            ApplyPosStyle();
            ConfigureCartTools();
            ConfigureBarcode();

            Load += frmPOS_Load;
            btnSearch.Click += btnSearch_Click;
            tbSearch.TextChanged += tbSearch_TextChanged;
            panel1.Resize += panel1_Resize;

            KeyPreview = true;
            KeyDown += frmPOS_KeyDown;
        }

        private void ConfigureReturnButton()
        {
            _returnButton = UiTheme.All(this)
                .OfType<Button>()
                .FirstOrDefault(b =>
                    (b.Name + b.Text).ToLowerInvariant().Contains("return")) ?? button1;

            panel1.Controls.Add(_returnButton);
            _returnButton.Dock = DockStyle.None;
            _returnButton.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            _returnButton.Visible = true;
            _returnButton.Click += returnButton_Click;
        }

        private void returnButton_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count > 0 &&
                MessageBox.Show(
                    "The cart still has items. Leave and discard them?",
                    "Return",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            Close();
        }

        private void ConfigureLayout()
        {
            Text = "Point of Sale";
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.CenterScreen;

            panel1.Dock = DockStyle.Top;
            panel1.Height = 70;

            panel2.Dock = DockStyle.Fill;

            panel3.Dock = DockStyle.Right;
            panel3.Width = 400;

            flowLayoutPanel1.Dock = DockStyle.Top;
            flowLayoutPanel1.Height = 62;
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.WrapContents = false;
            flowLayoutPanel1.FlowDirection =
                FlowDirection.LeftToRight;
            flowLayoutPanel1.Padding =
                new Padding(12, 0, 12, 0);

            flowLayoutPanel2.Dock = DockStyle.Fill;
            flowLayoutPanel2.AutoScroll = true;
            flowLayoutPanel2.WrapContents = true;
            flowLayoutPanel2.Padding = new Padding(16);
            flowLayoutPanel2.FlowDirection =
                FlowDirection.LeftToRight;

            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.MultiSelect = false;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            panel4.Dock = DockStyle.Bottom;
            panel4.Height = 180;
            panel4.Padding = new Padding(12, 8, 12, 12);

            btnCheckout.Dock = DockStyle.Top;
            btnCheckout.Height = 56;

            btnClear.Dock = DockStyle.Bottom;
            btnClear.Height = 44;

            lblTotal = new Label
            {
                Dock = DockStyle.Top,
                Height = 56,
                TextAlign = ContentAlignment.MiddleRight,
                Text = "TOTAL  ₱0.00"
            };

            panel4.Controls.Add(lblTotal);

            ConfigureCartColumns();
        }

        private void ConfigureCartColumns()
        {
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add(
                "Product",
                "Product");

            dataGridView1.Columns.Add(
                "Quantity",
                "Qty");

            dataGridView1.Columns.Add(
                "Price",
                "Price");

            dataGridView1.Columns.Add(
                "Total",
                "Total");

            dataGridView1.Columns["Product"].AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            dataGridView1.Columns["Quantity"].AutoSizeMode =
                DataGridViewAutoSizeColumnMode.None;
            dataGridView1.Columns["Quantity"].Width = 55;
            dataGridView1.Columns["Quantity"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dataGridView1.Columns["Price"].AutoSizeMode =
                DataGridViewAutoSizeColumnMode.None;
            dataGridView1.Columns["Price"].Width = 90;
            dataGridView1.Columns["Price"].DefaultCellStyle.Format =
                "₱#,##0.00";
            dataGridView1.Columns["Price"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            dataGridView1.Columns["Total"].AutoSizeMode =
                DataGridViewAutoSizeColumnMode.None;
            dataGridView1.Columns["Total"].Width = 100;
            dataGridView1.Columns["Total"].DefaultCellStyle.Format =
                "₱#,##0.00";
            dataGridView1.Columns["Total"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
        }

        private void ApplyPosStyle()
        {
            BackColor = Color.White;

            panel1.BackColor = UiTheme.Maroon;
            panel2.BackColor = Color.White;
            panel3.BackColor = Color.White;
            panel4.BackColor = Color.White;
            flowLayoutPanel1.BackColor = UiTheme.LightMaroon;
            flowLayoutPanel2.BackColor = Color.FromArgb(248, 248, 248);

            label1.Text = "Search product";
            label1.AutoSize = true;
            label1.ForeColor = Color.White;
            label1.Font = new Font(
                "Segoe UI",
                11F,
                FontStyle.Bold);

            tbSearch.Font = new Font("Segoe UI", 11F);
            tbSearch.Width = 320;
            tbSearch.BackColor = Color.White;
            tbSearch.ForeColor = Color.Black;
            tbSearch.BorderStyle = BorderStyle.FixedSingle;

            _returnButton.Text = "← Return";
            _returnButton.Size = new Size(110, 34);
            UiTheme.StyleHeaderButton(_returnButton);

            btnSearch.Text = "Search";
            btnSearch.Size = new Size(90, 34);
            UiTheme.StyleHeaderButton(btnSearch);

            btnVoidRefund.Text = "Refund";
            btnVoidRefund.Size = new Size(110, 34);
            UiTheme.StyleHeaderButton(btnVoidRefund);
            panel1.Controls.Add(btnVoidRefund);
            panel5.Visible = false;
            btnVoidRefund.BringToFront();
            btnVoidRefund.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            LayoutHeader();

            lblTotal.Font = new Font(
                "Segoe UI",
                18F,
                FontStyle.Bold);
            lblTotal.ForeColor = UiTheme.Maroon;
            lblTotal.BackColor = Color.White;
            lblTotal.Padding = new Padding(0, 0, 8, 0);

            btnCheckout.Text = "CHECKOUT";
            UiTheme.StyleButton(btnCheckout);

            btnClear.Text = "Void Order";
            UiTheme.StyleDeleteButton(btnClear);

            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.GridColor = UiTheme.Border;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;
            dataGridView1.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.ColumnHeadersHeight = 38;
            dataGridView1.RowTemplate.Height = 40;

            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor =
                UiTheme.Maroon;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9.5F, FontStyle.Bold);

            dataGridView1.DefaultCellStyle.Font =
                new Font("Segoe UI", 11F);
            dataGridView1.DefaultCellStyle.BackColor = Color.White;
            dataGridView1.DefaultCellStyle.ForeColor = UiTheme.Black;
            dataGridView1.DefaultCellStyle.SelectionBackColor =
                UiTheme.LightMaroon;
            dataGridView1.DefaultCellStyle.SelectionForeColor =
                UiTheme.Black;
        }

        private void LayoutHeader()
        {
            _returnButton.Location = new Point(
                20,
                (panel1.Height - _returnButton.Height) / 2);

            label1.Location = new Point(
                _returnButton.Right + 24,
                (panel1.Height - label1.Height) / 2);

            tbSearch.Location = new Point(
                label1.Right + 10,
                (panel1.Height - tbSearch.Height) / 2);

            btnSearch.Location = new Point(
                tbSearch.Right + 10,
                (panel1.Height - btnSearch.Height) / 2);

            btnVoidRefund.Location = new Point(
                panel1.ClientSize.Width - btnVoidRefund.Width - 20,
                (panel1.Height - btnVoidRefund.Height) / 2);

            if (tbBarcode != null)
            {
                lblBarcode.Location = new Point(
                    btnSearch.Right + 28,
                    (panel1.Height - lblBarcode.Height) / 2);

                tbBarcode.Location = new Point(
                    lblBarcode.Right + 8,
                    (panel1.Height - tbBarcode.Height) / 2);

                int statusLeft = tbBarcode.Right + 12;
                int statusRight = btnVoidRefund.Left - 12;

                lblScanStatus.Location = new Point(
                    statusLeft,
                    (panel1.Height - lblScanStatus.Height) / 2);
                lblScanStatus.Width = Math.Max(0, statusRight - statusLeft);
            }
        }

        // ---------- + / - / Void Item buttons above the total ----------
        private void ConfigureCartTools()
        {
            TableLayoutPanel tools = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 54,
                ColumnCount = 3,
                RowCount = 1,
                Padding = new Padding(0, 0, 0, 6),
                BackColor = Color.White
            };
            tools.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            tools.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            tools.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
            tools.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            btnQtyMinus = new Button { Text = "\u2212", Dock = DockStyle.Fill, Margin = new Padding(0, 0, 6, 0) };
            btnQtyPlus = new Button { Text = "+", Dock = DockStyle.Fill, Margin = new Padding(0, 0, 6, 0) };
            btnVoidItem = new Button { Text = "Void Item", Dock = DockStyle.Fill, Margin = new Padding(0) };

            UiTheme.StyleModifyButton(btnQtyMinus);
            UiTheme.StyleModifyButton(btnQtyPlus);
            UiTheme.StyleDeleteButton(btnVoidItem);

            btnQtyMinus.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            btnQtyPlus.Font = new Font("Segoe UI", 18F, FontStyle.Bold);

            btnQtyMinus.Click += delegate { ChangeSelectedQuantity(-1); FocusScanner(); };
            btnQtyPlus.Click += delegate { ChangeSelectedQuantity(1); FocusScanner(); };
            btnVoidItem.Click += delegate { VoidSelectedLine(); FocusScanner(); };

            // The designer never connected this button to anything, so hook it up here.
            btnClear.Click += btnClear_Click;

            tools.Controls.Add(btnQtyMinus, 0, 0);
            tools.Controls.Add(btnQtyPlus, 1, 0);
            tools.Controls.Add(btnVoidItem, 2, 0);

            panel4.Height += 54;
            panel4.Controls.Add(tools);
        }

        // ---------- Barcode input ----------
        private void ConfigureBarcode()
        {
            lblBarcode = new Label
            {
                Text = "Scan barcode",
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold)
            };

            tbBarcode = new TextBox
            {
                Width = 220,
                Font = new Font("Segoe UI", 11F),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ForeColor = Color.Black
            };

            lblScanStatus = new Label
            {
                AutoSize = false,
                Height = 24,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Text = "Ready: scan or type a code, then Enter (F3)"
            };

            panel1.Controls.Add(lblBarcode);
            panel1.Controls.Add(tbBarcode);
            panel1.Controls.Add(lblScanStatus);

            _scanner = new BarcodeScanner(this, tbBarcode);
            _scanner.Scanned += HandleScan;

            Shown += delegate { FocusScanner(); };

            LayoutHeader();
        }

        private void FocusScanner()
        {
            if (_scanner != null) _scanner.Focus();
        }

        private void HandleScan(string code)
        {
            try
            {
                Product product = _productManager.FindByScan(code);

                if (product == null)
                {
                    ScanFeedback("\u2716 No product found for \"" + code + "\"", false);
                    return;
                }

                if (product.StockQuantity <= 0)
                {
                    ScanFeedback("\u2716 " + product.Name + " is out of stock", false);
                    return;
                }

                if (AddProductToCart(product))
                {
                    ScanFeedback("\u2714 Added " + product.Name, true);
                }
                else
                {
                    FocusScanner();
                }
            }
            catch (Exception ex)
            {
                ScanFeedback("\u2716 Scan failed: " + ex.Message, false);
            }
        }

        private void ScanFeedback(string text, bool success)
        {
            lblScanStatus.Text = text;
            lblScanStatus.ForeColor = success
                ? Color.FromArgb(200, 255, 200)
                : Color.FromArgb(255, 214, 102);

            if (!success) SystemSounds.Beep.Play();

            FocusScanner();
        }

        private void panel1_Resize(object sender, EventArgs e)
        {
            LayoutHeader();
        }

        private void frmPOS_Load(object sender, EventArgs e)
        {
            _selectedCategoryId = null;

            LoadProducts(string.Empty);
            LoadCategories();
            UpdateTotal();
        }

        private void LoadCategories()
        {
            flowLayoutPanel1.Controls.Clear();

            AddCategoryButton(
                "All Products",
                null);

            try
            {
                List<ProductCategory> categories =
                    _productManager.GetCategories();

                HashSet<int> categoryIds =
                    new HashSet<int>();

                foreach (ProductCategory category in categories)
                {
                    if (category == null ||
                        category.CategoryId <= 0 ||
                        string.IsNullOrWhiteSpace(
                            category.CategoryName) ||
                        !categoryIds.Add(category.CategoryId))
                    {
                        continue;
                    }

                    AddCategoryButton(
                        category.CategoryName.Trim(),
                        category.CategoryId);
                }

                // Fallback: create filters from the categories
                // attached to the loaded products.
                foreach (Product product in _products)
                {
                    if (product.CategoryId <= 0 ||
                        string.IsNullOrWhiteSpace(
                            product.CategoryName) ||
                        !categoryIds.Add(product.CategoryId))
                    {
                        continue;
                    }

                    AddCategoryButton(
                        product.CategoryName.Trim(),
                        product.CategoryId);
                }

                HighlightCategory();
                flowLayoutPanel1.PerformLayout();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Categories could not be loaded.\n\n" +
                    ex.Message,
                    "Category error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void AddCategoryButton(
            string text,
            int? categoryId)
        {
            Button categoryButton = new Button
            {
                Text = text,
                Width = 150,
                Height = 38,
                Margin = new Padding(0, 12, 8, 12),
                Tag = categoryId
            };

            UiTheme.StyleCategoryButton(categoryButton, false);

            categoryButton.Click += delegate
            {
                _selectedCategoryId = categoryId;
                HighlightCategory();
                DisplayProducts();
            };

            flowLayoutPanel1.Controls.Add(categoryButton);
        }

        private void HighlightCategory()
        {
            foreach (Control control in flowLayoutPanel1.Controls)
            {
                Button button = control as Button;

                if (button == null)
                {
                    continue;
                }

                bool selected;

                if (_selectedCategoryId.HasValue)
                {
                    selected = button.Tag is int &&
                               (int)button.Tag == _selectedCategoryId.Value;
                }
                else
                {
                    selected = button.Tag == null;
                }

                UiTheme.StyleCategoryButton(button, selected);
            }
        }

        private void LoadProducts(string searchText)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchText))
                {
                    _products = _productManager.GetAll();
                }
                else
                {
                    _products = _productManager.Search(searchText);
                }

                DisplayProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Products could not be loaded from the database.\n\n" +
                    ex.Message,
                    "Database error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DisplayProducts()
        {
            flowLayoutPanel2.Controls.Clear();

            foreach (Product product in _products)
            {
                if (_selectedCategoryId.HasValue &&
                    product.CategoryId != _selectedCategoryId.Value)
                {
                    continue;
                }

                bool outOfStock = product.StockQuantity <= 0;

                Button productButton = new Button
                {
                    Width = 190,
                    Height = 100,
                    Margin = new Padding(8),
                    Tag = product,
                    Enabled = !outOfStock,
                    Text = outOfStock
                        ? product.Name +
                          Environment.NewLine +
                          "OUT OF STOCK"
                        : product.Name +
                          Environment.NewLine +
                          "₱" + product.UnitPrice.ToString("N2") +
                          Environment.NewLine +
                          "Stock: " + product.StockQuantity
                };

                UiTheme.StyleProductTile(
                    productButton,
                    product.IsLowStock,
                    outOfStock);

                if (!outOfStock)
                {
                    productButton.Click += productButton_Click;
                }

                flowLayoutPanel2.Controls.Add(productButton);
            }
        }

        private void productButton_Click(
            object sender,
            EventArgs e)
        {
            Button productButton = (Button)sender;
            Product product = (Product)productButton.Tag;

            AddProductToCart(product);
        }

        private bool AddProductToCart(Product product)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                Product inCart = row.Tag as Product;

                if (inCart == null ||
                    inCart.ProductId != product.ProductId)
                {
                    continue;
                }

                int quantity =
                    Convert.ToInt32(row.Cells["Quantity"].Value) + 1;

                if (quantity > product.StockQuantity)
                {
                    ShowNotEnoughStock(product);
                    return false;
                }

                SetRowQuantity(row, quantity);
                UpdateTotal();
                return true;
            }

            int rowIndex = dataGridView1.Rows.Add(
                product.Name,
                1,
                product.UnitPrice,
                product.UnitPrice);

            dataGridView1.Rows[rowIndex].Tag = product;
            dataGridView1.CurrentCell =
                dataGridView1.Rows[rowIndex].Cells[0];

            UpdateTotal();
            return true;
        }

        private void SetRowQuantity(
            DataGridViewRow row,
            int quantity)
        {
            Product product = (Product)row.Tag;

            row.Cells["Quantity"].Value = quantity;
            row.Cells["Total"].Value = quantity * product.UnitPrice;
        }

        private void ChangeSelectedQuantity(int change)
        {
            if (dataGridView1.CurrentRow == null)
            {
                return;
            }

            DataGridViewRow row = dataGridView1.CurrentRow;
            Product product = (Product)row.Tag;

            int quantity =
                Convert.ToInt32(row.Cells["Quantity"].Value) + change;

            if (quantity <= 0)
            {
                dataGridView1.Rows.Remove(row);
            }
            else if (quantity > product.StockQuantity)
            {
                ShowNotEnoughStock(product);
                return;
            }
            else
            {
                SetRowQuantity(row, quantity);
            }

            UpdateTotal();
        }

        // Void Item: take one line out of the order that is being built (nothing is charged yet).
        private void VoidSelectedLine()
        {
            DataGridViewRow row = dataGridView1.CurrentRow;

            if (row == null)
            {
                MessageBox.Show(
                    "Select an item in the cart first.",
                    "Void Item",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(
                    "Void " + row.Cells["Product"].Value + " x" + row.Cells["Quantity"].Value +
                    " from this order?",
                    "Void Item",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            dataGridView1.Rows.Remove(row);
            UpdateTotal();
        }

        // Void Order: cancel the whole order that is being built, without leaving the POS.
        private void VoidOrder()
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show(
                    "There is no order to void.",
                    "Void Order",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(
                    "Void the whole order (" + dataGridView1.Rows.Count + " item(s), " +
                    lblTotal.Text.Replace("TOTAL", "total").Replace("  ", " ") + ")?\n" +
                    "Nothing has been charged yet, so the cart will just be emptied.",
                    "Void Order",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            dataGridView1.Rows.Clear();
            UpdateTotal();
            ScanFeedback("Order voided. Ready for the next customer.", true);
        }

        private void ShowNotEnoughStock(Product product)
        {
            MessageBox.Show(
                product.Name + ": only " +
                product.StockQuantity + " in stock.",
                "Not enough stock",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private decimal GetTotal()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                total += Convert.ToDecimal(row.Cells["Total"].Value);
            }

            return total;
        }

        private void UpdateTotal()
        {
            lblTotal.Text = "TOTAL  ₱" + GetTotal().ToString("N2");
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadProducts(tbSearch.Text.Trim());
        }

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            LoadProducts(tbSearch.Text.Trim());
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show(
                    "The cart is empty.",
                    "Checkout",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            Transaction transaction = new Transaction
            {
                CashierId = Session.CurrentUser == null
                    ? 0
                    : Session.CurrentUser.UserId,
                TransactionDate = DateTime.Now
            };

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                Product product = row.Tag as Product;

                if (product == null)
                {
                    continue;
                }

                int quantity =
                    Convert.ToInt32(row.Cells["Quantity"].Value);

                transaction.Items.Add(new TransactionItem
                {
                    ProductId = product.ProductId,
                    ProductName = product.Name,
                    Quantity = quantity,
                    UnitPrice = product.UnitPrice,
                    CostPrice = product.CostPrice
                });
            }

            using (frmPaymentPOS paymentForm =
                new frmPaymentPOS(transaction))
            {
                if (paymentForm.ShowDialog(this) == DialogResult.OK)
                {
                    dataGridView1.Rows.Clear();
                    UpdateTotal();

                    // Stock changed, so reload the product list.
                    LoadProducts(tbSearch.Text.Trim());
                    FocusScanner();
                }
            }
        }

        // "Refund" button: refunds an already paid receipt (needs an admin approval).
        private void btnVoidRefund_Click(object sender, EventArgs e)
        {
            using (frmRefundVoidTransaction refund =
                new frmRefundVoidTransaction())
            {
                if (refund.ShowDialog(this) == DialogResult.OK)
                {
                    // Refunded items went back into stock.
                    LoadProducts(tbSearch.Text.Trim());
                }
            }

            FocusScanner();
        }

        // "Void Order" button (was Clear Cart).
        private void btnClear_Click(object sender, EventArgs e)
        {
            VoidOrder();
            FocusScanner();
        }

        private void frmPOS_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F2)
            {
                btnCheckout.PerformClick();
                e.Handled = true;
                return;
            }

            if (e.KeyCode == Keys.F3)
            {
                FocusScanner();
                e.Handled = true;
                return;
            }

            if (tbSearch.Focused || tbBarcode.Focused)
            {
                return;
            }

            if (e.KeyCode == Keys.Delete)
            {
                VoidSelectedLine();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Add || e.KeyCode == Keys.Oemplus)
            {
                ChangeSelectedQuantity(1);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Subtract || e.KeyCode == Keys.OemMinus)
            {
                ChangeSelectedQuantity(-1);
                e.Handled = true;
            }
        }
    }
}