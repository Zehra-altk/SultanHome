using SultanHome.Shared;
using SultanHome.Tools;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SultanHome.WinUI
{
    public partial class CartItemControl : UserControl
    {
        public CartItemControl(CartItem ci)
        {
            InitializeComponent();
            choosedCartItem = ci;
        }

        CartItem choosedCartItem;

        public delegate void ShoppingCartChangedEventHandler();
        public event ShoppingCartChangedEventHandler ShoppingCartChanged;

        public delegate void QuantityChangedEventHandler();
        public event QuantityChangedEventHandler QuantityChanged;

        private void CartItemControl_Load(object sender, EventArgs e)
        {
            lblProductName.Text = choosedCartItem.ProductName;
            lblDescription.Text = choosedCartItem.Description;
            nudQuantity.Value = choosedCartItem.Quantity;
            lblSalesPrice.Text = choosedCartItem.SalesPrice.ToString("C2");
            lblProductTotal.Text = choosedCartItem.ProductTotal.ToString("C2");
            pbxProductImage.Image = Image.FromFile(FileServer.GetProductFilePath(choosedCartItem.ProductId));
        }

        private void nudQuantity_ValueChanged(object sender, EventArgs e)
        {
            choosedCartItem.Quantity = (int)nudQuantity.Value;
            lblProductTotal.Text = choosedCartItem.ProductTotal.ToString("C2");
            QuantityChanged.Invoke();
        }

        private void btnRemoveCartItem_Click(object sender, EventArgs e)
        {
            ShoppingCart.RemoveItem(choosedCartItem.ProductId);
            ShoppingCartChanged.Invoke();
        }
    }
}
