namespace SultanHome.WinUI
{
    partial class CartItemControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CartItemControl));
            pbxProductImage = new PictureBox();
            lblProductName = new Label();
            lblDescription = new Label();
            nudQuantity = new NumericUpDown();
            label1 = new Label();
            lblSalesPrice = new Label();
            lblProductTotal = new Label();
            btnRemoveCartItem = new Button();
            ((System.ComponentModel.ISupportInitialize)pbxProductImage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            SuspendLayout();
            // 
            // pbxProductImage
            // 
            pbxProductImage.Location = new Point(3, 3);
            pbxProductImage.Name = "pbxProductImage";
            pbxProductImage.Size = new Size(143, 94);
            pbxProductImage.SizeMode = PictureBoxSizeMode.StretchImage;
            pbxProductImage.TabIndex = 0;
            pbxProductImage.TabStop = false;
            // 
            // lblProductName
            // 
            lblProductName.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblProductName.Location = new Point(152, 3);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(476, 49);
            lblProductName.TabIndex = 1;
            lblProductName.Text = "label1";
            // 
            // lblDescription
            // 
            lblDescription.Location = new Point(152, 52);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(476, 45);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "label1";
            // 
            // nudQuantity
            // 
            nudQuantity.Location = new Point(634, 10);
            nudQuantity.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(71, 27);
            nudQuantity.TabIndex = 3;
            nudQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantity.ValueChanged += nudQuantity_ValueChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(711, 12);
            label1.Name = "label1";
            label1.Size = new Size(16, 20);
            label1.TabIndex = 4;
            label1.Text = "x";
            // 
            // lblSalesPrice
            // 
            lblSalesPrice.AutoSize = true;
            lblSalesPrice.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSalesPrice.Location = new Point(733, 10);
            lblSalesPrice.Name = "lblSalesPrice";
            lblSalesPrice.Size = new Size(86, 28);
            lblSalesPrice.TabIndex = 5;
            lblSalesPrice.Text = "102.90 ₺";
            // 
            // lblProductTotal
            // 
            lblProductTotal.AutoSize = true;
            lblProductTotal.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblProductTotal.Location = new Point(733, 49);
            lblProductTotal.Name = "lblProductTotal";
            lblProductTotal.Size = new Size(86, 28);
            lblProductTotal.TabIndex = 5;
            lblProductTotal.Text = "102.90 ₺";
            // 
            // btnRemoveCartItem
            // 
            btnRemoveCartItem.Image = (Image)resources.GetObject("btnRemoveCartItem.Image");
            btnRemoveCartItem.Location = new Point(634, 52);
            btnRemoveCartItem.Name = "btnRemoveCartItem";
            btnRemoveCartItem.Size = new Size(71, 29);
            btnRemoveCartItem.TabIndex = 6;
            btnRemoveCartItem.UseVisualStyleBackColor = true;
            btnRemoveCartItem.Click += btnRemoveCartItem_Click;
            // 
            // CartItemControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(btnRemoveCartItem);
            Controls.Add(lblProductTotal);
            Controls.Add(lblSalesPrice);
            Controls.Add(label1);
            Controls.Add(nudQuantity);
            Controls.Add(lblDescription);
            Controls.Add(lblProductName);
            Controls.Add(pbxProductImage);
            Name = "CartItemControl";
            Size = new Size(840, 100);
            Load += CartItemControl_Load;
            ((System.ComponentModel.ISupportInitialize)pbxProductImage).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbxProductImage;
        private Label lblProductName;
        private Label lblDescription;
        private NumericUpDown nudQuantity;
        private Label label1;
        private Label lblSalesPrice;
        private Label lblProductTotal;
        private Button btnRemoveCartItem;
    }
}
