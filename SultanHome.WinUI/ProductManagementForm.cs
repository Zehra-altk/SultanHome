using SultanHome.Entity;
using SultanHome.Service;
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
    public partial class ProductManagementForm : Form
    {
        public ProductManagementForm()
        {
            InitializeComponent();
        }

        int choosedProductId = -1;

        private void ProductManagementForm_Load(object sender, EventArgs e)
        {
            cmbCategory.DataSource = CategoryService.Instance.GetAll();
            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "Id";
            cmbCategory.SelectedIndex = -1;

            dgvProducts.DataSource = ProductService.Instance.GetAll();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Product prd = new Product() { Name = txtName.Text };
            prd.Description = txtDescription.Text;
            prd.SalesPrice = nudSalesPrice.Value;
            prd.Stock = (int)nudStock.Value;

            Category ctg = (Category)cmbCategory.SelectedItem;
            prd.CategoryId = ctg.Id;
            prd.Image = openFileDialog1.FileName;

            if (choosedProductId > 0)
            {
                //Seçili ürün var demektir update yapılacaktır
                prd.Id = choosedProductId;
                bool sonuc = ProductService.Instance.Update(prd);
                if (sonuc)
                {
                    dgvProducts.DataSource = ProductService.Instance.GetAll();
                    choosedProductId = -1;
                    MessageBox.Show("Ürün güncelleme işlemi başarılı!");
                }
                else
                {
                    MessageBox.Show("Ürün güncelleme sırasında bir hata oluştu!");
                }
            }
            else
            {
                bool sonuc = ProductService.Instance.Insert(prd);
                if (sonuc)
                {
                    dgvProducts.DataSource = ProductService.Instance.GetAll();
                    MessageBox.Show("Ürün ekleme işlemi başarılı!");
                }
                else
                {
                    MessageBox.Show("Ürün ekleme sırasında bir hata oluştu!");
                }
            }
        }

        private void pbxPicture_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Png Dosyası (.png) | *.png | Jpg Dosyası (.jpg) | *.jpg | Jpeg Dosyası (.jpeg) | *.jpeg";
            DialogResult sonuc = openFileDialog1.ShowDialog();
            if (sonuc == DialogResult.OK)
            {
                pbxPicture.Image = Image.FromFile(openFileDialog1.FileName);
            }
        }

        private void dgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvProducts.CurrentRow != null)
            {
                Product prd = (Product)dgvProducts.CurrentRow.DataBoundItem;
                choosedProductId = prd.Id;
                txtName.Text = prd.Name;
                txtDescription.Text = prd.Description;
                nudSalesPrice.Value = prd.SalesPrice;
                nudStock.Value = prd.Stock;
                cmbCategory.SelectedValue = prd.CategoryId;
                using (var s = new FileStream(FileServer.GetProductFilePath(prd.Id), FileMode.Open))
                {
                    pbxPicture.Image = Image.FromStream(s);
                }
            }
        }
    }
}
