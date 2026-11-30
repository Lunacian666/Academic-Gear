using BusinessLogic.Repository;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;


namespace UI
{
    public partial class Dashboard : Form
    {
        private bool loggingOut;
        private readonly SalesRepo _salesRepo = new SalesRepo();
        private readonly ProductRepo _productRepo = new ProductRepo();
        private readonly UserRepo _userRepo = new UserRepo();

        public Dashboard()
        {
            InitializeComponent();


            ConfigureActivityGrid();

            FormClosed -= Dashboard_FormClosed;
            FormClosed += Dashboard_FormClosed;

            btnSupplier.Click += (s, e) => OpenChild(new SupplierManagement());
            btnReports.Click += (s, e) => OpenChild(new ReportsForm());
            btnManageAcc.Click += (s, e) => OpenChild(new ManageAccountCashier());
            btnHome.Click += (s, e) =>
            {
                Show();
                SetActiveNavButton(btnHome);
                lblHome.Text = "Admin Dashboard";
                LoadDashboardData();
                lblHome.Focus();
            };

            Shown += (s, e) =>
            {
                lblAdminAcc.Text = (Session.Username ?? "Admin").ToUpper();
                lblWelcomeAdmin.Text = "Welcome, " + (Session.Username ?? "Admin");
                SetActiveNavButton(btnHome);
                LoadDashboardData();
                lblHome.Focus();
            };
        }

        private void LoadDashboardData()
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(Session.Username))
                {
                    var profile = _userRepo.GetProfile(Session.Username);
                    if (profile != null)
                    {
                        string userUpper = profile.Username.ToUpper();
                        lblAdminAcc.Text = userUpper == "ADMIN" ? "ADMINACC" : userUpper;
                        lblAdministrator.Text = "ADMINISTRATOR";

                        string displayName = !string.IsNullOrWhiteSpace(profile.FullName)
                            ? profile.FullName
                            : profile.Username;
                        lblWelcomeAdmin.Text = "Welcome, " + displayName;
                    }
                }

                // load products and count low stock under 5
                List<ProductInfo> products = _productRepo.GetProducts();
                int totalProducts = products.Count;
                int lowStockCount = products.Count(p => p.Quantity < 5);

                lblTotalProductsValue.Text = totalProducts.ToString("N0");
                lblLowStockValue.Text = lowStockCount.ToString("N0");

                // only count completed sales from today
                DataTable todaySalesTable = _salesRepo.SearchReceipts("", "", DateTime.Today);
                decimal todaySales = 0m;

                foreach (DataRow row in todaySalesTable.Rows)
                {
                    string status = row["Status"] == DBNull.Value ? "" : row["Status"].ToString();
                    if (string.Equals(status, "Completed", StringComparison.OrdinalIgnoreCase) &&
                        row["TotalAmount"] != DBNull.Value)
                    {
                        todaySales += Convert.ToDecimal(row["TotalAmount"]);
                    }
                }

                lblTodaySalesValue.Text = "₱" + todaySales.ToString("N2");

                // show lowest stock items first
                dgvRecentActivity.Rows.Clear();

                foreach (var item in products.OrderBy(p => p.Quantity).Take(15))
                {
                    int rowIndex = dgvRecentActivity.Rows.Add(
                        item.ProductCode,
                        item.ProductName,
                        item.CategoryName,
                        item.Price.ToString("N2"),
                        item.Quantity
                    );

                    if (item.Quantity < 5)
                    {
                        dgvRecentActivity.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 247, 237);
                        dgvRecentActivity.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(154, 52, 18);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load dashboard data: " + ex.Message,
                    "Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void SetActiveNavButton(Button activeButton)
        {
            Button[] navButtons =
            {
                btnHome,
                lblInventory,
                btnReports,
                btnSalesHistory,
                btnSupplier,
                btnManageAcc
            };

            foreach (Button btn in navButtons)
            {
                bool isActive = (btn == activeButton);
                btn.BackColor = isActive ? Color.DarkBlue : Color.Gainsboro;
                btn.ForeColor = isActive ? Color.White : Color.Black;
            }
        }

        private void ConfigureActivityGrid()
        {
            dgvRecentActivity.AutoGenerateColumns = false;
            dgvRecentActivity.Columns.Clear();
            dgvRecentActivity.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductCode",
                HeaderText = "PRODUCT CODE",
                Width = 150
            });
            dgvRecentActivity.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductName",
                HeaderText = "PRODUCT NAME",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvRecentActivity.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Category",
                HeaderText = "CATEGORY",
                Width = 160
            });
            dgvRecentActivity.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Price",
                HeaderText = "PRICE",
                Width = 130
            });
            dgvRecentActivity.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "AvailableStock",
                HeaderText = "AVAILABLE STOCK",
                Width = 150
            });
        }

        private void OpenChild(Form child)
        {
            child.FormClosed += (s, e) =>
            {
                if (!IsDisposed)
                {
                    Show();
                    SetActiveNavButton(btnHome);
                }
            };
            child.Show();
            Hide();
        }

        private void Dashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!loggingOut) Application.Exit();
        }

        private void Dashboard_Shown(object sender, EventArgs e) { lblHome.Focus(); }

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

        private void btnSalesHistory_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(btnSalesHistory);
            OpenChild(new SalesHistory());
        }

        private void btnProductManagement_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(btnProducts);
            OpenChild(new ProductModule());
        }

        private void lblInventory_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(lblInventory);
            OpenChild(new InventoryManagement());
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            pnlReportSubmenu.Visible = !pnlReportSubmenu.Visible;
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(btnProducts);
            OpenChild(new ProductModule());
        }
    }
}