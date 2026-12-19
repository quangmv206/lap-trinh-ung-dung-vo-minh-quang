namespace MiniSupermarket.WinForms
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            btnLogin.Click += btnLogin_Click;
        }

        // Sự kiện khi người dùng bấm nút Đăng nhập
        private async void btnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            // Kiểm tra ràng buộc cơ bản phía Client
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;
            try
            {
                bool success = await ApiClientService.LoginAsync(username, password);

                if (success)
                {
                    MessageBox.Show($"Đăng nhập thành công với quyền: {SessionManager.CurrentRole}",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Mở khung giao diện điều khiển trung tâm Single-Form Shell (Buổi 4)
                    using var mainShell = new FormMainShell();
                    Hide();
                    var result = mainShell.ShowDialog();

                    if (result == DialogResult.Retry)
                    {
                        // Người dùng chọn Đăng xuất -> quay lại màn hình đăng nhập
                        txtPass.Text = string.Empty;
                        Show();
                        txtUser.Focus();
                    }
                    else
                    {
                        Close(); // Đóng hẳn ứng dụng khi form chính tắt
                    }
                }
                else
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Đăng nhập thất bại",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối đến Server: " + ex.Message, "Lỗi hệ thống",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    btnLogin.Enabled = true;
                }
            }
        }
    }
}
