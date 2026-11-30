using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using BusinessLogic.Repository;

namespace UI
{
    public partial class AddProduct : Form
    {
        private readonly ProductRepo products = new ProductRepo();
        private readonly int editingId;
        private bool loading;
        private readonly string[] units =
        {
            "Piece (pc)", "Pack", "Ream", "Box", "Set", "Pad", "Roll",
            "Bottle", "Tube", "Sheet", "Bundle", "Pair"
        };

        public AddProduct() : this(0) { }

        public AddProduct(int productId)
        {
            editingId = productId;
            InitializeComponent();
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUnitPerMeasure.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUnitPerMeasure.Items.Clear();
            cmbUnitPerMeasure.Items.AddRange(units);
            cmbUnitPerMeasure.SelectedIndex = 0;
            txtProductCode.ReadOnly = true;
            txtQuantity.ReadOnly = editingId > 0;
            txtCostPrice.Enter += (s, e) => txtCostPrice.SelectAll();
            txtSellingPrice.Enter += (s, e) => txtSellingPrice.SelectAll();
            cmbCategory.SelectedIndexChanged += (s, e) =>
            {
                if (!loading && editingId == 0) GenerateCode();
            };
            Shown += (s, e) => LoadRegistration();
        }

        private void LoadRegistration()
        {
            try
            {
                loading = true;
                btnSave.Enabled = false;
                cmbCategory.Items.Clear();
                foreach (CategoryInfo category in products.GetCategories())
                    cmbCategory.Items.Add(category);
                cmbCategory.SelectedIndex = -1;

                cmbSupplier.DataSource = null;
                cmbSupplier.DisplayMember = "SupplierName";
                cmbSupplier.ValueMember = "Id";
                cmbSupplier.DataSource = products.GetSuppliers();
                cmbSupplier.SelectedIndex = -1;

                if (editingId > 0)
                {
                    ProductInfo product = products.GetProduct(editingId);
                    if (product == null)
                    {
                        MessageBox.Show("Product no longer exists.", "Edit Product");
                        Close();
                        return;
                    }
                    txtProductCode.Text = product.ProductCode;
                    txtProductName.Text = product.ProductName;
                    txtCostPrice.Text = product.Cost.ToString("0.00", CultureInfo.CurrentCulture);
                    txtSellingPrice.Text = product.Price.ToString("0.00", CultureInfo.CurrentCulture);
                    txtQuantity.Text = product.Quantity.ToString(CultureInfo.CurrentCulture);
                    foreach (CategoryInfo category in cmbCategory.Items)
                    {
                        if (category.Id == product.CategoryId)
                        {
                            cmbCategory.SelectedItem = category;
                            break;
                        }
                    }
                    if (!cmbUnitPerMeasure.Items.Contains(product.UnitOfMeasure))
                        cmbUnitPerMeasure.Items.Add(product.UnitOfMeasure);
                    cmbUnitPerMeasure.SelectedItem = product.UnitOfMeasure;
                    cmbSupplier.SelectedValue = product.SupplierId;
                    lblAddProduct.Text = "Edit Product";
                    btnSave.Text = "Update";
                }
                else
                {
                    txtProductCode.Clear();
                    txtProductName.Clear();
                    txtCostPrice.Clear();
                    txtSellingPrice.Clear();
                    txtQuantity.Clear();
                    cmbUnitPerMeasure.SelectedIndex = 0;
                    lblAddProduct.Text = "Add Product";
                    btnSave.Text = "Save Product";
                }
                btnSave.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { loading = false; }
        }

        private void GenerateCode()
        {
            CategoryInfo category = cmbCategory.SelectedItem as CategoryInfo;
            if (category == null)
            {
                txtProductCode.Clear();
                return;
            }
            string name = category.Name;
            string prefix = name == "Writing Materials" ? "WRT" :
                name == "Art Materials" ? "ART" :
                name == "Folders and Envelopes" ? "FDE" :
                name == "School Supplies" ? "SCH" :
                name == "Office Supplies" ? "OFF" : "PPR";
            txtProductCode.Text = prefix + "-" + DateTime.Now.ToString("yyyyMMdd") +
                Guid.NewGuid().ToString("N").Substring(0, 8).ToUpperInvariant();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            CategoryInfo category = cmbCategory.SelectedItem as CategoryInfo;
            string unit = cmbUnitPerMeasure.SelectedItem as string;
            string name = txtProductName.Text.Trim();
            int supplierId;
            decimal cost;
            decimal sellingPrice;
            int stock;

            if (cmbSupplier.SelectedIndex < 0 ||
                !int.TryParse(Convert.ToString(cmbSupplier.SelectedValue), out supplierId) || supplierId <= 0 ||
                category == null || string.IsNullOrWhiteSpace(name) || name.Length > 100 ||
                string.IsNullOrWhiteSpace(unit) || string.IsNullOrWhiteSpace(txtProductCode.Text) ||
                !decimal.TryParse(txtCostPrice.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out cost) ||
                !decimal.TryParse(txtSellingPrice.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out sellingPrice) ||
                !int.TryParse(txtQuantity.Text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out stock) ||
                cost < 0 || sellingPrice < 0 || stock < 0 ||
                cost > 9999999999999999.99m || sellingPrice > 9999999999999999.99m)
            {
                MessageBox.Show("Enter a valid supplier, category, name, unit, cost, selling price and quantity.",
                    "Product Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                products.SaveProduct(new ProductInfo
                {
                    Id = editingId,
                    ProductCode = txtProductCode.Text.Trim(),
                    ProductName = name,
                    CategoryId = category.Id,
                    SupplierId = supplierId,
                    UnitOfMeasure = unit,
                    Cost = cost,
                    Price = sellingPrice,
                    Quantity = stock
                });
                MessageBox.Show(editingId > 0 ? "Product updated." : "Product registered.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                MessageBox.Show(ex.Number == 2601 || ex.Number == 2627
                    ? "Product code already exists." : ex.Message,
                    "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e) { Close(); }
        private void btnBack_Click_1(object sender, EventArgs e) { Close(); }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Reset the fields?", "Reset", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                LoadRegistration();
                if (editingId == 0 && cmbCategory.SelectedItem != null) GenerateCode();
            }
        }
    }
}
