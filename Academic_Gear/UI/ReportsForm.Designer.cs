namespace UI
{
    partial class ReportsForm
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
            this.header = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblAdminAcc = new System.Windows.Forms.Label();
            this.lblAdministrator = new System.Windows.Forms.Label();
            this.summaryCard = new System.Windows.Forms.Panel();
            this.lblSalesSummary = new System.Windows.Forms.Label();
            this.lblInventoryGrossSummary = new System.Windows.Forms.Label();
            this.refresh = new System.Windows.Forms.Button();
            this.back = new System.Windows.Forms.Button();
            this.grid = new System.Windows.Forms.DataGridView();

            this.header.SuspendLayout();
            this.summaryCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();

            // 
            // header
            // 
            this.header.BackColor = System.Drawing.Color.Navy;
            this.header.Controls.Add(this.lblTitle);
            this.header.Controls.Add(this.lblAdminAcc);
            this.header.Controls.Add(this.lblAdministrator);
            this.header.Dock = System.Windows.Forms.DockStyle.Top;
            this.header.Location = new System.Drawing.Point(0, 0);
            this.header.Name = "header";
            this.header.Size = new System.Drawing.Size(1280, 56);
            this.header.TabIndex = 0;

            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Britannic Bold", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(24, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(265, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "AcademicGear Reports";

            // 
            // lblAdminAcc
            // 
            this.lblAdminAcc.AutoSize = true;
            this.lblAdminAcc.Font = new System.Drawing.Font("Perpetua Titling MT", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdminAcc.ForeColor = System.Drawing.Color.White;
            this.lblAdminAcc.Location = new System.Drawing.Point(1125, 10);
            this.lblAdminAcc.Name = "lblAdminAcc";
            this.lblAdminAcc.Size = new System.Drawing.Size(93, 17);
            this.lblAdminAcc.TabIndex = 1;
            this.lblAdminAcc.Text = "ADMINACC";

            // 
            // lblAdministrator
            // 
            this.lblAdministrator.AutoSize = true;
            this.lblAdministrator.Font = new System.Drawing.Font("Perpetua Titling MT", 7.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdministrator.ForeColor = System.Drawing.Color.White;
            this.lblAdministrator.Location = new System.Drawing.Point(1126, 30);
            this.lblAdministrator.Name = "lblAdministrator";
            this.lblAdministrator.Size = new System.Drawing.Size(92, 12);
            this.lblAdministrator.TabIndex = 2;
            this.lblAdministrator.Text = "ADMINISTRATOR";

            // 
            // summaryCard
            // 
            this.summaryCard.BackColor = System.Drawing.Color.White;
            this.summaryCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.summaryCard.Controls.Add(this.lblSalesSummary);
            this.summaryCard.Controls.Add(this.lblInventoryGrossSummary);
            this.summaryCard.Location = new System.Drawing.Point(24, 72);
            this.summaryCard.Name = "summaryCard";
            this.summaryCard.Size = new System.Drawing.Size(1232, 78);
            this.summaryCard.TabIndex = 1;

            // 
            // lblSalesSummary
            // 
            this.lblSalesSummary.AutoSize = true;
            this.lblSalesSummary.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSalesSummary.Location = new System.Drawing.Point(18, 12);
            this.lblSalesSummary.Name = "lblSalesSummary";
            this.lblSalesSummary.Size = new System.Drawing.Size(295, 21);
            this.lblSalesSummary.TabIndex = 0;
            this.lblSalesSummary.Text = "Sales: 0   Net: 0.00   Discounts: 0.00";

            // 
            // lblInventoryGrossSummary
            // 
            this.lblInventoryGrossSummary.AutoSize = true;
            this.lblInventoryGrossSummary.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInventoryGrossSummary.Location = new System.Drawing.Point(18, 42);
            this.lblInventoryGrossSummary.Name = "lblInventoryGrossSummary";
            this.lblInventoryGrossSummary.Size = new System.Drawing.Size(310, 21);
            this.lblInventoryGrossSummary.TabIndex = 1;
            this.lblInventoryGrossSummary.Text = "Products: 0   Low stock: 0   Gross: 0.00";

            // 
            // refresh
            // 
            this.refresh.BackColor = System.Drawing.Color.White;
            this.refresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.refresh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.refresh.Location = new System.Drawing.Point(24, 162);
            this.refresh.Name = "refresh";
            this.refresh.Size = new System.Drawing.Size(110, 32);
            this.refresh.TabIndex = 2;
            this.refresh.Text = "Refresh";
            this.refresh.UseVisualStyleBackColor = false;
            this.refresh.Click += new System.EventHandler(this.refresh_Click);

            // 
            // back
            // 
            this.back.BackColor = System.Drawing.Color.Gainsboro;
            this.back.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.back.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.back.Location = new System.Drawing.Point(144, 162);
            this.back.Name = "back";
            this.back.Size = new System.Drawing.Size(110, 32);
            this.back.TabIndex = 3;
            this.back.Text = "Back";
            this.back.UseVisualStyleBackColor = false;
            this.back.Click += new System.EventHandler(this.back_Click);

            // 
            // grid
            // 
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.BackgroundColor = System.Drawing.Color.White;
            this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grid.Location = new System.Drawing.Point(24, 206);
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.RowHeadersWidth = 45;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(1232, 490);
            this.grid.TabIndex = 4;

            // 
            // ReportsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.back);
            this.Controls.Add(this.refresh);
            this.Controls.Add(this.summaryCard);
            this.Controls.Add(this.header);
            this.MinimumSize = new System.Drawing.Size(1280, 720);
            this.Name = "ReportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AcademicGear Reports";
            this.header.ResumeLayout(false);
            this.header.PerformLayout();
            this.summaryCard.ResumeLayout(false);
            this.summaryCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel header;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAdminAcc;
        private System.Windows.Forms.Label lblAdministrator;
        private System.Windows.Forms.Panel summaryCard;
        private System.Windows.Forms.Label lblSalesSummary;
        private System.Windows.Forms.Label lblInventoryGrossSummary;
        private System.Windows.Forms.Button refresh;
        private System.Windows.Forms.Button back;
        private System.Windows.Forms.DataGridView grid;
    }
}