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

            txtSearchProduct.Enter += txtSearchProduct_Enter;
            txtSearchProduct.Leave += txtSearchProduct_Leave;
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.MultiSelect = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            LoadProducts();
        }

        private void btnAddStock_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null || dgvProducts.CurrentRow.IsNewRow)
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


        private void LoadProducts(string search = "")
        {
            ProductRepo repository = new ProductRepo();

            if (search == "Search by product name...")
                search = "";

            var products = repository.GetProducts(search.Trim());

            dgvProducts.DataSource = null;
            dgvProducts.AutoGenerateColumns = false;

            dgvProducts.Columns[0].DataPropertyName = "ProductCode";
            dgvProducts.Columns[1].DataPropertyName = "ProductName";
            dgvProducts.Columns[2].DataPropertyName = "SupplierName";
            dgvProducts.Columns[3].DataPropertyName = "CategoryName";
            dgvProducts.Columns[4].DataPropertyName = "Quantity";
            dgvProducts.Columns[5].DataPropertyName = "UnitOfMeasure";
            dgvProducts.Columns[6].DataPropertyName = "Cost";
            dgvProducts.Columns[7].DataPropertyName = "Price";

            dgvProducts.DataSource = products;
            dgvProducts.ClearSelection();

            foreach (DataGridViewColumn column in dgvProducts.Columns)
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

        private void txtSearchProduct_TextChanged(object sender, EventArgs e)
        {
            LoadProducts(txtSearchProduct.Text);
        }

        private void txtSearchProduct_Enter(object sender, EventArgs e)
        {
            if(txtSearchProduct.Text == "Search by product name...")
            {
                txtSearchProduct.Clear();
            }
        }
        private void txtSearchProduct_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearchProduct.Text))
            {
                txtSearchProduct.Text = "Search by product name...";
            }
        }
        private void btnBack_Click(object sender, EventArgs e) { Close(); }
    }
}
