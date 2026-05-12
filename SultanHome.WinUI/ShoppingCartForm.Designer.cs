namespace SultanHome.WinUI
{
    partial class ShoppingCartForm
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
            btnCompleteOrder = new Button();
            cmbCustomer = new ComboBox();
            label2 = new Label();
            lblPaymentTotal = new Label();
            label8 = new Label();
            lblDiscountTotal = new Label();
            lblShoppingCartTotal = new Label();
            label9 = new Label();
            label7 = new Label();
            label5 = new Label();
            label3 = new Label();
            label1 = new Label();
            flpCartItems = new FlowLayoutPanel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnCompleteOrder);
            panel1.Controls.Add(cmbCustomer);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(lblPaymentTotal);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(lblDiscountTotal);
            panel1.Controls.Add(lblShoppingCartTotal);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Right;
            panel1.Location = new Point(871, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(302, 506);
            panel1.TabIndex = 0;
            // 
            // btnCompleteOrder
            // 
            btnCompleteOrder.Location = new Point(6, 269);
            btnCompleteOrder.Name = "btnCompleteOrder";
            btnCompleteOrder.Size = new Size(284, 38);
            btnCompleteOrder.TabIndex = 2;
            btnCompleteOrder.Text = "Siparişi Tamamla";
            btnCompleteOrder.UseVisualStyleBackColor = true;
            btnCompleteOrder.Click += btnCompleteOrder_Click;
            // 
            // cmbCustomer
            // 
            cmbCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCustomer.FormattingEnabled = true;
            cmbCustomer.Location = new Point(6, 32);
            cmbCustomer.Name = "cmbCustomer";
            cmbCustomer.Size = new Size(284, 28);
            cmbCustomer.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(100, 75);
            label2.Name = "label2";
            label2.Size = new Size(104, 23);
            label2.TabIndex = 0;
            label2.Text = "Sipariş Özeti";
            // 
            // lblPaymentTotal
            // 
            lblPaymentTotal.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblPaymentTotal.Location = new Point(185, 227);
            lblPaymentTotal.Name = "lblPaymentTotal";
            lblPaymentTotal.RightToLeft = RightToLeft.Yes;
            lblPaymentTotal.Size = new Size(105, 20);
            lblPaymentTotal.TabIndex = 0;
            lblPaymentTotal.Text = "label1";
            // 
            // label8
            // 
            label8.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Strikeout, GraphicsUnit.Point, 162);
            label8.Location = new Point(185, 192);
            label8.Name = "label8";
            label8.RightToLeft = RightToLeft.Yes;
            label8.Size = new Size(105, 20);
            label8.TabIndex = 0;
            label8.Text = "49.99₺";
            // 
            // lblDiscountTotal
            // 
            lblDiscountTotal.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblDiscountTotal.Location = new Point(185, 155);
            lblDiscountTotal.Name = "lblDiscountTotal";
            lblDiscountTotal.RightToLeft = RightToLeft.Yes;
            lblDiscountTotal.Size = new Size(105, 20);
            lblDiscountTotal.TabIndex = 0;
            lblDiscountTotal.Text = "0.00₺";
            // 
            // lblShoppingCartTotal
            // 
            lblShoppingCartTotal.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblShoppingCartTotal.Location = new Point(185, 119);
            lblShoppingCartTotal.Name = "lblShoppingCartTotal";
            lblShoppingCartTotal.RightToLeft = RightToLeft.Yes;
            lblShoppingCartTotal.Size = new Size(105, 20);
            lblShoppingCartTotal.TabIndex = 0;
            lblShoppingCartTotal.Text = "label1";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(6, 227);
            label9.Name = "label9";
            label9.Size = new Size(124, 20);
            label9.TabIndex = 0;
            label9.Text = "Ödenecek Tutar : ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 192);
            label7.Name = "label7";
            label7.Size = new Size(103, 20);
            label7.TabIndex = 0;
            label7.Text = "Kargo Ücreti : ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 155);
            label5.Name = "label5";
            label5.Size = new Size(109, 20);
            label5.TabIndex = 0;
            label5.Text = "İndirim Tutarı : ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 119);
            label3.Name = "label3";
            label3.Size = new Size(122, 20);
            label3.TabIndex = 0;
            label3.Text = "Sipariş Toplamı : ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 9);
            label1.Name = "label1";
            label1.Size = new Size(65, 20);
            label1.TabIndex = 0;
            label1.Text = "Müşteri :";
            // 
            // flpCartItems
            // 
            flpCartItems.AutoScroll = true;
            flpCartItems.Dock = DockStyle.Fill;
            flpCartItems.Location = new Point(0, 0);
            flpCartItems.Name = "flpCartItems";
            flpCartItems.Size = new Size(871, 506);
            flpCartItems.TabIndex = 1;
            // 
            // ShoppingCartForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1173, 506);
            Controls.Add(flpCartItems);
            Controls.Add(panel1);
            MaximizeBox = false;
            Name = "ShoppingCartForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SultanHome - Sepetim";
            Activated += ShoppingCartForm_Activated;
            Load += ShoppingCartForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private FlowLayoutPanel flpCartItems;
        private ComboBox cmbCustomer;
        private Label label2;
        private Label label3;
        private Label label1;
        private Button btnCompleteOrder;
        private Label lblPaymentTotal;
        private Label label8;
        private Label lblDiscountTotal;
        private Label lblShoppingCartTotal;
        private Label label9;
        private Label label7;
        private Label label5;
    }
}