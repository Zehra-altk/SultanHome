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
    public partial class ManagementForm : Form
    {
        public ManagementForm()
        {
            InitializeComponent();
        }

        ProductManagementForm pmf;

        OrderHistoryForm OrderHistoryForm;

        private void productsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (pmf == null || pmf.IsDisposed)
                pmf = new ProductManagementForm();
            pmf.MdiParent = this;
            pmf.Show();
        }

        private void ordersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (OrderHistoryForm == null || OrderHistoryForm.IsDisposed)
                OrderHistoryForm = new OrderHistoryForm();
            OrderHistoryForm.MdiParent = this;
            OrderHistoryForm.Show();
        }
    }
}
