namespace UI
{
    partial class SearchReceipt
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
            this.btnBack = new System.Windows.Forms.Button();
            this.dtReceipt = new System.Windows.Forms.DateTimePicker();
            this.dgSearchReceipt = new System.Windows.Forms.DataGridView();
            this.clmReceiptNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmCashier = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmPaymentMethid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clmView = new System.Windows.Forms.DataGridViewButtonColumn();
            this.lblPayment = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.btnSearchReceipt = new System.Windows.Forms.Button();
            this.txtSearchReceipt = new System.Windows.Forms.TextBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblReceipt = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbPayment = new System.Windows.Forms.ComboBox();

            ((System.ComponentModel.ISupportInitialize)(this.dgSearchReceipt)).BeginInit();
            this.panel3.SuspendLayout();
            this.SuspendLayout();

            // 
            // panel3 (Top Header Banner)
            // 
            this.panel3.BackColor = System.Drawing.Color.DarkBlue;
            this.panel3.Controls.Add(this.btnBack);
            this.panel3.Controls.Add(this.lblReceipt);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Controls.Add(this.label5);
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1280, 60);
            this.panel3.TabIndex = 66;

            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.White;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.DarkBlue;
            this.btnBack.Location = new System.Drawing.Point(20, 15);
            this.btnBack.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(86, 30);
            this.btnBack.TabIndex = 73;
            this.btnBack.Text = "<- Back";
            this.btnBack.UseVisualStyleBackColor = false;

            // 
            // lblReceipt
            // 
            this.lblReceipt.AutoSize = true;
            this.lblReceipt.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblReceipt.ForeColor = System.Drawing.Color.White;
            this.lblReceipt.Location = new System.Drawing.Point(120, 15);
            this.lblReceipt.Name = "lblReceipt";
            this.lblReceipt.Size = new System.Drawing.Size(96, 28);
            this.lblReceipt.TabIndex = 4;
            this.lblReceipt.Text = "Receipt";

            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(1135, 11);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(102, 19);
            this.label5.TabIndex = 2;
            this.label5.Text = "CASHIERACC";

            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Regular);
            this.label2.ForeColor = System.Drawing.Color.Gainsboro;
            this.label2.Location = new System.Drawing.Point(1152, 32);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 15);
            this.label2.TabIndex = 3;
            this.label2.Text = "Cashier";

            // 
            // btnSearchReceipt
            // 
            this.btnSearchReceipt.BackColor = System.Drawing.Color.DarkBlue;
            this.btnSearchReceipt.FlatAppearance.BorderSize = 0;
            this.btnSearchReceipt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchReceipt.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSearchReceipt.ForeColor = System.Drawing.Color.White;
            this.btnSearchReceipt.Location = new System.Drawing.Point(24, 80);
            this.btnSearchReceipt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSearchReceipt.Name = "btnSearchReceipt";
            this.btnSearchReceipt.Size = new System.Drawing.Size(92, 30);
            this.btnSearchReceipt.TabIndex = 68;
            this.btnSearchReceipt.Text = "Search";
            this.btnSearchReceipt.UseVisualStyleBackColor = false;

            // 
            // txtSearchReceipt
            // 
            this.txtSearchReceipt.BackColor = System.Drawing.Color.White;
            this.txtSearchReceipt.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearchReceipt.ForeColor = System.Drawing.Color.Black;
            this.txtSearchReceipt.Location = new System.Drawing.Point(124, 82);
            this.txtSearchReceipt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtSearchReceipt.Name = "txtSearchReceipt";
            this.txtSearchReceipt.Size = new System.Drawing.Size(310, 25);
            this.txtSearchReceipt.TabIndex = 67;
            this.txtSearchReceipt.Text = "Search by Receipt Number....";

            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDate.ForeColor = System.Drawing.Color.Black;
            this.lblDate.Location = new System.Drawing.Point(465, 85);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(42, 19);
            this.lblDate.TabIndex = 69;
            this.lblDate.Text = "Date:";

            // 
            // dtReceipt
            // 
            this.dtReceipt.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtReceipt.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtReceipt.Location = new System.Drawing.Point(515, 83);
            this.dtReceipt.Name = "dtReceipt";
            this.dtReceipt.Size = new System.Drawing.Size(260, 24);
            this.dtReceipt.TabIndex = 72;

            // 
            // lblPayment
            // 
            this.lblPayment.AutoSize = true;
            this.lblPayment.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPayment.ForeColor = System.Drawing.Color.Black;
            this.lblPayment.Location = new System.Drawing.Point(815, 85);
            this.lblPayment.Name = "lblPayment";
            this.lblPayment.Size = new System.Drawing.Size(73, 19);
            this.lblPayment.TabIndex = 70;
            this.lblPayment.Text = "Payment:";
            this.lblPayment.TextAlign = System.Drawing.ContentAlignment.TopRight;

            // 
            // cmbPayment
            // 
            this.cmbPayment.BackColor = System.Drawing.Color.White;
            this.cmbPayment.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbPayment.FormattingEnabled = true;
            this.cmbPayment.Location = new System.Drawing.Point(896, 82);
            this.cmbPayment.Name = "cmbPayment";
            this.cmbPayment.Size = new System.Drawing.Size(360, 25);
            this.cmbPayment.TabIndex = 74;

            // 
            // dgSearchReceipt
            // 
            this.dgSearchReceipt.BackgroundColor = System.Drawing.Color.White;
            this.dgSearchReceipt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgSearchReceipt.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgSearchReceipt.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.clmReceiptNo,
                this.clmDate,
                this.clmCashier,
                this.clmTotal,
                this.clmPaymentMethid,
                this.clmView
            });
            this.dgSearchReceipt.EnableHeadersVisualStyles = false;
            this.dgSearchReceipt.Location = new System.Drawing.Point(24, 124);
            this.dgSearchReceipt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgSearchReceipt.Name = "dgSearchReceipt";
            this.dgSearchReceipt.RowHeadersWidth = 36;
            this.dgSearchReceipt.RowTemplate.Height = 26;
            this.dgSearchReceipt.Size = new System.Drawing.Size(1232, 572);
            this.dgSearchReceipt.TabIndex = 71;

            // 
            // Columns
            // 
            this.clmReceiptNo.HeaderText = "RECEIPT NO.";
            this.clmReceiptNo.MinimumWidth = 6;
            this.clmReceiptNo.Name = "clmReceiptNo";
            this.clmReceiptNo.Width = 140;

            this.clmDate.HeaderText = "DATE";
            this.clmDate.MinimumWidth = 6;
            this.clmDate.Name = "clmDate";
            this.clmDate.Width = 220;

            this.clmCashier.HeaderText = "CASHIER";
            this.clmCashier.MinimumWidth = 6;
            this.clmCashier.Name = "clmCashier";
            this.clmCashier.Width = 190;

            this.clmTotal.HeaderText = "TOTAL";
            this.clmTotal.MinimumWidth = 6;
            this.clmTotal.Name = "clmTotal";
            this.clmTotal.Width = 180;

            this.clmPaymentMethid.HeaderText = "PAYMENT METHOD";
            this.clmPaymentMethid.MinimumWidth = 6;
            this.clmPaymentMethid.Name = "clmPaymentMethid";
            this.clmPaymentMethid.Width = 200;

            this.clmView.HeaderText = "VIEW";
            this.clmView.MinimumWidth = 6;
            this.clmView.Name = "clmView";
            this.clmView.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.clmView.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.clmView.Width = 120;

            // 
            // SearchReceipt
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.dgSearchReceipt);
            this.Controls.Add(this.cmbPayment);
            this.Controls.Add(this.lblPayment);
            this.Controls.Add(this.dtReceipt);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.txtSearchReceipt);
            this.Controls.Add(this.btnSearchReceipt);
            this.Controls.Add(this.panel3);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "SearchReceipt";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SearchReceipt";

            ((System.ComponentModel.ISupportInitialize)(this.dgSearchReceipt)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.DateTimePicker dtReceipt;
        private System.Windows.Forms.DataGridView dgSearchReceipt;
        private System.Windows.Forms.Label lblPayment;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Button btnSearchReceipt;
        private System.Windows.Forms.TextBox txtSearchReceipt;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblReceipt;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmReceiptNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmCashier;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn clmPaymentMethid;
        private System.Windows.Forms.DataGridViewButtonColumn clmView;
        public System.Windows.Forms.ComboBox cmbPayment;
    }
}