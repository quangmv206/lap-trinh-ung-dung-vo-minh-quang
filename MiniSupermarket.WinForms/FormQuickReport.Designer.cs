namespace MiniSupermarket.WinForms
{
    partial class FormQuickReport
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
            panelFilter = new Panel();
            btnRunReport = new Button();
            chkAllTime = new CheckBox();
            dtpReportDate = new DateTimePicker();
            lblReportDate = new Label();
            panelKpiContainer = new TableLayoutPanel();
            panelCard1 = new Panel();
            lblTotalOrders = new Label();
            lblCard1Title = new Label();
            panelCard2 = new Panel();
            lblTotalRevenue = new Label();
            lblCard2Title = new Label();
            panelCard3 = new Panel();
            lblBestSeller = new Label();
            lblCard3Title = new Label();
            dgvReportOrders = new DataGridView();
            panelFilter.SuspendLayout();
            panelKpiContainer.SuspendLayout();
            panelCard1.SuspendLayout();
            panelCard2.SuspendLayout();
            panelCard3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReportOrders).BeginInit();
            SuspendLayout();
            // 
            // panelFilter
            // 
            panelFilter.BackColor = Color.White;
            panelFilter.Controls.Add(btnRunReport);
            panelFilter.Controls.Add(chkAllTime);
            panelFilter.Controls.Add(dtpReportDate);
            panelFilter.Controls.Add(lblReportDate);
            panelFilter.Dock = DockStyle.Top;
            panelFilter.Location = new Point(0, 0);
            panelFilter.Name = "panelFilter";
            panelFilter.Size = new Size(1010, 60);
            panelFilter.TabIndex = 0;
            // 
            // lblReportDate
            // 
            lblReportDate.AutoSize = true;
            lblReportDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblReportDate.Location = new Point(16, 20);
            lblReportDate.Name = "lblReportDate";
            lblReportDate.Size = new Size(146, 19);
            lblReportDate.TabIndex = 0;
            lblReportDate.Text = "Chọn ngày báo cáo:";
            // 
            // dtpReportDate
            // 
            dtpReportDate.Font = new Font("Segoe UI", 10F);
            dtpReportDate.Format = DateTimePickerFormat.Short;
            dtpReportDate.Location = new Point(172, 16);
            dtpReportDate.Name = "dtpReportDate";
            dtpReportDate.Size = new Size(150, 25);
            dtpReportDate.TabIndex = 1;
            // 
            // chkAllTime
            // 
            chkAllTime.AutoSize = true;
            chkAllTime.Checked = true;
            chkAllTime.CheckState = CheckState.Checked;
            chkAllTime.Font = new Font("Segoe UI", 10F);
            chkAllTime.Location = new Point(342, 18);
            chkAllTime.Name = "chkAllTime";
            chkAllTime.Size = new Size(189, 23);
            chkAllTime.TabIndex = 2;
            chkAllTime.Text = "Thống kê toàn bộ dữ liệu";
            chkAllTime.UseVisualStyleBackColor = true;
            // 
            // btnRunReport
            // 
            btnRunReport.BackColor = Color.FromArgb(41, 100, 180);
            btnRunReport.Cursor = Cursors.Hand;
            btnRunReport.FlatAppearance.BorderSize = 0;
            btnRunReport.FlatStyle = FlatStyle.Flat;
            btnRunReport.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRunReport.ForeColor = Color.White;
            btnRunReport.Location = new Point(550, 13);
            btnRunReport.Name = "btnRunReport";
            btnRunReport.Size = new Size(145, 34);
            btnRunReport.TabIndex = 3;
            btnRunReport.Text = "Xem báo cáo";
            btnRunReport.UseVisualStyleBackColor = false;
            // 
            // panelKpiContainer
            // 
            panelKpiContainer.ColumnCount = 3;
            panelKpiContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            panelKpiContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            panelKpiContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33334F));
            panelKpiContainer.Controls.Add(panelCard1, 0, 0);
            panelKpiContainer.Controls.Add(panelCard2, 1, 0);
            panelKpiContainer.Controls.Add(panelCard3, 2, 0);
            panelKpiContainer.Dock = DockStyle.Top;
            panelKpiContainer.Location = new Point(0, 60);
            panelKpiContainer.Name = "panelKpiContainer";
            panelKpiContainer.Padding = new Padding(8, 12, 8, 12);
            panelKpiContainer.RowCount = 1;
            panelKpiContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelKpiContainer.Size = new Size(1010, 145);
            panelKpiContainer.TabIndex = 1;
            // 
            // panelCard1
            // 
            panelCard1.BackColor = Color.FromArgb(41, 100, 180);
            panelCard1.Controls.Add(lblTotalOrders);
            panelCard1.Controls.Add(lblCard1Title);
            panelCard1.Dock = DockStyle.Fill;
            panelCard1.Location = new Point(14, 18);
            panelCard1.Margin = new Padding(6);
            panelCard1.Name = "panelCard1";
            panelCard1.Padding = new Padding(14);
            panelCard1.Size = new Size(318, 109);
            panelCard1.TabIndex = 0;
            // 
            // lblCard1Title
            // 
            lblCard1Title.AutoSize = true;
            lblCard1Title.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblCard1Title.ForeColor = Color.White;
            lblCard1Title.Location = new Point(14, 14);
            lblCard1Title.Name = "lblCard1Title";
            lblCard1Title.Size = new Size(141, 19);
            lblCard1Title.TabIndex = 0;
            lblCard1Title.Text = "TỔNG SỐ HÓA ĐƠN";
            // 
            // lblTotalOrders
            // 
            lblTotalOrders.AutoSize = false;
            lblTotalOrders.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTotalOrders.ForeColor = Color.White;
            lblTotalOrders.Location = new Point(14, 44);
            lblTotalOrders.Name = "lblTotalOrders";
            lblTotalOrders.Size = new Size(290, 50);
            lblTotalOrders.TabIndex = 1;
            lblTotalOrders.Text = "0";
            // 
            // panelCard2
            // 
            panelCard2.BackColor = Color.FromArgb(27, 138, 68);
            panelCard2.Controls.Add(lblTotalRevenue);
            panelCard2.Controls.Add(lblCard2Title);
            panelCard2.Dock = DockStyle.Fill;
            panelCard2.Location = new Point(344, 18);
            panelCard2.Margin = new Padding(6);
            panelCard2.Name = "panelCard2";
            panelCard2.Padding = new Padding(14);
            panelCard2.Size = new Size(318, 109);
            panelCard2.TabIndex = 1;
            // 
            // lblCard2Title
            // 
            lblCard2Title.AutoSize = true;
            lblCard2Title.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblCard2Title.ForeColor = Color.White;
            lblCard2Title.Location = new Point(14, 14);
            lblCard2Title.Name = "lblCard2Title";
            lblCard2Title.Size = new Size(134, 19);
            lblCard2Title.TabIndex = 0;
            lblCard2Title.Text = "TỔNG DOANH THU";
            // 
            // lblTotalRevenue
            // 
            lblTotalRevenue.AutoSize = false;
            lblTotalRevenue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTotalRevenue.ForeColor = Color.White;
            lblTotalRevenue.Location = new Point(14, 44);
            lblTotalRevenue.Name = "lblTotalRevenue";
            lblTotalRevenue.Size = new Size(290, 50);
            lblTotalRevenue.TabIndex = 1;
            lblTotalRevenue.Text = "0 đ";
            // 
            // panelCard3
            // 
            panelCard3.BackColor = Color.FromArgb(211, 84, 0);
            panelCard3.Controls.Add(lblBestSeller);
            panelCard3.Controls.Add(lblCard3Title);
            panelCard3.Dock = DockStyle.Fill;
            panelCard3.Location = new Point(674, 18);
            panelCard3.Margin = new Padding(6);
            panelCard3.Name = "panelCard3";
            panelCard3.Padding = new Padding(14);
            panelCard3.Size = new Size(322, 109);
            panelCard3.TabIndex = 2;
            // 
            // lblCard3Title
            // 
            lblCard3Title.AutoSize = true;
            lblCard3Title.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblCard3Title.ForeColor = Color.White;
            lblCard3Title.Location = new Point(14, 14);
            lblCard3Title.Name = "lblCard3Title";
            lblCard3Title.Size = new Size(187, 19);
            lblCard3Title.TabIndex = 0;
            lblCard3Title.Text = "MẶT HÀNG BÁN CHẠY NHẤT";
            // 
            // lblBestSeller
            // 
            lblBestSeller.AutoSize = false;
            lblBestSeller.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblBestSeller.ForeColor = Color.White;
            lblBestSeller.Location = new Point(14, 44);
            lblBestSeller.Name = "lblBestSeller";
            lblBestSeller.Size = new Size(294, 52);
            lblBestSeller.TabIndex = 1;
            lblBestSeller.Text = "--";
            // 
            // dgvReportOrders
            // 
            dgvReportOrders.AllowUserToAddRows = false;
            dgvReportOrders.AllowUserToDeleteRows = false;
            dgvReportOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReportOrders.BackgroundColor = Color.White;
            dgvReportOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReportOrders.Dock = DockStyle.Fill;
            dgvReportOrders.Location = new Point(0, 205);
            dgvReportOrders.Name = "dgvReportOrders";
            dgvReportOrders.ReadOnly = true;
            dgvReportOrders.RowHeadersVisible = false;
            dgvReportOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReportOrders.Size = new Size(1010, 395);
            dgvReportOrders.TabIndex = 2;
            // 
            // FormQuickReport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1010, 600);
            Controls.Add(dgvReportOrders);
            Controls.Add(panelKpiContainer);
            Controls.Add(panelFilter);
            Name = "FormQuickReport";
            Text = "Báo cáo Doanh thu Nhanh - Bách hóa Gia đình Bà Tư";
            panelFilter.ResumeLayout(false);
            panelFilter.PerformLayout();
            panelKpiContainer.ResumeLayout(false);
            panelCard1.ResumeLayout(false);
            panelCard1.PerformLayout();
            panelCard2.ResumeLayout(false);
            panelCard2.PerformLayout();
            panelCard3.ResumeLayout(false);
            panelCard3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReportOrders).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelFilter;
        private Label lblReportDate;
        private DateTimePicker dtpReportDate;
        private CheckBox chkAllTime;
        private Button btnRunReport;
        private TableLayoutPanel panelKpiContainer;
        private Panel panelCard1;
        private Label lblCard1Title;
        private Label lblTotalOrders;
        private Panel panelCard2;
        private Label lblCard2Title;
        private Label lblTotalRevenue;
        private Panel panelCard3;
        private Label lblCard3Title;
        private Label lblBestSeller;
        private DataGridView dgvReportOrders;
    }
}
