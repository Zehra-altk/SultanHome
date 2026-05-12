using SultanHome.DataAccess;
using SultanHome.Service;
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
    public partial class OrderHistoryForm : Form
    {
        public OrderHistoryForm()
        {
            InitializeComponent();
        }

        private void OrderHistoryForm_Load(object sender, EventArgs e)
        {
            dgvOrders.DataSource = OrderService.Instance.GetOrders();
        }

        private void dgvOrders_SelectionChanged(object sender, EventArgs e)
        {
            if(dgvOrders.CurrentRow != null)
            {
                int orderId = (int)dgvOrders.CurrentRow.Cells["Id"].Value;
                dgvOrderHistory.DataSource = OrderDetailService.Instance.GetOrderDetail(orderId);
            }
        }
    }
}
