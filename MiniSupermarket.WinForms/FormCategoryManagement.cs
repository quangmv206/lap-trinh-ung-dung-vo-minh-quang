using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormCategoryManagement : Form
    {
        public FormCategoryManagement()
        {
            InitializeComponent();

            // Gắn sự kiện bằng code (KHÔNG nhấp đúp vào nút trong Designer nữa)
            Load += FormCategoryManagement_Load;
            btnLoad.Click += btnLoad_Click;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnSearch.Click += btnSearch_Click;
            dgvCategories.CellClick += dgvCategories_CellClick;
        }

        // Tạo HttpClient có gắn kèm Bearer Token bảo mật
        private HttpClient GetAuthenticatedClient()
        {
            return ApiClientService.CreateAuthenticatedClient();
        }

        // Form vừa bật lên: phân quyền Thêm/Sửa (Admin & Warehouse), Xóa (Chỉ Admin), tự tải dữ liệu từ API
        private async void FormCategoryManagement_Load(object? sender, EventArgs e)
        {
            bool canEdit = SessionManager.CurrentRole == "Admin" || SessionManager.CurrentRole == "Warehouse";
            bool canDelete = SessionManager.CurrentRole == "Admin";

            if (!canEdit)
            {
                btnAdd.Enabled = false;
                btnAdd.Text = "Thêm (Admin/Kho)";

                btnUpdate.Enabled = false;
                btnUpdate.Text = "Sửa (Admin/Kho)";

                txtCategoryName.ReadOnly = true;
                txtDescription.ReadOnly = true;
            }

            if (!canDelete)
            {
                btnDelete.Enabled = false;
                btnDelete.Text = "Xóa (Chỉ Admin)";
            }

            Text = $"Quản lý Nhóm hàng - Quyền hiện tại: {SessionManager.CurrentRole}";
            await LoadDataAsync();
        }

        // Gọi API GET lấy danh sách và đổ lên DataGridView
        private async Task LoadDataAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();
                var categories = await client.GetFromJsonAsync<List<CategoryDto>>("categories");
                dgvCategories.DataSource = categories;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi quyền truy cập hoặc mất kết nối: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        // Click vào một dòng: đưa dữ liệu lên các ô nhập
        private void dgvCategories_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCategories.Rows[e.RowIndex];
                txtId.Text = row.Cells["CategoryId"].Value?.ToString() ?? string.Empty;
                txtCategoryName.Text = row.Cells["CategoryName"].Value?.ToString() ?? string.Empty;
                txtDescription.Text = row.Cells["Description"].Value?.ToString() ?? string.Empty;
            }
        }

        // THÊM MỚI (POST)
        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            var newCat = new
            {
                CategoryName = txtCategoryName.Text.Trim(),
                Description = txtDescription.Text.Trim()
            };

            using var client = GetAuthenticatedClient();
            var response = await client.PostAsJsonAsync("categories", newCat);

            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Thêm mới thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadDataAsync();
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
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng cần sửa!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(txtId.Text);
            var updateCat = new
            {
                CategoryId = id,
                CategoryName = txtCategoryName.Text.Trim(),
                Description = txtDescription.Text.Trim()
            };

            using var client = GetAuthenticatedClient();
            var response = await client.PutAsJsonAsync($"categories/{id}", updateCat);

            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Cập nhật thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadDataAsync();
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
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng cần xóa!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(txtId.Text);
            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa nhóm hàng ID = {id}?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                using var client = GetAuthenticatedClient();
                var response = await client.DeleteAsync($"categories/{id}");

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Xóa thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadDataAsync();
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

        // TÌM KIẾM (GET search?keyword=...)
        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                await LoadDataAsync();
                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();
                var result = await client.GetFromJsonAsync<List<CategoryDto>>(
                    $"categories/search?keyword={Uri.EscapeDataString(keyword)}");
                dgvCategories.DataSource = result;
            }
            catch (Exception)
            {
                MessageBox.Show("Không tìm thấy kết quả phù hợp!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Xóa trắng các ô nhập liệu
        private void ClearInputs()
        {
            txtId.Text = "";
            txtCategoryName.Text = "";
            txtDescription.Text = "";
        }

        // Các hàm rỗng để Designer không báo lỗi (do lỡ nhấp đúp vào label/nút)
        private void label1_Click(object? sender, EventArgs e) { }
        private void label2_Click(object? sender, EventArgs e) { }
        private void button1_Click(object? sender, EventArgs e) { }
    }

    // Lớp DTO hứng dữ liệu JSON từ Server
    public class CategoryDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
