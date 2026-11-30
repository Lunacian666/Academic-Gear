namespace UI
{
    partial class Receipt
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
                System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
                System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
                System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
                System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
                this.btnCancel = new System.Windows.Forms.Button();
                this.btnPrint = new System.Windows.Forms.Button();
                this.panel1 = new System.Windows.Forms.Panel();
                this.lblPayMethod = new System.Windows.Forms.Label();
                this.lblNumChange = new System.Windows.Forms.Label();
                this.lblNumCash = new System.Windows.Forms.Label();
                this.lblNumDiscount = new System.Windows.Forms.Label();
                this.lblNumTotalAmount = new System.Windows.Forms.Label();
                this.lblCash = new System.Windows.Forms.Label();
                this.lblChange = new System.Windows.Forms.Label();
                this.lblPaymentMethod = new System.Windows.Forms.Label();
                this.lblDiscount = new System.Windows.Forms.Label();
                this.lblTotalAmount = new System.Windows.Forms.Label();
                this.label1 = new System.Windows.Forms.Label();
                this.label4 = new System.Windows.Forms.Label();
                this.dgvReceipt = new System.Windows.Forms.DataGridView();
                this.panel3 = new System.Windows.Forms.Panel();
                this.label2 = new System.Windows.Forms.Label();
                this.lblAcademicGear = new System.Windows.Forms.Label();
                this.label5 = new System.Windows.Forms.Label();
                this.panel4 = new System.Windows.Forms.Panel();
                this.lblDateValue = new System.Windows.Forms.Label();
                this.lblCashier = new System.Windows.Forms.Label();
                this.lblCashierName = new System.Windows.Forms.Label();
                this.lblDateTime = new System.Windows.Forms.Label();
                this.clmProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
                this.clmQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
                this.clmPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
                this.clmTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
                this.panel1.SuspendLayout();
                ((System.ComponentModel.ISupportInitialize)(this.dgvReceipt)).BeginInit();
                this.panel3.SuspendLayout();
                this.panel4.SuspendLayout();
                this.SuspendLayout();
                // 
                // panel3 (Header Banner)
                // 
                this.panel3.BackColor = System.Drawing.Color.DarkBlue;
                this.panel3.Controls.Add(this.label2);
                this.panel3.Controls.Add(this.lblAcademicGear);
                this.panel3.Controls.Add(this.label5);
                this.panel3.Location = new System.Drawing.Point(16, 14);
                this.panel3.Margin = new System.Windows.Forms.Padding(2);
                this.panel3.Name = "panel3";
                this.panel3.Size = new System.Drawing.Size(416, 48);
                this.panel3.TabIndex = 58;
                // 
                // lblAcademicGear
                // 
                this.lblAcademicGear.AutoSize = true;
                this.lblAcademicGear.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
                this.lblAcademicGear.ForeColor = System.Drawing.Color.White;
                this.lblAcademicGear.Location = new System.Drawing.Point(122, 11);
                this.lblAcademicGear.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
                this.lblAcademicGear.Name = "lblAcademicGear";
                this.lblAcademicGear.Size = new System.Drawing.Size(172, 25);
                this.lblAcademicGear.TabIndex = 0;
                this.lblAcademicGear.Text = "Academic Gear";
                // 
                // label2
                // 
                this.label2.AutoSize = true;
                this.label2.Font = new System.Drawing.Font("Segoe UI", 7.5F);
                this.label2.ForeColor = System.Drawing.Color.Gainsboro;
                this.label2.Location = new System.Drawing.Point(998, 32);
                this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
                this.label2.Name = "label2";
                this.label2.Size = new System.Drawing.Size(42, 13);
                this.label2.TabIndex = 3;
                this.label2.Text = "Cashier";
                // 
                // label5
                // 
                this.label5.AutoSize = true;
                this.label5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
                this.label5.ForeColor = System.Drawing.Color.White;
                this.label5.Location = new System.Drawing.Point(972, 15);
                this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
                this.label5.Name = "label5";
                this.label5.Size = new System.Drawing.Size(102, 19);
                this.label5.TabIndex = 2;
                this.label5.Text = "CASHIERACC";
                // 
                // panel4 (Metadata Card)
                // 
                this.panel4.BackColor = System.Drawing.Color.White;
                this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                this.panel4.Controls.Add(this.lblDateValue);
                this.panel4.Controls.Add(this.lblCashier);
                this.panel4.Controls.Add(this.lblCashierName);
                this.panel4.Controls.Add(this.lblDateTime);
                this.panel4.Location = new System.Drawing.Point(16, 66);
                this.panel4.Margin = new System.Windows.Forms.Padding(2);
                this.panel4.Name = "panel4";
                this.panel4.Size = new System.Drawing.Size(416, 64);
                this.panel4.TabIndex = 57;
                // 
                // lblDateTime
                // 
                this.lblDateTime.AutoSize = true;
                this.lblDateTime.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
                this.lblDateTime.ForeColor = System.Drawing.Color.Black;
                this.lblDateTime.Location = new System.Drawing.Point(13, 10);
                this.lblDateTime.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
                this.lblDateTime.Name = "lblDateTime";
                this.lblDateTime.Size = new System.Drawing.Size(104, 17);
                this.lblDateTime.TabIndex = 44;
                this.lblDateTime.Text = "Date and Time:";
                // 
                // lblDateValue (Read-Only Timestamp)
                // 
                this.lblDateValue.AutoSize = true;
                this.lblDateValue.Font = new System.Drawing.Font("Segoe UI", 9.5F);
                this.lblDateValue.ForeColor = System.Drawing.Color.Black;
                this.lblDateValue.Location = new System.Drawing.Point(130, 10);
                this.lblDateValue.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
                this.lblDateValue.Name = "lblDateValue";
                this.lblDateValue.Size = new System.Drawing.Size(18, 17);
                this.lblDateValue.TabIndex = 47;
                this.lblDateValue.Text = "-";
                // 
                // lblCashier
                // 
                this.lblCashier.AutoSize = true;
                this.lblCashier.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
                this.lblCashier.ForeColor = System.Drawing.Color.Black;
                this.lblCashier.Location = new System.Drawing.Point(13, 35);
                this.lblCashier.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
                this.lblCashier.Name = "lblCashier";
                this.lblCashier.Size = new System.Drawing.Size(58, 17);
                this.lblCashier.TabIndex = 46;
                this.lblCashier.Text = "Cashier:";
                // 
                // lblCashierName
                // 
                this.lblCashierName.AutoSize = true;
                this.lblCashierName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
                this.lblCashierName.ForeColor = System.Drawing.Color.DarkBlue;
                this.lblCashierName.Location = new System.Drawing.Point(130, 35);
                this.lblCashierName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
                this.lblCashierName.Name = "lblCashierName";
                this.lblCashierName.Size = new System.Drawing.Size(26, 17);
                this.lblCashierName.TabIndex = 45;
                this.lblCashierName.Text = ".....";
                // 
                // dgvReceipt
                // 
                this.dgvReceipt.AllowUserToAddRows = false;
                this.dgvReceipt.AllowUserToDeleteRows = false;
                this.dgvReceipt.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
                this.dgvReceipt.BackgroundColor = System.Drawing.Color.White;
                this.dgvReceipt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                this.dgvReceipt.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
                this.dgvReceipt.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                this.dgvReceipt.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clmProductName,
            this.clmQty,
            this.clmPrice,
            this.clmTotal});
                this.dgvReceipt.EnableHeadersVisualStyles = false;
                this.dgvReceipt.Location = new System.Drawing.Point(16, 136);
                this.dgvReceipt.Margin = new System.Windows.Forms.Padding(2);
                this.dgvReceipt.Name = "dgvReceipt";
                this.dgvReceipt.ReadOnly = true;
                this.dgvReceipt.RowHeadersVisible = false;
                this.dgvReceipt.RowHeadersWidth = 51;
                this.dgvReceipt.RowTemplate.Height = 24;
                this.dgvReceipt.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
                this.dgvReceipt.Size = new System.Drawing.Size(416, 216);
                this.dgvReceipt.TabIndex = 60;
                // 
                // clmProductName
                // 
                dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
                this.clmProductName.DefaultCellStyle = dataGridViewCellStyle13;
                this.clmProductName.FillWeight = 95.42435F;
                this.clmProductName.HeaderText = "PRODUCT NAME";
                this.clmProductName.MinimumWidth = 6;
                this.clmProductName.Name = "clmProductName";
                this.clmProductName.ReadOnly = true;
                // 
                // clmQty
                // 
                dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
                this.clmQty.DefaultCellStyle = dataGridViewCellStyle14;
                this.clmQty.FillWeight = 35.0048F;
                this.clmQty.HeaderText = "QTY";
                this.clmQty.MinimumWidth = 6;
                this.clmQty.Name = "clmQty";
                this.clmQty.ReadOnly = true;
                // 
                // clmPrice
                // 
                dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
                this.clmPrice.DefaultCellStyle = dataGridViewCellStyle15;
                this.clmPrice.FillWeight = 96.98203F;
                this.clmPrice.HeaderText = "PRICE";
                this.clmPrice.MinimumWidth = 6;
                this.clmPrice.Name = "clmPrice";
                this.clmPrice.ReadOnly = true;
                // 
                // clmTotal
                // 
                dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
                this.clmTotal.DefaultCellStyle = dataGridViewCellStyle16;
                this.clmTotal.FillWeight = 172.5888F;
                this.clmTotal.HeaderText = "TOTAL";
                this.clmTotal.MinimumWidth = 6;
                this.clmTotal.Name = "clmTotal";
                this.clmTotal.ReadOnly = true;
                // 
                // panel1 (Summary Card)
                // 
                this.panel1.BackColor = System.Drawing.Color.White;
                this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                this.panel1.Controls.Add(this.lblPayMethod);
                this.panel1.Controls.Add(this.lblNumChange);
                this.panel1.Controls.Add(this.lblNumCash);
                this.panel1.Controls.Add(this.lblNumDiscount);
                this.panel1.Controls.Add(this.lblNumTotalAmount);
                this.panel1.Controls.Add(this.lblCash);
                this.panel1.Controls.Add(this.lblChange);
                this.panel1.Controls.Add(this.lblPaymentMethod);
                this.panel1.Controls.Add(this.lblDiscount);
                this.panel1.Controls.Add(this.lblTotalAmount);
                this.panel1.Controls.Add(this.label1);
                this.panel1.Controls.Add(this.label4);
                this.panel1.Location = new System.Drawing.Point(16, 358);
                this.panel1.Margin = new System.Windows.Forms.Padding(2);
                this.panel1.Name = "panel1";
                this.panel1.Size = new System.Drawing.Size(416, 90);
                this.panel1.TabIndex = 59;
                // 
                // lblTotalAmount
                // 
                this.lblTotalAmount.AutoSize = true;
                this.lblTotalAmount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
                this.lblTotalAmount.ForeColor = System.Drawing.Color.Black;
                this.lblTotalAmount.Location = new System.Drawing.Point(13, 8);
                this.lblTotalAmount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
                this.lblTotalAmount.Name = "lblTotalAmount";
                this.lblTotalAmount.Size = new System.Drawing.Size(96, 17);
                this.lblTotalAmount.TabIndex = 48;
                this.lblTotalAmount.Text = "Total Amount:";
                // 
                // lblNumTotalAmount
                // 
                this.lblNumTotalAmount.AutoSize = true;
                this.lblNumTotalAmount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
                this.lblNumTotalAmount.ForeColor = System.Drawing.Color.DarkBlue;
                this.lblNumTotalAmount.Location = new System.Drawing.Point(148, 8);
                this.lblNumTotalAmount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
                this.lblNumTotalAmount.Name = "lblNumTotalAmount";
                this.lblNumTotalAmount.Size = new System.Drawing.Size(44, 17);
                this.lblNumTotalAmount.TabIndex = 48;
                this.lblNumTotalAmount.Text = "₱0.00";
                // 
                // lblCash
                // 
                this.lblCash.AutoSize = true;
                this.lblCash.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
                this.lblCash.ForeColor = System.Drawing.Color.Black;
                this.lblCash.Location = new System.Drawing.Point(225, 8);
                this.lblCash.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
                this.lblCash.Name = "lblCash";
                this.lblCash.Size = new System.Drawing.Size(42, 17);
                this.lblCash.TabIndex = 50;
                this.lblCash.Text = "Cash:";
                // 
                // lblNumCash
                // 
                this.lblNumCash.AutoSize = true;
                this.lblNumCash.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
                this.lblNumCash.ForeColor = System.Drawing.Color.Black;
                this.lblNumCash.Location = new System.Drawing.Point(298, 8);
                this.lblNumCash.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
                this.lblNumCash.Name = "lblNumCash";
                this.lblNumCash.Size = new System.Drawing.Size(44, 17);
                this.lblNumCash.TabIndex = 52;
                this.lblNumCash.Text = "₱0.00";
                // 
                // lblDiscount
                // 
                this.lblDiscount.AutoSize = true;
                this.lblDiscount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
                this.lblDiscount.ForeColor = System.Drawing.Color.Black;
                this.lblDiscount.Location = new System.Drawing.Point(13, 34);
                this.lblDiscount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
                this.lblDiscount.Name = "lblDiscount";
                this.lblDiscount.Size = new System.Drawing.Size(67, 17);
                this.lblDiscount.TabIndex = 49;
                this.lblDiscount.Text = "Discount:";
                // 
                // lblNumDiscount
                // 
                this.lblNumDiscount.AutoSize = true;
                this.lblNumDiscount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
                this.lblNumDiscount.ForeColor = System.Drawing.Color.Black;
                this.lblNumDiscount.Location = new System.Drawing.Point(148, 34);
                this.lblNumDiscount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
                this.lblNumDiscount.Name = "lblNumDiscount";
                this.lblNumDiscount.Size = new System.Drawing.Size(44, 17);
                this.lblNumDiscount.TabIndex = 51;
                this.lblNumDiscount.Text = "₱0.00";
                // 
                // lblChange
                // 
                this.lblChange.AutoSize = true;
                this.lblChange.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
                this.lblChange.ForeColor = System.Drawing.Color.Black;
                this.lblChange.Location = new System.Drawing.Point(225, 34);
                this.lblChange.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
                this.lblChange.Name = "lblChange";
                this.lblChange.Size = new System.Drawing.Size(58, 17);
                this.lblChange.TabIndex = 49;
                this.lblChange.Text = "Change:";
                // 
                // lblNumChange
                // 
                this.lblNumChange.AutoSize = true;
                this.lblNumChange.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
                this.lblNumChange.ForeColor = System.Drawing.Color.Black;
                this.lblNumChange.Location = new System.Drawing.Point(298, 34);
                this.lblNumChange.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
                this.lblNumChange.Name = "lblNumChange";
                this.lblNumChange.Size = new System.Drawing.Size(44, 17);
                this.lblNumChange.TabIndex = 53;
                this.lblNumChange.Text = "₱0.00";
                // 
                // lblPaymentMethod
                // 
                this.lblPaymentMethod.AutoSize = true;
                this.lblPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
                this.lblPaymentMethod.ForeColor = System.Drawing.Color.Black;
                this.lblPaymentMethod.Location = new System.Drawing.Point(13, 62);
                this.lblPaymentMethod.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
                this.lblPaymentMethod.Name = "lblPaymentMethod";
                this.lblPaymentMethod.Size = new System.Drawing.Size(119, 17);
                this.lblPaymentMethod.TabIndex = 49;
                this.lblPaymentMethod.Text = "Payment Method:";
                // 
                // lblPayMethod
                // 
                this.lblPayMethod.AutoSize = true;
                this.lblPayMethod.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
                this.lblPayMethod.ForeColor = System.Drawing.Color.DarkBlue;
                this.lblPayMethod.Location = new System.Drawing.Point(148, 62);
                this.lblPayMethod.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
                this.lblPayMethod.Name = "lblPayMethod";
                this.lblPayMethod.Size = new System.Drawing.Size(26, 17);
                this.lblPayMethod.TabIndex = 54;
                this.lblPayMethod.Text = ".....";
                // 
                // label1
                // 
                this.label1.AutoSize = true;
                this.label1.Font = new System.Drawing.Font("Segoe UI", 7.5F);
                this.label1.ForeColor = System.Drawing.Color.Gainsboro;
                this.label1.Location = new System.Drawing.Point(998, 32);
                this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
                this.label1.Name = "label1";
                this.label1.Size = new System.Drawing.Size(42, 13);
                this.label1.TabIndex = 3;
                this.label1.Text = "Cashier";
                // 
                // label4
                // 
                this.label4.AutoSize = true;
                this.label4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
                this.label4.ForeColor = System.Drawing.Color.White;
                this.label4.Location = new System.Drawing.Point(972, 15);
                this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
                this.label4.Name = "label4";
                this.label4.Size = new System.Drawing.Size(102, 19);
                this.label4.TabIndex = 2;
                this.label4.Text = "CASHIERACC";
                // 
                // btnPrint
                // 
                this.btnPrint.BackColor = System.Drawing.Color.DarkBlue;
                this.btnPrint.FlatAppearance.BorderSize = 0;
                this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                this.btnPrint.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
                this.btnPrint.ForeColor = System.Drawing.Color.White;
                this.btnPrint.Location = new System.Drawing.Point(84, 460);
                this.btnPrint.Margin = new System.Windows.Forms.Padding(2);
                this.btnPrint.Name = "btnPrint";
                this.btnPrint.Size = new System.Drawing.Size(120, 32);
                this.btnPrint.TabIndex = 61;
                this.btnPrint.Text = "Print";
                this.btnPrint.UseVisualStyleBackColor = false;
                this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
                // 
                // btnCancel
                // 
                this.btnCancel.BackColor = System.Drawing.Color.White;
                this.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.DarkBlue;
                this.btnCancel.FlatAppearance.BorderSize = 1;
                this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
                this.btnCancel.ForeColor = System.Drawing.Color.DarkBlue;
                this.btnCancel.Location = new System.Drawing.Point(242, 460);
                this.btnCancel.Margin = new System.Windows.Forms.Padding(2);
                this.btnCancel.Name = "btnCancel";
                this.btnCancel.Size = new System.Drawing.Size(120, 32);
                this.btnCancel.TabIndex = 62;
                this.btnCancel.Text = "Cancel";
                this.btnCancel.UseVisualStyleBackColor = false;
                this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
                // 
                // Receipt
                // 
                this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
                this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
                this.BackColor = System.Drawing.Color.WhiteSmoke;
                this.ClientSize = new System.Drawing.Size(448, 506);
                this.Controls.Add(this.btnCancel);
                this.Controls.Add(this.btnPrint);
                this.Controls.Add(this.panel1);
                this.Controls.Add(this.dgvReceipt);
                this.Controls.Add(this.panel3);
                this.Controls.Add(this.panel4);
                this.Font = new System.Drawing.Font("Segoe UI", 9F);
                this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
                this.Margin = new System.Windows.Forms.Padding(2);
                this.MaximizeBox = false;
                this.MinimizeBox = false;
                this.Name = "Receipt";
                this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
                this.Text = "Receipt";
                this.panel1.ResumeLayout(false);
                this.panel1.PerformLayout();
                ((System.ComponentModel.ISupportInitialize)(this.dgvReceipt)).EndInit();
                this.panel3.ResumeLayout(false);
                this.panel3.PerformLayout();
                this.panel4.ResumeLayout(false);
                this.panel4.PerformLayout();
                this.ResumeLayout(false);

            }
        }

        #endregion

        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblPayMethod;
        private System.Windows.Forms.Label lblNumChange;
        private System.Windows.Forms.Label lblNumCash;
        private System.Windows.Forms.Label lblNumDiscount;
        private System.Windows.Forms.Label lblNumTotalAmount;
        private System.Windows.Forms.Label lblCash;
        private System.Windows.Forms.Label lblChange;
        private System.Windows.Forms.Label lblPaymentMethod;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dgvReceipt;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblAcademicGear;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label lblDateValue;
        private System.Windows.Forms.Label lblCashier;
        private System.Windows.Forms.Label lblCashierName;
        private System.Windows.Forms.Label lblDateTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmTotal;
    }
}