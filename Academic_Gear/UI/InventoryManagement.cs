using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic.Repository;

namespace UI
{
    public partial class InventoryManagement : Form
    {
        private const string SearchPlaceholder = "Search by product name...";
        private const int LowStockLimit = 5; // low stock = below this number

        private readonly ProductRepo products = new ProductRepo();
        private bool loading;
        private Label totalValueLabel;    // the "---" under Total Products
        private Label lowStockValueLabel; // the "---" under Low Stock Products

        public InventoryManagement()
        {
            InitializeComponent();
            SetupSummaryLabels();
            dgvProductManagement.ReadOnly = true;
            dgvProductManagement.AllowUserToAddRows = false;
            dgvProductManagement.MultiSelect = false;
            dgvProductManagement.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductManagement.AutoGenerateColumns = false;
            dgvProductManagement.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            btnSearchPN.Click += (s, e) => LoadProducts();
            txtSearchProduct.TextChanged += (s, e) => LoadProducts();
            txtSearchProduct.Enter += (s, e) => { if (txtSearchProduct.Text == SearchPlaceholder) txtSearchProduct.Clear(); };
            cmbCategories.SelectedIndexChanged += (s, e) => { if (!loading) LoadProducts(); };
            chkLowStock.CheckedChanged += (s, e) => LoadProducts();
            Shown += (s, e) => Reload();
        }

        private void Reload()
        {
            try
            {
                loading = true;
                string previous = (cmbCategories.SelectedItem as CategoryInfo)?.Name;
                cmbCategories.Items.Clear();
                cmbCategories.Items.Add("All Categories");
                foreach (CategoryInfo category in products.GetCategories()) cmbCategories.Items.Add(category);
                cmbCategories.SelectedIndex = 0;
                if (!string.IsNullOrEmpty(previous))
                    for (int i = 1; i < cmbCategories.Items.Count; i++)
                        if ((cmbCategories.Items[i] as CategoryInfo).Name == previous) cmbCategories.SelectedIndex = i;
                loading = false;

                UpdateSummary();
                LoadProducts();
            }
            catch (Exception ex)
            {
                loading = false;
                ShowError(ex);
            }
        }

        // Finds the two "---" labels (left = total, right = low stock) and enlarges them
        private void SetupSummaryLabels()
        {
            var dashLabels = GetLabels(this)
                .Where(l => l.Text.Trim().Length > 0 && l.Text.Trim().Trim('-', '_').Length == 0)
                .OrderBy(l => GetLeftOnForm(l))
                .ToList();

            if (dashLabels.Count != 2) return;

            totalValueLabel = dashLabels[0];
            lowStockValueLabel = dashLabels[1];

            foreach (Label label in dashLabels)
            {
                int centerX = label.Left + label.Width / 2;
                int centerY = label.Top + label.Height / 2;

                label.AutoSize = false;
                label.Font = new Font(label.Font.FontFamily, 28F, FontStyle.Bold); // change 28F to resize
                label.Size = new Size(200, 60);
                label.Location = new Point(centerX - 100, centerY - 30);
                label.TextAlign = ContentAlignment.MiddleCenter;
            }
        }

        // Gets all labels, including those inside panels
        private static IEnumerable<Label> GetLabels(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is Label label) yield return label;

                foreach (Label child in GetLabels(control)) yield return child;
            }
        }

        private int GetLeftOnForm(Control control)
        {
            int left = 0;
            for (Control c = control; c != null && c != this; c = c.Parent) left += c.Left;
            return left;
        }

        // Counts all products, regardless of search or category filter
        private void UpdateSummary()
        {
            if (totalValueLabel == null || lowStockValueLabel == null) return;

            var allProducts = products.GetProducts("", null).ToList();

            totalValueLabel.Text = allProducts.Count.ToString();
            lowStockValueLabel.Text = allProducts.Count(p => p.Quantity < LowStockLimit).ToString();
        }

        private void LoadProducts()
        {
            if (loading) return;

            try
            {
                string search = txtSearchProduct.Text == SearchPlaceholder ? "" : txtSearchProduct.Text.Trim();
                int? category = (cmbCategories.SelectedItem as CategoryInfo)?.Id;

                var productList = products.GetProducts(search, category).ToList();

                // Show only low stock products when checked
                if (chkLowStock.Checked)
                {
                    productList = productList.Where(p => p.Quantity < LowStockLimit).ToList();
                }

                dgvProductManagement.Rows.Clear();

                foreach (ProductInfo product in productList)
                {
                    int row = dgvProductManagement.Rows.Add(
                        product.ProductCode,
                        product.ProductName,
                        "", // Supplier (not filled yet)
                        product.CategoryName,
                        product.Price.ToString("N2"),
                        product.Quantity);

                    dgvProductManagement.Rows[row].Tag = product;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private static void ShowError(Exception ex)
        {
            MessageBox.Show(ex.Message, "Inventory Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            ProductInfo product = GetSelectedProduct();
            if (product == null) return;

            MessageBox.Show(
                "PRODUCT DETAILS\n\n" +
                "Product Code: " + product.ProductCode + "\n" +
                "Product Name: " + product.ProductName + "\n" +
                "Category: " + product.CategoryName + "\n" +
                "Unit: " + product.UnitOfMeasure + "\n" +
                "Price: " + product.Price.ToString("N2") + "\n" +
                "Available Stock: " + product.Quantity,
                "View Product", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private ProductInfo GetSelectedProduct()
        {
            if (dgvProductManagement.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a product first.",
                    "No Product Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            return dgvProductManagement.SelectedRows[0].Tag as ProductInfo;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            ProductInfo product = GetSelectedProduct();
            if (product == null) return;
            OpenProduct(product.Id);
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            ProductInfo product = GetSelectedProduct();
            if (product == null) return;

            DialogResult result = MessageBox.Show(
                "Are you sure you want to remove this product?\n\n" +
                "Product Name: " + product.ProductName +
                "\nProduct Code: " + product.ProductCode,
                "Confirm Product Removal",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    products.DeleteProduct(product.Id);

                    MessageBox.Show(
                        "Product removed successfully!",
                        "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Reload();
                }
                catch (Exception ex)
                {
                    ShowError(ex);
                }
            }
        }

        private void OpenProduct(int id)
        {
            var form = new AddProduct(id);
            form.FormClosed += (s, e) =>
            {
                Show();
                Reload();
            };
            form.Show();
            Hide();
        }
    }
}