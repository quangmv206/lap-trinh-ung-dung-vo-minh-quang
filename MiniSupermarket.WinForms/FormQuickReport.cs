using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormQuickReport : Form
    {
        public FormQuickReport()
        {
            InitializeComponent();
            Load += FormQuickReport_Load;
            btnRunReport.Click += btnRunReport_Click;
        }

        private async void FormQuickReport_Load(object? sender, EventArgs e)
        {
            await LoadReportAsync();
        }

        private async void btnRunReport_Click(object? sender, EventArgs e)
        {
            await LoadReportAsync();
        }

        private async Task LoadReportAsync()
        {
            try
            {
                string dateParam = dtpReportDate.Value.ToString("yyyy-MM-dd");
                bool allTime = chkAllTime.Checked;
                var report = await ApiClientService.Client.GetFromJsonAsync<QuickReportDto>(
                    $"orders/quick-report?date={dateParam}&allTime={allTime}");

                if (report != null)
                {
                    lblTotalOrders.Text = report.TotalOrders.ToString("N0");
                    lblTotalRevenue.Text = $"{report.TotalRevenue:N0} đ";
                    lblBestSeller.Text = report.BestSellerName;
                    dgvReportOrders.DataSource = report.Orders;

                    if (dgvReportOrders.Columns.Contains("OrderId")) dgvReportOrders.Columns["OrderId"].HeaderText = "Mã ID";
                    if (dgvReportOrders.Columns.Contains("OrderCode")) dgvReportOrders.Columns["OrderCode"].HeaderText = "Mã hóa đơn";
                    if (dgvReportOrders.Columns.Contains("CreatedDate")) dgvReportOrders.Columns["CreatedDate"].HeaderText = "Ngày lập";
                    if (dgvReportOrders.Columns.Contains("CashierUsername")) dgvReportOrders.Columns["CashierUsername"].HeaderText = "Thu ngân";
                    if (dgvReportOrders.Columns.Contains("CustomerName")) dgvReportOrders.Columns["CustomerName"].HeaderText = "Khách hàng";
                    if (dgvReportOrders.Columns.Contains("TotalItems")) dgvReportOrders.Columns["TotalItems"].HeaderText = "Số SP";
                    if (dgvReportOrders.Columns.Contains("FinalAmount"))
                    {
                        dgvReportOrders.Columns["FinalAmount"].HeaderText = "Tổng tiền";
                        dgvReportOrders.Columns["FinalAmount"].DefaultCellStyle.Format = "N0";
                    }
                    if (dgvReportOrders.Columns.Contains("RewardPoints")) dgvReportOrders.Columns["RewardPoints"].HeaderText = "Điểm";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải báo cáo doanh thu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public class QuickReportDto
    {
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public string BestSellerName { get; set; } = string.Empty;
        public List<OrderSummaryDto> Orders { get; set; } = new();
    }

    public class OrderSummaryDto
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string CashierUsername { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public int TotalItems { get; set; }
        public decimal FinalAmount { get; set; }
        public int RewardPoints { get; set; }
    }
}
