namespace MiniSupermarket.WinForms
{
    partial class FormPOS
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
            panelLeft = new Panel();
            dgvCart = new DataGridView();
            panelCatalog = new Panel();
            dgvCatalog = new DataGridView();
            panelCatalogHeader = new Panel();
            txtQuickSearch = new TextBox();
            lblCatalogTitle = new Label();
            panelBarcodeBar = new Panel();
            txtBarcode = new TextBox();
            lblBarcode = new Label();
            panelRight = new Panel();
            btnClearCart = new Button();
            btnCheckout = new Button();
            lblChange = new Label();
            lblChangeTitle = new Label();
            txtCashReceived = new TextBox();
            lblCashTitle = new Label();
            lblTotalAmount = new Label();
            lblTotalTitle = new Label();
            lblCustomerName = new Label();
            txtCustomerPhone = new TextBox();
            lblCustomerPhone = new Label();
            lblRightHeader = new Label();
            panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            panelCatalog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCatalog).BeginInit();
            panelCatalogHeader.SuspendLayout();
            panelBarcodeBar.SuspendLayout();
            panelRight.SuspendLayout();
            SuspendLayout();
            // 
            // panelLeft (65% chiều ngang - Giỏ hàng thanh toán)
            // 
            panelLeft.Controls.Add(dgvCart);
            panelLeft.Controls.Add(panelCatalog);
            panelLeft.Controls.Add(panelBarcodeBar);
            panelLeft.Dock = DockStyle.Fill;
            panelLeft.Location = new Point(0, 0);
            panelLeft.Name = "panelLeft";
            panelLeft.Padding = new Padding(8);
            panelLeft.Size = new Size(655, 600);
            panelLeft.TabIndex = 0;
            // 
            // panelBarcodeBar
            // 
            panelBarcodeBar.BackColor = Color.White;
            panelBarcodeBar.Controls.Add(txtBarcode);
            panelBarcodeBar.Controls.Add(lblBarcode);
            panelBarcodeBar.Dock = DockStyle.Top;
            panelBarcodeBar.Location = new Point(8, 8);
            panelBarcodeBar.Name = "panelBarcodeBar";
            panelBarcodeBar.Size = new Size(639, 58);
            panelBarcodeBar.TabIndex = 0;
            // 
            // lblBarcode
            // 
            lblBarcode.AutoSize = true;
            lblBarcode.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBarcode.Location = new Point(12, 18);
            lblBarcode.Name = "lblBarcode";
            lblBarcode.Size = new Size(105, 19);
            lblBarcode.TabIndex = 0;
            lblBarcode.Text = "Quét mã vạch:";
            // 
            // txtBarcode
            // 
            txtBarcode.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBarcode.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtBarcode.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtBarcode.Font = new Font("Segoe UI", 11F);
            txtBarcode.Location = new Point(125, 14);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.PlaceholderText = "Quét mã vạch rồi nhấn Enter hoặc nhấp đúp SP gợi ý bên dưới...";
            txtBarcode.Size = new Size(500, 27);
            txtBarcode.TabIndex = 1;
            // 
            // dgvCart
            // 
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.Location = new Point(8, 66);
            dgvCart.Name = "dgvCart";
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersVisible = false;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.Size = new Size(639, 286);
            dgvCart.TabIndex = 1;
            // 
            // panelCatalog (Gợi ý sản phẩm phía dưới để chọn nhanh)
            // 
            panelCatalog.BackColor = Color.White;
            panelCatalog.Controls.Add(dgvCatalog);
            panelCatalog.Controls.Add(panelCatalogHeader);
            panelCatalog.Dock = DockStyle.Bottom;
            panelCatalog.Location = new Point(8, 352);
            panelCatalog.Name = "panelCatalog";
            panelCatalog.Padding = new Padding(0, 6, 0, 0);
            panelCatalog.Size = new Size(639, 240);
            panelCatalog.TabIndex = 2;
            // 
            // panelCatalogHeader
            // 
            panelCatalogHeader.BackColor = Color.FromArgb(244, 245, 247);
            panelCatalogHeader.Controls.Add(txtQuickSearch);
            panelCatalogHeader.Controls.Add(lblCatalogTitle);
            panelCatalogHeader.Dock = DockStyle.Top;
            panelCatalogHeader.Location = new Point(0, 6);
            panelCatalogHeader.Name = "panelCatalogHeader";
            panelCatalogHeader.Size = new Size(639, 38);
            panelCatalogHeader.TabIndex = 0;
            // 
            // lblCatalogTitle
            // 
            lblCatalogTitle.AutoSize = true;
            lblCatalogTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCatalogTitle.ForeColor = Color.FromArgb(24, 30, 48);
            lblCatalogTitle.Location = new Point(8, 10);
            lblCatalogTitle.Name = "lblCatalogTitle";
            lblCatalogTitle.Size = new Size(290, 17);
            lblCatalogTitle.TabIndex = 0;
            lblCatalogTitle.Text = "GỢI Ý SẢN PHẨM (Nhấp đúp để thêm vào giỏ):";
            // 
            // txtQuickSearch
            // 
            txtQuickSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtQuickSearch.Location = new Point(391, 7);
            txtQuickSearch.Name = "txtQuickSearch";
            txtQuickSearch.PlaceholderText = "Tìm nhanh tên SP hoặc mã vạch...";
            txtQuickSearch.Size = new Size(240, 23);
            txtQuickSearch.TabIndex = 1;
            // 
            // dgvCatalog
            // 
            dgvCatalog.AllowUserToAddRows = false;
            dgvCatalog.AllowUserToDeleteRows = false;
            dgvCatalog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCatalog.BackgroundColor = Color.White;
            dgvCatalog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCatalog.Dock = DockStyle.Fill;
            dgvCatalog.Location = new Point(0, 44);
            dgvCatalog.Name = "dgvCatalog";
            dgvCatalog.ReadOnly = true;
            dgvCatalog.RowHeadersVisible = false;
            dgvCatalog.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCatalog.Size = new Size(639, 196);
            dgvCatalog.TabIndex = 1;
            // 
            // panelRight (35% chiều ngang - Thông tin Khách hàng & Thanh toán)
            // 
            panelRight.BackColor = Color.White;
            panelRight.Controls.Add(btnClearCart);
            panelRight.Controls.Add(btnCheckout);
            panelRight.Controls.Add(lblChange);
            panelRight.Controls.Add(lblChangeTitle);
            panelRight.Controls.Add(txtCashReceived);
            panelRight.Controls.Add(lblCashTitle);
            panelRight.Controls.Add(lblTotalAmount);
            panelRight.Controls.Add(lblTotalTitle);
            panelRight.Controls.Add(lblCustomerName);
            panelRight.Controls.Add(txtCustomerPhone);
            panelRight.Controls.Add(lblCustomerPhone);
            panelRight.Controls.Add(lblRightHeader);
            panelRight.Dock = DockStyle.Right;
            panelRight.Location = new Point(655, 0);
            panelRight.Name = "panelRight";
            panelRight.Padding = new Padding(15);
            panelRight.Size = new Size(355, 600);
            panelRight.TabIndex = 1;
            // 
            // lblRightHeader
            // 
            lblRightHeader.AutoSize = true;
            lblRightHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblRightHeader.ForeColor = Color.FromArgb(24, 30, 48);
            lblRightHeader.Location = new Point(16, 15);
            lblRightHeader.Name = "lblRightHeader";
            lblRightHeader.Size = new Size(256, 21);
            lblRightHeader.TabIndex = 0;
            lblRightHeader.Text = "THÔNG TIN THANH TOÁN POS";
            // 
            // lblCustomerPhone
            // 
            lblCustomerPhone.AutoSize = true;
            lblCustomerPhone.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCustomerPhone.Location = new Point(16, 56);
            lblCustomerPhone.Name = "lblCustomerPhone";
            lblCustomerPhone.Size = new Size(173, 17);
            lblCustomerPhone.TabIndex = 1;
            lblCustomerPhone.Text = "SĐT Khách hàng tích điểm:";
            // 
            // txtCustomerPhone
            // 
            txtCustomerPhone.Font = new Font("Segoe UI", 10.5F);
            txtCustomerPhone.Location = new Point(16, 78);
            txtCustomerPhone.Name = "txtCustomerPhone";
            txtCustomerPhone.PlaceholderText = "Nhập SĐT (để trống nếu khách vãng lai)";
            txtCustomerPhone.Size = new Size(322, 26);
            txtCustomerPhone.TabIndex = 2;
            // 
            // lblCustomerName
            // 
            lblCustomerName.AutoSize = false;
            lblCustomerName.BackColor = Color.FromArgb(244, 245, 247);
            lblCustomerName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCustomerName.ForeColor = Color.FromArgb(41, 100, 180);
            lblCustomerName.Location = new Point(16, 112);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Padding = new Padding(8, 0, 0, 0);
            lblCustomerName.Size = new Size(322, 32);
            lblCustomerName.TabIndex = 3;
            lblCustomerName.Text = "Khách vãng lai";
            lblCustomerName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTotalTitle
            // 
            lblTotalTitle.AutoSize = true;
            lblTotalTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTotalTitle.Location = new Point(16, 168);
            lblTotalTitle.Name = "lblTotalTitle";
            lblTotalTitle.Size = new Size(181, 19);
            lblTotalTitle.TabIndex = 4;
            lblTotalTitle.Text = "TỔNG TIỀN THANH TOÁN:";
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.AutoSize = false;
            lblTotalAmount.BackColor = Color.FromArgb(255, 248, 225);
            lblTotalAmount.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(192, 57, 43);
            lblTotalAmount.Location = new Point(16, 192);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Padding = new Padding(0, 0, 10, 0);
            lblTotalAmount.Size = new Size(322, 56);
            lblTotalAmount.TabIndex = 5;
            lblTotalAmount.Text = "0 đ";
            lblTotalAmount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblCashTitle
            // 
            lblCashTitle.AutoSize = true;
            lblCashTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCashTitle.Location = new Point(16, 268);
            lblCashTitle.Name = "lblCashTitle";
            lblCashTitle.Size = new Size(121, 19);
            lblCashTitle.TabIndex = 6;
            lblCashTitle.Text = "Tiền khách đưa:";
            // 
            // txtCashReceived
            // 
            txtCashReceived.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            txtCashReceived.Location = new Point(16, 292);
            txtCashReceived.Name = "txtCashReceived";
            txtCashReceived.Size = new Size(322, 31);
            txtCashReceived.TabIndex = 7;
            txtCashReceived.TextAlign = HorizontalAlignment.Right;
            // 
            // lblChangeTitle
            // 
            lblChangeTitle.AutoSize = true;
            lblChangeTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblChangeTitle.Location = new Point(16, 340);
            lblChangeTitle.Name = "lblChangeTitle";
            lblChangeTitle.Size = new Size(146, 19);
            lblChangeTitle.TabIndex = 8;
            lblChangeTitle.Text = "Tiền thừa trả khách:";
            // 
            // lblChange
            // 
            lblChange.AutoSize = false;
            lblChange.BackColor = Color.FromArgb(244, 245, 247);
            lblChange.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblChange.Location = new Point(16, 364);
            lblChange.Name = "lblChange";
            lblChange.Padding = new Padding(0, 0, 10, 0);
            lblChange.Size = new Size(322, 44);
            lblChange.TabIndex = 9;
            lblChange.Text = "0 đ";
            lblChange.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnCheckout
            // 
            btnCheckout.BackColor = Color.FromArgb(27, 138, 68);
            btnCheckout.Cursor = Cursors.Hand;
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Location = new Point(16, 434);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(322, 52);
            btnCheckout.TabIndex = 10;
            btnCheckout.Text = "THANH TOÁN (F9)";
            btnCheckout.UseVisualStyleBackColor = false;
            // 
            // btnClearCart
            // 
            btnClearCart.BackColor = Color.FromArgb(192, 57, 43);
            btnClearCart.Cursor = Cursors.Hand;
            btnClearCart.FlatAppearance.BorderSize = 0;
            btnClearCart.FlatStyle = FlatStyle.Flat;
            btnClearCart.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnClearCart.ForeColor = Color.White;
            btnClearCart.Location = new Point(16, 498);
            btnClearCart.Name = "btnClearCart";
            btnClearCart.Size = new Size(322, 42);
            btnClearCart.TabIndex = 11;
            btnClearCart.Text = "HỦY GIỎ HÀNG";
            btnClearCart.UseVisualStyleBackColor = false;
            // 
            // FormPOS
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1010, 600);
            Controls.Add(panelLeft);
            Controls.Add(panelRight);
            KeyPreview = true;
            Name = "FormPOS";
            Text = "Bán hàng Quầy POS - Bách hóa Gia đình Bà Tư";
            panelLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            panelCatalog.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCatalog).EndInit();
            panelCatalogHeader.ResumeLayout(false);
            panelCatalogHeader.PerformLayout();
            panelBarcodeBar.ResumeLayout(false);
            panelBarcodeBar.PerformLayout();
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelLeft;
        private Panel panelBarcodeBar;
        private Label lblBarcode;
        private TextBox txtBarcode;
        private DataGridView dgvCart;
        private Panel panelCatalog;
        private Panel panelCatalogHeader;
        private Label lblCatalogTitle;
        private TextBox txtQuickSearch;
        private DataGridView dgvCatalog;
        private Panel panelRight;
        private Label lblRightHeader;
        private Label lblCustomerPhone;
        private TextBox txtCustomerPhone;
        private Label lblCustomerName;
        private Label lblTotalTitle;
        private Label lblTotalAmount;
        private Label lblCashTitle;
        private TextBox txtCashReceived;
        private Label lblChangeTitle;
        private Label lblChange;
        private Button btnCheckout;
        private Button btnClearCart;
    }
}
