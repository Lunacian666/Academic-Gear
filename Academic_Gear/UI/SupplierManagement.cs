using System;
using System.Windows.Forms;
using BusinessLogic.Repository;

namespace UI
{
    public partial class SupplierManagement : Form
    {
        private readonly SupplierRepo suppliers = new SupplierRepo();
        private readonly UserRepo users = new UserRepo();
        private int selectedSupplierId = 0;

        public SupplierManagement()
        {
            InitializeComponent();
            Shown += (s, e) => LoadSuppliers();
        }

        private void BtnNewSupplier_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadSuppliers();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ClearForm()
        {
            selectedSupplierId = 0;
            txtSupplierName.Clear();
            txtContactPerson.Clear();
            txtContactNumber.Clear();
            grid.ClearSelection();
            txtSupplierName.Focus();
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || grid.Rows.Count == 0) return;

            var row = grid.Rows[e.RowIndex];
            selectedSupplierId = row.Cells["Id"]?.Value != null && int.TryParse(row.Cells["Id"].Value.ToString(), out int id)
                ? id
                : 0;

            txtSupplierName.Text = row.Cells["SupplierName"]?.Value?.ToString() ?? string.Empty;
            txtContactPerson.Text = row.Cells["ContactPerson"]?.Value?.ToString() ?? string.Empty;
            txtContactNumber.Text = row.Cells["ContactNumber"]?.Value?.ToString() ?? string.Empty;
        }

        private void BtnSaveUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                suppliers.Save(
                    selectedSupplierId,
                    txtSupplierName.Text.Trim(),
                    txtContactPerson.Text.Trim(),
                    txtContactNumber.Text.Trim());

                MessageBox.Show(
                    selectedSupplierId == 0 ? "Supplier added." : "Supplier updated.",
                    "Supplier Management");

                ClearForm();
                LoadSuppliers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Supplier Management");
            }
        }

        private void BtnDeleteSelected_Click(object sender, EventArgs e)
        {
            int idToDelete = selectedSupplierId;
            if (idToDelete <= 0 && grid.CurrentRow?.Cells["Id"]?.Value != null &&
                int.TryParse(grid.CurrentRow.Cells["Id"].Value.ToString(), out int rowId))
            {
                idToDelete = rowId;
            }

            if (idToDelete <= 0)
            {
                MessageBox.Show("Select a supplier first.", "Supplier Management");
                return;
            }

            string name = txtSupplierName.Text.Trim();
            string prompt = string.IsNullOrWhiteSpace(name)
                ? "Delete the selected supplier?"
                : $"Delete supplier \"{name}\"?";

            if (MessageBox.Show(prompt, "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                suppliers.Delete(idToDelete);
                MessageBox.Show("Supplier deleted.", "Supplier Management");
                ClearForm();
                LoadSuppliers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Supplier Management");
            }
        }

        private void LoadSuppliers()
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(Session.Username))
                {
                    var profile = users.GetProfile(Session.Username);
                    string rawUser = profile != null && !string.IsNullOrWhiteSpace(profile.Username)
                        ? profile.Username.ToUpper()
                        : Session.Username.ToUpper();

                    lblAdminAcc.Text = rawUser == "ADMIN" ? "ADMINACC" : rawUser;
                    lblAdministrator.Text = "ADMINISTRATOR";
                }

                grid.DataSource = suppliers.GetSuppliers();
                if (grid.Columns["Id"] != null)
                {
                    grid.Columns["Id"].FillWeight = 10F;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Supplier Management Error");
            }
        }
    }
}
