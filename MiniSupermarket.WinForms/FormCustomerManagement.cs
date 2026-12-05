using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form
    {
        public FormCustomerManagement()
        {
            InitializeComponent();
            cboMembershipRank.SelectedIndex = 0;

            // Gắn sự kiện bằng code
            Load += FormCustomerManagement_Load;
            btnLoad.Click += btnLoad_Click;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnSearch.Click += btnSearch_Click;
            dgvCustomers.CellClick += dgvCustomers_CellClick;
        }

        // Tạo HttpClient có gắn kèm Bearer Token bảo mật
        private HttpClient GetAuthenticatedClient()
        {
            return ApiClientService.CreateAuthenticatedClient();
        }

        // Phân quyền giao diện và tự động tải danh sách khi mở Form
        private async void FormCustomerManagement_Load(object? sender, EventArgs e)
        {
            // Phân quyền giao diện: Chỉ Admin mới được phép thao tác nút Xóa khách hàng
            if (SessionManager.CurrentRole != "Admin")
            {
                btnDelete.Enabled = false;
                btnDelete.Text = "Xóa (Chỉ Admin)";
            }

            // Hiển thị thông tin vai trò đang đăng nhập trên tiêu đề Form
            Text = $"Quản lý Khách hàng - Quyền hiện tại: {SessionManager.CurrentRole}";
            await LoadCustomersAsync();
        }

        // Gọi API GET lấy danh sách khách hàng đổ lên DataGridView
        private async Task LoadCustomersAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();
                var customers = await client.GetFromJsonAsync<List<CustomerDto>>("customers");
                dgvCustomers.DataSource = customers;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi quyền truy cập hoặc mất kết nối: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            await LoadCustomersAsync();
        }

        // Click một dòng: hiển thị dữ liệu lên các ô nhập
        private void dgvCustomers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
                txtCustomerId.Text = row.Cells["CustomerId"].Value?.ToString() ?? string.Empty;
                txtCustomerName.Text = row.Cells["CustomerName"].Value?.ToString() ?? string.Empty;
                txtPhoneNumber.Text = row.Cells["PhoneNumber"].Value?.ToString() ?? string.Empty;
                txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? string.Empty;
                txtRewardPoints.Text = row.Cells["RewardPoints"].Value?.ToString() ?? "0";
                cboMembershipRank.Text = row.Cells["MembershipRank"].Value?.ToString() ?? "Chuẩn";
            }
        }

        // THÊM MỚI (POST)
        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtRewardPoints.Text, out int points))
            {
                points = 0;
            }

            var newCustomer = new
            {
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = string.IsNullOrWhiteSpace(cboMembershipRank.Text) ? "Chuẩn" : cboMembershipRank.Text
            };

            using var client = GetAuthenticatedClient();
            var response = await client.PostAsJsonAsync("customers", newCustomer);

            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Thêm khách hàng mới thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadCustomersAsync();
                ClearInputs();
            }
            else
            {
                string error = await ApiClientService.ReadErrorMessageAsync(response);
                MessageBox.Show(error, "Thêm mới thất bại",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // CẬP NHẬT (PUT)
        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCustomerId.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(txtCustomerId.Text);
            if (!int.TryParse(txtRewardPoints.Text, out int points))
            {
                points = 0;
            }

            var updateCustomer = new
            {
                CustomerId = id,
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = string.IsNullOrWhiteSpace(cboMembershipRank.Text) ? "Chuẩn" : cboMembershipRank.Text
            };

            using var client = GetAuthenticatedClient();
            var response = await client.PutAsJsonAsync($"customers/{id}", updateCustomer);

            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadCustomersAsync();
                ClearInputs();
            }
            else
            {
                string error = await ApiClientService.ReadErrorMessageAsync(response);
                MessageBox.Show(error, "Cập nhật thất bại",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // XÓA (DELETE)
        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCustomerId.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(txtCustomerId.Text);
            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa khách hàng ID = {id}?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                using var client = GetAuthenticatedClient();
                var response = await client.DeleteAsync($"customers/{id}");

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Xóa khách hàng thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    string error = await ApiClientService.ReadErrorMessageAsync(response);
                    MessageBox.Show(error, "Xóa thất bại",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        // TÌM KIẾM theo Tên hoặc SĐT
        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                await LoadCustomersAsync();
                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();
                var result = await client.GetFromJsonAsync<List<CustomerDto>>(
                    $"customers/search?keyword={Uri.EscapeDataString(keyword)}");
                dgvCustomers.DataSource = result;
            }
            catch (Exception)
            {
                MessageBox.Show("Không tìm thấy khách hàng phù hợp!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Xóa trắng các ô nhập liệu
        private void ClearInputs()
        {
            txtCustomerId.Text = "";
            txtCustomerName.Text = "";
            txtPhoneNumber.Text = "";
            txtAddress.Text = "";
            txtRewardPoints.Text = "0";
            cboMembershipRank.SelectedIndex = 0;
        }

        // Các hàm rỗng để Designer không báo lỗi (do lỡ nhấp đúp vào control)
        private void txtKeyword_TextChanged(object? sender, EventArgs e) { }
        private void label5_Click(object? sender, EventArgs e) { }
        private void cboMembershipRank_SelectedIndexChanged(object? sender, EventArgs e) { }
    }

    // Lớp DTO hứng dữ liệu JSON từ Server
    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
        public int RewardPoints { get; set; }
        public string MembershipRank { get; set; } = "Chuẩn";
    }
}
