using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BusinessLogic.Repository;

namespace UI
{
    public partial class ProductModule : Form
    {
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
                MessageBox.Show(
                    "Please select a product first.",
                    "No Product Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ProductInfo selectedProduct = dgvProducts.CurrentRow.DataBoundItem as ProductInfo;

            using (AddStock addStockForm = new AddStock(selectedProduct))
            {
                if (addStockForm.ShowDialog(this) == DialogResult.OK)
                {
                    LoadProducts();
                }
            }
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
                column.DefaultCellStyle.ForeColor = Color.Black;
                column.DefaultCellStyle.BackColor = Color.White;
                column.DefaultCellStyle.SelectionForeColor = Color.White;
                column.DefaultCellStyle.SelectionBackColor =
                    Color.FromArgb(0, 120, 215);
            }

            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                row.DefaultCellStyle.ForeColor = Color.Black;
                row.DefaultCellStyle.BackColor = Color.White;

                foreach (DataGridViewCell cell in row.Cells)
                {
                    cell.Style.ForeColor = Color.Black;
                    cell.Style.BackColor = Color.White;
                    cell.Style.SelectionForeColor = Color.White;
                    cell.Style.SelectionBackColor =
                        Color.FromArgb(0, 120, 215);
                }
            }

            dgvProducts.ClearSelection();
            dgvProducts.Refresh();
        }


        private void dgvProducts_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvProducts.Rows[e.RowIndex];

            ProductInfo product = row.DataBoundItem as ProductInfo;
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            using (AddProduct productForm = new AddProduct())
            {
                if (productForm.ShowDialog(this) == DialogResult.OK)
                {
                    LoadProducts();
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null || dgvProducts.CurrentRow.IsNewRow)
            {
                MessageBox.Show(
                    "Please Select a product to edit.",
                    "No Product Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ProductInfo selectedProduct = dgvProducts.CurrentRow.DataBoundItem as ProductInfo;

            if (selectedProduct == null)
            {
                MessageBox.Show(
                    "Unable to retrieve the selected product.",
                    "Selection Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (AddProduct editFrom = new AddProduct(selectedProduct.Id))
            {
                if (editFrom.ShowDialog(this) == DialogResult.OK)
                {
                    LoadProducts();
                }
            }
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
    }
}
