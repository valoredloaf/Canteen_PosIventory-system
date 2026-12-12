using System;
using System.Linq;
using System.Windows.Forms;
using Canteen_PosIventory_system.UI;

namespace Canteen_PosIventory_system
{
    public partial class ucTransaction : UserControl
    {
        public ucTransaction()
        {
            InitializeComponent();
            ApplyUiStyle();
        }

        private void ApplyUiStyle()
        {
            var controls = UiTheme.All(this).ToList();

            var filters = UiTheme.Row(
                UiTheme.Field("Date", controls.OfType<DateTimePicker>().First(), 150),
                UiTheme.Field("Search receipt or cashier", controls.OfType<TextBox>().First(), 260),
                UiTheme.Field("Status or payment", controls.OfType<ComboBox>().First(), 190),
                UiTheme.FindButton(this, "Search"),
                UiTheme.FindButton(this, "Reset"));

            var actions = UiTheme.Row(
                FlowDirection.RightToLeft,
                UiTheme.FindButton(this, "Void"),
                UiTheme.FindButton(this, "View"));

            UiTheme.BuildPage(this, "Transaction History", new Control[] { filters },
                controls.OfType<DataGridView>().First(), actions);
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }
    }
}