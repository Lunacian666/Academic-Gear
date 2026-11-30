using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic.Repository;

namespace UI
{
    public partial class ReportsForm : Form
    {
        private readonly SalesRepo sales = new SalesRepo();
        private readonly ProductRepo products = new ProductRepo();
        private readonly UserRepo users = new UserRepo();

        public ReportsForm()
        {
            InitializeComponent();
            Shown += (s, e) => Reload();
        }

        private void refresh_Click(object sender, EventArgs e)
        {
            Reload();
        }

        private void back_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Reload()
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

                DataTable records = sales.GetHistoryLines();
                var items = products.GetProducts();
                SalesSummary summary = sales.GetSummary();
                int low = items.Count(p => p.Quantity <= 10);

                lblSalesSummary.Text =
                    "Sales: " + summary.CompletedSales +
                    "   Net: " + summary.Net.ToString("N2") +
                    "   Discounts: " + summary.Discounts.ToString("N2");

                lblInventoryGrossSummary.Text =
                    "Products: " + items.Count +
                    "   Low stock: " + low +
                    "   Gross: " + summary.Gross.ToString("N2");

                grid.DataSource = records;

                if (grid.Columns["PaymentMethod"] != null)
                {
                    grid.Columns["PaymentMethod"].Visible = false;
                }

                if (grid.Columns["Status"] != null)
                {
                    grid.Columns["Status"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Reports Error");
            }
        }
    }
}
