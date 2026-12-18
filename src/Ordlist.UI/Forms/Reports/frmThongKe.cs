using System;
using System.Windows.Forms;
using Ordlist.Core.Entities;

namespace Ordlist.UI.Forms.Reports
{
    public partial class frmThongKe : Form
    {
        private readonly AppServices _services;

        public frmThongKe()
        {
            InitializeComponent();
        }

        public frmThongKe(AppServices services, User currentUser) : this()
        {
            _services = services;
            dtpFrom.Value = DateTime.Today.AddDays(-30);
            dtpTo.Value = DateTime.Today;
            LoadReport();
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadReport();

        private void LoadReport()
        {
            if (_services == null) return;
            var summary = _services.Reports.GetRevenueSummary(dtpFrom.Value, dtpTo.Value);

            lblRevenueVal.Text = $"{summary.TotalRevenue:N0} đ";
            lblOrdersVal.Text = summary.TotalOrders.ToString();
            lblAvgVal.Text = $"{summary.AverageOrderValue:N0} đ";

            dgvDaily.Rows.Clear();
            foreach (var d in summary.DailyItems)
            {
                dgvDaily.Rows.Add(d.DateLabel, d.OrderCount, $"{d.Revenue:N0} đ");
            }

            dgvTop.Rows.Clear();
            foreach (var t in summary.TopDishes)
            {
                dgvTop.Rows.Add(t.ItemName, t.TotalQuantity, $"{t.TotalRevenue:N0} đ");
            }
        }
    }
}
