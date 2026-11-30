using BusinessLogic.Repository;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    public partial class SearchReceipt : Form
    {
        private readonly SalesRepo sales = new SalesRepo();

        public SearchReceipt()
        {
            InitializeComponent();

            dgSearchReceipt.ReadOnly = true;
            dgSearchReceipt.AllowUserToAddRows = false;
            dgSearchReceipt.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgSearchReceipt.MultiSelect = false;
            dgSearchReceipt.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgSearchReceipt.EnableHeadersVisualStyles = false;
            dgSearchReceipt.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(147, 196, 236);
            dgSearchReceipt.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgSearchReceipt.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8.5F, FontStyle.Bold);
            dgSearchReceipt.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 9F);

            if (dgSearchReceipt.Columns.Contains("clmView"))
                dgSearchReceipt.Columns["clmView"].Visible = false;
            if (dgSearchReceipt.Columns.Contains("clmDelete"))
                dgSearchReceipt.Columns["clmDelete"].Visible = false;

            cmbPayment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPayment.Items.Clear();
            cmbPayment.Items.AddRange(new object[] { "All Payments", "Cash" });
            cmbPayment.SelectedIndex = 0;

            dtReceipt.ShowCheckBox = true;
            dtReceipt.Checked = false;

            btnBack.Click += (s, e) => Close();
            btnSearchReceipt.Click += (s, e) => LoadReceipts();
            txtSearchReceipt.Enter += (s, e) =>
            {
                if (txtSearchReceipt.Text == "Search by Receipt Number....") txtSearchReceipt.Clear();
            };
            cmbPayment.SelectedIndexChanged += (s, e) => LoadReceipts();
            dtReceipt.ValueChanged += (s, e) => LoadReceipts();
            dgSearchReceipt.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) OpenReceipt(e.RowIndex); };
            Shown += (s, e) => LoadReceipts();
        }

        private void LoadReceipts()
        {
            try
            {
                string search = txtSearchReceipt.Text == "Search by Receipt Number...." ? "" : txtSearchReceipt.Text.Trim();
                string method = cmbPayment.SelectedIndex <= 0 ? "" : cmbPayment.SelectedItem.ToString();
                DateTime? date = dtReceipt.Checked ? (DateTime?)dtReceipt.Value.Date : null;
                DataTable table = sales.SearchReceipts(search, method, date);
                dgSearchReceipt.Rows.Clear();

                foreach (DataRow record in table.Rows)
                {
                    bool cancelled = Convert.ToString(record["Status"]) == "Cancelled";
                    int row = dgSearchReceipt.Rows.Add(
                        record["Id"],
                        Convert.ToDateTime(record["SaleDate"]).ToString("yyyy-MM-dd HH:mm"),
                        Convert.ToString(record["CashierUsername"]),
                        "₱" + Convert.ToDecimal(record["TotalAmount"]).ToString("N2"),
                        Convert.ToString(record["PaymentMethod"]));

                    dgSearchReceipt.Rows[row].Tag = Convert.ToInt32(record["Id"]);
                    if (cancelled)
                        dgSearchReceipt.Rows[row].DefaultCellStyle.ForeColor = Color.Gray;
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Receipt Search Error"); }
        }

        private int GetSelectedReceiptId()
        {
            if (dgSearchReceipt.CurrentRow == null || dgSearchReceipt.CurrentRow.Index < 0)
            {
                MessageBox.Show("Please select a receipt row first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return -1;
            }

            return Convert.ToInt32(dgSearchReceipt.CurrentRow.Tag);
        }

        // Wire your top "View" button's Click event to this method
        private void btnView_Click(object sender, EventArgs e)
        {
            int id = GetSelectedReceiptId();
            if (id > 0) OpenReceiptById(id);
        }

        // Optional: wire a top "Cancel Sale" button's Click event to this method
        private void btnCancelSale_Click(object sender, EventArgs e)
        {
            int id = GetSelectedReceiptId();
            if (id > 0) CancelReceiptById(id);
        }

        private void OpenReceipt(int row)
        {
            int id = Convert.ToInt32(dgSearchReceipt.Rows[row].Tag);
            OpenReceiptById(id);
        }

        private void OpenReceiptById(int id)
        {
            try
            {
                if (sales.GetSale(id) == null)
                {
                    MessageBox.Show("Sale has been cancelled; a completed receipt is not available.");
                    return;
                }
                using (var form = new Receipt(id)) form.ShowDialog(this);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Receipt Error"); }
        }

        private void CancelReceiptById(int id)
        {
            if (Session.Role != "Admin") { MessageBox.Show("Only Admin can cancel completed sales."); return; }
            if (MessageBox.Show("Cancel sale #" + id + " and restore its stock? This will preserve its history.",
                "Cancel Sale", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                sales.CancelSale(id);
                LoadReceipts();
                MessageBox.Show("Sale cancelled and stock restored.");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Cancellation Error"); }
        }
    }
}