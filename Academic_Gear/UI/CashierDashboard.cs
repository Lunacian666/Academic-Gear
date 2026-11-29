using BusinessLogic.Repository;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace UI
{
    public partial class CashierDashboard : Form
    {
        private readonly ProductRepo products = new ProductRepo();
        private readonly SalesRepo sales = new SalesRepo();
        private readonly UserRepo users = new UserRepo();
        private bool loggingOut;

        public CashierDashboard()
        {
            InitializeComponent();
            StyleGridHeaders();

            FormClosed += CashierDashboard_FormClosed;
            btnProduct.Click += (s, e) => OpenChild(new StockAvailability());
            btnReceipt.Click += (s, e) => OpenChild(new SearchReceipt());
            btnSalesHistory.Click += (s, e) => OpenChild(new SalesHistory());
            btnManageAccount.Click += (s, e) => OpenChild(new ManageAccountCashier());
            btnHome.Click += (s, e) =>
            {
                Show();
                LoadCashierDashboardData();
                lblHome.Focus();
            };

            Shown += (s, e) => LoadCashierDashboardData();
        }

        private void StyleGridHeaders()
        {
            dgvCashierItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.None;
            dgvCashierItems.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(147, 196, 236);
            dgvCashierItems.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvCashierItems.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            dgvCashierItems.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvCashierItems.RowTemplate.Height = 26;
        }

        private void LoadCashierDashboardData()
        {
            try
            {
                string rawUser = string.IsNullOrWhiteSpace(Session.Username) ? "cashier" : Session.Username.Trim();
                if (!string.IsNullOrWhiteSpace(Session.Username))
                {
                    var profile = users.GetProfile(Session.Username);
                    if (profile != null && !string.IsNullOrWhiteSpace(profile.Username))
                    {
                        rawUser = profile.Username.Trim();
                    }
                }

                lblCashierAcc.Text = rawUser.ToUpper();
                lblCashier.Text = "CASHIER";
                lblWelcomeCashier.Text = "Welcome, " + rawUser;

                var items = products.GetProducts();
                int lowCount = items.Count(p => p.Quantity <= 10);
                SalesSummary summary = sales.GetSummary();

                lblTotalProductsValue.Text = items.Count.ToString();
                lblLowStockValue.Text = lowCount.ToString();
                lblTodaySalesValue.Text = "₱" + summary.Net.ToString("N2");

                var table = new DataTable();
                table.Columns.Add("PRODUCT CODE");
                table.Columns.Add("PRODUCT NAME");
                table.Columns.Add("PRICE");
                table.Columns.Add("AVAILABLE STOCK");

                foreach (var p in items.OrderBy(p => p.Quantity).ThenBy(p => p.ProductName))
                {
                    table.Rows.Add(
                        p.ProductCode,
                        p.ProductName,
                        p.Price.ToString("N2"),
                        p.Quantity
                    );
                }

                dgvCashierItems.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Cashier Dashboard");
            }
        }

        private void OpenChild(Form child)
        {
            child.FormClosed += (s, e) =>
            {
                if (!IsDisposed)
                {
                    Show();
                    LoadCashierDashboardData();
                }
            };
            child.Show();
            Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Log out?", "Confirm Logout", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes) return;
            LogInAdmin login = Application.OpenForms.OfType<LogInAdmin>().FirstOrDefault();
            if (login == null) { Application.Exit(); return; }
            loggingOut = true;
            Session.Clear();
            login.Show();
            Close();
        }

        private void btnPOS_Click(object sender, EventArgs e) { OpenChild(new PointOfSale()); }

        private void CashierDashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!loggingOut) Application.Exit();
        }
    }
}
