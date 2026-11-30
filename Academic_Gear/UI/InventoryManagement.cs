using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic.Repository;

namespace UI
{
    public partial class InventoryManagement : Form
    {
        private readonly ProductRepo products = new ProductRepo();
        private bool loading;

        public InventoryManagement()
        {
            InitializeComponent();
            {
                LoadProducts();
            };
            btnView.Click += btnView_Click;
            btnEdit.Click += btnEdit_Click;
            btnRemove.Click += btnRemove_Click;
            dgvProductManagement.ReadOnly = true;
            dgvProductManagement.AllowUserToAddRows = false;
            dgvProductManagement.AllowUserToDeleteRows = false;
            dgvProductManagement.MultiSelect = false;
            dgvProductManagement.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductManagement.AutoGenerateColumns = false;
            dgvProductManagement.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductManagement.DefaultCellStyle.ForeColor = Color.Black;
            dgvProductManagement.DefaultCellStyle.BackColor = Color.White;
            dgvProductManagement.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvProductManagement.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvProductManagement.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
            dgvProductManagement.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;

            btnView.Text = "View Stock";
            btnEdit.Text = "Correct Stock";
            btnRemove.Text = "Damage / Loss";

            var history = new Button
            {
                Text = "Stock History",
                Name = "btnStockHistory",
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                Font = btnView.Font,
                Size = btnView.Size,
                Location = new Point(btnRemove.Right + 14, btnRemove.Top)
            };
            history.Click += (s, e) =>
            {
                using (var form = new StockHistoryForm(products)) form.ShowDialog(this);
            };
            Controls.Add(history);

            btnSearchPN.Click += (s, e) => LoadProducts();
            txtSearchProduct.TextChanged += (s, e) => LoadProducts();
            txtSearchProduct.Enter += (s, e) =>
            {
                if (txtSearchProduct.Text.StartsWith("Search by product", StringComparison.OrdinalIgnoreCase))
                    txtSearchProduct.Clear();
            };
            cmbCategories.SelectedIndexChanged += (s, e) =>
            {
                if (!loading) LoadProducts();
            };
            chkLowStock.CheckedChanged += (s, e) => LoadProducts();
            Shown += (s, e) => Reload();
        }

        private void Reload()
        {
            try
            {
                loading = true;
                int? selectedCategory = (cmbCategories.SelectedItem as CategoryInfo)?.Id;
                cmbCategories.Items.Clear();
                cmbCategories.Items.Add("All Categories");
                foreach (CategoryInfo category in products.GetCategories())
                    cmbCategories.Items.Add(category);
                cmbCategories.SelectedIndex = 0;
                if (selectedCategory.HasValue)
                {
                    for (int i = 1; i < cmbCategories.Items.Count; i++)
                    {
                        var category = cmbCategories.Items[i] as CategoryInfo;
                        if (category != null && category.Id == selectedCategory.Value)
                        {
                            cmbCategories.SelectedIndex = i;
                            break;
                        }
                    }
                }
                loading = false;
                LoadProducts();
            }
            catch (Exception ex)
            {
                loading = false;
                ShowError(ex);
            }
        }


        private void LoadProducts()
        {
            if (loading)
                return;

            try
            {
                string search = txtSearchProduct.Text.Trim();

                if (string.Equals(
                    search,
                    "Search by product name...",
                    StringComparison.OrdinalIgnoreCase))
                {
                    search = "";
                }

                int? category =
                    (cmbCategories.SelectedItem as CategoryInfo)?.Id;

                var productList = products.GetProducts(search, category);

                if (chkLowStock.Checked)
                {
                    productList = productList
                        .Where(p => p.Quantity <= 5)
                        .ToList();
                }
            if (loading) return;
            try
            {
                string search = txtSearchProduct.Text.StartsWith("Search by product", StringComparison.OrdinalIgnoreCase)
                    ? "" : txtSearchProduct.Text.Trim();
                int? categoryId = (cmbCategories.SelectedItem as CategoryInfo)?.Id;
                var allProducts = products.GetProducts();
                lblOutputTP.Text = allProducts.Count.ToString();
                lblOutputLSP.Text = allProducts.Count(p => p.Quantity <= 5).ToString();
                var filtered = products.GetProducts(search, categoryId);
                if (chkLowStock.Checked) filtered = filtered.Where(p => p.Quantity <= 5).ToList();

                dgvProductManagement.Rows.Clear();
                foreach (ProductInfo product in filtered)
                {
                    int row = dgvProductManagement.Rows.Add(
                        product.ProductCode,
                        product.ProductName,
                        product.SupplierName ?? "",
                        product.CategoryName,
                        product.Price.ToString("N2"),
                        product.Quantity
                    );

                    dgvProductManagement.Rows[row].Tag = product;
                }

                dgvProductManagement.ClearSelection();
                dgvProductManagement.Refresh();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
                    int row = dgvProductManagement.Rows.Add(product.ProductCode, product.ProductName,
                        product.SupplierName, product.CategoryName, product.Price.ToString("N2"), product.Quantity);
                    dgvProductManagement.Rows[row].Tag = product;
                }
                dgvProductManagement.ClearSelection();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private ProductInfo SelectedProduct()
        {
            if (dgvProductManagement.SelectedRows.Count < 1)
            {
                MessageBox.Show("Please select a product first.", "No Product Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            return dgvProductManagement.SelectedRows[0].Tag as ProductInfo;
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            ProductInfo product = SelectedProduct();
            if (product == null) return;
            MessageBox.Show(
                "Product Code: " + product.ProductCode + "\n" +
                "Product Name: " + product.ProductName + "\n" +
                "Supplier: " + product.SupplierName + "\n" +
                "Category: " + product.CategoryName + "\n" +
                "Unit: " + product.UnitOfMeasure + "\n" +
                "Cost: " + product.Cost.ToString("N2") + "\n" +
                "Selling Price: " + product.Price.ToString("N2") + "\n" +
                "Available Stock: " + product.Quantity,
                "Warehouse Stock", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            ProductInfo product = SelectedProduct();
            if (product == null) return;
            try
            {
                ProductInfo live = products.GetProduct(product.Id);
                if (live == null) throw new InvalidOperationException("Product no longer exists.");
                int? count = UiPrompts.AskStockCount(live.ProductName, live.Quantity);
                if (!count.HasValue || count.Value == live.Quantity) return;
                int difference = count.Value - live.Quantity;
                if (MessageBox.Show("Correct available " + live.ProductName + " stock from " + live.Quantity +
                    " to " + count.Value + "?", "Confirm Stock Correction",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                products.AdjustStock(live.Id, difference, "Physical stock count correction", Session.Username);
                Reload();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            ProductInfo product = SelectedProduct();
            if (product == null) return;
            try
            {
                ProductInfo live = products.GetProduct(product.Id);
                if (live == null) throw new InvalidOperationException("Product no longer exists.");
                if (live.Quantity < 1)
                {
                    MessageBox.Show("There is no available stock to deduct.", "Damage / Loss");
                    return;
                }
                int? amount = UiPrompts.AskQuantity(live.ProductName + " damaged or lost", 1, live.Quantity);
                if (!amount.HasValue) return;
                if (MessageBox.Show("Deduct " + amount.Value + " damaged or lost unit(s) of " + live.ProductName + "?",
                    "Confirm Damage / Loss", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) != DialogResult.Yes) return;
                products.AdjustStock(live.Id, -amount.Value, "Damaged or lost stock", Session.Username);
                Reload();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnBack_Click(object sender, EventArgs e) { Close(); }

        private static void ShowError(Exception ex)
        {
            MessageBox.Show(ex.Message, "Inventory Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    public sealed class StockHistoryForm : Form
    {
        private readonly ProductRepo repository;
        private readonly DataGridView grid = new DataGridView();

        public StockHistoryForm(ProductRepo products)
        {
            repository = products;
            Text = "AcademicGear - Stock Movement History";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1100, 650);
            MinimumSize = new Size(700, 400);
            var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(8) };
            var refresh = new Button { Text = "Refresh", Width = 100 };
            var close = new Button { Text = "Close", Width = 100 };
            refresh.Click += (s, e) => Reload();
            close.Click += (s, e) => Close();
            top.Controls.Add(refresh);
            top.Controls.Add(close);
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Controls.Add(grid);
            Controls.Add(top);
            Shown += (s, e) => Reload();
        }

        private void Reload()
        {
            try { grid.DataSource = repository.GetStockHistory(); }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Stock History Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

namespace UI
{
    public sealed class InventoryReportForm : Form
    {
        private readonly ProductRepo repository = new ProductRepo();
        private readonly DataGridView grid = new DataGridView();
        private readonly Label summary = new Label();

        public InventoryReportForm()
        {
            Text = "AcademicGear - Inventory Report";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1150, 650);
            MinimumSize = new Size(720, 400);
            var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(8) };
            var refresh = new Button { Text = "Refresh", Width = 100 };
            var close = new Button { Text = "Close", Width = 100 };
            refresh.Click += (s, e) => Reload();
            close.Click += (s, e) => Close();
            top.Controls.AddRange(new Control[] { refresh, close });
            summary.Dock = DockStyle.Bottom;
            summary.Height = 40;
            summary.TextAlign = ContentAlignment.MiddleLeft;
            summary.Padding = new Padding(12, 0, 0, 0);
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Controls.Add(grid);
            Controls.Add(summary);
            Controls.Add(top);
            Shown += (s, e) => Reload();
        }

        private void Reload()
        {
            try
            {
                var products = repository.GetProducts();
                var table = new System.Data.DataTable();
                table.Columns.Add("Product Code");
                table.Columns.Add("Product Name");
                table.Columns.Add("Supplier");
                table.Columns.Add("Category");
                table.Columns.Add("Unit");
                table.Columns.Add("Cost", typeof(decimal));
                table.Columns.Add("Selling Price", typeof(decimal));
                table.Columns.Add("Available Stock", typeof(int));
                table.Columns.Add("Stock Cost Value", typeof(decimal));
                foreach (var product in products)
                    table.Rows.Add(product.ProductCode, product.ProductName, product.SupplierName,
                        product.CategoryName, product.UnitOfMeasure, product.Cost, product.Price,
                        product.Quantity, product.Cost * product.Quantity);
                grid.DataSource = table;
                foreach (string money in new[] { "Cost", "Selling Price", "Stock Cost Value" })
                    grid.Columns[money].DefaultCellStyle.Format = "N2";
                decimal total = products.Sum(p => p.Cost * p.Quantity);
                summary.Text = "Products: " + products.Count + "     Low stock (5 or fewer): " +
                    products.Count(p => p.Quantity <= 5) + "     Inventory cost value: ₱" + total.ToString("N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Inventory Report Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
