using System;
using System.Drawing;
using System.Windows.Forms;
using BusinessLogic.Repository;

namespace UI
{
    public partial class ProductModule : Form
    {
        private readonly ProductRepo products = new ProductRepo();
        private bool loading;

        public ProductModule()
        {
            InitializeComponent();
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.DefaultCellStyle.BackColor = Color.White;
            dgvProducts.DefaultCellStyle.ForeColor = Color.Black;
            dgvProducts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvProducts.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvProducts.RowsDefaultCellStyle.ForeColor = Color.Black;
            dgvProducts.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
            dgvProducts.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;

            string[] fields = { "ProductCode", "ProductName", "SupplierName", "CategoryName", "Quantity", "UnitOfMeasure", "Cost", "Price" };
            if (dgvProducts.Columns.Count != fields.Length)
                throw new InvalidOperationException("The Product Module must contain eight product columns.");
            for (int i = 0; i < fields.Length; i++)
            {
                dgvProducts.Columns[i].DataPropertyName = fields[i];
                dgvProducts.Columns[i].DefaultCellStyle.ForeColor = Color.Black;
                dgvProducts.Columns[i].DefaultCellStyle.BackColor = Color.White;
                dgvProducts.Columns[i].DefaultCellStyle.SelectionForeColor = Color.White;
            }
            dgvProducts.Columns[6].DefaultCellStyle.Format = "N2";
            dgvProducts.Columns[7].DefaultCellStyle.Format = "N2";

            txtSearchProduct.TextChanged += (s, e) =>
            {
                if (!loading) LoadProducts();
            };
            txtSearchProduct.Enter += (s, e) =>
            {
                if (txtSearchProduct.Text == "Search by product name...") txtSearchProduct.Clear();
            };
            Shown += (s, e) => LoadProducts();
        }

        private void LoadProducts()
        {
            if (loading) return;
            try
            {
                loading = true;
                string search = txtSearchProduct.Text == "Search by product name..." ? "" : txtSearchProduct.Text.Trim();
                dgvProducts.DataSource = null;
                dgvProducts.DataSource = products.GetProducts(search);
                dgvProducts.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Product Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { loading = false; }
        }

        private ProductInfo SelectedProduct()
        {
            if (dgvProducts.SelectedRows.Count < 1 || dgvProducts.SelectedRows[0].IsNewRow)
            {
                MessageBox.Show("Please select a product first.", "No Product Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            ProductInfo selected = dgvProducts.SelectedRows[0].DataBoundItem as ProductInfo;
            if (selected == null)
                MessageBox.Show("The selected product is unavailable.", "Selection Error");
            return selected;
        }

        private void btnAddStock_Click(object sender, EventArgs e)
        {
            ProductInfo selected = SelectedProduct();
            if (selected == null) return;
            using (var form = new AddStock(selected))
                if (form.ShowDialog(this) == DialogResult.OK) LoadProducts();
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            using (var form = new AddProduct())
                if (form.ShowDialog(this) == DialogResult.OK) LoadProducts();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            ProductInfo selected = SelectedProduct();
            if (selected == null) return;
            using (var form = new AddProduct(selected.Id))
                if (form.ShowDialog(this) == DialogResult.OK) LoadProducts();
        }

        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void btnBack_Click(object sender, EventArgs e) { Close(); }
    }
}
