using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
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
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1280, 720);
            Size = new Size(1280, 720);
            AlignReportLayout();

            dgvProductSalesReport.ReadOnly = true;
            dgvProductSalesReport.AllowUserToAddRows = false;
            dgvProductSalesReport.AllowUserToDeleteRows = false;
            dgvProductSalesReport.MultiSelect = false;
            dgvProductSalesReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductSalesReport.AutoGenerateColumns = false;
            dgvProductSalesReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            ConfigureGridColumns();

            btnBack.Click += (s, e) => Close();
            dtpDateFrom.ValueChanged += (s, e) => { if (!initializing) LoadReport(); };
            dtpTo.ValueChanged += (s, e) => { if (!initializing) LoadReport(); };
            cmbCategory.SelectedIndexChanged += (s, e) => { if (!initializing) LoadReport(); };

            printDocument.DocumentName = "AcademicGear Product Sales Report";
            printDocument.DefaultPageSettings.Landscape = true;
            printDocument.DefaultPageSettings.Margins = new Margins(45, 45, 45, 45);
            printDocument.BeginPrint += (s, e) => { printIndex = 0; pageNumber = 0; };
            printDocument.PrintPage += PrintDocument_PrintPage;

            Shown += (s, e) => InitializeReport();
        }

        private void AlignReportLayout()
        {
            const int leftMargin = 40;
            const int rightEdge = 1240; // 1280 - 40 right margin
            const int filterY = 128;

            // 1. Align Date From -> To -> Category evenly across the 1200px width
            lblReportAsOf.Location = new Point(leftMargin, filterY);
            dtpDateFrom.Location = new Point(155, filterY + 1);
            dtpDateFrom.Size = new Size(210, 24);

            label3.Location = new Point(385, filterY);
            dtpTo.Location = new Point(425, filterY + 1);
            dtpTo.Size = new Size(210, 24);

            cmbCategory.Size = new Size(220, 25);
            cmbCategory.Location = new Point(rightEdge - cmbCategory.Width, filterY);
            label1.Location = new Point(cmbCategory.Left - label1.Width - 10, filterY);

            // 2. Align grid left & right edges (40 to 1240)
            dgvProductSalesReport.Location = new Point(leftMargin, 168);
            dgvProductSalesReport.Size = new Size(rightEdge - leftMargin, 420);

            // 3. Center Total Sales panel under the grid and align the value cleanly
            panel1.Size = new Size(460, 56);
            panel1.Location = new Point((1280 - panel1.Width) / 2, 608);

            label2.Location = new Point(24, 12);
            lblTotalSales.AutoSize = false;
            lblTotalSales.Size = new Size(250, 32);
            lblTotalSales.Location = new Point(185, 12);
            lblTotalSales.TextAlign = ContentAlignment.MiddleRight;
        }

        private void ConfigureGridColumns()
        {
            if (dgvProductSalesReport.Columns.Count >= 7)
            {
                dgvProductSalesReport.Columns[0].DataPropertyName = nameof(ProductSalesRow.ProductCode);
                dgvProductSalesReport.Columns[1].DataPropertyName = nameof(ProductSalesRow.ProductName);
                dgvProductSalesReport.Columns[2].DataPropertyName = nameof(ProductSalesRow.Supplier);
                dgvProductSalesReport.Columns[3].DataPropertyName = nameof(ProductSalesRow.Category);
                dgvProductSalesReport.Columns[4].DataPropertyName = nameof(ProductSalesRow.Unit);
                dgvProductSalesReport.Columns[5].DataPropertyName = nameof(ProductSalesRow.QuantitySold);
                dgvProductSalesReport.Columns[6].DataPropertyName = nameof(ProductSalesRow.SalesAmount);
                dgvProductSalesReport.Columns[6].DefaultCellStyle.Format = "N2";
                return;
            }

            dgvProductSalesReport.Columns.Clear();
            dgvProductSalesReport.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "PRODUCT CODE", DataPropertyName = nameof(ProductSalesRow.ProductCode) });
            dgvProductSalesReport.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "PRODUCT NAME", DataPropertyName = nameof(ProductSalesRow.ProductName) });
            dgvProductSalesReport.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "SUPPLIER", DataPropertyName = nameof(ProductSalesRow.Supplier) });
            dgvProductSalesReport.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "CATEGORY", DataPropertyName = nameof(ProductSalesRow.Category) });
            dgvProductSalesReport.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "UNIT", DataPropertyName = nameof(ProductSalesRow.Unit) });
            dgvProductSalesReport.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "QUANTITY SOLD", DataPropertyName = nameof(ProductSalesRow.QuantitySold) });
            dgvProductSalesReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "SALES AMOUNT",
                DataPropertyName = nameof(ProductSalesRow.SalesAmount),
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });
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

        private int? GetSelectedCategoryId()
        {
            if (cmbCategory.SelectedItem is CategoryInfo category)
                return category.Id;
            return null;
        }

        private void LoadReport()
        {
            if (initializing) return;

            reportFrom = dtpDateFrom.Value.Date;
            reportTo = dtpTo.Value.Date;

            if (reportFrom > reportTo)
            {
                reportRows = new List<ProductSalesRow>();
                dgvProductSalesReport.DataSource = null;
                reportTotal = 0m;
                lblTotalSales.Text = "₱0.00";
                return;
            }

            DateTime toExclusive = reportTo.AddDays(1);
            int? categoryId = GetSelectedCategoryId();

            const string sql = @"
SELECT
    p.ProductCode,
    COALESCE(si.ProductNameSnapshot, p.ProductName) AS ProductName,
    COALESCE(sup.SupplierName, N'N/A') AS Supplier,
    COALESCE(c.CategoryName, N'N/A') AS Category,
    p.UnitOfMeasure AS Unit,
    SUM(si.Quantity) AS QuantitySold,
    SUM(COALESCE(si.LineTotal, si.Quantity * si.UnitPrice)) AS SalesAmount
FROM dbo.tblSaleItems si
INNER JOIN dbo.tblSales s ON si.SaleId = s.Id
INNER JOIN dbo.tblProducts p ON si.ProductId = p.Id
LEFT JOIN dbo.tblCategories c ON p.CategoryId = c.Id
LEFT JOIN dbo.tblSuppliers sup ON p.SupplierId = sup.Id
WHERE s.SaleDate >= @FromDate
  AND s.SaleDate < @ToExclusive
  AND (@CategoryId IS NULL OR p.CategoryId = @CategoryId)
  AND (s.Status IS NULL OR s.Status <> N'Cancelled')
GROUP BY
    p.Id,
    p.ProductCode,
    COALESCE(si.ProductNameSnapshot, p.ProductName),
    sup.SupplierName,
    c.CategoryName,
    p.UnitOfMeasure
ORDER BY SalesAmount DESC, ProductName ASC;";

            var rows = new List<ProductSalesRow>();

            try
            {
                using (var con = LocalDatabase.CreateConnection())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = reportFrom;
                    cmd.Parameters.Add("@ToExclusive", SqlDbType.DateTime).Value = toExclusive;
                    cmd.Parameters.Add("@CategoryId", SqlDbType.Int).Value = (object)categoryId ?? DBNull.Value;

                    con.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            rows.Add(new ProductSalesRow
                            {
                                ProductCode = reader["ProductCode"]?.ToString() ?? string.Empty,
                                ProductName = reader["ProductName"]?.ToString() ?? string.Empty,
                                Supplier = reader["Supplier"]?.ToString() ?? string.Empty,
                                Category = reader["Category"]?.ToString() ?? string.Empty,
                                Unit = reader["Unit"]?.ToString() ?? string.Empty,
                                QuantitySold = reader["QuantitySold"] != DBNull.Value ? Convert.ToInt32(reader["QuantitySold"]) : 0,
                                SalesAmount = reader["SalesAmount"] != DBNull.Value ? Convert.ToDecimal(reader["SalesAmount"]) : 0m
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Product Sales Report Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            reportRows = rows;
            reportTotal = reportRows.Sum(r => r.SalesAmount);

            dgvProductSalesReport.DataSource = null;
            dgvProductSalesReport.DataSource = reportRows;
            dgvProductSalesReport.ClearSelection();

            lblTotalSales.Text = $"₱{reportTotal.ToString("N2", CultureInfo.InvariantCulture)}";
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            pageNumber++;
            Graphics g = e.Graphics;
            Rectangle bounds = e.MarginBounds;

            using (var titleFont = new Font("Segoe UI", 14F, FontStyle.Bold))
            using (var metaFont = new Font("Segoe UI", 9.5F, FontStyle.Regular))
            using (var headerFont = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (var bodyFont = new Font("Segoe UI", 9F, FontStyle.Regular))
            {
                float y = bounds.Top;
                g.DrawString("Product Sales Report", titleFont, Brushes.Black, bounds.Left, y);
                y += 28;

                string catText = cmbCategory.SelectedItem?.ToString() ?? "All Categories";
                g.DrawString($"Period: {reportFrom:yyyy-MM-dd} to {reportTo:yyyy-MM-dd}   |   Category: {catText}   |   Page {pageNumber}",
                    metaFont, Brushes.DimGray, bounds.Left, y);
                y += 24;

                int[] colWidths = { 130, 210, 140, 140, 90, 100, 120 };
                string[] headers = { "Code", "Product Name", "Supplier", "Category", "Unit", "Qty Sold", "Sales Amount" };

                float x = bounds.Left;
                for (int i = 0; i < headers.Length; i++)
                {
                    g.DrawString(headers[i], headerFont, Brushes.Black, new RectangleF(x, y, colWidths[i], 22));
                    x += colWidths[i];
                }
                y += 24;
                g.DrawLine(Pens.Black, bounds.Left, y, bounds.Right, y);
                y += 6;

                while (printIndex < reportRows.Count)
                {
                    if (y + 24 > bounds.Bottom - 30)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    var item = reportRows[printIndex];
                    string[] values =
                    {
                        item.ProductCode,
                        item.ProductName,
                        item.Supplier,
                        item.Category,
                        item.Unit,
                        item.QuantitySold.ToString(),
                        $"₱{item.SalesAmount:N2}"
                    };

                    x = bounds.Left;
                    for (int i = 0; i < values.Length; i++)
                    {
                        g.DrawString(values[i], bodyFont, Brushes.Black, new RectangleF(x, y, colWidths[i], 20));
                        x += colWidths[i];
                    }

                    y += 22;
                    printIndex++;
                }

                y += 10;
                g.DrawLine(Pens.Black, bounds.Left, y, bounds.Right, y);
                y += 8;
                g.DrawString($"Total Sales: ₱{reportTotal:N2}", headerFont, Brushes.Black, bounds.Left, y);
                e.HasMorePages = false;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}