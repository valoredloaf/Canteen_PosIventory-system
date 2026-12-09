using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Canteen_PosIventory_system.Security;

namespace Canteen_PosIventory_system
{
    public partial class UCProduct : UserControl
    {
        public UCProduct()
        {
            InitializeComponent();

            if (Session.CurrentUser != null &&
                Session.CurrentUser.RoleName == "Cashier")
            {
                panel5.Visible = false;
            }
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
    }
}
