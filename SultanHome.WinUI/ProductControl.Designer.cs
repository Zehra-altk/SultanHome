namespace SultanHome.WinUI
{
    partial class ProductControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProductControl));
            pbxProductImage = new PictureBox();
            lblProductName = new Label();
            btnAddBasket = new Button();
            btnShowDescription = new Button();
            ((System.ComponentModel.ISupportInitialize)pbxProductImage).BeginInit();
            SuspendLayout();
            // 
            // pbxProductImage
            // 
            pbxProductImage.Location = new Point(0, 0);
            pbxProductImage.Name = "pbxProductImage";
            pbxProductImage.Size = new Size(200, 200);
            pbxProductImage.SizeMode = PictureBoxSizeMode.StretchImage;
            pbxProductImage.TabIndex = 0;
            pbxProductImage.TabStop = false;
            // 
            // lblProductName
            // 
            lblProductName.Location = new Point(2, 203);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(198, 45);
            lblProductName.TabIndex = 1;
            lblProductName.Text = "ProductName";
            // 
            // btnAddBasket
            // 
            btnAddBasket.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnAddBasket.Image = (Image)resources.GetObject("btnAddBasket.Image");
            btnAddBasket.ImageAlign = ContentAlignment.MiddleRight;
            btnAddBasket.Location = new Point(2, 248);
            btnAddBasket.Name = "btnAddBasket";
            btnAddBasket.Size = new Size(147, 43);
            btnAddBasket.TabIndex = 3;
            btnAddBasket.Text = "29.99 ₺";
            btnAddBasket.TextAlign = ContentAlignment.MiddleLeft;
            btnAddBasket.UseVisualStyleBackColor = true;
            btnAddBasket.Click += btnAddBasket_Click;
            // 
            // btnShowDescription
            // 
            btnShowDescription.Image = (Image)resources.GetObject("btnShowDescription.Image");
            btnShowDescription.Location = new Point(153, 249);
            btnShowDescription.Name = "btnShowDescription";
            btnShowDescription.Size = new Size(43, 41);
            btnShowDescription.TabIndex = 4;
            btnShowDescription.UseVisualStyleBackColor = true;
            btnShowDescription.Click += btnShowDescription_Click;
            // 
            // ProductControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(btnShowDescription);
            Controls.Add(btnAddBasket);
            Controls.Add(lblProductName);
            Controls.Add(pbxProductImage);
            Name = "ProductControl";
            Size = new Size(199, 293);
            Load += ProductControl_Load;
            MouseEnter += ProductControl_MouseEnter;
            MouseLeave += ProductControl_MouseLeave;
            ((System.ComponentModel.ISupportInitialize)pbxProductImage).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pbxProductImage;
        private Label lblProductName;
        private Button btnAddBasket;
        private Button btnShowDescription;
    }
}
