namespace MiniSupermarket.WinForms
{
    partial class FormUserManagement
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelRight = new Panel();
            btnToggleLock = new Button();
            btnResetPassword = new Button();
            btnAddUser = new Button();
            cboRole = new ComboBox();
            lblRole = new Label();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtFullName = new TextBox();
            lblFullName = new Label();
            txtUsername = new TextBox();
            lblUsername = new Label();
            lblFormHeader = new Label();
            dgvUsers = new DataGridView();
            panelRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();
            // 
            // panelRight
            // 
            panelRight.BackColor = Color.White;
            panelRight.Controls.Add(btnToggleLock);
            panelRight.Controls.Add(btnResetPassword);
            panelRight.Controls.Add(btnAddUser);
            panelRight.Controls.Add(cboRole);
            panelRight.Controls.Add(lblRole);
            panelRight.Controls.Add(txtPassword);
            panelRight.Controls.Add(lblPassword);
            panelRight.Controls.Add(txtFullName);
            panelRight.Controls.Add(lblFullName);
            panelRight.Controls.Add(txtUsername);
            panelRight.Controls.Add(lblUsername);
            panelRight.Controls.Add(lblFormHeader);
            panelRight.Dock = DockStyle.Right;
            panelRight.Location = new Point(680, 0);
            panelRight.Name = "panelRight";
            panelRight.Size = new Size(330, 600);
            panelRight.TabIndex = 0;
            // 
            // lblFormHeader
            // 
            lblFormHeader.AutoSize = true;
            lblFormHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFormHeader.Location = new Point(16, 16);
            lblFormHeader.Name = "lblFormHeader";
            lblFormHeader.Size = new Size(216, 20);
            lblFormHeader.TabIndex = 0;
            lblFormHeader.Text = "TẠO & PHÂN QUYỀN NHÂN VIÊN";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(16, 56);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(92, 15);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Tên đăng nhập:";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(16, 75);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(295, 23);
            txtUsername.TabIndex = 2;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(16, 112);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(105, 15);
            lblFullName.TabIndex = 3;
            lblFullName.Text = "Họ tên nhân viên:";
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(16, 131);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(295, 23);
            txtFullName.TabIndex = 4;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(16, 168);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(95, 15);
            lblPassword.TabIndex = 5;
            lblPassword.Text = "Mật khẩu khởi tạo:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(16, 187);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(295, 23);
            txtPassword.TabIndex = 6;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Location = new Point(16, 224);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(80, 15);
            lblRole.TabIndex = 7;
            lblRole.Text = "Vai trò (Role):";
            // 
            // cboRole
            // 
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.FormattingEnabled = true;
            cboRole.Location = new Point(16, 243);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(295, 23);
            cboRole.TabIndex = 8;
            // 
            // btnAddUser
            // 
            btnAddUser.BackColor = Color.FromArgb(27, 138, 68);
            btnAddUser.FlatAppearance.BorderSize = 0;
            btnAddUser.FlatStyle = FlatStyle.Flat;
            btnAddUser.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddUser.ForeColor = Color.White;
            btnAddUser.Location = new Point(16, 288);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(295, 40);
            btnAddUser.TabIndex = 9;
            btnAddUser.Text = "Tạo tài khoản mới";
            btnAddUser.UseVisualStyleBackColor = false;
            // 
            // btnResetPassword
            // 
            btnResetPassword.BackColor = Color.FromArgb(41, 100, 180);
            btnResetPassword.FlatAppearance.BorderSize = 0;
            btnResetPassword.FlatStyle = FlatStyle.Flat;
            btnResetPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnResetPassword.ForeColor = Color.White;
            btnResetPassword.Location = new Point(16, 340);
            btnResetPassword.Name = "btnResetPassword";
            btnResetPassword.Size = new Size(295, 40);
            btnResetPassword.TabIndex = 10;
            btnResetPassword.Text = "Đặt lại mật khẩu (123456)";
            btnResetPassword.UseVisualStyleBackColor = false;
            // 
            // btnToggleLock
            // 
            btnToggleLock.BackColor = Color.FromArgb(192, 57, 43);
            btnToggleLock.FlatAppearance.BorderSize = 0;
            btnToggleLock.FlatStyle = FlatStyle.Flat;
            btnToggleLock.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnToggleLock.ForeColor = Color.White;
            btnToggleLock.Location = new Point(16, 392);
            btnToggleLock.Name = "btnToggleLock";
            btnToggleLock.Size = new Size(295, 40);
            btnToggleLock.TabIndex = 11;
            btnToggleLock.Text = "Khóa / Mở khóa tài khoản";
            btnToggleLock.UseVisualStyleBackColor = false;
            // 
            // dgvUsers
            // 
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.Location = new Point(0, 0);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new Size(680, 600);
            dgvUsers.TabIndex = 1;
            // 
            // FormUserManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1010, 600);
            Controls.Add(dgvUsers);
            Controls.Add(panelRight);
            Name = "FormUserManagement";
            Text = "Quản trị Tài khoản & Phân quyền";
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelRight;
        private Label lblFormHeader;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblRole;
        private ComboBox cboRole;
        private Button btnAddUser;
        private Button btnResetPassword;
        private Button btnToggleLock;
        private DataGridView dgvUsers;
    }
}
