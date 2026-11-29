namespace UI
{
    partial class Dashboard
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
            this.lblAdministrator = new System.Windows.Forms.Label();
            this.lblHome = new System.Windows.Forms.Label();
            this.lblAdminAcc = new System.Windows.Forms.Label();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.btnHome = new System.Windows.Forms.Button();
            this.lblInventory = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnSalesHistory = new System.Windows.Forms.Button();
            this.btnStockAvailability = new System.Windows.Forms.Button();
            this.btnSupplier = new System.Windows.Forms.Button();
            this.btnManageAcc = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelActivity = new System.Windows.Forms.Panel();
            this.dgvRecentActivity = new System.Windows.Forms.DataGridView();
            this.lblRecentActivity = new System.Windows.Forms.Label();
            this.cardTodaySales = new System.Windows.Forms.Panel();
            this.lblTodaySalesValue = new System.Windows.Forms.Label();
            this.lblTodaySalesTitle = new System.Windows.Forms.Label();
            this.cardLowStock = new System.Windows.Forms.Panel();
            this.lblLowStockValue = new System.Windows.Forms.Label();
            this.lblLowStockTitle = new System.Windows.Forms.Label();
            this.cardTotalProducts = new System.Windows.Forms.Panel();
            this.lblTotalProductsValue = new System.Windows.Forms.Label();
            this.lblTotalProductsTitle = new System.Windows.Forms.Label();
            this.lblWelcomeAdmin = new System.Windows.Forms.Label();
            this.panelTop.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.panelActivity.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentActivity)).BeginInit();
            this.cardTodaySales.SuspendLayout();
            this.cardLowStock.SuspendLayout();
            this.cardTotalProducts.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.DarkBlue;
            this.panelTop.Controls.Add(this.lblAdministrator);
            this.panelTop.Controls.Add(this.lblHome);
            this.panelTop.Controls.Add(this.lblAdminAcc);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1264, 58);
            this.panelTop.TabIndex = 0;
            // 
            // lblAdministrator
            // 
            this.lblAdministrator.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAdministrator.AutoSize = true;
            this.lblAdministrator.Font = new System.Drawing.Font("Times New Roman", 7.8F);
            this.lblAdministrator.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblAdministrator.Location = new System.Drawing.Point(1120, 31);
            this.lblAdministrator.Name = "lblAdministrator";
            this.lblAdministrator.Size = new System.Drawing.Size(99, 14);
            this.lblAdministrator.TabIndex = 3;
            this.lblAdministrator.Text = "ADMINISTRATOR";
            // 
            // lblHome
            // 
            this.lblHome.AutoSize = true;
            this.lblHome.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Bold);
            this.lblHome.ForeColor = System.Drawing.Color.White;
            this.lblHome.Location = new System.Drawing.Point(24, 14);
            this.lblHome.Name = "lblHome";
            this.lblHome.Size = new System.Drawing.Size(199, 26);
            this.lblHome.TabIndex = 0;
            this.lblHome.Text = "Admin Dashboard";
            // 
            // lblAdminAcc
            // 
            this.lblAdminAcc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAdminAcc.AutoSize = true;
            this.lblAdminAcc.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblAdminAcc.ForeColor = System.Drawing.Color.White;
            this.lblAdminAcc.Location = new System.Drawing.Point(1120, 12);
            this.lblAdminAcc.Name = "lblAdminAcc";
            this.lblAdminAcc.Size = new System.Drawing.Size(85, 17);
            this.lblAdminAcc.TabIndex = 2;
            this.lblAdminAcc.Text = "ADMINACC";
            // 
            // panelLeft
            // 
            this.panelLeft.BackColor = System.Drawing.Color.Gainsboro;
            this.panelLeft.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelLeft.Controls.Add(this.lblBrand);
            this.panelLeft.Controls.Add(this.btnHome);
            this.panelLeft.Controls.Add(this.lblInventory);
            this.panelLeft.Controls.Add(this.btnReports);
            this.panelLeft.Controls.Add(this.btnSalesHistory);
            this.panelLeft.Controls.Add(this.btnStockAvailability);
            this.panelLeft.Controls.Add(this.btnSupplier);
            this.panelLeft.Controls.Add(this.btnManageAcc);
            this.panelLeft.Controls.Add(this.label2);
            this.panelLeft.Controls.Add(this.btnLogout);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 58);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(215, 623);
            this.panelLeft.TabIndex = 1;
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblBrand.Location = new System.Drawing.Point(14, 16);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(146, 19);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "ACADEMIC GEAR";
            // 
            // btnHome
            // 
            this.btnHome.BackColor = System.Drawing.Color.DarkBlue;
            this.btnHome.FlatAppearance.BorderSize = 0;
            this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHome.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnHome.ForeColor = System.Drawing.Color.White;
            this.btnHome.Location = new System.Drawing.Point(8, 52);
            this.btnHome.Name = "btnHome";
            this.btnHome.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnHome.Size = new System.Drawing.Size(196, 36);
            this.btnHome.TabIndex = 11;
            this.btnHome.Text = "Home";
            this.btnHome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHome.UseVisualStyleBackColor = false;
            // 
            // lblInventory
            // 
            this.lblInventory.BackColor = System.Drawing.Color.Gainsboro;
            this.lblInventory.FlatAppearance.BorderSize = 0;
            this.lblInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblInventory.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblInventory.ForeColor = System.Drawing.Color.Black;
            this.lblInventory.Location = new System.Drawing.Point(8, 94);
            this.lblInventory.Name = "lblInventory";
            this.lblInventory.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblInventory.Size = new System.Drawing.Size(196, 36);
            this.lblInventory.TabIndex = 12;
            this.lblInventory.Text = "Inventory Management";
            this.lblInventory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblInventory.UseVisualStyleBackColor = false;
            this.lblInventory.Click += new System.EventHandler(this.lblInventory_Click);
            // 
            // btnReports
            // 
            this.btnReports.BackColor = System.Drawing.Color.Gainsboro;
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnReports.ForeColor = System.Drawing.Color.Black;
            this.btnReports.Location = new System.Drawing.Point(8, 136);
            this.btnReports.Name = "btnReports";
            this.btnReports.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnReports.Size = new System.Drawing.Size(196, 36);
            this.btnReports.TabIndex = 13;
            this.btnReports.Text = "Reports";
            this.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReports.UseVisualStyleBackColor = false;
            // 
            // btnSalesHistory
            // 
            this.btnSalesHistory.BackColor = System.Drawing.Color.Gainsboro;
            this.btnSalesHistory.FlatAppearance.BorderSize = 0;
            this.btnSalesHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalesHistory.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnSalesHistory.ForeColor = System.Drawing.Color.Black;
            this.btnSalesHistory.Location = new System.Drawing.Point(8, 178);
            this.btnSalesHistory.Name = "btnSalesHistory";
            this.btnSalesHistory.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnSalesHistory.Size = new System.Drawing.Size(196, 36);
            this.btnSalesHistory.TabIndex = 14;
            this.btnSalesHistory.Text = "Sales History";
            this.btnSalesHistory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSalesHistory.UseVisualStyleBackColor = false;
            this.btnSalesHistory.Click += new System.EventHandler(this.btnSalesHistory_Click);
            // 
            // btnStockAvailability
            // 
            this.btnStockAvailability.BackColor = System.Drawing.Color.Gainsboro;
            this.btnStockAvailability.FlatAppearance.BorderSize = 0;
            this.btnStockAvailability.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStockAvailability.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnStockAvailability.ForeColor = System.Drawing.Color.Black;
            this.btnStockAvailability.Location = new System.Drawing.Point(8, 220);
            this.btnStockAvailability.Name = "btnStockAvailability";
            this.btnStockAvailability.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnStockAvailability.Size = new System.Drawing.Size(196, 36);
            this.btnStockAvailability.TabIndex = 15;
            this.btnStockAvailability.Text = "Stock Availability";
            this.btnStockAvailability.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStockAvailability.UseVisualStyleBackColor = false;
            // 
            // btnSupplier
            // 
            this.btnSupplier.BackColor = System.Drawing.Color.Gainsboro;
            this.btnSupplier.FlatAppearance.BorderSize = 0;
            this.btnSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupplier.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnSupplier.ForeColor = System.Drawing.Color.Black;
            this.btnSupplier.Location = new System.Drawing.Point(8, 262);
            this.btnSupplier.Name = "btnSupplier";
            this.btnSupplier.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnSupplier.Size = new System.Drawing.Size(196, 36);
            this.btnSupplier.TabIndex = 16;
            this.btnSupplier.Text = "Supplier";
            this.btnSupplier.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSupplier.UseVisualStyleBackColor = false;
            // 
            // btnManageAcc
            // 
            this.btnManageAcc.BackColor = System.Drawing.Color.Gainsboro;
            this.btnManageAcc.FlatAppearance.BorderSize = 0;
            this.btnManageAcc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageAcc.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnManageAcc.ForeColor = System.Drawing.Color.Black;
            this.btnManageAcc.Location = new System.Drawing.Point(8, 304);
            this.btnManageAcc.Name = "btnManageAcc";
            this.btnManageAcc.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnManageAcc.Size = new System.Drawing.Size(196, 36);
            this.btnManageAcc.TabIndex = 17;
            this.btnManageAcc.Text = "Manage Account";
            this.btnManageAcc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnManageAcc.UseVisualStyleBackColor = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label2.ForeColor = System.Drawing.Color.DimGray;
            this.label2.Location = new System.Drawing.Point(12, 355);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(198, 17);
            this.label2.TabIndex = 2;
            this.label2.Text = "--------------------------------------";
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.Red;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(14, 382);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(184, 34);
            this.btnLogout.TabIndex = 11;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.SystemColors.Control;
            this.panelMain.Controls.Add(this.panelActivity);
            this.panelMain.Controls.Add(this.cardTodaySales);
            this.panelMain.Controls.Add(this.cardLowStock);
            this.panelMain.Controls.Add(this.cardTotalProducts);
            this.panelMain.Controls.Add(this.lblWelcomeAdmin);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(215, 58);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1049, 623);
            this.panelMain.TabIndex = 3;
            // 
            // panelActivity
            // 
            this.panelActivity.BackColor = System.Drawing.Color.White;
            this.panelActivity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelActivity.Controls.Add(this.dgvRecentActivity);
            this.panelActivity.Controls.Add(this.lblRecentActivity);
            this.panelActivity.Location = new System.Drawing.Point(28, 200);
            this.panelActivity.Name = "panelActivity";
            this.panelActivity.Size = new System.Drawing.Size(969, 390);
            this.panelActivity.TabIndex = 7;
            // 
            // dgvRecentActivity
            // 
            this.dgvRecentActivity.AllowUserToAddRows = false;
            this.dgvRecentActivity.AllowUserToDeleteRows = false;
            this.dgvRecentActivity.BackgroundColor = System.Drawing.Color.White;
            this.dgvRecentActivity.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecentActivity.Location = new System.Drawing.Point(16, 40);
            this.dgvRecentActivity.Name = "dgvRecentActivity";
            this.dgvRecentActivity.ReadOnly = true;
            this.dgvRecentActivity.RowHeadersVisible = false;
            this.dgvRecentActivity.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecentActivity.Size = new System.Drawing.Size(935, 332);
            this.dgvRecentActivity.TabIndex = 1;
            // 
            // lblRecentActivity
            // 
            this.lblRecentActivity.AutoSize = true;
            this.lblRecentActivity.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.lblRecentActivity.ForeColor = System.Drawing.Color.Black;
            this.lblRecentActivity.Location = new System.Drawing.Point(16, 12);
            this.lblRecentActivity.Name = "lblRecentActivity";
            this.lblRecentActivity.Size = new System.Drawing.Size(181, 19);
            this.lblRecentActivity.TabIndex = 0;
            this.lblRecentActivity.Text = "Low Stock / Recent Items";
            // 
            // cardTodaySales
            // 
            this.cardTodaySales.BackColor = System.Drawing.Color.White;
            this.cardTodaySales.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardTodaySales.Controls.Add(this.lblTodaySalesValue);
            this.cardTodaySales.Controls.Add(this.lblTodaySalesTitle);
            this.cardTodaySales.Location = new System.Drawing.Point(692, 65);
            this.cardTodaySales.Name = "cardTodaySales";
            this.cardTodaySales.Size = new System.Drawing.Size(305, 115);
            this.cardTodaySales.TabIndex = 6;
            // 
            // lblTodaySalesValue
            // 
            this.lblTodaySalesValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.lblTodaySalesValue.ForeColor = System.Drawing.Color.Green;
            this.lblTodaySalesValue.Location = new System.Drawing.Point(16, 52);
            this.lblTodaySalesValue.Name = "lblTodaySalesValue";
            this.lblTodaySalesValue.Size = new System.Drawing.Size(270, 35);
            this.lblTodaySalesValue.TabIndex = 1;
            this.lblTodaySalesValue.Text = "---";
            this.lblTodaySalesValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTodaySalesTitle
            // 
            this.lblTodaySalesTitle.AutoSize = true;
            this.lblTodaySalesTitle.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.lblTodaySalesTitle.ForeColor = System.Drawing.Color.Black;
            this.lblTodaySalesTitle.Location = new System.Drawing.Point(16, 14);
            this.lblTodaySalesTitle.Name = "lblTodaySalesTitle";
            this.lblTodaySalesTitle.Size = new System.Drawing.Size(101, 19);
            this.lblTodaySalesTitle.TabIndex = 0;
            this.lblTodaySalesTitle.Text = "Today\'s Sales";
            // 
            // cardLowStock
            // 
            this.cardLowStock.BackColor = System.Drawing.Color.White;
            this.cardLowStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardLowStock.Controls.Add(this.lblLowStockValue);
            this.cardLowStock.Controls.Add(this.lblLowStockTitle);
            this.cardLowStock.Location = new System.Drawing.Point(360, 65);
            this.cardLowStock.Name = "cardLowStock";
            this.cardLowStock.Size = new System.Drawing.Size(305, 115);
            this.cardLowStock.TabIndex = 5;
            // 
            // lblLowStockValue
            // 
            this.lblLowStockValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.lblLowStockValue.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblLowStockValue.Location = new System.Drawing.Point(16, 52);
            this.lblLowStockValue.Name = "lblLowStockValue";
            this.lblLowStockValue.Size = new System.Drawing.Size(270, 35);
            this.lblLowStockValue.TabIndex = 1;
            this.lblLowStockValue.Text = "---";
            this.lblLowStockValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLowStockTitle
            // 
            this.lblLowStockTitle.AutoSize = true;
            this.lblLowStockTitle.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.lblLowStockTitle.ForeColor = System.Drawing.Color.Black;
            this.lblLowStockTitle.Location = new System.Drawing.Point(16, 14);
            this.lblLowStockTitle.Name = "lblLowStockTitle";
            this.lblLowStockTitle.Size = new System.Drawing.Size(141, 19);
            this.lblLowStockTitle.TabIndex = 0;
            this.lblLowStockTitle.Text = "Low Stock Products";
            // 
            // cardTotalProducts
            // 
            this.cardTotalProducts.BackColor = System.Drawing.Color.White;
            this.cardTotalProducts.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardTotalProducts.Controls.Add(this.lblTotalProductsValue);
            this.cardTotalProducts.Controls.Add(this.lblTotalProductsTitle);
            this.cardTotalProducts.Location = new System.Drawing.Point(28, 65);
            this.cardTotalProducts.Name = "cardTotalProducts";
            this.cardTotalProducts.Size = new System.Drawing.Size(305, 115);
            this.cardTotalProducts.TabIndex = 4;
            // 
            // lblTotalProductsValue
            // 
            this.lblTotalProductsValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.lblTotalProductsValue.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTotalProductsValue.Location = new System.Drawing.Point(16, 52);
            this.lblTotalProductsValue.Name = "lblTotalProductsValue";
            this.lblTotalProductsValue.Size = new System.Drawing.Size(270, 35);
            this.lblTotalProductsValue.TabIndex = 1;
            this.lblTotalProductsValue.Text = "---";
            this.lblTotalProductsValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotalProductsTitle
            // 
            this.lblTotalProductsTitle.AutoSize = true;
            this.lblTotalProductsTitle.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalProductsTitle.ForeColor = System.Drawing.Color.Black;
            this.lblTotalProductsTitle.Location = new System.Drawing.Point(16, 14);
            this.lblTotalProductsTitle.Name = "lblTotalProductsTitle";
            this.lblTotalProductsTitle.Size = new System.Drawing.Size(105, 19);
            this.lblTotalProductsTitle.TabIndex = 0;
            this.lblTotalProductsTitle.Text = "Total Products";
            // 
            // lblWelcomeAdmin
            // 
            this.lblWelcomeAdmin.AutoSize = true;
            this.lblWelcomeAdmin.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Bold);
            this.lblWelcomeAdmin.ForeColor = System.Drawing.Color.Black;
            this.lblWelcomeAdmin.Location = new System.Drawing.Point(28, 20);
            this.lblWelcomeAdmin.Name = "lblWelcomeAdmin";
            this.lblWelcomeAdmin.Size = new System.Drawing.Size(185, 26);
            this.lblWelcomeAdmin.TabIndex = 2;
            this.lblWelcomeAdmin.Text = "Welcome, Admin";
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelTop);
            this.Name = "Dashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard";
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelLeft.ResumeLayout(false);
            this.panelLeft.PerformLayout();
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.panelActivity.ResumeLayout(false);
            this.panelActivity.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentActivity)).EndInit();
            this.cardTodaySales.ResumeLayout(false);
            this.cardTodaySales.PerformLayout();
            this.cardLowStock.ResumeLayout(false);
            this.cardLowStock.PerformLayout();
            this.cardTotalProducts.ResumeLayout(false);
            this.cardTotalProducts.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblHome;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblAdminAcc;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblAdministrator;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Label lblWelcomeAdmin;
        private System.Windows.Forms.Panel cardTotalProducts;
        private System.Windows.Forms.Label lblTotalProductsTitle;
        private System.Windows.Forms.Label lblTotalProductsValue;
        private System.Windows.Forms.Panel cardLowStock;
        private System.Windows.Forms.Label lblLowStockTitle;
        private System.Windows.Forms.Label lblLowStockValue;
        private System.Windows.Forms.Panel cardTodaySales;
        private System.Windows.Forms.Label lblTodaySalesTitle;
        private System.Windows.Forms.Label lblTodaySalesValue;
        private System.Windows.Forms.Panel panelActivity;
        private System.Windows.Forms.Label lblRecentActivity;
        private System.Windows.Forms.DataGridView dgvRecentActivity;
        private System.Windows.Forms.Button btnManageAcc;
        private System.Windows.Forms.Button btnSupplier;
        private System.Windows.Forms.Button btnStockAvailability;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnSalesHistory;
        private System.Windows.Forms.Button lblInventory;
        private System.Windows.Forms.Button btnReports;
    }
}
