namespace UI
{
    partial class PointOfSale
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
            {
                this.panelTop = new System.Windows.Forms.Panel();
                this.lblProducts = new System.Windows.Forms.Label();
                this.btnSearchPN = new System.Windows.Forms.Button();
                this.txtSearchProduct = new System.Windows.Forms.TextBox();
                this.lblCashierAcc = new System.Windows.Forms.Label();
                this.lblCashier = new System.Windows.Forms.Label();
                this.dgvProducts = new System.Windows.Forms.DataGridView();
                this.ProductCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
                this.ProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
                this.Category = new System.Windows.Forms.DataGridViewTextBoxColumn();
                this.Price = new System.Windows.Forms.DataGridViewTextBoxColumn();
                this.AvailableStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
                this.lblQuantity = new System.Windows.Forms.Label();
                this.udQuantity = new System.Windows.Forms.NumericUpDown();
                this.btnAddProduct = new System.Windows.Forms.Button();
                this.panel1 = new System.Windows.Forms.Panel();
                this.lblSalesItems = new System.Windows.Forms.Label();
                this.btnClear = new System.Windows.Forms.Button();
                this.label1 = new System.Windows.Forms.Label();
                this.label3 = new System.Windows.Forms.Label();
                this.dgvSalesItem = new System.Windows.Forms.DataGridView();
                this.clmProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
                this.clmQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
                this.clmPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
                this.clmTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
                this.panel3 = new System.Windows.Forms.Panel();
                this.lblPayment = new System.Windows.Forms.Label();
                this.label2 = new System.Windows.Forms.Label();
                this.label5 = new System.Windows.Forms.Label();
                this.panel4 = new System.Windows.Forms.Panel();
                this.lblSubTotal = new System.Windows.Forms.Label();
                this.lblNumSubTotal = new System.Windows.Forms.Label();
                this.lblDiscount = new System.Windows.Forms.Label();
                this.txtDiscount = new System.Windows.Forms.TextBox();
                this.lblChangeLabel = new System.Windows.Forms.Label();
                this.lblNumDiscount = new System.Windows.Forms.Label();
                this.lblTotalAmount = new System.Windows.Forms.Label();
                this.lblNumTotalAmount = new System.Windows.Forms.Label();
                this.btnProcessPayment = new System.Windows.Forms.Button();
                this.panel2 = new System.Windows.Forms.Panel();
                this.btnNewSale = new System.Windows.Forms.Button();
                this.btnPrintReceipt = new System.Windows.Forms.Button();
                this.btnCancelSale = new System.Windows.Forms.Button();

                this.panelTop.SuspendLayout();
                ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
                ((System.ComponentModel.ISupportInitialize)(this.udQuantity)).BeginInit();
                this.panel1.SuspendLayout();
                ((System.ComponentModel.ISupportInitialize)(this.dgvSalesItem)).BeginInit();
                this.panel3.SuspendLayout();
                this.panel4.SuspendLayout();
                this.panel2.SuspendLayout();
                this.SuspendLayout();

                // 
                // panelTop
                // 
                this.panelTop.BackColor = System.Drawing.Color.DarkBlue;
                this.panelTop.Controls.Add(this.lblProducts);
                this.panelTop.Controls.Add(this.lblCashierAcc);
                this.panelTop.Controls.Add(this.lblCashier);
                this.panelTop.Location = new System.Drawing.Point(0, 0);
                this.panelTop.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
                this.panelTop.Name = "panelTop";
                this.panelTop.Size = new System.Drawing.Size(1280, 56);
                this.panelTop.TabIndex = 0;

                // 
                // lblProducts
                // 
                this.lblProducts.AutoSize = true;
                this.lblProducts.BackColor = System.Drawing.Color.DarkBlue;
                this.lblProducts.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
                this.lblProducts.ForeColor = System.Drawing.Color.White;
                this.lblProducts.Location = new System.Drawing.Point(24, 13);
                this.lblProducts.Name = "lblProducts";
                this.lblProducts.Size = new System.Drawing.Size(222, 28);
                this.lblProducts.TabIndex = 0;
                this.lblProducts.Text = "Point of Sale";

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
                // btnSearchPN
                // 
                this.btnSearchPN.BackColor = System.Drawing.Color.DarkBlue;
                this.btnSearchPN.FlatAppearance.BorderSize = 0;
                this.btnSearchPN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                this.btnSearchPN.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
                this.btnSearchPN.ForeColor = System.Drawing.Color.White;
                this.btnSearchPN.Location = new System.Drawing.Point(24, 70);
                this.btnSearchPN.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
                this.btnSearchPN.Name = "btnSearchPN";
                this.btnSearchPN.Size = new System.Drawing.Size(92, 30);
                this.btnSearchPN.TabIndex = 1;
                this.btnSearchPN.Text = "Search";
                this.btnSearchPN.UseVisualStyleBackColor = false;

                // 
                // txtSearchProduct
                // 
                this.txtSearchProduct.BackColor = System.Drawing.Color.White;
                this.txtSearchProduct.Font = new System.Drawing.Font("Segoe UI", 10F);
                this.txtSearchProduct.ForeColor = System.Drawing.Color.Black;
                this.txtSearchProduct.Location = new System.Drawing.Point(124, 72);
                this.txtSearchProduct.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
                this.txtSearchProduct.Name = "txtSearchProduct";
                this.txtSearchProduct.Size = new System.Drawing.Size(496, 25);
                this.txtSearchProduct.TabIndex = 2;
                this.txtSearchProduct.Text = "Search by product name...";

                // 
                // dgvProducts
                // 
                this.dgvProducts.BackgroundColor = System.Drawing.Color.White;
                this.dgvProducts.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                this.dgvProducts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.ProductCode,
                this.ProductName,
                this.Category,
                this.Price,
                this.AvailableStock
            });
                this.dgvProducts.EnableHeadersVisualStyles = false;
                this.dgvProducts.Location = new System.Drawing.Point(24, 108);
                this.dgvProducts.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
                this.dgvProducts.Name = "dgvProducts";
                this.dgvProducts.RowHeadersWidth = 36;
                this.dgvProducts.RowTemplate.Height = 26;
                this.dgvProducts.Size = new System.Drawing.Size(596, 466);
                this.dgvProducts.TabIndex = 3;

                // 
                // ProductCode
                // 
                this.ProductCode.HeaderText = "PRODUCT CODE";
                this.ProductCode.MinimumWidth = 6;
                this.ProductCode.Name = "ProductCode";
                this.ProductCode.Width = 110;

                // 
                // ProductName
                // 
                this.ProductName.HeaderText = "PRODUCT NAME";
                this.ProductName.MinimumWidth = 6;
                this.ProductName.Name = "ProductName";
                this.ProductName.Width = 140;

                // 
                // Category
                // 
                this.Category.HeaderText = "CATEGORY";
                this.Category.MinimumWidth = 6;
                this.Category.Name = "Category";
                this.Category.Width = 110;

                // 
                // Price
                // 
                this.Price.HeaderText = "PRICE";
                this.Price.MinimumWidth = 6;
                this.Price.Name = "Price";
                this.Price.Width = 90;

                // 
                // AvailableStock
                // 
                this.AvailableStock.HeaderText = "AVAILABLE STOCK";
                this.AvailableStock.MinimumWidth = 6;
                this.AvailableStock.Name = "AvailableStock";
                this.AvailableStock.Width = 110;

                // 
                // lblQuantity
                // 
                this.lblQuantity.AutoSize = true;
                this.lblQuantity.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
                this.lblQuantity.Location = new System.Drawing.Point(24, 588);
                this.lblQuantity.Name = "lblQuantity";
                this.lblQuantity.Size = new System.Drawing.Size(80, 19);
                this.lblQuantity.TabIndex = 4;
                this.lblQuantity.Text = "Quantity:";

                // 
                // udQuantity
                // 
                this.udQuantity.Font = new System.Drawing.Font("Segoe UI", 10F);
                this.udQuantity.Location = new System.Drawing.Point(110, 586);
                this.udQuantity.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
                this.udQuantity.Name = "udQuantity";
                this.udQuantity.Size = new System.Drawing.Size(110, 25);
                this.udQuantity.TabIndex = 5;

                // 
                // btnAddProduct
                // 
                this.btnAddProduct.BackColor = System.Drawing.Color.DarkBlue;
                this.btnAddProduct.FlatAppearance.BorderSize = 0;
                this.btnAddProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                this.btnAddProduct.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
                this.btnAddProduct.ForeColor = System.Drawing.Color.White;
                this.btnAddProduct.Location = new System.Drawing.Point(234, 583);
                this.btnAddProduct.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
                this.btnAddProduct.Name = "btnAddProduct";
                this.btnAddProduct.Size = new System.Drawing.Size(145, 32);
                this.btnAddProduct.TabIndex = 6;
                this.btnAddProduct.Text = "Add Product";
                this.btnAddProduct.UseVisualStyleBackColor = false;

                // 
                // panel1
                // 
                this.panel1.BackColor = System.Drawing.Color.White;
                this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                this.panel1.Controls.Add(this.lblSalesItems);
                this.panel1.Controls.Add(this.btnClear);
                this.panel1.Controls.Add(this.label1);
                this.panel1.Controls.Add(this.label3);
                this.panel1.Location = new System.Drawing.Point(636, 70);
                this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
                this.panel1.Name = "panel1";
                this.panel1.Size = new System.Drawing.Size(620, 44);
                this.panel1.TabIndex = 7;

                // 
                // lblSalesItems
                // 
                this.lblSalesItems.AutoSize = true;
                this.lblSalesItems.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
                this.lblSalesItems.ForeColor = System.Drawing.Color.DarkBlue;
                this.lblSalesItems.Location = new System.Drawing.Point(14, 10);
                this.lblSalesItems.Name = "lblSalesItems";
                this.lblSalesItems.Size = new System.Drawing.Size(96, 20);
                this.lblSalesItems.TabIndex = 0;
                this.lblSalesItems.Text = "Sales Items";

                // 
                // btnClear
                // 
                this.btnClear.BackColor = System.Drawing.Color.Gainsboro;
                this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
                this.btnClear.Location = new System.Drawing.Point(524, 7);
                this.btnClear.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
                this.btnClear.Name = "btnClear";
                this.btnClear.Size = new System.Drawing.Size(80, 28);
                this.btnClear.TabIndex = 1;
                this.btnClear.Text = "Clear";
                this.btnClear.UseVisualStyleBackColor = false;

                // 
                // label1
                // 
                this.label1.AutoSize = true;
                this.label1.Name = "label1";
                this.label1.Size = new System.Drawing.Size(10, 13);
                this.label1.TabIndex = 2;
                this.label1.Text = "";
                this.label1.Visible = false;

                // 
                // label3
                // 
                this.label3.AutoSize = true;
                this.label3.Name = "label3";
                this.label3.Size = new System.Drawing.Size(10, 13);
                this.label3.TabIndex = 3;
                this.label3.Text = "";
                this.label3.Visible = false;

                // 
                // dgvSalesItem
                // 
                this.dgvSalesItem.BackgroundColor = System.Drawing.Color.White;
                this.dgvSalesItem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                this.dgvSalesItem.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                this.dgvSalesItem.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.clmProductName,
                this.clmQty,
                this.clmPrice,
                this.clmTotal
            });
                this.dgvSalesItem.EnableHeadersVisualStyles = false;
                this.dgvSalesItem.Location = new System.Drawing.Point(636, 114);
                this.dgvSalesItem.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
                this.dgvSalesItem.Name = "dgvSalesItem";
                this.dgvSalesItem.RowHeadersWidth = 36;
                this.dgvSalesItem.RowTemplate.Height = 26;
                this.dgvSalesItem.Size = new System.Drawing.Size(620, 260);
                this.dgvSalesItem.TabIndex = 8;

                // 
                // clmProductName
                // 
                this.clmProductName.HeaderText = "PRODUCT NAME";
                this.clmProductName.MinimumWidth = 6;
                this.clmProductName.Name = "clmProductName";
                this.clmProductName.Width = 150;

                // 
                // clmQty
                // 
                this.clmQty.HeaderText = "QTY";
                this.clmQty.MinimumWidth = 6;
                this.clmQty.Name = "clmQty";
                this.clmQty.Width = 70;

                // 
                // clmPrice
                // 
                this.clmPrice.HeaderText = "PRICE";
                this.clmPrice.MinimumWidth = 6;
                this.clmPrice.Name = "clmPrice";
                this.clmPrice.Width = 90;

                // 
                // clmTotal
                // 
                this.clmTotal.HeaderText = "TOTAL";
                this.clmTotal.MinimumWidth = 6;
                this.clmTotal.Name = "clmTotal";
                this.clmTotal.Width = 90;

                // 
                // panel3
                // 
                this.panel3.BackColor = System.Drawing.Color.White;
                this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                this.panel3.Controls.Add(this.lblPayment);
                this.panel3.Controls.Add(this.label2);
                this.panel3.Controls.Add(this.label5);
                this.panel3.Location = new System.Drawing.Point(636, 388);
                this.panel3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
                this.panel3.Name = "panel3";
                this.panel3.Size = new System.Drawing.Size(620, 40);
                this.panel3.TabIndex = 9;

                // 
                // lblPayment
                // 
                this.lblPayment.AutoSize = true;
                this.lblPayment.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
                this.lblPayment.ForeColor = System.Drawing.Color.DarkBlue;
                this.lblPayment.Location = new System.Drawing.Point(14, 9);
                this.lblPayment.Name = "lblPayment";
                this.lblPayment.Size = new System.Drawing.Size(140, 20);
                this.lblPayment.TabIndex = 0;
                this.lblPayment.Text = "Cash Payment";

                // 
                // label2
                // 
                this.label2.AutoSize = true;
                this.label2.Name = "label2";
                this.label2.Size = new System.Drawing.Size(10, 13);
                this.label2.TabIndex = 1;
                this.label2.Text = "";
                this.label2.Visible = false;

                // 
                // label5
                // 
                this.label5.AutoSize = true;
                this.label5.Name = "label5";
                this.label5.Size = new System.Drawing.Size(10, 13);
                this.label5.TabIndex = 2;
                this.label5.Text = "";
                this.label5.Visible = false;

                // 
                // panel4
                // 
                this.panel4.BackColor = System.Drawing.Color.White;
                this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                this.panel4.Controls.Add(this.lblSubTotal);
                this.panel4.Controls.Add(this.lblNumSubTotal);
                this.panel4.Controls.Add(this.lblDiscount);
                this.panel4.Controls.Add(this.txtDiscount);
                this.panel4.Controls.Add(this.lblChangeLabel);
                this.panel4.Controls.Add(this.lblNumDiscount);
                this.panel4.Controls.Add(this.lblTotalAmount);
                this.panel4.Controls.Add(this.lblNumTotalAmount);
                this.panel4.Location = new System.Drawing.Point(636, 428);
                this.panel4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
                this.panel4.Name = "panel4";
                this.panel4.Size = new System.Drawing.Size(620, 198);
                this.panel4.TabIndex = 10;

                // 
                // lblSubTotal
                // 
                this.lblSubTotal.AutoSize = true;
                this.lblSubTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
                this.lblSubTotal.Location = new System.Drawing.Point(20, 18);
                this.lblSubTotal.Name = "lblSubTotal";
                this.lblSubTotal.Size = new System.Drawing.Size(78, 19);
                this.lblSubTotal.TabIndex = 0;
                this.lblSubTotal.Text = "Subtotal:";

                // 
                // lblNumSubTotal
                // 
                this.lblNumSubTotal.AutoSize = true;
                this.lblNumSubTotal.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
                this.lblNumSubTotal.Location = new System.Drawing.Point(490, 18);
                this.lblNumSubTotal.Name = "lblNumSubTotal";
                this.lblNumSubTotal.Size = new System.Drawing.Size(46, 19);
                this.lblNumSubTotal.TabIndex = 1;
                this.lblNumSubTotal.Text = "0.00";

                // 
                // lblDiscount
                // 
                this.lblDiscount.AutoSize = true;
                this.lblDiscount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
                this.lblDiscount.Location = new System.Drawing.Point(20, 58);
                this.lblDiscount.Name = "lblDiscount";
                this.lblDiscount.Size = new System.Drawing.Size(115, 19);
                this.lblDiscount.TabIndex = 2;
                this.lblDiscount.Text = "Cash Tendered:";

                // 
                // txtDiscount
                // 
                this.txtDiscount.Font = new System.Drawing.Font("Segoe UI", 10F);
                this.txtDiscount.Location = new System.Drawing.Point(450, 55);
                this.txtDiscount.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
                this.txtDiscount.Name = "txtDiscount";
                this.txtDiscount.Size = new System.Drawing.Size(145, 25);
                this.txtDiscount.TabIndex = 3;

                // 
                // lblChangeLabel
                // 
                this.lblChangeLabel.AutoSize = true;
                this.lblChangeLabel.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
                this.lblChangeLabel.ForeColor = System.Drawing.Color.DarkBlue;
                this.lblChangeLabel.Location = new System.Drawing.Point(20, 98);
                this.lblChangeLabel.Name = "lblChangeLabel";
                this.lblChangeLabel.Size = new System.Drawing.Size(72, 19);
                this.lblChangeLabel.TabIndex = 4;
                this.lblChangeLabel.Text = "Change:";

                // 
                // lblNumDiscount
                // 
                this.lblNumDiscount.AutoSize = true;
                this.lblNumDiscount.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
                this.lblNumDiscount.ForeColor = System.Drawing.Color.Green;
                this.lblNumDiscount.Location = new System.Drawing.Point(490, 98);
                this.lblNumDiscount.Name = "lblNumDiscount";
                this.lblNumDiscount.Size = new System.Drawing.Size(44, 20);
                this.lblNumDiscount.TabIndex = 5;
                this.lblNumDiscount.Text = "0.00";

                // 
                // lblTotalAmount
                // 
                this.lblTotalAmount.AutoSize = true;
                this.lblTotalAmount.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
                this.lblTotalAmount.ForeColor = System.Drawing.Color.DarkBlue;
                this.lblTotalAmount.Location = new System.Drawing.Point(20, 148);
                this.lblTotalAmount.Name = "lblTotalAmount";
                this.lblTotalAmount.Size = new System.Drawing.Size(128, 21);
                this.lblTotalAmount.TabIndex = 6;
                this.lblTotalAmount.Text = "Total Amount:";

                // 
                // lblNumTotalAmount
                // 
                this.lblNumTotalAmount.AutoSize = true;
                this.lblNumTotalAmount.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
                this.lblNumTotalAmount.ForeColor = System.Drawing.Color.Green;
                this.lblNumTotalAmount.Location = new System.Drawing.Point(490, 148);
                this.lblNumTotalAmount.Name = "lblNumTotalAmount";
                this.lblNumTotalAmount.Size = new System.Drawing.Size(55, 23);
                this.lblNumTotalAmount.TabIndex = 7;
                this.lblNumTotalAmount.Text = "0.00";

                // 
                // btnProcessPayment
                // 
                this.btnProcessPayment.BackColor = System.Drawing.Color.DarkBlue;
                this.btnProcessPayment.FlatAppearance.BorderSize = 0;
                this.btnProcessPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                this.btnProcessPayment.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
                this.btnProcessPayment.ForeColor = System.Drawing.Color.White;
                this.btnProcessPayment.Location = new System.Drawing.Point(636, 642);
                this.btnProcessPayment.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
                this.btnProcessPayment.Name = "btnProcessPayment";
                this.btnProcessPayment.Size = new System.Drawing.Size(620, 46);
                this.btnProcessPayment.TabIndex = 11;
                this.btnProcessPayment.Text = "Process Payment";
                this.btnProcessPayment.UseVisualStyleBackColor = false;

                // 
                // panel2
                // 
                this.panel2.BackColor = System.Drawing.Color.Gainsboro;
                this.panel2.Controls.Add(this.btnNewSale);
                this.panel2.Controls.Add(this.btnPrintReceipt);
                this.panel2.Controls.Add(this.btnCancelSale);
                this.panel2.Location = new System.Drawing.Point(0, 636);
                this.panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
                this.panel2.Name = "panel2";
                this.panel2.Size = new System.Drawing.Size(625, 84);
                this.panel2.TabIndex = 12;

                // 
                // btnNewSale
                // 
                this.btnNewSale.BackColor = System.Drawing.Color.White;
                this.btnNewSale.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                this.btnNewSale.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
                this.btnNewSale.Location = new System.Drawing.Point(24, 18);
                this.btnNewSale.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
                this.btnNewSale.Name = "btnNewSale";
                this.btnNewSale.Size = new System.Drawing.Size(145, 38);
                this.btnNewSale.TabIndex = 0;
                this.btnNewSale.Text = "New Sale";
                this.btnNewSale.UseVisualStyleBackColor = false;

                // 
                // btnPrintReceipt
                // 
                this.btnPrintReceipt.BackColor = System.Drawing.Color.White;
                this.btnPrintReceipt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                this.btnPrintReceipt.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
                this.btnPrintReceipt.Location = new System.Drawing.Point(183, 18);
                this.btnPrintReceipt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
                this.btnPrintReceipt.Name = "btnPrintReceipt";
                this.btnPrintReceipt.Size = new System.Drawing.Size(145, 38);
                this.btnPrintReceipt.TabIndex = 1;
                this.btnPrintReceipt.Text = "Print Receipt";
                this.btnPrintReceipt.UseVisualStyleBackColor = false;
                this.btnPrintReceipt.Click += new System.EventHandler(this.btnPrintReceipt_Click);

                // 
                // btnCancelSale
                // 
                this.btnCancelSale.BackColor = System.Drawing.Color.Red;
                this.btnCancelSale.FlatAppearance.BorderSize = 0;
                this.btnCancelSale.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                this.btnCancelSale.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
                this.btnCancelSale.ForeColor = System.Drawing.Color.White;
                this.btnCancelSale.Location = new System.Drawing.Point(342, 18);
                this.btnCancelSale.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
                this.btnCancelSale.Name = "btnCancelSale";
                this.btnCancelSale.Size = new System.Drawing.Size(145, 38);
                this.btnCancelSale.TabIndex = 2;
                this.btnCancelSale.Text = "Cancel Sale";
                this.btnCancelSale.UseVisualStyleBackColor = false;
                this.btnCancelSale.Click += new System.EventHandler(this.btnCancelSale_Click);

                // 
                // PointOfSale
                // 
                this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
                this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
                this.BackColor = System.Drawing.Color.WhiteSmoke;
                this.ClientSize = new System.Drawing.Size(1280, 720);
                this.Controls.Add(this.btnProcessPayment);
                this.Controls.Add(this.panel4);
                this.Controls.Add(this.panel3);
                this.Controls.Add(this.dgvSalesItem);
                this.Controls.Add(this.panel1);
                this.Controls.Add(this.btnAddProduct);
                this.Controls.Add(this.udQuantity);
                this.Controls.Add(this.lblQuantity);
                this.Controls.Add(this.dgvProducts);
                this.Controls.Add(this.txtSearchProduct);
                this.Controls.Add(this.btnSearchPN);
                this.Controls.Add(this.panel2);
                this.Controls.Add(this.panelTop);
                this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
                this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
                this.MaximizeBox = false;
                this.Name = "PointOfSale";
                this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
                this.Text = "PointOfSale";
                this.panelTop.ResumeLayout(false);
                this.panelTop.PerformLayout();
                ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
                ((System.ComponentModel.ISupportInitialize)(this.udQuantity)).EndInit();
                this.panel1.ResumeLayout(false);
                this.panel1.PerformLayout();
                ((System.ComponentModel.ISupportInitialize)(this.dgvSalesItem)).EndInit();
                this.panel3.ResumeLayout(false);
                this.panel3.PerformLayout();
                this.panel4.ResumeLayout(false);
                this.panel4.PerformLayout();
                this.panel2.ResumeLayout(false);
                this.ResumeLayout(false);
                this.PerformLayout();
            }
        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblProducts;
        private System.Windows.Forms.Button btnSearchPN;
        private System.Windows.Forms.TextBox txtSearchProduct;
        private System.Windows.Forms.Label lblCashierAcc;
        private System.Windows.Forms.Label lblCashier;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductCode;
        private new System.Windows.Forms.DataGridViewTextBoxColumn ProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Category;
        private System.Windows.Forms.DataGridViewTextBoxColumn Price;
        private System.Windows.Forms.DataGridViewTextBoxColumn AvailableStock;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown udQuantity;
        private System.Windows.Forms.Button btnAddProduct;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblSalesItems;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvSalesItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmTotal;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblPayment;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label lblSubTotal;
        private System.Windows.Forms.Label lblNumSubTotal;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.TextBox txtDiscount;
        private System.Windows.Forms.Label lblChangeLabel;
        private System.Windows.Forms.Label lblNumDiscount;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.Label lblNumTotalAmount;
        private System.Windows.Forms.Button btnProcessPayment;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnNewSale;
        private System.Windows.Forms.Button btnPrintReceipt;
        private System.Windows.Forms.Button btnCancelSale;
    }
}
