namespace UI
{
    partial class ProductSalesReport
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnPrintReport = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTotalInventoryValue = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvProductSalesReport = new System.Windows.Forms.DataGridView();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpDateFrom = new System.Windows.Forms.DateTimePicker();
            this.lblReportAsOf = new System.Windows.Forms.Label();
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblAdministrator = new System.Windows.Forms.Label();
            this.lblProductSalesReport = new System.Windows.Forms.Label();
            this.lblAdminAcc = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.colProductCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSupplier = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuantitySold = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSalesAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductSalesReport)).BeginInit();
            this.panelTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.SystemColors.HighlightText;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI Variable Text", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.btnCancel.Location = new System.Drawing.Point(727, 611);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(162, 36);
            this.btnCancel.TabIndex = 39;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnPrintReport
            // 
            this.btnPrintReport.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btnPrintReport.Font = new System.Drawing.Font("Segoe UI Variable Text", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintReport.ForeColor = System.Drawing.Color.Snow;
            this.btnPrintReport.Location = new System.Drawing.Point(938, 611);
            this.btnPrintReport.Name = "btnPrintReport";
            this.btnPrintReport.Size = new System.Drawing.Size(162, 36);
            this.btnPrintReport.TabIndex = 38;
            this.btnPrintReport.Text = "Print Report";
            this.btnPrintReport.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.panel1.Controls.Add(this.lblTotalInventoryValue);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(106, 596);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(449, 65);
            this.panel1.TabIndex = 37;
            // 
            // lblTotalInventoryValue
            // 
            this.lblTotalInventoryValue.AutoSize = true;
            this.lblTotalInventoryValue.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalInventoryValue.ForeColor = System.Drawing.Color.Black;
            this.lblTotalInventoryValue.Location = new System.Drawing.Point(251, 15);
            this.lblTotalInventoryValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalInventoryValue.Name = "lblTotalInventoryValue";
            this.lblTotalInventoryValue.Size = new System.Drawing.Size(41, 32);
            this.lblTotalInventoryValue.TabIndex = 4;
            this.lblTotalInventoryValue.Text = "---";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(13, 15);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(151, 32);
            this.label2.TabIndex = 4;
            this.label2.Text = "Total Sales:";
            // 
            // dgvProductSalesReport
            // 
            this.dgvProductSalesReport.AllowUserToAddRows = false;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            this.dgvProductSalesReport.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvProductSalesReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProductSalesReport.BackgroundColor = System.Drawing.Color.White;
            this.dgvProductSalesReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProductSalesReport.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colProductCode,
            this.colProductName,
            this.colSupplier,
            this.colCategory,
            this.colUnit,
            this.colQuantitySold,
            this.colSalesAmount});
            this.dgvProductSalesReport.GridColor = System.Drawing.Color.DimGray;
            this.dgvProductSalesReport.Location = new System.Drawing.Point(35, 152);
            this.dgvProductSalesReport.Name = "dgvProductSalesReport";
            this.dgvProductSalesReport.ReadOnly = true;
            this.dgvProductSalesReport.RowHeadersWidth = 51;
            this.dgvProductSalesReport.RowTemplate.Height = 24;
            this.dgvProductSalesReport.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProductSalesReport.Size = new System.Drawing.Size(1185, 430);
            this.dgvProductSalesReport.TabIndex = 36;
            // 
            // cmbCategory
            // 
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new System.Drawing.Point(1058, 92);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(162, 24);
            this.cmbCategory.TabIndex = 35;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(945, 90);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 25);
            this.label1.TabIndex = 34;
            this.label1.Text = "Category:";
            // 
            // dtpDateFrom
            // 
            this.dtpDateFrom.Location = new System.Drawing.Point(155, 93);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.Size = new System.Drawing.Size(228, 22);
            this.dtpDateFrom.TabIndex = 33;
            // 
            // lblReportAsOf
            // 
            this.lblReportAsOf.AutoSize = true;
            this.lblReportAsOf.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReportAsOf.ForeColor = System.Drawing.Color.Black;
            this.lblReportAsOf.Location = new System.Drawing.Point(30, 90);
            this.lblReportAsOf.Name = "lblReportAsOf";
            this.lblReportAsOf.Size = new System.Drawing.Size(119, 25);
            this.lblReportAsOf.TabIndex = 32;
            this.lblReportAsOf.Text = "Date From:";
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.DarkBlue;
            this.panelTop.Controls.Add(this.lblAdministrator);
            this.panelTop.Controls.Add(this.lblProductSalesReport);
            this.panelTop.Controls.Add(this.lblAdminAcc);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Margin = new System.Windows.Forms.Padding(4);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1262, 71);
            this.panelTop.TabIndex = 31;
            // 
            // lblAdministrator
            // 
            this.lblAdministrator.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAdministrator.AutoSize = true;
            this.lblAdministrator.Font = new System.Drawing.Font("Times New Roman", 7.8F);
            this.lblAdministrator.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblAdministrator.Location = new System.Drawing.Point(1115, 40);
            this.lblAdministrator.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAdministrator.Name = "lblAdministrator";
            this.lblAdministrator.Size = new System.Drawing.Size(112, 15);
            this.lblAdministrator.TabIndex = 3;
            this.lblAdministrator.Text = "ADMINISTRATOR";
            // 
            // lblProductSalesReport
            // 
            this.lblProductSalesReport.AutoSize = true;
            this.lblProductSalesReport.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Bold);
            this.lblProductSalesReport.ForeColor = System.Drawing.Color.White;
            this.lblProductSalesReport.Location = new System.Drawing.Point(27, 18);
            this.lblProductSalesReport.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblProductSalesReport.Name = "lblProductSalesReport";
            this.lblProductSalesReport.Size = new System.Drawing.Size(285, 35);
            this.lblProductSalesReport.TabIndex = 0;
            this.lblProductSalesReport.Text = "Product Sales Report";
            // 
            // lblAdminAcc
            // 
            this.lblAdminAcc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAdminAcc.AutoSize = true;
            this.lblAdminAcc.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblAdminAcc.ForeColor = System.Drawing.Color.White;
            this.lblAdminAcc.Location = new System.Drawing.Point(1119, 17);
            this.lblAdminAcc.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAdminAcc.Name = "lblAdminAcc";
            this.lblAdminAcc.Size = new System.Drawing.Size(101, 19);
            this.lblAdminAcc.TabIndex = 2;
            this.lblAdminAcc.Text = "ADMINACC";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(407, 91);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 25);
            this.label3.TabIndex = 40;
            this.label3.Text = "To:";
            // 
            // dtpTo
            // 
            this.dtpTo.Location = new System.Drawing.Point(458, 94);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(228, 22);
            this.dtpTo.TabIndex = 41;
            // 
            // colProductCode
            // 
            this.colProductCode.HeaderText = "PRODUCT CODE";
            this.colProductCode.MinimumWidth = 6;
            this.colProductCode.Name = "colProductCode";
            this.colProductCode.ReadOnly = true;
            // 
            // colProductName
            // 
            this.colProductName.HeaderText = "PRODUCT NAME";
            this.colProductName.MinimumWidth = 6;
            this.colProductName.Name = "colProductName";
            this.colProductName.ReadOnly = true;
            // 
            // colSupplier
            // 
            this.colSupplier.HeaderText = "SUPPLIER";
            this.colSupplier.MinimumWidth = 6;
            this.colSupplier.Name = "colSupplier";
            this.colSupplier.ReadOnly = true;
            // 
            // colCategory
            // 
            this.colCategory.HeaderText = "CATEGORY";
            this.colCategory.MinimumWidth = 6;
            this.colCategory.Name = "colCategory";
            this.colCategory.ReadOnly = true;
            // 
            // colUnit
            // 
            this.colUnit.HeaderText = "UNIT";
            this.colUnit.MinimumWidth = 6;
            this.colUnit.Name = "colUnit";
            this.colUnit.ReadOnly = true;
            // 
            // colQuantitySold
            // 
            this.colQuantitySold.HeaderText = "QUANTITY SOLD";
            this.colQuantitySold.MinimumWidth = 6;
            this.colQuantitySold.Name = "colQuantitySold";
            this.colQuantitySold.ReadOnly = true;
            // 
            // colSalesAmount
            // 
            this.colSalesAmount.HeaderText = "SALES AMOUNT";
            this.colSalesAmount.MinimumWidth = 6;
            this.colSalesAmount.Name = "colSalesAmount";
            this.colSalesAmount.ReadOnly = true;
            // 
            // ProductSalesReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1262, 673);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnPrintReport);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dgvProductSalesReport);
            this.Controls.Add(this.cmbCategory);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtpDateFrom);
            this.Controls.Add(this.lblReportAsOf);
            this.Controls.Add(this.panelTop);
            this.Name = "ProductSalesReport";
            this.Text = "ProducrSalesReport";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductSalesReport)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnPrintReport;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTotalInventoryValue;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvProductSalesReport;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpDateFrom;
        private System.Windows.Forms.Label lblReportAsOf;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblAdministrator;
        private System.Windows.Forms.Label lblProductSalesReport;
        private System.Windows.Forms.Label lblAdminAcc;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProductCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSupplier;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuantitySold;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSalesAmount;
    }
}