using System;
using System.Globalization;
using System.Windows.Forms;
using BusinessLogic.Repository;

namespace UI
{
    public partial class AddStock : Form
    {
        private readonly ProductInfo product;
        private readonly ProductRepo repository = new ProductRepo();
        private int currentStock;

        public AddStock(ProductInfo selected)
        {
            InitializeComponent();
            if (selected == null) throw new ArgumentNullException("selected");
            product = repository.GetProduct(selected.Id);
            if (product == null) throw new InvalidOperationException("Selected product no longer exists.");
            currentStock = product.Quantity;
            lblProductCode.Text = product.ProductCode;
            lblProductName.Text = product.ProductName;
            lblCategory.Text = product.CategoryName;
            lblSupplier.Text = product.SupplierName;
            lblCurrentStock.Text = currentStock.ToString(CultureInfo.CurrentCulture);
            numAdditionalQuantity.Minimum = 1;
            numAdditionalQuantity.Maximum = 1000000;
            numAdditionalQuantity.Value = 1;
            numAdditionalQuantity.ValueChanged += (s, e) => UpdatePreview();
            UpdatePreview();
            btnConfirmAdd.Click += Confirm;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            btnBack.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
        }

        private void UpdatePreview()
        {
            long total = (long)currentStock + (long)numAdditionalQuantity.Value;
            lblNewTotalStock.Text = total <= int.MaxValue ? total.ToString("N0") : "Stock limit exceeded";
            btnConfirmAdd.Enabled = total <= int.MaxValue;
        }

        private void Confirm(object sender, EventArgs e)
        {
            int quantity = (int)numAdditionalQuantity.Value;
            if (MessageBox.Show("Receive " + quantity + " unit(s) of " + product.ProductName + "?",
                "Confirm Delivery", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                int updated = repository.AddStock(product.Id, quantity, Session.Username);
                MessageBox.Show("Stock updated. Available quantity: " + updated, "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Stock Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
