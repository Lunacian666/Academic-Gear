using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using BusinessLogic.Repository;

namespace UI
{
    public partial class Receipt : Form
    {
        private readonly int? saleId;
        private SaleInfo sale;
        private readonly PrintDocument document = new PrintDocument();
        private int printIndex;

        public Receipt() : this(null) { }
        public Receipt(int id) : this((int?)id) { }

        private Receipt(int? id)
        {
            saleId = id;
            InitializeComponent();
            ApplyTheme();

            dgvReceipt.ReadOnly = true;
            dgvReceipt.AllowUserToAddRows = false;
            dgvReceipt.AllowUserToDeleteRows = false;
            dgvReceipt.RowHeadersVisible = false;
            dgvReceipt.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReceipt.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReceipt.EnableHeadersVisualStyles = false;
            dgvReceipt.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(147, 196, 236);
            dgvReceipt.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvReceipt.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);

            Shown += Receipt_Shown;
            document.PrintPage += Document_PrintPage;

            document.DefaultPageSettings.PaperSize =
                new PaperSize("80mm Receipt", 315, 550);

            document.DefaultPageSettings.Margins =
                new Margins(12, 30, 30, 12);

            document.OriginAtMargins = true;
        }

        private void ApplyTheme()
        {
            BackColor = Color.WhiteSmoke;
            Font = new Font("Segoe UI", 9.5F);
            StartPosition = FormStartPosition.CenterParent;

            dgvReceipt.BackgroundColor = Color.White;
            dgvReceipt.BorderStyle = BorderStyle.FixedSingle;

            StylePrimaryButton(btnPrint);
            StyleSecondaryButton(btnCancel);
        }

        private static void StylePrimaryButton(Button btn)
        {
            if (btn == null) return;
            btn.BackColor = Color.DarkBlue;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.UseVisualStyleBackColor = false;
        }

        private static void StyleSecondaryButton(Button btn)
        {
            if (btn == null) return;
            btn.BackColor = Color.White;
            btn.ForeColor = Color.DarkBlue;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = Color.DarkBlue;
            btn.FlatAppearance.BorderSize = 1;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.UseVisualStyleBackColor = false;
        }

        private static string Peso(decimal amount)
        {
            return "₱" + amount.ToString("N2");
        }

        private bool LoadSale()
        {
            if (!saleId.HasValue)
            {
                btnPrint.Enabled = false;
                MessageBox.Show("Open a completed sale to display its receipt.");
                return false;
            }
            try
            {
                sale = new SalesRepo().GetSale(saleId.Value);
                if (sale == null)
                {
                    MessageBox.Show("Receipt not found for this sale.");
                    btnPrint.Enabled = false;
                    return false;
                }
                Text = "Receipt #" + sale.Id;
                lblDateValue.Text = sale.Date.ToString("yyyy-MM-dd HH:mm");
                lblCashierName.Text = sale.Cashier;
                lblPayMethod.Text = sale.PaymentMethod;
                lblNumTotalAmount.Text = Peso(sale.Total);
                lblNumDiscount.Text = Peso(sale.Discount);
                lblNumCash.Text = Peso(sale.Received);
                lblNumChange.Text = Peso(sale.Change);
                dgvReceipt.Rows.Clear();
                foreach (SaleLine line in sale.Items)
                    dgvReceipt.Rows.Add(line.ProductName, line.Quantity,
                        Peso(line.UnitPrice), Peso(line.LineTotal));
                return true;
            }
            catch (Exception ex)
            {
                btnPrint.Enabled = false;
                MessageBox.Show("Unable to load receipt.\n" + ex.Message,
                    "Receipt Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public void ShowPrintPreview(IWin32Window owner = null)
        {
            if (sale == null && !LoadSale()) return;
            try
            {
                printIndex = 0;
                using (var preview = new PrintPreviewDialog())
                {
                    preview.Document = document;
                    preview.Width = 850;
                    preview.Height = 700;
                    if (owner != null) preview.ShowDialog(owner);
                    else preview.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Printing failed: " + ex.Message,
                    "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Receipt_Shown(object sender, EventArgs e)
        {
            LoadSale();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            ShowPrintPreview(this);
        }

        private void Document_PrintPage(object sender, PrintPageEventArgs e)
        {
            if (sale == null) return;

            using (Font titleFont = new Font("Arial", 14, FontStyle.Bold))
            using (Font normalFont = new Font("Arial", 10))
            using (Font boldFont = new Font("Arial", 10, FontStyle.Bold))
            {
                Graphics g = e.Graphics;

                float x = e.MarginBounds.Left;
                float y = e.MarginBounds.Top;
                float width = e.MarginBounds.Width;
                float right = x + width;

                float lineHeight = 22f;

                StringFormat center = new StringFormat
                {
                    Alignment = StringAlignment.Center
                };

                StringFormat rightAlign = new StringFormat
                {
                    Alignment = StringAlignment.Far
                };

                // Store name
                g.DrawString("ACADEMIC GEAR", titleFont, Brushes.Black,
                    new RectangleF(x, y, width, 28), center);
                y += 30;

                g.DrawString("SALES RECEIPT", normalFont, Brushes.Black,
                    new RectangleF(x, y, width, 22), center);
                y += 32;

                // Receipt information
                g.DrawString("Receipt #: " + sale.Id, normalFont,
                    Brushes.Black, x, y);
                y += lineHeight;

                g.DrawString("Date: " + sale.Date.ToString("yyyy-MM-dd HH:mm"),
                    normalFont, Brushes.Black, x, y);
                y += lineHeight;

                g.DrawString("Cashier: " + sale.Cashier,
                    normalFont, Brushes.Black, x, y);
                y += lineHeight;

                g.DrawString("Payment: " + sale.PaymentMethod,
                    normalFont, Brushes.Black, x, y);
                y += 30;

                // Separator
                g.DrawLine(Pens.Black, x, y, right, y);
                y += 12;

                // Products
                foreach (SaleLine line in sale.Items)
                {
                    g.DrawString(line.ProductName, boldFont,
                        Brushes.Black, new RectangleF(x, y, width, 40));
                    y += lineHeight;

                    string details = line.Quantity + " x " + Peso(line.UnitPrice);

                    g.DrawString(details, normalFont,
                        Brushes.Black, x + 5, y);

                    g.DrawString(Peso(line.LineTotal),
                        normalFont, Brushes.Black,
                        new RectangleF(x, y, width, lineHeight),
                        rightAlign);

                    y += 32;
                }

                // Separator
                g.DrawLine(Pens.Black, x, y, right, y);
                y += 15;

                // Subtotal
                g.DrawString("Subtotal:", normalFont, Brushes.Black, x, y);
                g.DrawString(Peso(sale.Subtotal),
                    normalFont, Brushes.Black,
                    new RectangleF(x, y, width, lineHeight), rightAlign);
                y += lineHeight;

                // Discount
                g.DrawString("Discount:", normalFont, Brushes.Black, x, y);
                g.DrawString(Peso(sale.Discount),
                    normalFont, Brushes.Black,
                    new RectangleF(x, y, width, lineHeight), rightAlign);
                y += 28;

                // Total
                g.DrawLine(Pens.Black, x, y, right, y);
                y += 12;

                g.DrawString("TOTAL:", boldFont, Brushes.Black, x, y);
                g.DrawString(Peso(sale.Total),
                    boldFont, Brushes.Black,
                    new RectangleF(x, y, width, lineHeight), rightAlign);
                y += 32;

                // Received
                g.DrawString("Received:", normalFont, Brushes.Black, x, y);
                g.DrawString(Peso(sale.Received),
                    normalFont, Brushes.Black,
                    new RectangleF(x, y, width, lineHeight), rightAlign);
                y += lineHeight;

                // Change
                g.DrawString("Change:", normalFont, Brushes.Black, x, y);
                g.DrawString(Peso(sale.Change),
                    normalFont, Brushes.Black,
                    new RectangleF(x, y, width, lineHeight), rightAlign);
                y += 32;

                g.DrawLine(Pens.Black, x, y, right, y);
                y += 25;

                // Footer
                g.DrawString("Thank you for shopping!",
                    normalFont, Brushes.Black,
                    new RectangleF(x, y, width, 30), center);

                e.HasMorePages = false;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Close the receipt?", "Confirm Close",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) Close();
        }
    }
}
