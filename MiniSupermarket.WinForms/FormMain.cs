namespace MiniSupermarket.WinForms
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            Load += FormMain_Load;
            btnCategories.Click += btnCategories_Click;
            btnCustomers.Click += btnCustomers_Click;
            btnRoles.Click += btnRoles_Click;
            btnAdminDashboard.Click += btnAdminDashboard_Click;
            btnStaffPos.Click += btnStaffPos_Click;
            btnLogout.Click += btnLogout_Click;
        }

        private void FormMain_Load(object? sender, EventArgs e)
        {
            lblSessionInfo.Text = $"Tài khoản: {SessionManager.CurrentUsername} | Quyền: {SessionManager.CurrentRole}";
            Text = $"Menu Chính - Quyền hiện tại: {SessionManager.CurrentRole}";
        }

        private void btnCategories_Click(object? sender, EventArgs e)
        {
            using var form = new FormCategoryManagement();
            form.ShowDialog();
        }

        private void btnCustomers_Click(object? sender, EventArgs e)
        {
            using var form = new FormCustomerManagement();
            form.ShowDialog();
        }

        private void btnRoles_Click(object? sender, EventArgs e)
        {
            using var form = new FormRoleManagement();
            form.ShowDialog();
        }

        private async void btnAdminDashboard_Click(object? sender, EventArgs e)
        {
            await CallRoleEndpointAsync("categories/admin-dashboard", "Admin Dashboard");
        }

        private async void btnStaffPos_Click(object? sender, EventArgs e)
        {
            await CallRoleEndpointAsync("categories/staff-pos", "Staff POS");
        }

        private static async Task CallRoleEndpointAsync(string endpoint, string title)
        {
            try
            {
                string result = await ApiClientService.GetDataWithTokenAsync(endpoint);
                MessageBox.Show(result, $"{title} - Thành công (200 OK)",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, $"{title} - Bị từ chối / Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            SessionManager.Clear();
            DialogResult = DialogResult.Retry;
            Close();
        }
    }
}
