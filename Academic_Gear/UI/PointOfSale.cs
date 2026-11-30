using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic.Repository;

namespace UI
{
    public partial class PointOfSale : Form
    {
        private readonly ProductRepo products = new ProductRepo();
        private readonly SalesRepo sales = new SalesRepo();
        private readonly List<SaleLine> cart = new List<SaleLine>();
        private int? lastSaleId;

        public PointOfSale()
        {
            InitializeComponent();
            StyleGridHeaders();

            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.RowHeadersVisible = false;

            dgvSalesItem.AllowUserToAddRows = false;
            dgvSalesItem.ReadOnly = true;
            dgvSalesItem.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSalesItem.MultiSelect = false;
            dgvSalesItem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSalesItem.RowHeadersVisible = false;

            dgvSalesItem.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "UpdateCart",
                HeaderText = "UPDATE",
                Text = "Update",
                UseColumnTextForButtonValue = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });
            dgvSalesItem.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "RemoveCart",
                HeaderText = "REMOVE",
                Text = "Remove",
                UseColumnTextForButtonValue = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });

            udQuantity.Minimum = 1;
            udQuantity.Maximum = 1000000;
            udQuantity.Value = 1;

            btnSearchPN.Click += (s, e) => LoadProducts();
            txtSearchProduct.TextChanged += (s, e) => LoadProducts();
            txtSearchProduct.Enter += (s, e) =>
            {
                if (txtSearchProduct.Text == "Search by product name...") txtSearchProduct.Clear();
            };

            btnAddProduct.Click += AddProduct;
            btnClear.Click += (s, e) => ClearCart(true);
            btnNewSale.Click += (s, e) => NewSale();
            btnProcessPayment.Click += ProcessPayment;
            txtDiscount.TextChanged += (s, e) => RefreshTotals();
            dgvSalesItem.CellContentClick += EditCart;

            Shown += (s, e) =>
            {
                lblCashierAcc.Text = string.IsNullOrWhiteSpace(Session.Username)
                    ? "CASHIERACC"
                    : Session.Username.Trim().ToUpper();
                lblCashier.Text = "CASHIER";
                LoadProducts();
                RefreshTotals();
            };
        }

        private void StyleGridHeaders()
        {
            foreach (var grid in new[] { dgvProducts, dgvSalesItem })
            {
                grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(147, 196, 236);
                grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
                grid.RowTemplate.Height = 26;
            }
        }

        private void LoadProducts()
        {
            try
            {
                string search = txtSearchProduct.Text == "Search by product name..." ? "" : txtSearchProduct.Text.Trim();
                dgvProducts.Rows.Clear();
                foreach (ProductInfo product in products.GetProducts(search))
                {
                    int row = dgvProducts.Rows.Add(product.ProductCode, product.ProductName,
                        product.CategoryName, Peso(product.Price), product.Quantity);
                    dgvProducts.Rows[row].Tag = product;
                }
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void AddProduct(object sender, EventArgs e)
        {
            ProductInfo selected = dgvProducts.CurrentRow?.Tag as ProductInfo;
            if (selected == null) { MessageBox.Show("Select a product first."); return; }
            try
            {
                ProductInfo live = products.GetProduct(selected.Id);
                if (live == null) throw new InvalidOperationException("Product not found. Refresh the list.");
                int quantity = (int)udQuantity.Value;
                SaleLine existing = cart.FirstOrDefault(x => x.ProductId == selected.Id);
                int current = existing == null ? 0 : existing.Quantity;
                if ((long)quantity + current > live.Quantity)
                    throw new InvalidOperationException("Only " + live.Quantity + " units available.");
                if (existing == null)
                    cart.Add(new SaleLine
                    {
                        ProductId = live.Id,
                        ProductName = live.ProductName,
                        UnitPrice = live.Price,
                        Quantity = quantity
                    });
                else
                {
                    existing.Quantity += quantity;
                    existing.UnitPrice = live.Price;
                    existing.ProductName = live.ProductName;
                }
                RefreshCart();
                udQuantity.Value = 1;
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void EditCart(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            int? id = dgvSalesItem.Rows[e.RowIndex].Tag as int?;
            if (!id.HasValue) return;
            SaleLine line = cart.FirstOrDefault(x => x.ProductId == id.Value);
            if (line == null) return;

            string name = dgvSalesItem.Columns[e.ColumnIndex].Name;
            if (name == "RemoveCart")
            {
                DialogResult confirm = MessageBox.Show(
                    "Do you really want to remove \"" + line.ProductName + "\" from the cart?",
                    "Remove Item",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes) return;

                cart.Remove(line);
                RefreshCart();
                return;
            }
            if (name != "UpdateCart") return;

            try
            {
                ProductInfo product = products.GetProduct(line.ProductId);
                if (product == null) throw new InvalidOperationException("Product no longer exists.");
                int? newQty = UiPrompts.AskQuantity(product.ProductName, line.Quantity, product.Quantity);
                if (!newQty.HasValue) return;
                line.Quantity = newQty.Value;
                line.UnitPrice = product.Price;
                line.ProductName = product.ProductName;
                RefreshCart();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void RefreshCart()
        {
            dgvSalesItem.Rows.Clear();
            foreach (SaleLine line in cart)
            {
                int row = dgvSalesItem.Rows.Add(line.ProductName, line.Quantity,
                    Peso(line.UnitPrice), Peso(line.LineTotal), "Update", "Remove");
                dgvSalesItem.Rows[row].Tag = line.ProductId;
            }
            RefreshTotals();
        }

        private decimal Subtotal { get { return cart.Sum(x => x.LineTotal); } }

        private bool TryGetCashTendered(out decimal cashTendered)
        {
            if (string.IsNullOrWhiteSpace(txtDiscount.Text))
            {
                cashTendered = 0m;
                return true;
            }
            return decimal.TryParse(txtDiscount.Text.Trim(), NumberStyles.Number,
                CultureInfo.CurrentCulture, out cashTendered) && cashTendered >= 0m;
        }

        private void RefreshTotals()
        {
            decimal total = Subtotal;
            decimal cashTendered;
            bool validCash = TryGetCashTendered(out cashTendered);

            lblNumSubTotal.Text = Peso(Subtotal);
            lblNumTotalAmount.Text = Peso(total);

            if (!validCash)
            {
                lblNumDiscount.Text = "Invalid";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDiscount.Text) || total == 0m)
            {
                lblNumDiscount.Text = Peso(0m);
                return;
            }

            decimal change = cashTendered - total;
            lblNumDiscount.Text = change >= 0m ? Peso(change) : "Insufficient";
        }

        private string Method()
        {
            return "Cash";
        }

        private void ProcessPayment(object sender, EventArgs e)
        {
            if (cart.Count == 0) { MessageBox.Show("Add a product first."); return; }

            decimal total = Subtotal;
            decimal received;
            if (!TryGetCashTendered(out received))
            {
                MessageBox.Show("Enter a valid cash amount.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDiscount.Text))
            {
                decimal? entered = UiPrompts.AskPayment(total);
                if (!entered.HasValue) return;
                received = entered.Value;
                txtDiscount.Text = received.ToString("0.00", CultureInfo.CurrentCulture);
            }

            if (received < total)
            {
                MessageBox.Show("Cash tendered is less than the total amount due.",
                    "Insufficient Cash", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal change = received - total;
            string method = Method();

            if (MessageBox.Show("Complete " + method + " payment of " + Peso(total) +
                "\nCash Tendered: " + Peso(received) +
                "\nChange: " + Peso(change) + "?",
                "Confirm Payment", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                int id = sales.Checkout(cart, 0m, method, received, Session.Username);
                lastSaleId = id;
                cart.Clear();
                txtDiscount.Clear();
                udQuantity.Value = 1;
                RefreshCart();
                LoadProducts();
                MessageBox.Show("Payment saved. Receipt #" + id +
                    "\nChange: " + Peso(change) + "\nStock updated.",
                    "Payment Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ShowSalePrintPreview(id);
            }
            catch (Exception ex) { ShowError(ex); LoadProducts(); }
        }

        private void ShowSalePrintPreview(int saleId)
        {
            SaleInfo sale = sales.GetSale(saleId);
            if (sale == null)
            {
                MessageBox.Show("Receipt not found for this sale.");
                return;
            }

            using (var doc = new PrintDocument())
            {
                doc.DefaultPageSettings.PaperSize =
                    new PaperSize("80mm Receipt", 315, 550);
                doc.DefaultPageSettings.Margins =
                    new Margins(12, 30, 30, 12);
                doc.OriginAtMargins = true;

                doc.PrintPage += (s, ev) =>
                {
                    using (Font titleFont = new Font("Arial", 14, FontStyle.Bold))
                    using (Font normalFont = new Font("Arial", 10))
                    using (Font boldFont = new Font("Arial", 10, FontStyle.Bold))
                    {
                        Graphics g = ev.Graphics;
                        float x = ev.MarginBounds.Left;
                        float y = ev.MarginBounds.Top;
                        float width = ev.MarginBounds.Width;
                        float right = x + width;
                        float lineHeight = 22f;

                        StringFormat center = new StringFormat { Alignment = StringAlignment.Center };
                        StringFormat rightAlign = new StringFormat { Alignment = StringAlignment.Far };

                        g.DrawString("ACADEMIC GEAR", titleFont, Brushes.Black,
                            new RectangleF(x, y, width, 28), center);
                        y += 30;

                        g.DrawString("SALES RECEIPT", normalFont, Brushes.Black,
                            new RectangleF(x, y, width, 22), center);
                        y += 32;

                        g.DrawString("Receipt #: " + sale.Id, normalFont, Brushes.Black, x, y);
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

                        g.DrawLine(Pens.Black, x, y, right, y);
                        y += 12;

                        foreach (SaleLine line in sale.Items)
                        {
                            g.DrawString(line.ProductName, boldFont, Brushes.Black,
                                new RectangleF(x, y, width, 40));
                            y += lineHeight;

                            string details = line.Quantity + " x " + Peso(line.UnitPrice);
                            g.DrawString(details, normalFont, Brushes.Black, x + 5, y);
                            g.DrawString(Peso(line.LineTotal), normalFont, Brushes.Black,
                                new RectangleF(x, y, width, lineHeight), rightAlign);
                            y += 32;
                        }

                        g.DrawLine(Pens.Black, x, y, right, y);
                        y += 15;

                        g.DrawString("Subtotal:", normalFont, Brushes.Black, x, y);
                        g.DrawString(Peso(sale.Subtotal), normalFont, Brushes.Black,
                            new RectangleF(x, y, width, lineHeight), rightAlign);
                        y += lineHeight;

                        g.DrawString("Discount:", normalFont, Brushes.Black, x, y);
                        g.DrawString(Peso(sale.Discount), normalFont, Brushes.Black,
                            new RectangleF(x, y, width, lineHeight), rightAlign);
                        y += 28;

                        g.DrawLine(Pens.Black, x, y, right, y);
                        y += 12;

                        g.DrawString("TOTAL:", boldFont, Brushes.Black, x, y);
                        g.DrawString(Peso(sale.Total), boldFont, Brushes.Black,
                            new RectangleF(x, y, width, lineHeight), rightAlign);
                        y += 32;

                        g.DrawString("Received:", normalFont, Brushes.Black, x, y);
                        g.DrawString(Peso(sale.Received), normalFont, Brushes.Black,
                            new RectangleF(x, y, width, lineHeight), rightAlign);
                        y += lineHeight;

                        g.DrawString("Change:", normalFont, Brushes.Black, x, y);
                        g.DrawString(Peso(sale.Change), normalFont, Brushes.Black,
                            new RectangleF(x, y, width, lineHeight), rightAlign);
                        y += 32;

                        g.DrawLine(Pens.Black, x, y, right, y);
                        y += 25;

                        g.DrawString("Thank you for shopping!", normalFont, Brushes.Black,
                            new RectangleF(x, y, width, 30), center);

                        ev.HasMorePages = false;
                    }
                };

                using (var preview = new PrintPreviewDialog())
                {
                    preview.Document = doc;
                    preview.Width = 850;
                    preview.Height = 700;
                    preview.ShowDialog(this);
                }
            }
        }

        private void ClearCart(bool ask)
        {
            if (ask && cart.Count > 0 && MessageBox.Show("Clear the current cart?", "Clear Cart",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            cart.Clear();
            RefreshCart();
        }

        private void NewSale()
        {
            if (cart.Count > 0 && MessageBox.Show("Discard the current cart?", "New Sale",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            ClearCart(false);
            txtDiscount.Clear();
            udQuantity.Value = 1;
            LoadProducts();
        }

        private void btnCancelSale_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Close Point of Sale? Unsaved cart items will be discarded.",
                "Cancel Sale", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) Close();
        }

        private void btnPrintReceipt_Click(object sender, EventArgs e)
        {
            try
            {
                int? id = lastSaleId ?? sales.GetLatestSaleId();
                if (!id.HasValue) { MessageBox.Show("No completed sale is available yet."); return; }
                ShowSalePrintPreview(id.Value);
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private static void ShowError(Exception ex)
        {
            MessageBox.Show(ex.Message, "POS Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static string Peso(decimal amount)
        {
            return "₱" + amount.ToString("N2");
        }
    }
}
