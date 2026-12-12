using System;
using System.Linq;
using System.Windows.Forms;
using Canteen_PosIventory_system.UI;

namespace Canteen_PosIventory_system
{
    public partial class ucPurchaseSupply : UserControl
    {
        public ucPurchaseSupply()
        {
            InitializeComponent();
            ApplyUiStyle();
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
                UiTheme.FindButton(this, "Add"));

            var actions = UiTheme.Row(
                FlowDirection.RightToLeft,
                UiTheme.FindButton(this, "Save"),
                UiTheme.FindButton(this, "Cancel"),
                UiTheme.FindButton(this, "Clear"));

            UiTheme.BuildPage(this, "Purchase Supply", new Control[] { order, item }, grid, actions);
        }
    }
}