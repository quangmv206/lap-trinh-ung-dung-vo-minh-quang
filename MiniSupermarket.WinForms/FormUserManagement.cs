using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormUserManagement : Form
    {
        public FormUserManagement()
        {
            InitializeComponent();
            cboRole.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" });
            cboRole.SelectedIndex = 1;

            Load += FormUserManagement_Load;
            btnAddUser.Click += btnAddUser_Click;
            btnResetPassword.Click += btnResetPassword_Click;
            btnToggleLock.Click += btnToggleLock_Click;
        }

        private async void FormUserManagement_Load(object? sender, EventArgs e)
        {
            await LoadUsersAsync();
        }

        private async Task LoadUsersAsync()
        {
            try
            {
                var users = await ApiClientService.Client.GetFromJsonAsync<List<UserDto>>("users");
                dgvUsers.DataSource = users;
                if (dgvUsers.Columns.Contains("Id")) dgvUsers.Columns["Id"].HeaderText = "Mã NV";
                if (dgvUsers.Columns.Contains("Username")) dgvUsers.Columns["Username"].HeaderText = "Tên đăng nhập";
                if (dgvUsers.Columns.Contains("FullName")) dgvUsers.Columns["FullName"].HeaderText = "Họ và tên";
                if (dgvUsers.Columns.Contains("Role")) dgvUsers.Columns["Role"].HeaderText = "Vai trò";
                if (dgvUsers.Columns.Contains("IsActive")) dgvUsers.Columns["IsActive"].HeaderText = "Đang hoạt động";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy danh sách tài khoản: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnAddUser_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Tên đăng nhập và mật khẩu không được trống!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newUser = new
            {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text.Trim(),
                FullName = txtFullName.Text.Trim(),
                Role = cboRole.SelectedItem?.ToString() ?? "Cashier"
            };

            var res = await ApiClientService.Client.PostAsJsonAsync("users", newUser);
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Tạo tài khoản mới thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadUsersAsync();
                txtUsername.Clear();
                txtPassword.Clear();
                txtFullName.Clear();
            }
            else
            {
                string err = await ApiClientService.ReadErrorMessageAsync(res);
                MessageBox.Show(err, "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void btnResetPassword_Click(object? sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow?.DataBoundItem is not UserDto selected)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản trong danh sách!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var res = await ApiClientService.Client.PutAsJsonAsync(
                $"users/{selected.Id}/reset-password",
                new { NewPassword = "123456" });

            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show($"Đã đặt lại mật khẩu cho '{selected.Username}' về '123456'.", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                string err = await ApiClientService.ReadErrorMessageAsync(res);
                MessageBox.Show(err, "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void btnToggleLock_Click(object? sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow?.DataBoundItem is not UserDto selected)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản trong danh sách!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var res = await ApiClientService.Client.PutAsync($"users/{selected.Id}/toggle-lock", null);
            if (res.IsSuccessStatusCode)
            {
                await LoadUsersAsync();
            }
            else
            {
                string err = await ApiClientService.ReadErrorMessageAsync(res);
                MessageBox.Show(err, "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
