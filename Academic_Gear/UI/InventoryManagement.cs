using System;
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
            dgvProductManagement.MultiSelect = false;
            dgvProductManagement.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductManagement.AutoGenerateColumns = false;
            dgvProductManagement.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            btnSearchPN.Click += (s, e) => LoadProducts();
            txtSearchProduct.TextChanged += (s, e) => LoadProducts();
            txtSearchProduct.Enter += (s, e) => { if (txtSearchProduct.Text == "Search by product name...") txtSearchProduct.Clear(); };
            cmbCategories.SelectedIndexChanged += (s, e) => { if (!loading) LoadProducts(); };
            Shown += (s, e) => Reload();
            chkLowStock.CheckedChanged += (s, e) => LoadProducts();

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
                LoadProducts();
            }
            catch (Exception ex) { loading = false; ShowError(ex); }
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

                dgvProductManagement.Rows.Clear();

                foreach (ProductInfo product in productList)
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
        }
        private void btnBack_Click(object sender, EventArgs e) { Close(); }

        private static void ShowError(Exception ex)
        {
            MessageBox.Show(ex.Message, "Inventory Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            ProductInfo product = GetSelectedProduct();
            if(product == null) return;

            MessageBox.Show(
                "PRODUCT DETAILS\n\n" +
                "Product Code: " + product.ProductCode + "\n" +
                "Product Name: " + product.ProductName + "\n" +
                "Category: " + product.CategoryName + "\n" +
                "Unit: " + product.UnitOfMeasure + "\n" +
                "Price: " + product.Price.ToString("N2") + "\n" +
                "Available Stock: " + product.Quantity, "View Product", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
