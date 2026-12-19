namespace MiniSupermarket.WinForms
{
    partial class FormProductManagement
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
            panelTop = new Panel();
            btnSearch = new Button();
            cboFilterCategory = new ComboBox();
            lblFilterCat = new Label();
            txtSearchBarcode = new TextBox();
            lblSearchBarcode = new Label();
            panelRight = new Panel();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            btnLoad = new Button();
            cboCategory = new ComboBox();
            lblCat = new Label();
            nudStock = new NumericUpDown();
            lblStock = new Label();
            nudPrice = new NumericUpDown();
            lblPrice = new Label();
            txtProductName = new TextBox();
            lblProductName = new Label();
            txtBarcode = new TextBox();
            lblBarcode = new Label();
            txtId = new TextBox();
            lblId = new Label();
            lblDetailHeader = new Label();
            dgvProducts = new DataGridView();
            panelTop.SuspendLayout();
            panelRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.White;
            panelTop.Controls.Add(btnSearch);
            panelTop.Controls.Add(cboFilterCategory);
            panelTop.Controls.Add(lblFilterCat);
            panelTop.Controls.Add(txtSearchBarcode);
            panelTop.Controls.Add(lblSearchBarcode);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1010, 56);
            panelTop.TabIndex = 0;
            // 
            // lblSearchBarcode
            // 
            lblSearchBarcode.AutoSize = true;
            lblSearchBarcode.Location = new Point(12, 20);
            lblSearchBarcode.Name = "lblSearchBarcode";
            lblSearchBarcode.Size = new Size(108, 15);
            lblSearchBarcode.TabIndex = 0;
            lblSearchBarcode.Text = "Mã vạch / Tên SP:";
            // 
            // txtSearchBarcode
            // 
            txtSearchBarcode.Location = new Point(126, 16);
            txtSearchBarcode.Name = "txtSearchBarcode";
            txtSearchBarcode.Size = new Size(230, 23);
            txtSearchBarcode.TabIndex = 1;
            // 
            // lblFilterCat
            // 
            lblFilterCat.AutoSize = true;
            lblFilterCat.Location = new Point(372, 20);
            lblFilterCat.Name = "lblFilterCat";
            lblFilterCat.Size = new Size(73, 15);
            lblFilterCat.TabIndex = 2;
            lblFilterCat.Text = "Nhóm hàng:";
            // 
            // cboFilterCategory
            // 
            cboFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterCategory.FormattingEnabled = true;
            cboFilterCategory.Location = new Point(451, 16);
            cboFilterCategory.Name = "cboFilterCategory";
            cboFilterCategory.Size = new Size(220, 23);
            cboFilterCategory.TabIndex = 3;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(41, 100, 180);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(685, 13);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(105, 30);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Tìm / Lọc";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // panelRight
            // 
            panelRight.BackColor = Color.White;
            panelRight.Controls.Add(btnDelete);
            panelRight.Controls.Add(btnUpdate);
            panelRight.Controls.Add(btnAdd);
            panelRight.Controls.Add(btnLoad);
            panelRight.Controls.Add(cboCategory);
            panelRight.Controls.Add(lblCat);
            panelRight.Controls.Add(nudStock);
            panelRight.Controls.Add(lblStock);
            panelRight.Controls.Add(nudPrice);
            panelRight.Controls.Add(lblPrice);
            panelRight.Controls.Add(txtProductName);
            panelRight.Controls.Add(lblProductName);
            panelRight.Controls.Add(txtBarcode);
            panelRight.Controls.Add(lblBarcode);
            panelRight.Controls.Add(txtId);
            panelRight.Controls.Add(lblId);
            panelRight.Controls.Add(lblDetailHeader);
            panelRight.Dock = DockStyle.Right;
            panelRight.Location = new Point(690, 56);
            panelRight.Name = "panelRight";
            panelRight.Size = new Size(320, 544);
            panelRight.TabIndex = 1;
            // 
            // lblDetailHeader
            // 
            lblDetailHeader.AutoSize = true;
            lblDetailHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDetailHeader.Location = new Point(15, 14);
            lblDetailHeader.Name = "lblDetailHeader";
            lblDetailHeader.Size = new Size(176, 20);
            lblDetailHeader.TabIndex = 0;
            lblDetailHeader.Text = "CHI TIẾT SẢN PHẨM";
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(15, 48);
            lblId.Name = "lblId";
            lblId.Size = new Size(46, 15);
            lblId.TabIndex = 1;
            lblId.Text = "Mã SP:";
            // 
            // txtId
            // 
            txtId.Location = new Point(15, 67);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(120, 23);
            txtId.TabIndex = 2;
            // 
            // lblBarcode
            // 
            lblBarcode.AutoSize = true;
            lblBarcode.Location = new Point(15, 100);
            lblBarcode.Name = "lblBarcode";
            lblBarcode.Size = new Size(98, 15);
            lblBarcode.TabIndex = 3;
            lblBarcode.Text = "Mã vạch Barcode:";
            // 
            // txtBarcode
            // 
            txtBarcode.Location = new Point(15, 119);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.Size = new Size(288, 23);
            txtBarcode.TabIndex = 4;
            // 
            // lblProductName
            // 
            lblProductName.AutoSize = true;
            lblProductName.Location = new Point(15, 152);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(85, 15);
            lblProductName.TabIndex = 5;
            lblProductName.Text = "Tên sản phẩm:";
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(15, 171);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(288, 23);
            txtProductName.TabIndex = 6;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(15, 204);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(76, 15);
            lblPrice.TabIndex = 7;
            lblPrice.Text = "Đơn giá (đ):";
            // 
            // nudPrice
            // 
            nudPrice.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            nudPrice.Location = new Point(15, 223);
            nudPrice.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            nudPrice.Name = "nudPrice";
            nudPrice.Size = new Size(288, 23);
            nudPrice.TabIndex = 8;
            nudPrice.ThousandsSeparator = true;
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Location = new Point(15, 256);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(106, 15);
            lblStock.TabIndex = 9;
            lblStock.Text = "Số lượng tồn kho:";
            // 
            // nudStock
            // 
            nudStock.Location = new Point(15, 275);
            nudStock.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudStock.Name = "nudStock";
            nudStock.Size = new Size(288, 23);
            nudStock.TabIndex = 10;
            // 
            // lblCat
            // 
            lblCat.AutoSize = true;
            lblCat.Location = new Point(15, 308);
            lblCat.Name = "lblCat";
            lblCat.Size = new Size(73, 15);
            lblCat.TabIndex = 11;
            lblCat.Text = "Nhóm hàng:";
            // 
            // cboCategory
            // 
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.FormattingEnabled = true;
            cboCategory.Location = new Point(15, 327);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(288, 23);
            cboCategory.TabIndex = 12;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(15, 372);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(138, 36);
            btnLoad.TabIndex = 13;
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(27, 138, 68);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(165, 372);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(138, 36);
            btnAdd.TabIndex = 14;
            btnAdd.Text = "Thêm SP";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(41, 100, 180);
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(15, 418);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(138, 36);
            btnUpdate.TabIndex = 15;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(192, 57, 43);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(165, 418);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(138, 36);
            btnDelete.TabIndex = 16;
            btnDelete.Text = "Xóa SP";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.Location = new Point(0, 56);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(690, 544);
            dgvProducts.TabIndex = 2;
            // 
            // FormProductManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1010, 600);
            Controls.Add(dgvProducts);
            Controls.Add(panelRight);
            Controls.Add(panelTop);
            Name = "FormProductManagement";
            Text = "Quản lý Sản phẩm & Kho hàng";
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop;
        private Label lblSearchBarcode;
        private TextBox txtSearchBarcode;
        private Label lblFilterCat;
        private ComboBox cboFilterCategory;
        private Button btnSearch;
        private Panel panelRight;
        private Label lblDetailHeader;
        private Label lblId;
        private TextBox txtId;
        private Label lblBarcode;
        private TextBox txtBarcode;
        private Label lblProductName;
        private TextBox txtProductName;
        private Label lblPrice;
        private NumericUpDown nudPrice;
        private Label lblStock;
        private NumericUpDown nudStock;
        private Label lblCat;
        private ComboBox cboCategory;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private DataGridView dgvProducts;
    }
}
