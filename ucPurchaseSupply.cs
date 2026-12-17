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
    public partial class ucPurchaseSupply : UserControl
    {
        private class LineRow
        {
            public string Product { get; set; }
            public int Quantity { get; set; }
            [System.ComponentModel.DisplayName("Unit Cost")]
            public string UnitCost { get; set; }
            public string Total { get; set; }
        }

        private readonly InventoryManager _inventory = new InventoryManager(
            new StockRepository(), new ProductRepository(), new PurchaseOrderRepository());
        private readonly ProductManager _products = new ProductManager(new ProductRepository());
        private readonly SupplierManager _suppliers = new SupplierManager(new SupplierRepository());

        // The order being built (not saved until Save is pressed).
        private readonly List<PurchaseOrderItem> _lines = new List<PurchaseOrderItem>();

        private Button _btnLowStock;
        private Button _btnReceive;

        // Products can only be ordered from the supplier they belong to ("Other" = outside sources).
        private List<Product> _allProducts = new List<Product>();
        private bool _loadingSuppliers;
        private int _lastSupplierIndex = -1;

        public ucPurchaseSupply()
        {
            InitializeComponent();

            _btnLowStock = new Button { Text = "Fill from low stock", Width = 170, Height = 36 };
            _btnReceive = new Button { Text = "Receive orders", Width = 150, Height = 36 };

            ApplyUiStyle();

            cbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            cbProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            dtPurchase.ReadOnly = true;
            dtPurchase.Text = DateTime.Today.ToString("yyyy-MM-dd");

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            cbProduct.SelectedIndexChanged += cbProduct_SelectedIndexChanged;
            cbSupplier.SelectedIndexChanged += cbSupplier_SelectedIndexChanged;
            btnAddPurchase.Click += btnAddPurchase_Click;
            btnClearPurchase.Click += delegate { ClearLines(); };
            btnCancelPurchase.Click += delegate { ClearLines(); tbQuantity.Clear(); };
            btnSavePurchase.Click += btnSavePurchase_Click;
            _btnLowStock.Click += btnLowStock_Click;
            _btnReceive.Click += btnReceive_Click;
            dataGridView1.KeyDown += dataGridView1_KeyDown;

            bool isAdmin = Session.CurrentUser != null && Session.CurrentUser.CanManageInventory;
            btnAddPurchase.Enabled = isAdmin;
            btnSavePurchase.Enabled = isAdmin;
            _btnLowStock.Enabled = isAdmin;
            _btnReceive.Enabled = isAdmin;

            Load += ucPurchaseSupply_Load;
        }

        private void ucPurchaseSupply_Load(object sender, EventArgs e)
        {
            if (System.ComponentModel.LicenseManager.UsageMode ==
                System.ComponentModel.LicenseUsageMode.Designtime) return;

            try
            {
                _loadingSuppliers = true;
                cbSupplier.DisplayMember = "Name";
                cbSupplier.DataSource = _suppliers.GetAllOtherLast();
                _loadingSuppliers = false;

                _allProducts = _products.GetAll();
                cbProduct.DisplayMember = "Name";

                _lastSupplierIndex = cbSupplier.SelectedIndex;
                FillProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load suppliers/products. Make sure MySQL is running.\n\n" + ex.Message,
                    "Purchase Supply", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static bool BelongsTo(Product product, Supplier supplier)
        {
            return product.SupplierId == supplier.SupplierId ||
                   (product.SupplierId == 0 && SupplierManager.IsOther(supplier));
        }

        // Only the chosen supplier's products can be ordered.
        private void FillProducts()
        {
            Supplier supplier = cbSupplier.SelectedItem as Supplier;

            List<Product> list = supplier == null
                ? new List<Product>()
                : _allProducts.Where(p => BelongsTo(p, supplier)).ToList();

            cbProduct.DataSource = null;
            cbProduct.DisplayMember = "Name";
            cbProduct.DataSource = list;

            if (list.Count == 0) tbCost.Clear();
        }

        private void cbSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loadingSuppliers) return;

            if (_lines.Count > 0 &&
                MessageBox.Show(
                    "Changing the supplier clears the order you are building. Continue?",
                    "Purchase Supply", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                _loadingSuppliers = true;
                cbSupplier.SelectedIndex = _lastSupplierIndex;
                _loadingSuppliers = false;
                return;
            }

            _lastSupplierIndex = cbSupplier.SelectedIndex;
            ClearLines();
            FillProducts();
        }

        private void cbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            Product product = cbProduct.SelectedItem as Product;
            if (product != null) tbCost.Text = product.CostPrice.ToString("0.00");
        }

        private void btnAddPurchase_Click(object sender, EventArgs e)
        {
            Product product = cbProduct.SelectedItem as Product;
            int quantity;
            decimal cost;

            if (product == null)
            {
                MessageBox.Show(
                    "Choose a product.\n\nEach supplier only lists the products assigned to it. " +
                    "To change a product's supplier, use Inventory > Edit.",
                    "Purchase Supply", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(tbQuantity.Text, out quantity) || quantity <= 0)
            {
                MessageBox.Show("Quantity must be a whole number above zero.", "Purchase Supply",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(tbCost.Text, out cost) || cost < 0)
            {
                MessageBox.Show("Cost must be a number.", "Purchase Supply",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PurchaseOrderItem existing = _lines.FirstOrDefault(l => l.ProductId == product.ProductId);
            if (existing != null)
            {
                existing.Quantity += quantity;
                existing.UnitCost = cost;
            }
            else
            {
                _lines.Add(new PurchaseOrderItem
                {
                    ProductId = product.ProductId,
                    ProductName = product.Name,
                    Quantity = quantity,
                    UnitCost = cost
                });
            }

            tbQuantity.Clear();
            RefreshGrid();
        }

        // "Fill from low stock": uses InventoryManager.DraftPurchaseOrder (items at/below critical level).
        private void btnLowStock_Click(object sender, EventArgs e)
        {
            Supplier supplier = cbSupplier.SelectedItem as Supplier;
            if (supplier == null)
            {
                MessageBox.Show("Choose a supplier first.", "Purchase Supply",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                PurchaseOrder draft = _inventory.DraftPurchaseOrder(supplier.SupplierId, Session.CurrentUser);

                // Only this supplier's products.
                HashSet<int> allowed = new HashSet<int>(
                    _allProducts.Where(p => BelongsTo(p, supplier)).Select(p => p.ProductId));
                List<PurchaseOrderItem> items = draft.Items.Where(i => allowed.Contains(i.ProductId)).ToList();

                if (items.Count == 0)
                {
                    MessageBox.Show("No product from this supplier is low on stock.", "Purchase Supply",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                _lines.Clear();
                _lines.AddRange(items);
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load low stock items.\n\n" + ex.Message, "Purchase Supply",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSavePurchase_Click(object sender, EventArgs e)
        {
            Supplier supplier = cbSupplier.SelectedItem as Supplier;
            if (supplier == null)
            {
                MessageBox.Show("Choose a supplier.", "Purchase Supply",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_lines.Count == 0)
            {
                MessageBox.Show("Add at least one product to the order.", "Purchase Supply",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PurchaseOrder order = new PurchaseOrder
            {
                PoNumber = "PO-" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                SupplierId = supplier.SupplierId,
                CreatedById = Session.CurrentUser.UserId,
                OrderDate = DateTime.Now
            };
            order.Items.AddRange(_lines);

            try
            {
                _inventory.SavePurchaseOrder(order, Session.CurrentUser);

                MessageBox.Show(
                    order.PoNumber + " saved as Pending.\nWhen the delivery arrives, press \"Receive orders\".",
                    "Purchase Supply", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearLines();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Purchase Supply", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save. Make sure MySQL is running.\n\n" + ex.Message,
                    "Purchase Supply", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReceive_Click(object sender, EventArgs e)
        {
            using (frmReceiveOrders form = new frmReceiveOrders())
            {
                form.ShowDialog(this);
            }
        }

        // Delete key removes the selected line from the order being built.
        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Delete || dataGridView1.CurrentRow == null) return;

            int index = dataGridView1.CurrentRow.Index;
            if (index >= 0 && index < _lines.Count)
            {
                _lines.RemoveAt(index);
                RefreshGrid();
            }

            e.Handled = true;
        }

        private void ClearLines()
        {
            _lines.Clear();
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dataGridView1.DataSource = _lines.Select(l => new LineRow
            {
                Product = l.ProductName,
                Quantity = l.Quantity,
                UnitCost = "₱" + l.UnitCost.ToString("N2"),
                Total = "₱" + (l.Quantity * l.UnitCost).ToString("N2")
            }).ToList();
        }

        private void ApplyUiStyle()
        {
            var grid = UiTheme.All(this).OfType<DataGridView>().First();

            var order = UiTheme.Row(
                UiTheme.Field("Supplier", UiTheme.FindInput(this, "Supplier:"), 340),
                UiTheme.Field("Date", UiTheme.FindInput(this, "Date"), 180));

            var item = UiTheme.Row(
                UiTheme.Field("Product", UiTheme.FindInput(this, "Product"), 340),
                UiTheme.Field("Quantity", UiTheme.FindInput(this, "Quantity"), 100),
                UiTheme.Field("Cost", UiTheme.FindInput(this, "Cost"), 130),
                UiTheme.FindButton(this, "Add"),
                _btnLowStock);

            var actions = UiTheme.Row(
                FlowDirection.RightToLeft,
                UiTheme.FindButton(this, "Save"),
                UiTheme.FindButton(this, "Cancel"),
                UiTheme.FindButton(this, "Clear"),
                _btnReceive);

            UiTheme.BuildPage(this, "Purchase Supply", new Control[] { order, item }, grid, actions);

            UiTheme.StyleProceedButton(_btnLowStock);
            UiTheme.StyleModifyButton(_btnReceive);
        }
    }
}