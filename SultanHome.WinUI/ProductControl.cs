using SultanHome.Entity;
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
    public partial class ProductControl : UserControl
    {
        public ProductControl(Product prd)
        {
            InitializeComponent();
            choosedProduct = prd;
        }

        public Product choosedProduct;

        private void ProductControl_Load(object sender, EventArgs e)
        {
            lblProductName.Text = choosedProduct.Name;
            btnAddBasket.Text = choosedProduct.SalesPrice.ToString("C2");
            
            pbxProductImage.Image = Image.FromFile(FileServer.GetProductFilePath(choosedProduct.Id));
        }

        private void ProductControl_MouseEnter(object sender, EventArgs e)
        {
            this.BorderStyle = BorderStyle.Fixed3D;
        }

        private void ProductControl_MouseLeave(object sender, EventArgs e)
        {
            this.BorderStyle = BorderStyle.FixedSingle;
        }

        private void btnShowDescription_Click(object sender, EventArgs e)
        {
            MessageBox.Show(choosedProduct.Description, "BİLGİ", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnAddBasket_Click(object sender, EventArgs e)
        {
            ShoppingCart.AddToCart(new CartItem()
            {
                ProductId = choosedProduct.Id,
                ProductName = choosedProduct.Name,
                Description = choosedProduct.Description,
                SalesPrice = choosedProduct.SalesPrice,
            });
        }
    }
}
