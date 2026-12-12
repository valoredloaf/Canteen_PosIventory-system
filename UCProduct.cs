using System;
using System.Linq;
using System.Windows.Forms;
using Canteen_PosIventory_system.Security;
using Canteen_PosIventory_system.UI;

namespace Canteen_PosIventory_system
{
    public partial class UCProduct : UserControl
    {
        public UCProduct()
        {
            InitializeComponent();
            ApplyUiStyle();

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
        }

        private void UCProduct_Load(object sender, EventArgs e)
        {
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            var addProduct = new frmAddProduct();
            addProduct.Show();
        }

        private void btnModifyCategory_Click(object sender, EventArgs e)
        {
            var modifyCategory = new frmCategory();
            modifyCategory.Show();
        }

        private void ApplyUiStyle()
        {
            bool isCashier = Session.CurrentUser != null &&
                             Session.CurrentUser.RoleName == "Cashier";

            var restricted = new Control[]
                {
                    btnSearchProduct, btnModifyCategory,
                    btnAddProduct, btnEditProduct, btnDeleteProduct
                }
                .Where(c => isCashier && panel5.Contains(c))
                .ToList();

            var toolbar = UiTheme.Row(
                UiTheme.Field("Search product", tbSearchProduct, 360),
                btnSearchProduct,
                btnModifyCategory);

            var actions = UiTheme.Row(
                FlowDirection.RightToLeft,
                btnDeleteProduct,
                btnEditProduct,
                btnAddProduct);

            UiTheme.BuildPage(this, "Product Inventory", new Control[] { toolbar }, dataGridView1, actions);

            restricted.ForEach(c => c.Visible = false);
        }
    }
}