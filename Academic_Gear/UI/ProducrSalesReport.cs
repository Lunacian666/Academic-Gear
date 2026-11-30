using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic.Database;
using BusinessLogic.Repository;

namespace UI
{
    public partial class ProductSalesReport : Form
    {
        private readonly ProductRepo repository = new ProductRepo();
        private readonly PrintDocument printDocument = new PrintDocument();
        private List<ProductSalesRow> reportRows = new List<ProductSalesRow>();
        private DateTime reportFrom;
        private DateTime reportTo;
        private int printIndex;
        private int pageNumber;
        private decimal reportTotal;
        private bool initializing;

        public PrintPageEventHandler PrintPage { get; }

        private sealed class ProductSalesRow
        {
            public string ProductCode { get; set; }
            public string ProductName { get; set; }
            public string Supplier { get; set; }
            public string Category { get; set; }
            public string Unit { get; set; }
            public int QuantitySold { get; set; }
            public decimal SalesAmount { get; set; }
        }

        public ProductSalesReport()
        {
            InitializeComponent();
            dgvProductSalesReport.ReadOnly = true;
            dgvProductSalesReport.AllowUserToAddRows = false;
            dgvProductSalesReport.AllowUserToDeleteRows = false;
            dgvProductSalesReport.MultiSelect = false;
            dgvProductSalesReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductSalesReport.AutoGenerateColumns = false;
            dgvProductSalesReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            btnBack.Click += (s, e) => Close();
            dtpDateFrom.ValueChanged += (s, e) => { if (!initializing) LoadReport(); };
            dtpTo.ValueChanged += (s, e) => { if (!initializing) LoadReport(); };
            cmbCategory.SelectedIndexChanged += (s, e) => { if (!initializing) LoadReport(); };
            printDocument.DocumentName = "AcademicGear Product Sales Report";
            printDocument.DefaultPageSettings.Landscape = true;
            printDocument.DefaultPageSettings.Margins = new Margins(45, 45, 45, 45);
            printDocument.BeginPrint += (s, e) => { printIndex = 0; pageNumber = 0; };
            printDocument.PrintPage += PrintPage;
            Shown += (s, e) => InitializeReport();
        }

        private void InitializeReport()
        {
            try
            {
                initializing = true;
                dtpDateFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                dtpTo.Value = DateTime.Today;
                cmbCategory.Items.Clear();
                cmbCategory.Items.Add("All Categories");
                foreach (CategoryInfo category in repository.GetCategories())
                    cmbCategory.Items.Add(category);
                cmbCategory.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Product Sales Report Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                initializing = false;
            }
            LoadReport();
        }

        private void LoadReport()
        {
            if (initializing) return;
            if (dtpDateFrom.Value.Date > dtpTo.Value.Date)
            {
                dgvProductSalesReport.Rows.Clear();
                reportRows.Clear();
                reportTotal = 0m;
                lblTotalSales.Text = "PHP 0.00";
                return;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

