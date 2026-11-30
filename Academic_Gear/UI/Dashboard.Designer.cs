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
            this.btnSalesReport = new System.Windows.Forms.Button();
            this.btnInventoryReport = new System.Windows.Forms.Button();
            this.btnProducts = new System.Windows.Forms.Button();
            this.lblBrand = new System.Windows.Forms.Label();
            this.btnHome = new System.Windows.Forms.Button();
            this.lblInventory = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnSalesHistory = new System.Windows.Forms.Button();
            this.btnSupplier = new System.Windows.Forms.Button();
            this.btnManageAcc = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlReportSubmenu = new System.Windows.Forms.FlowLayoutPanel();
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
            this.panelTop.Margin = new System.Windows.Forms.Padding(4);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1685, 71);
            this.panelTop.TabIndex = 0;
            // 
            // lblAdministrator
            // 
            this.lblAdministrator.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAdministrator.AutoSize = true;
            this.lblAdministrator.Font = new System.Drawing.Font("Times New Roman", 7.8F);
            this.lblAdministrator.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblAdministrator.Location = new System.Drawing.Point(1493, 38);
            this.lblAdministrator.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAdministrator.Name = "lblAdministrator";
            this.lblAdministrator.Size = new System.Drawing.Size(112, 15);
            this.lblAdministrator.TabIndex = 3;
            this.lblAdministrator.Text = "ADMINISTRATOR";
            // 
            // lblHome
            // 
            this.lblHome.AutoSize = true;
            this.lblHome.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Bold);
            this.lblHome.ForeColor = System.Drawing.Color.White;
            this.lblHome.Location = new System.Drawing.Point(32, 17);
            this.lblHome.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHome.Name = "lblHome";
            this.lblHome.Size = new System.Drawing.Size(248, 35);
            this.lblHome.TabIndex = 0;
            this.lblHome.Text = "Admin Dashboard";
            // 
            // lblAdminAcc
            // 
            this.lblAdminAcc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAdminAcc.AutoSize = true;
            this.lblAdminAcc.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblAdminAcc.ForeColor = System.Drawing.Color.White;
            this.lblAdminAcc.Location = new System.Drawing.Point(1493, 15);
            this.lblAdminAcc.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAdminAcc.Name = "lblAdminAcc";
            this.lblAdminAcc.Size = new System.Drawing.Size(101, 19);
            this.lblAdminAcc.TabIndex = 2;
            this.lblAdminAcc.Text = "ADMINACC";
            // 
            // panelLeft
            // 
            this.panelLeft.BackColor = System.Drawing.Color.Gainsboro;
            this.panelLeft.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelLeft.Controls.Add(this.btnSalesReport);
            this.panelLeft.Controls.Add(this.btnInventoryReport);
            this.panelLeft.Controls.Add(this.btnProducts);
            this.panelLeft.Controls.Add(this.lblBrand);
            this.panelLeft.Controls.Add(this.btnHome);
            this.panelLeft.Controls.Add(this.lblInventory);
            this.panelLeft.Controls.Add(this.btnReports);
            this.panelLeft.Controls.Add(this.btnSalesHistory);
            this.panelLeft.Controls.Add(this.btnSupplier);
            this.panelLeft.Controls.Add(this.btnManageAcc);
            this.panelLeft.Controls.Add(this.label2);
            this.panelLeft.Controls.Add(this.btnLogout);
            this.panelLeft.Controls.Add(this.pnlReportSubmenu);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 71);
            this.panelLeft.Margin = new System.Windows.Forms.Padding(4);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(286, 767);
            this.panelLeft.TabIndex = 1;
            // 
            // btnSalesReport
            // 
            this.btnSalesReport.BackColor = System.Drawing.Color.Gainsboro;
            this.btnSalesReport.FlatAppearance.BorderSize = 0;
            this.btnSalesReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalesReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalesReport.ForeColor = System.Drawing.Color.Black;
            this.btnSalesReport.Location = new System.Drawing.Point(47, 383);
            this.btnSalesReport.Margin = new System.Windows.Forms.Padding(4);
            this.btnSalesReport.Name = "btnSalesReport";
            this.btnSalesReport.Padding = new System.Windows.Forms.Padding(13, 0, 0, 0);
            this.btnSalesReport.Size = new System.Drawing.Size(234, 38);
            this.btnSalesReport.TabIndex = 20;
            this.btnSalesReport.Text = "Sales";
            this.btnSalesReport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSalesReport.UseVisualStyleBackColor = false;
            // 
            // btnInventoryReport
            // 
            this.btnInventoryReport.BackColor = System.Drawing.Color.Gainsboro;
            this.btnInventoryReport.FlatAppearance.BorderSize = 0;
            this.btnInventoryReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInventoryReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInventoryReport.ForeColor = System.Drawing.Color.Black;
            this.btnInventoryReport.Location = new System.Drawing.Point(47, 337);
            this.btnInventoryReport.Margin = new System.Windows.Forms.Padding(4);
            this.btnInventoryReport.Name = "btnInventoryReport";
            this.btnInventoryReport.Padding = new System.Windows.Forms.Padding(13, 0, 0, 0);
            this.btnInventoryReport.Size = new System.Drawing.Size(226, 38);
            this.btnInventoryReport.TabIndex = 19;
            this.btnInventoryReport.Text = "Inventory";
            this.btnInventoryReport.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInventoryReport.UseVisualStyleBackColor = false;
            // 
            // btnProducts
            // 
            this.btnProducts.BackColor = System.Drawing.Color.Gainsboro;
            this.btnProducts.FlatAppearance.BorderSize = 0;
            this.btnProducts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProducts.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnProducts.ForeColor = System.Drawing.Color.Black;
            this.btnProducts.Location = new System.Drawing.Point(11, 186);
            this.btnProducts.Margin = new System.Windows.Forms.Padding(4);
            this.btnProducts.Name = "btnProducts";
            this.btnProducts.Padding = new System.Windows.Forms.Padding(13, 0, 0, 0);
            this.btnProducts.Size = new System.Drawing.Size(261, 44);
            this.btnProducts.TabIndex = 18;
            this.btnProducts.Text = "Products";
            this.btnProducts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProducts.UseVisualStyleBackColor = false;
            this.btnProducts.Click += new System.EventHandler(this.btnProducts_Click);
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblBrand.Location = new System.Drawing.Point(19, 20);
            this.lblBrand.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(180, 23);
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
            this.btnHome.Location = new System.Drawing.Point(11, 64);
            this.btnHome.Margin = new System.Windows.Forms.Padding(4);
            this.btnHome.Name = "btnHome";
            this.btnHome.Padding = new System.Windows.Forms.Padding(13, 0, 0, 0);
            this.btnHome.Size = new System.Drawing.Size(261, 44);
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
            this.lblInventory.Location = new System.Drawing.Point(11, 240);
            this.lblInventory.Margin = new System.Windows.Forms.Padding(4);
            this.lblInventory.Name = "lblInventory";
            this.lblInventory.Padding = new System.Windows.Forms.Padding(13, 0, 0, 0);
            this.lblInventory.Size = new System.Drawing.Size(261, 44);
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
            this.btnReports.Location = new System.Drawing.Point(7, 295);
            this.btnReports.Margin = new System.Windows.Forms.Padding(4);
            this.btnReports.Name = "btnReports";
            this.btnReports.Padding = new System.Windows.Forms.Padding(13, 0, 0, 0);
            this.btnReports.Size = new System.Drawing.Size(261, 44);
            this.btnReports.TabIndex = 13;
            this.btnReports.Text = "Reports";
            this.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // btnSalesHistory
            // 
            this.btnSalesHistory.BackColor = System.Drawing.Color.Gainsboro;
            this.btnSalesHistory.FlatAppearance.BorderSize = 0;
            this.btnSalesHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalesHistory.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnSalesHistory.ForeColor = System.Drawing.Color.Black;
            this.btnSalesHistory.Location = new System.Drawing.Point(12, 424);
            this.btnSalesHistory.Margin = new System.Windows.Forms.Padding(4);
            this.btnSalesHistory.Name = "btnSalesHistory";
            this.btnSalesHistory.Padding = new System.Windows.Forms.Padding(13, 0, 0, 0);
            this.btnSalesHistory.Size = new System.Drawing.Size(261, 44);
            this.btnSalesHistory.TabIndex = 14;
            this.btnSalesHistory.Text = "Sales History";
            this.btnSalesHistory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSalesHistory.UseVisualStyleBackColor = false;
            this.btnSalesHistory.Click += new System.EventHandler(this.btnSalesHistory_Click);
            // 
            // btnSupplier
            // 
            this.btnSupplier.BackColor = System.Drawing.Color.Gainsboro;
            this.btnSupplier.FlatAppearance.BorderSize = 0;
            this.btnSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupplier.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnSupplier.ForeColor = System.Drawing.Color.Black;
            this.btnSupplier.Location = new System.Drawing.Point(12, 127);
            this.btnSupplier.Margin = new System.Windows.Forms.Padding(4);
            this.btnSupplier.Name = "btnSupplier";
            this.btnSupplier.Padding = new System.Windows.Forms.Padding(13, 0, 0, 0);
            this.btnSupplier.Size = new System.Drawing.Size(261, 44);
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
            this.btnManageAcc.Location = new System.Drawing.Point(12, 476);
            this.btnManageAcc.Margin = new System.Windows.Forms.Padding(4);
            this.btnManageAcc.Name = "btnManageAcc";
            this.btnManageAcc.Padding = new System.Windows.Forms.Padding(13, 0, 0, 0);
            this.btnManageAcc.Size = new System.Drawing.Size(261, 44);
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
            this.label2.Location = new System.Drawing.Point(19, 543);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(237, 20);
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
            this.btnLogout.Location = new System.Drawing.Point(22, 576);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(4);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(245, 42);
            this.btnLogout.TabIndex = 11;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // pnlReportSubmenu
            // 
            this.pnlReportSubmenu.Location = new System.Drawing.Point(33, 337);
            this.pnlReportSubmenu.Name = "pnlReportSubmenu";
            this.pnlReportSubmenu.Size = new System.Drawing.Size(242, 97);
            this.pnlReportSubmenu.TabIndex = 21;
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
            this.panelMain.Location = new System.Drawing.Point(286, 71);
            this.panelMain.Margin = new System.Windows.Forms.Padding(4);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1399, 767);
            this.panelMain.TabIndex = 3;
            // 
            // panelActivity
            // 
            this.panelActivity.BackColor = System.Drawing.Color.White;
            this.panelActivity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelActivity.Controls.Add(this.dgvRecentActivity);
            this.panelActivity.Controls.Add(this.lblRecentActivity);
            this.panelActivity.Location = new System.Drawing.Point(37, 246);
            this.panelActivity.Margin = new System.Windows.Forms.Padding(4);
            this.panelActivity.Name = "panelActivity";
            this.panelActivity.Size = new System.Drawing.Size(1291, 480);
            this.panelActivity.TabIndex = 7;
            // 
            // dgvRecentActivity
            // 
            this.dgvRecentActivity.AllowUserToAddRows = false;
            this.dgvRecentActivity.AllowUserToDeleteRows = false;
            this.dgvRecentActivity.BackgroundColor = System.Drawing.Color.White;
            this.dgvRecentActivity.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecentActivity.Location = new System.Drawing.Point(21, 49);
            this.dgvRecentActivity.Margin = new System.Windows.Forms.Padding(4);
            this.dgvRecentActivity.Name = "dgvRecentActivity";
            this.dgvRecentActivity.ReadOnly = true;
            this.dgvRecentActivity.RowHeadersVisible = false;
            this.dgvRecentActivity.RowHeadersWidth = 51;
            this.dgvRecentActivity.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecentActivity.Size = new System.Drawing.Size(1247, 409);
            this.dgvRecentActivity.TabIndex = 1;
            // 
            // lblRecentActivity
            // 
            this.lblRecentActivity.AutoSize = true;
            this.lblRecentActivity.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.lblRecentActivity.ForeColor = System.Drawing.Color.Black;
            this.lblRecentActivity.Location = new System.Drawing.Point(21, 15);
            this.lblRecentActivity.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRecentActivity.Name = "lblRecentActivity";
            this.lblRecentActivity.Size = new System.Drawing.Size(228, 23);
            this.lblRecentActivity.TabIndex = 0;
            this.lblRecentActivity.Text = "Low Stock / Recent Items";
            // 
            // cardTodaySales
            // 
            this.cardTodaySales.BackColor = System.Drawing.Color.White;
            this.cardTodaySales.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardTodaySales.Controls.Add(this.lblTodaySalesValue);
            this.cardTodaySales.Controls.Add(this.lblTodaySalesTitle);
            this.cardTodaySales.Location = new System.Drawing.Point(923, 80);
            this.cardTodaySales.Margin = new System.Windows.Forms.Padding(4);
            this.cardTodaySales.Name = "cardTodaySales";
            this.cardTodaySales.Size = new System.Drawing.Size(406, 141);
            this.cardTodaySales.TabIndex = 6;
            // 
            // lblTodaySalesValue
            // 
            this.lblTodaySalesValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.lblTodaySalesValue.ForeColor = System.Drawing.Color.Green;
            this.lblTodaySalesValue.Location = new System.Drawing.Point(21, 64);
            this.lblTodaySalesValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTodaySalesValue.Name = "lblTodaySalesValue";
            this.lblTodaySalesValue.Size = new System.Drawing.Size(360, 43);
            this.lblTodaySalesValue.TabIndex = 1;
            this.lblTodaySalesValue.Text = "---";
            this.lblTodaySalesValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTodaySalesTitle
            // 
            this.lblTodaySalesTitle.AutoSize = true;
            this.lblTodaySalesTitle.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.lblTodaySalesTitle.ForeColor = System.Drawing.Color.Black;
            this.lblTodaySalesTitle.Location = new System.Drawing.Point(21, 17);
            this.lblTodaySalesTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTodaySalesTitle.Name = "lblTodaySalesTitle";
            this.lblTodaySalesTitle.Size = new System.Drawing.Size(124, 23);
            this.lblTodaySalesTitle.TabIndex = 0;
            this.lblTodaySalesTitle.Text = "Today\'s Sales";
            // 
            // cardLowStock
            // 
            this.cardLowStock.BackColor = System.Drawing.Color.White;
            this.cardLowStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardLowStock.Controls.Add(this.lblLowStockValue);
            this.cardLowStock.Controls.Add(this.lblLowStockTitle);
            this.cardLowStock.Location = new System.Drawing.Point(480, 80);
            this.cardLowStock.Margin = new System.Windows.Forms.Padding(4);
            this.cardLowStock.Name = "cardLowStock";
            this.cardLowStock.Size = new System.Drawing.Size(406, 141);
            this.cardLowStock.TabIndex = 5;
            // 
            // lblLowStockValue
            // 
            this.lblLowStockValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.lblLowStockValue.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblLowStockValue.Location = new System.Drawing.Point(21, 64);
            this.lblLowStockValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLowStockValue.Name = "lblLowStockValue";
            this.lblLowStockValue.Size = new System.Drawing.Size(360, 43);
            this.lblLowStockValue.TabIndex = 1;
            this.lblLowStockValue.Text = "---";
            this.lblLowStockValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLowStockTitle
            // 
            this.lblLowStockTitle.AutoSize = true;
            this.lblLowStockTitle.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.lblLowStockTitle.ForeColor = System.Drawing.Color.Black;
            this.lblLowStockTitle.Location = new System.Drawing.Point(21, 17);
            this.lblLowStockTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLowStockTitle.Name = "lblLowStockTitle";
            this.lblLowStockTitle.Size = new System.Drawing.Size(179, 23);
            this.lblLowStockTitle.TabIndex = 0;
            this.lblLowStockTitle.Text = "Low Stock Products";
            // 
            // cardTotalProducts
            // 
            this.cardTotalProducts.BackColor = System.Drawing.Color.White;
            this.cardTotalProducts.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardTotalProducts.Controls.Add(this.lblTotalProductsValue);
            this.cardTotalProducts.Controls.Add(this.lblTotalProductsTitle);
            this.cardTotalProducts.Location = new System.Drawing.Point(37, 80);
            this.cardTotalProducts.Margin = new System.Windows.Forms.Padding(4);
            this.cardTotalProducts.Name = "cardTotalProducts";
            this.cardTotalProducts.Size = new System.Drawing.Size(406, 141);
            this.cardTotalProducts.TabIndex = 4;
            // 
            // lblTotalProductsValue
            // 
            this.lblTotalProductsValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.lblTotalProductsValue.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTotalProductsValue.Location = new System.Drawing.Point(21, 64);
            this.lblTotalProductsValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalProductsValue.Name = "lblTotalProductsValue";
            this.lblTotalProductsValue.Size = new System.Drawing.Size(360, 43);
            this.lblTotalProductsValue.TabIndex = 1;
            this.lblTotalProductsValue.Text = "---";
            this.lblTotalProductsValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotalProductsTitle
            // 
            this.lblTotalProductsTitle.AutoSize = true;
            this.lblTotalProductsTitle.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalProductsTitle.ForeColor = System.Drawing.Color.Black;
            this.lblTotalProductsTitle.Location = new System.Drawing.Point(21, 17);
            this.lblTotalProductsTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalProductsTitle.Name = "lblTotalProductsTitle";
            this.lblTotalProductsTitle.Size = new System.Drawing.Size(132, 23);
            this.lblTotalProductsTitle.TabIndex = 0;
            this.lblTotalProductsTitle.Text = "Total Products";
            // 
            // lblWelcomeAdmin
            // 
            this.lblWelcomeAdmin.AutoSize = true;
            this.lblWelcomeAdmin.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Bold);
            this.lblWelcomeAdmin.ForeColor = System.Drawing.Color.Black;
            this.lblWelcomeAdmin.Location = new System.Drawing.Point(37, 25);
            this.lblWelcomeAdmin.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblWelcomeAdmin.Name = "lblWelcomeAdmin";
            this.lblWelcomeAdmin.Size = new System.Drawing.Size(227, 35);
            this.lblWelcomeAdmin.TabIndex = 2;
            this.lblWelcomeAdmin.Text = "Welcome, Admin";
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1685, 838);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelTop);
            this.Margin = new System.Windows.Forms.Padding(4);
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
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnSalesHistory;
        private System.Windows.Forms.Button lblInventory;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnProducts;
        private System.Windows.Forms.Button btnInventoryReport;
        private System.Windows.Forms.Button btnSalesReport;
        private System.Windows.Forms.FlowLayoutPanel pnlReportSubmenu;
    }
}
