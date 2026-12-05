namespace MiniSupermarket.WinForms
{
    partial class FormMain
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
            lblTitle = new Label();
            lblSessionInfo = new Label();
            btnCategories = new Button();
            btnCustomers = new Button();
            btnRoles = new Button();
            btnAdminDashboard = new Button();
            btnStaffPos = new Button();
            btnLogout = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(45, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(340, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI";
            // 
            // lblSessionInfo
            // 
            lblSessionInfo.AutoSize = true;
            lblSessionInfo.ForeColor = Color.DarkBlue;
            lblSessionInfo.Location = new Point(45, 55);
            lblSessionInfo.Name = "lblSessionInfo";
            lblSessionInfo.Size = new Size(200, 15);
            lblSessionInfo.TabIndex = 1;
            lblSessionInfo.Text = "Đang đăng nhập: ...";
            // 
            // btnCategories
            // 
            btnCategories.Location = new Point(45, 90);
            btnCategories.Name = "btnCategories";
            btnCategories.Size = new Size(340, 40);
            btnCategories.TabIndex = 2;
            btnCategories.Text = "Quản lý Nhóm hàng (Categories)";
            btnCategories.UseVisualStyleBackColor = true;
            // 
            // btnCustomers
            // 
            btnCustomers.Location = new Point(45, 140);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Size = new Size(340, 40);
            btnCustomers.TabIndex = 3;
            btnCustomers.Text = "Quản lý Khách hàng thân thiết (Customers)";
            btnCustomers.UseVisualStyleBackColor = true;
            // 
            // btnRoles
            // 
            btnRoles.Location = new Point(45, 190);
            btnRoles.Name = "btnRoles";
            btnRoles.Size = new Size(340, 40);
            btnRoles.TabIndex = 4;
            btnRoles.Text = "Quản lý Vai trò nhân sự (Roles)";
            btnRoles.UseVisualStyleBackColor = true;
            // 
            // btnAdminDashboard
            // 
            btnAdminDashboard.Location = new Point(45, 245);
            btnAdminDashboard.Name = "btnAdminDashboard";
            btnAdminDashboard.Size = new Size(165, 36);
            btnAdminDashboard.TabIndex = 5;
            btnAdminDashboard.Text = "Test Admin Dashboard";
            btnAdminDashboard.UseVisualStyleBackColor = true;
            // 
            // btnStaffPos
            // 
            btnStaffPos.Location = new Point(220, 245);
            btnStaffPos.Name = "btnStaffPos";
            btnStaffPos.Size = new Size(165, 36);
            btnStaffPos.TabIndex = 6;
            btnStaffPos.Text = "Test Staff POS";
            btnStaffPos.UseVisualStyleBackColor = true;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(45, 298);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(340, 36);
            btnLogout.TabIndex = 7;
            btnLogout.Text = "Đăng xuất";
            btnLogout.UseVisualStyleBackColor = true;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(432, 355);
            Controls.Add(btnLogout);
            Controls.Add(btnStaffPos);
            Controls.Add(btnAdminDashboard);
            Controls.Add(btnRoles);
            Controls.Add(btnCustomers);
            Controls.Add(btnCategories);
            Controls.Add(lblSessionInfo);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Menu Chính - MiniSupermarket";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSessionInfo;
        private Button btnCategories;
        private Button btnCustomers;
        private Button btnRoles;
        private Button btnAdminDashboard;
        private Button btnStaffPos;
        private Button btnLogout;
    }
}
