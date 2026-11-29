namespace UI
{
    partial class CashierDashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblHome = new System.Windows.Forms.Label();
            this.lblCashierAcc = new System.Windows.Forms.Label();
            this.lblCashier = new System.Windows.Forms.Label();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.btnHome = new System.Windows.Forms.Button();
            this.btnPOS = new System.Windows.Forms.Button();
            this.btnProduct = new System.Windows.Forms.Button();
            this.btnSalesHistory = new System.Windows.Forms.Button();
            this.btnReceipt = new System.Windows.Forms.Button();
            this.btnManageAccount = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblWelcomeCashier = new System.Windows.Forms.Label();
            this.cardTotalProducts = new System.Windows.Forms.Panel();
            this.lblCardTotalTitle = new System.Windows.Forms.Label();
            this.lblTotalProductsValue = new System.Windows.Forms.Label();
            this.cardLowStock = new System.Windows.Forms.Panel();
            this.lblCardLowTitle = new System.Windows.Forms.Label();
            this.lblLowStockValue = new System.Windows.Forms.Label();
            this.cardTodaySales = new System.Windows.Forms.Panel();
            this.lblCardSalesTitle = new System.Windows.Forms.Label();
            this.lblTodaySalesValue = new System.Windows.Forms.Label();
            this.pnlGridCard = new System.Windows.Forms.Panel();
            this.lblGridTitle = new System.Windows.Forms.Label();
            this.dgvCashierItems = new System.Windows.Forms.DataGridView();

            this.panelTop.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.cardTotalProducts.SuspendLayout();
            this.cardLowStock.SuspendLayout();
            this.cardTodaySales.SuspendLayout();
            this.pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCashierItems)).BeginInit();
            this.SuspendLayout();

            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.DarkBlue;
            this.panelTop.Controls.Add(this.lblHome);
            this.panelTop.Controls.Add(this.lblCashierAcc);
            this.panelTop.Controls.Add(this.lblCashier);
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1280, 56);
            this.panelTop.TabIndex = 0;

            // 
            // lblHome
            // 
            this.lblHome.AutoSize = true;
            this.lblHome.BackColor = System.Drawing.Color.DarkBlue;
            this.lblHome.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHome.ForeColor = System.Drawing.Color.White;
            this.lblHome.Location = new System.Drawing.Point(24, 13);
            this.lblHome.Name = "lblHome";
            this.lblHome.Size = new System.Drawing.Size(218, 30);
            this.lblHome.TabIndex = 0;
            this.lblHome.Text = "Cashier Dashboard";

            // 
            // lblCashierAcc
            // 
            this.lblCashierAcc.AutoSize = true;
            this.lblCashierAcc.BackColor = System.Drawing.Color.DarkBlue;
            this.lblCashierAcc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCashierAcc.ForeColor = System.Drawing.Color.White;
            this.lblCashierAcc.Location = new System.Drawing.Point(1135, 10);
            this.lblCashierAcc.Name = "lblCashierAcc";
            this.lblCashierAcc.Size = new System.Drawing.Size(102, 19);
            this.lblCashierAcc.TabIndex = 1;
            this.lblCashierAcc.Text = "CASHIERACC";

            // 
            // lblCashier
            // 
            this.lblCashier.AutoSize = true;
            this.lblCashier.BackColor = System.Drawing.Color.DarkBlue;
            this.lblCashier.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Regular);
            this.lblCashier.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblCashier.Location = new System.Drawing.Point(1152, 31);
            this.lblCashier.Name = "lblCashier";
            this.lblCashier.Size = new System.Drawing.Size(51, 15);
            this.lblCashier.TabIndex = 2;
            this.lblCashier.Text = "CASHIER";

            // 
            // panelLeft
            // 
            this.panelLeft.BackColor = System.Drawing.Color.Gainsboro;
            this.panelLeft.Controls.Add(this.lblBrand);
            this.panelLeft.Controls.Add(this.btnHome);
            this.panelLeft.Controls.Add(this.btnPOS);
            this.panelLeft.Controls.Add(this.btnProduct);
            this.panelLeft.Controls.Add(this.btnSalesHistory);
            this.panelLeft.Controls.Add(this.btnReceipt);
            this.panelLeft.Controls.Add(this.btnManageAccount);
            this.panelLeft.Controls.Add(this.label2);
            this.panelLeft.Controls.Add(this.btnLogout);
            this.panelLeft.Location = new System.Drawing.Point(0, 56);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(215, 664);
            this.panelLeft.TabIndex = 1;

            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblBrand.Location = new System.Drawing.Point(18, 18);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(124, 17);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "ACADEMIC GEAR";

            // 
            // btnHome
            // 
            this.btnHome.BackColor = System.Drawing.Color.DarkBlue;
            this.btnHome.FlatAppearance.BorderSize = 0;
            this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHome.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnHome.ForeColor = System.Drawing.Color.White;
            this.btnHome.Location = new System.Drawing.Point(10, 50);
            this.btnHome.Name = "btnHome";
            this.btnHome.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnHome.Size = new System.Drawing.Size(195, 38);
            this.btnHome.TabIndex = 1;
            this.btnHome.Text = "Home";
            this.btnHome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHome.UseVisualStyleBackColor = false;

            // 
            // btnPOS
            // 
            this.btnPOS.BackColor = System.Drawing.Color.Gainsboro;
            this.btnPOS.FlatAppearance.BorderSize = 0;
            this.btnPOS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPOS.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.btnPOS.ForeColor = System.Drawing.Color.Black;
            this.btnPOS.Location = new System.Drawing.Point(10, 96);
            this.btnPOS.Name = "btnPOS";
            this.btnPOS.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnPOS.Size = new System.Drawing.Size(195, 38);
            this.btnPOS.TabIndex = 2;
            this.btnPOS.Text = "Point of Sale";
            this.btnPOS.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPOS.UseVisualStyleBackColor = false;
            this.btnPOS.Click += new System.EventHandler(this.btnPOS_Click);

            // 
            // btnProduct
            // 
            this.btnProduct.BackColor = System.Drawing.Color.Gainsboro;
            this.btnProduct.FlatAppearance.BorderSize = 0;
            this.btnProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProduct.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.btnProduct.ForeColor = System.Drawing.Color.Black;
            this.btnProduct.Location = new System.Drawing.Point(10, 142);
            this.btnProduct.Name = "btnProduct";
            this.btnProduct.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnProduct.Size = new System.Drawing.Size(195, 38);
            this.btnProduct.TabIndex = 3;
            this.btnProduct.Text = "Product";
            this.btnProduct.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProduct.UseVisualStyleBackColor = false;

            // 
            // btnSalesHistory
            // 
            this.btnSalesHistory.BackColor = System.Drawing.Color.Gainsboro;
            this.btnSalesHistory.FlatAppearance.BorderSize = 0;
            this.btnSalesHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalesHistory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.btnSalesHistory.ForeColor = System.Drawing.Color.Black;
            this.btnSalesHistory.Location = new System.Drawing.Point(10, 188);
            this.btnSalesHistory.Name = "btnSalesHistory";
            this.btnSalesHistory.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnSalesHistory.Size = new System.Drawing.Size(195, 38);
            this.btnSalesHistory.TabIndex = 4;
            this.btnSalesHistory.Text = "Sales History";
            this.btnSalesHistory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSalesHistory.UseVisualStyleBackColor = false;

            // 
            // btnReceipt
            // 
            this.btnReceipt.BackColor = System.Drawing.Color.Gainsboro;
            this.btnReceipt.FlatAppearance.BorderSize = 0;
            this.btnReceipt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReceipt.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.btnReceipt.ForeColor = System.Drawing.Color.Black;
            this.btnReceipt.Location = new System.Drawing.Point(10, 234);
            this.btnReceipt.Name = "btnReceipt";
            this.btnReceipt.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnReceipt.Size = new System.Drawing.Size(195, 38);
            this.btnReceipt.TabIndex = 5;
            this.btnReceipt.Text = "Receipt";
            this.btnReceipt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReceipt.UseVisualStyleBackColor = false;

            // 
            // btnManageAccount
            // 
            this.btnManageAccount.BackColor = System.Drawing.Color.Gainsboro;
            this.btnManageAccount.FlatAppearance.BorderSize = 0;
            this.btnManageAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageAccount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.btnManageAccount.ForeColor = System.Drawing.Color.Black;
            this.btnManageAccount.Location = new System.Drawing.Point(10, 280);
            this.btnManageAccount.Name = "btnManageAccount";
            this.btnManageAccount.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnManageAccount.Size = new System.Drawing.Size(195, 38);
            this.btnManageAccount.TabIndex = 6;
            this.btnManageAccount.Text = "Manage Account";
            this.btnManageAccount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnManageAccount.UseVisualStyleBackColor = false;

            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label2.ForeColor = System.Drawing.Color.Silver;
            this.label2.Location = new System.Drawing.Point(14, 540);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(185, 15);
            this.label2.TabIndex = 7;
            this.label2.Text = "--------------------------------------";

            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.Red;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(16, 568);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(130, 38);
            this.btnLogout.TabIndex = 8;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // 
            // lblWelcomeCashier
            // 
            this.lblWelcomeCashier.AutoSize = true;
            this.lblWelcomeCashier.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblWelcomeCashier.ForeColor = System.Drawing.Color.Black;
            this.lblWelcomeCashier.Location = new System.Drawing.Point(242, 76);
            this.lblWelcomeCashier.Name = "lblWelcomeCashier";
            this.lblWelcomeCashier.Size = new System.Drawing.Size(230, 32);
            this.lblWelcomeCashier.TabIndex = 2;
            this.lblWelcomeCashier.Text = "Welcome, cashier";

            // 
            // cardTotalProducts
            // 
            this.cardTotalProducts.BackColor = System.Drawing.Color.White;
            this.cardTotalProducts.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardTotalProducts.Controls.Add(this.lblCardTotalTitle);
            this.cardTotalProducts.Controls.Add(this.lblTotalProductsValue);
            this.cardTotalProducts.Location = new System.Drawing.Point(242, 124);
            this.cardTotalProducts.Name = "cardTotalProducts";
            this.cardTotalProducts.Size = new System.Drawing.Size(316, 112);
            this.cardTotalProducts.TabIndex = 3;

            // 
            // lblCardTotalTitle
            // 
            this.lblCardTotalTitle.AutoSize = true;
            this.lblCardTotalTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblCardTotalTitle.ForeColor = System.Drawing.Color.Black;
            this.lblCardTotalTitle.Location = new System.Drawing.Point(16, 14);
            this.lblCardTotalTitle.Name = "lblCardTotalTitle";
            this.lblCardTotalTitle.Size = new System.Drawing.Size(124, 19);
            this.lblCardTotalTitle.TabIndex = 0;
            this.lblCardTotalTitle.Text = "Total Products";

            // 
            // lblTotalProductsValue
            // 
            this.lblTotalProductsValue.AutoSize = true;
            this.lblTotalProductsValue.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTotalProductsValue.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTotalProductsValue.Location = new System.Drawing.Point(132, 48);
            this.lblTotalProductsValue.Name = "lblTotalProductsValue";
            this.lblTotalProductsValue.Size = new System.Drawing.Size(34, 41);
            this.lblTotalProductsValue.TabIndex = 1;
            this.lblTotalProductsValue.Text = "0";

            // 
            // cardLowStock
            // 
            this.cardLowStock.BackColor = System.Drawing.Color.White;
            this.cardLowStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardLowStock.Controls.Add(this.lblCardLowTitle);
            this.cardLowStock.Controls.Add(this.lblLowStockValue);
            this.cardLowStock.Location = new System.Drawing.Point(576, 124);
            this.cardLowStock.Name = "cardLowStock";
            this.cardLowStock.Size = new System.Drawing.Size(316, 112);
            this.cardLowStock.TabIndex = 4;

            // 
            // lblCardLowTitle
            // 
            this.lblCardLowTitle.AutoSize = true;
            this.lblCardLowTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblCardLowTitle.ForeColor = System.Drawing.Color.Black;
            this.lblCardLowTitle.Location = new System.Drawing.Point(16, 14);
            this.lblCardLowTitle.Name = "lblCardLowTitle";
            this.lblCardLowTitle.Size = new System.Drawing.Size(156, 19);
            this.lblCardLowTitle.TabIndex = 0;
            this.lblCardLowTitle.Text = "Low Stock Products";

            // 
            // lblLowStockValue
            // 
            this.lblLowStockValue.AutoSize = true;
            this.lblLowStockValue.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblLowStockValue.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblLowStockValue.Location = new System.Drawing.Point(132, 48);
            this.lblLowStockValue.Name = "lblLowStockValue";
            this.lblLowStockValue.Size = new System.Drawing.Size(34, 41);
            this.lblLowStockValue.TabIndex = 1;
            this.lblLowStockValue.Text = "0";

            // 
            // cardTodaySales
            // 
            this.cardTodaySales.BackColor = System.Drawing.Color.White;
            this.cardTodaySales.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardTodaySales.Controls.Add(this.lblCardSalesTitle);
            this.cardTodaySales.Controls.Add(this.lblTodaySalesValue);
            this.cardTodaySales.Location = new System.Drawing.Point(910, 124);
            this.cardTodaySales.Name = "cardTodaySales";
            this.cardTodaySales.Size = new System.Drawing.Size(344, 112);
            this.cardTodaySales.TabIndex = 5;

            // 
            // lblCardSalesTitle
            // 
            this.lblCardSalesTitle.AutoSize = true;
            this.lblCardSalesTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblCardSalesTitle.ForeColor = System.Drawing.Color.Black;
            this.lblCardSalesTitle.Location = new System.Drawing.Point(16, 14);
            this.lblCardSalesTitle.Name = "lblCardSalesTitle";
            this.lblCardSalesTitle.Size = new System.Drawing.Size(113, 19);
            this.lblCardSalesTitle.TabIndex = 0;
            this.lblCardSalesTitle.Text = "Today's Sales";

            // 
            // lblTodaySalesValue
            // 
            this.lblTodaySalesValue.AutoSize = true;
            this.lblTodaySalesValue.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTodaySalesValue.ForeColor = System.Drawing.Color.Green;
            this.lblTodaySalesValue.Location = new System.Drawing.Point(92, 48);
            this.lblTodaySalesValue.Name = "lblTodaySalesValue";
            this.lblTodaySalesValue.Size = new System.Drawing.Size(134, 41);
            this.lblTodaySalesValue.TabIndex = 1;
            this.lblTodaySalesValue.Text = "₱0.00";

            // 
            // pnlGridCard
            // 
            this.pnlGridCard.BackColor = System.Drawing.Color.White;
            this.pnlGridCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlGridCard.Controls.Add(this.lblGridTitle);
            this.pnlGridCard.Controls.Add(this.dgvCashierItems);
            this.pnlGridCard.Location = new System.Drawing.Point(242, 254);
            this.pnlGridCard.Name = "pnlGridCard";
            this.pnlGridCard.Size = new System.Drawing.Size(1012, 440);
            this.pnlGridCard.TabIndex = 6;

            // 
            // lblGridTitle
            // 
            this.lblGridTitle.AutoSize = true;
            this.lblGridTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblGridTitle.ForeColor = System.Drawing.Color.Black;
            this.lblGridTitle.Location = new System.Drawing.Point(16, 12);
            this.lblGridTitle.Name = "lblGridTitle";
            this.lblGridTitle.Size = new System.Drawing.Size(172, 19);
            this.lblGridTitle.TabIndex = 0;
            this.lblGridTitle.Text = "Low Stock / Recent Items";

            // 
            // dgvCashierItems
            // 
            this.dgvCashierItems.AllowUserToAddRows = false;
            this.dgvCashierItems.AllowUserToDeleteRows = false;
            this.dgvCashierItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCashierItems.BackgroundColor = System.Drawing.Color.White;
            this.dgvCashierItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCashierItems.EnableHeadersVisualStyles = false;
            this.dgvCashierItems.Location = new System.Drawing.Point(16, 40);
            this.dgvCashierItems.Name = "dgvCashierItems";
            this.dgvCashierItems.ReadOnly = true;
            this.dgvCashierItems.RowHeadersVisible = false;
            this.dgvCashierItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCashierItems.Size = new System.Drawing.Size(978, 382);
            this.dgvCashierItems.TabIndex = 1;

            // 
            // CashierDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.pnlGridCard);
            this.Controls.Add(this.cardTodaySales);
            this.Controls.Add(this.cardLowStock);
            this.Controls.Add(this.cardTotalProducts);
            this.Controls.Add(this.lblWelcomeCashier);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelLeft);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CashierDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CashierDashboard";
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelLeft.ResumeLayout(false);
            this.panelLeft.PerformLayout();
            this.cardTotalProducts.ResumeLayout(false);
            this.cardTotalProducts.PerformLayout();
            this.cardLowStock.ResumeLayout(false);
            this.cardLowStock.PerformLayout();
            this.cardTodaySales.ResumeLayout(false);
            this.cardTodaySales.PerformLayout();
            this.pnlGridCard.ResumeLayout(false);
            this.pnlGridCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCashierItems)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblHome;
        private System.Windows.Forms.Label lblCashierAcc;
        private System.Windows.Forms.Label lblCashier;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnPOS;
        private System.Windows.Forms.Button btnProduct;
        private System.Windows.Forms.Button btnSalesHistory;
        private System.Windows.Forms.Button btnReceipt;
        private System.Windows.Forms.Button btnManageAccount;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblWelcomeCashier;
        private System.Windows.Forms.Panel cardTotalProducts;
        private System.Windows.Forms.Label lblCardTotalTitle;
        private System.Windows.Forms.Label lblTotalProductsValue;
        private System.Windows.Forms.Panel cardLowStock;
        private System.Windows.Forms.Label lblCardLowTitle;
        private System.Windows.Forms.Label lblLowStockValue;
        private System.Windows.Forms.Panel cardTodaySales;
        private System.Windows.Forms.Label lblCardSalesTitle;
        private System.Windows.Forms.Label lblTodaySalesValue;
        private System.Windows.Forms.Panel pnlGridCard;
        private System.Windows.Forms.Label lblGridTitle;
        private System.Windows.Forms.DataGridView dgvCashierItems;
    }
}
