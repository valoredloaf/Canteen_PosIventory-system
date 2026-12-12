using System;
using System.Linq;
using System.Windows.Forms;
using Canteen_PosIventory_system.UI;

namespace Canteen_PosIventory_system
{
    public partial class ucViewSupplier : UserControl
    {
        public ucViewSupplier()
        {
            InitializeComponent();
            ApplyUiStyle();
        }

        private void ApplyUiStyle()
        {
            var grid = UiTheme.All(this).OfType<DataGridView>().First();
            var address = UiTheme.FindInput(this, "Address");

            var search = UiTheme.Row(
                UiTheme.Field("Search", UiTheme.FindInput(this, "Search"), 360),
                UiTheme.FindButton(this, "Search"));

            var details = UiTheme.Row(
                UiTheme.Field("Name", UiTheme.FindInput(this, "Name"), 200),
                UiTheme.Field("Contact", UiTheme.FindInput(this, "Contact"), 160),
                UiTheme.Field("Email", UiTheme.FindInput(this, "Email"), 220),
                UiTheme.Field("Address", address, 280),
                UiTheme.FindButton(this, "Clear"));

            var actions = UiTheme.Row(
                UiTheme.FindButton(this, "Add"),
                UiTheme.FindButton(this, "Edit"),
                UiTheme.FindButton(this, "Delete"));

            UiTheme.BuildPage(this, "Suppliers", new Control[] { search, details, actions }, grid);
        }

        private void label6_Click(object sender, EventArgs e)
        {
        }

        private void btnAddSupplier_Click(object sender, EventArgs e)
        {
            var addSupplier = new frmAddSupplier();
            addSupplier.Show();
        }
    }
}