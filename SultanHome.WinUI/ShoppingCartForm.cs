using SultanHome.Entity;
using SultanHome.Service;
using SultanHome.Shared;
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
    public partial class ShoppingCartForm : Form
    {
        public ShoppingCartForm()
        {
            InitializeComponent();
        }

        private void LoadShoppingCartItems()
        {
            flpCartItems.Controls.Clear();
            foreach (CartItem ci in ShoppingCart.Items)
            {
                CartItemControl ctrl = new CartItemControl(ci);
                ctrl.ShoppingCartChanged += CartItemControl_ShoppingCartChanged;
                ctrl.QuantityChanged += CartItemControl_QuantityChanged;

                flpCartItems.Controls.Add(ctrl);
            }
            lblShoppingCartTotal.Text = ShoppingCart.ShoppingCartTotal.ToString("C2");
            lblPaymentTotal.Text = ShoppingCart.ShoppingCartTotal.ToString("C2");
        }

        private void CartItemControl_QuantityChanged()
        {
            lblShoppingCartTotal.Text = ShoppingCart.ShoppingCartTotal.ToString("C2");
            lblPaymentTotal.Text = ShoppingCart.ShoppingCartTotal.ToString("C2");
        }

        private void CartItemControl_ShoppingCartChanged()
        {
            LoadShoppingCartItems();
        }

        private void ShoppingCartForm_Load(object sender, EventArgs e)
        {
            LoadShoppingCartItems();
            cmbCustomer.DataSource = CustomerService.Instance.GetAll();
            cmbCustomer.DisplayMember = "FullName";
            cmbCustomer.ValueMember = "Id";
            cmbCustomer.SelectedIndex = -1;
        }

        private void ShoppingCartForm_Activated(object sender, EventArgs e)
        {
            LoadShoppingCartItems();
        }

        private void btnCompleteOrder_Click(object sender, EventArgs e)
        {
            if (cmbCustomer.SelectedValue is null)
            {
                MessageBox.Show("Lütfen müşteri seçimi yapınız!");
                return;
            }
            if (ShoppingCart.Items.Any())
            {
                Order ord = new Order();
                ord.CustomerId = (int)cmbCustomer.SelectedValue;
                ord.TotalAmount = ShoppingCart.ShoppingCartTotal;

                List<OrderDetail> detailList = new List<OrderDetail>();
                foreach (CartItem ci in ShoppingCart.Items)
                {
                    OrderDetail detail = new OrderDetail();
                    detail.ProductId = ci.ProductId;
                    detail.Quantity = ci.Quantity;
                    detailList.Add(detail);
                }

                bool sonuc = OrderService.Instance.CompleteOrder(ord, detailList);               
                if (sonuc)
                {
                    MessageBox.Show("Sipariş başarıyla tamamlandı.");
                    ShoppingCart.Items.Clear();
                    LoadShoppingCartItems();
                }
                else
                    MessageBox.Show("Sipariş tamamlanırken bir hata oluştu.");
            }
            else
                MessageBox.Show("Sepetinizde ürün bulunmamaktadır.");
        }
    }
}
