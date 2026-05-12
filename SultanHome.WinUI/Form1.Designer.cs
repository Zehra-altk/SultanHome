namespace SultanHome.WinUI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panel1 = new Panel();
            btnAyarlar = new Button();
            btnSepetim = new Button();
            btnDashboard = new Button();
            flpProducts = new FlowLayoutPanel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(btnAyarlar);
            panel1.Controls.Add(btnSepetim);
            panel1.Controls.Add(btnDashboard);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(180, 707);
            panel1.TabIndex = 0;
            // 
            // btnAyarlar
            // 
            btnAyarlar.Image = (Image)resources.GetObject("btnAyarlar.Image");
            btnAyarlar.ImageAlign = ContentAlignment.MiddleLeft;
            btnAyarlar.Location = new Point(3, 652);
            btnAyarlar.Name = "btnAyarlar";
            btnAyarlar.Size = new Size(170, 42);
            btnAyarlar.TabIndex = 0;
            btnAyarlar.Text = "Ayarlar";
            btnAyarlar.UseVisualStyleBackColor = true;
            btnAyarlar.Click += btnAyarlar_Click;
            // 
            // btnSepetim
            // 
            btnSepetim.Image = (Image)resources.GetObject("btnSepetim.Image");
            btnSepetim.ImageAlign = ContentAlignment.MiddleLeft;
            btnSepetim.Location = new Point(3, 59);
            btnSepetim.Name = "btnSepetim";
            btnSepetim.Size = new Size(170, 42);
            btnSepetim.TabIndex = 0;
            btnSepetim.Text = "Sepetim";
            btnSepetim.UseVisualStyleBackColor = true;
            btnSepetim.Click += btnSepetim_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.Image = (Image)resources.GetObject("btnDashboard.Image");
            btnDashboard.ImageAlign = ContentAlignment.MiddleLeft;
            btnDashboard.Location = new Point(3, 11);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(170, 42);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = true;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // flpProducts
            // 
            flpProducts.AutoScroll = true;
            flpProducts.Dock = DockStyle.Fill;
            flpProducts.Location = new Point(180, 0);
            flpProducts.Name = "flpProducts";
            flpProducts.Size = new Size(1217, 707);
            flpProducts.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1397, 707);
            Controls.Add(flpProducts);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Sultan Home";
            WindowState = FormWindowState.Maximized;
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnAyarlar;
        private Button btnSepetim;
        private Button btnDashboard;
        private FlowLayoutPanel flpProducts;
    }
}
