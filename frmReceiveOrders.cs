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
    /// <summary>
    /// Lists pending purchase orders. "Mark as Received" adds the ordered items to stock.
    /// Built in code (no designer file).
    /// </summary>
    public class frmReceiveOrders : Form
    {
        private class OrderRow
        {
            public int PurchaseOrderId { get; set; }
            [System.ComponentModel.DisplayName("PO No.")]
            public string PoNumber { get; set; }
            public string Supplier { get; set; }
            public string Date { get; set; }
            public string Items { get; set; }
            public string Total { get; set; }
        }

        private readonly InventoryManager _inventory = new InventoryManager(
            new StockRepository(), new ProductRepository(), new PurchaseOrderRepository());
        private readonly SupplierManager _suppliers = new SupplierManager(new SupplierRepository());

        private readonly DataGridView _grid = new DataGridView();
        private readonly Button _btnReceive = new Button { Text = "Mark as Received", Width = 170, Height = 38 };
        private readonly Button _btnClose = new Button { Text = "Close", Width = 100, Height = 38 };

        public frmReceiveOrders()
        {
            Text = "Receive Purchase Orders";
            ClientSize = new Size(820, 440);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;

            Label title = new Label
            {
                Text = "Pending Purchase Orders",
                Dock = DockStyle.Top,
                Height = 48,
                BackColor = UiTheme.Maroon,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0)
            };

            Panel bottom = new Panel { Dock = DockStyle.Bottom, Height = 58, BackColor = Color.White };
            _btnReceive.Location = new Point(12, 10);
            _btnClose.Location = new Point(194, 10);
            bottom.Controls.Add(_btnReceive);
            bottom.Controls.Add(_btnClose);

            _grid.Dock = DockStyle.Fill;
            _grid.ReadOnly = true;
            _grid.AllowUserToAddRows = false;
            _grid.MultiSelect = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            UiTheme.StyleGrid(_grid);
            _grid.DataBindingComplete += (s, e) =>
            {
                if (_grid.Columns.Contains("PurchaseOrderId"))
                    _grid.Columns["PurchaseOrderId"].Visible = false;
            };

            // Fill first, then the top/bottom bars, so the grid takes the remaining space.
            Controls.Add(_grid);
            Controls.Add(bottom);
            Controls.Add(title);

            UiTheme.StyleCreateButton(_btnReceive);
            UiTheme.StyleProceedButton(_btnClose);

            _btnReceive.Click += btnReceive_Click;
            _btnClose.Click += delegate { Close(); };
            Load += delegate { LoadOrders(); };
        }

        private void LoadOrders()
        {
            try
            {
                Dictionary<int, string> names = _suppliers.GetAll()
                    .ToDictionary(s => s.SupplierId, s => s.Name);

                _grid.DataSource = _inventory.GetPendingOrders().Select(o => new OrderRow
                {
                    PurchaseOrderId = o.PurchaseOrderId,
                    PoNumber = o.PoNumber,
                    Supplier = names.ContainsKey(o.SupplierId) ? names[o.SupplierId] : "?",
                    Date = o.OrderDate.ToString("yyyy-MM-dd HH:mm"),
                    Items = string.Join(", ", o.Items.Select(i => i.ProductName + " x" + i.Quantity)),
                    Total = "₱" + o.Items.Sum(i => i.Quantity * i.UnitCost).ToString("N2")
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load orders. Make sure MySQL is running.\n\n" + ex.Message,
                    "Purchase Orders", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReceive_Click(object sender, EventArgs e)
        {
            OrderRow row = _grid.CurrentRow == null ? null : _grid.CurrentRow.DataBoundItem as OrderRow;
            if (row == null)
            {
                MessageBox.Show("Select an order first.", "Purchase Orders",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(
                    "Mark " + row.PoNumber + " as received?\nThe items will be added to stock.",
                    "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _inventory.ReceiveOrder(row.PurchaseOrderId, Session.CurrentUser);
                MessageBox.Show(row.PoNumber + " received. Stock updated.", "Purchase Orders",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadOrders();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Purchase Orders", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save. Make sure MySQL is running.\n\n" + ex.Message,
                    "Purchase Orders", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
