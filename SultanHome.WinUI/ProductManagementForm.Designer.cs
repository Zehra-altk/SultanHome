namespace SultanHome.WinUI
{
    partial class ProductManagementForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            btnSave = new Button();
            pbxPicture = new PictureBox();
            cmbCategory = new ComboBox();
            nudStock = new NumericUpDown();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            nudSalesPrice = new NumericUpDown();
            label3 = new Label();
            txtDescription = new TextBox();
            label2 = new Label();
            txtName = new TextBox();
            label1 = new Label();
            dgvProducts = new DataGridView();
            openFileDialog1 = new OpenFileDialog();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbxPicture).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSalesPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnSave);
            panel1.Controls.Add(pbxPicture);
            panel1.Controls.Add(cmbCategory);
            panel1.Controls.Add(nudStock);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(nudSalesPrice);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtDescription);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtName);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(993, 131);
            panel1.TabIndex = 1;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(830, 78);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(144, 41);
            btnSave.TabIndex = 5;
            btnSave.Text = "Kaydet";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // pbxPicture
            // 
            pbxPicture.BorderStyle = BorderStyle.FixedSingle;
            pbxPicture.Location = new Point(636, 33);
            pbxPicture.Name = "pbxPicture";
            pbxPicture.Size = new Size(188, 86);
            pbxPicture.SizeMode = PictureBoxSizeMode.StretchImage;
            pbxPicture.TabIndex = 4;
            pbxPicture.TabStop = false;
            pbxPicture.Click += pbxPicture_Click;
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(428, 33);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(202, 28);
            cmbCategory.TabIndex = 4;
            // 
            // nudStock
            // 
            nudStock.Location = new Point(220, 92);
            nudStock.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            nudStock.Name = "nudStock";
            nudStock.Size = new Size(202, 27);
            nudStock.TabIndex = 3;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(636, 9);
            label6.Name = "label6";
            label6.Size = new Size(62, 20);
            label6.TabIndex = 0;
            label6.Text = "Görsel : ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(428, 8);
            label5.Name = "label5";
            label5.Size = new Size(77, 20);
            label5.TabIndex = 0;
            label5.Text = "Kategori : ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(220, 68);
            label4.Name = "label4";
            label4.Size = new Size(49, 20);
            label4.TabIndex = 0;
            label4.Text = "Stok : ";
            // 
            // nudSalesPrice
            // 
            nudSalesPrice.Location = new Point(220, 33);
            nudSalesPrice.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
            nudSalesPrice.Name = "nudSalesPrice";
            nudSalesPrice.Size = new Size(202, 27);
            nudSalesPrice.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(220, 6);
            label3.Name = "label3";
            label3.Size = new Size(51, 20);
            label3.TabIndex = 0;
            label3.Text = "Fiyat : ";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(12, 92);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(202, 27);
            txtDescription.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 69);
            label2.Name = "label2";
            label2.Size = new Size(91, 20);
            label2.TabIndex = 0;
            label2.Text = "Açıklaması : ";
            // 
            // txtName
            // 
            txtName.Location = new Point(12, 33);
            txtName.Name = "txtName";
            txtName.Size = new Size(202, 27);
            txtName.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 10);
            label1.Name = "label1";
            label1.Size = new Size(78, 20);
            label1.TabIndex = 0;
            label1.Text = "Ürün Adı : ";
            // 
            // dgvProducts
            // 
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.Location = new Point(0, 131);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersWidth = 51;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(993, 493);
            dgvProducts.TabIndex = 1;
            dgvProducts.CellDoubleClick += dgvProducts_CellDoubleClick;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // ProductManagementForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(993, 624);
            Controls.Add(dgvProducts);
            Controls.Add(panel1);
            Name = "ProductManagementForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sultan Home - Ürün Ayarları";
            Load += ProductManagementForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbxPicture).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSalesPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private DataGridView dgvProducts;
        private TextBox txtDescription;
        private Label label2;
        private TextBox txtName;
        private Label label1;
        private NumericUpDown nudStock;
        private Label label4;
        private NumericUpDown nudSalesPrice;
        private Label label3;
        private ComboBox cmbCategory;
        private Label label5;
        private Button btnSave;
        private PictureBox pbxPicture;
        private Label label6;
        private OpenFileDialog openFileDialog1;
    }
}