using SultanHome.Entity;
using SultanHome.Service;

namespace SultanHome.WinUI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAyarlar_Click(object sender, EventArgs e)
        {
            ManagementForm mf = new();
            mf.ShowDialog();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            //flpProducts.Controls.Clear();
            List<Product> products = ProductService.Instance.GetAll();
            foreach (Product prd in products)
            {
                ProductControl? oldPc = flpProducts.Controls.Cast<ProductControl>().ToList().FirstOrDefault(x => x.choosedProduct.Id == prd.Id);
                if (oldPc is null)
                {
                    ProductControl pc = new ProductControl(prd);
                    flpProducts.Controls.Add(pc);
                }
                else
                {
                    //db'den gelen prd nesnesine karþýlýk bir ProductControl
                    //zaten daha önceden oluþturulup flp'ye eklenmiþ demektir.
                    //Bu durumda flp'ye eklenmiþ olan ProductControl içindeki
                    //choosedProduct nesnesini db'den gelen prd nesnesini karþýlaþtýrýlýr ve deðiþiklik varsa yine yenisi oluþturularak flp'ye bu eklenir.
                }
            }
        }

        private void btnSepetim_Click(object sender, EventArgs e)
        {
            ShoppingCartForm scf = new();
            scf.Show();
        }
    }
}
