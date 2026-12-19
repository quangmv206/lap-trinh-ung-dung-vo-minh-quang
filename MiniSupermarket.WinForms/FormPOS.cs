using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormPOS : Form
    {
        private readonly List<CartItemDto> _cart = new();
        private List<ProductDto> _catalog = new();

        public FormPOS()
        {
            InitializeComponent();
            SetupCartGrid();

            Load += FormPOS_Load;
            txtBarcode.KeyDown += txtBarcode_KeyDown;
            btnAddBarcode.Click += btnAddBarcode_Click;
            txtQuickSearch.TextChanged += txtQuickSearch_TextChanged;
            dgvCatalog.CellDoubleClick += dgvCatalog_CellDoubleClick;
            txtCustomerPhone.KeyDown += txtCustomerPhone_KeyDown;
            btnFindCustomer.Click += btnFindCustomer_Click;
            txtCashReceived.TextChanged += txtCashReceived_TextChanged;
            btnCheckout.Click += btnCheckout_Click;
            btnClearCart.Click += btnClearCart_Click;
            KeyDown += FormPOS_KeyDown;
        }

        private async void FormPOS_Load(object? sender, EventArgs e)
        {
            await LoadCatalogAsync();
        }

        private async Task LoadCatalogAsync()
        {
            try
            {
                _catalog = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>("products")
                    ?? new List<ProductDto>();

                var autoComplete = new AutoCompleteStringCollection();
                autoComplete.AddRange(_catalog.Select(p => p.Barcode).ToArray());
                txtBarcode.AutoCompleteCustomSource = autoComplete;

                BindCatalogGrid(_catalog);
            }
            catch
            {
                // Giữ giao diện POS sẵn sàng nếu API chưa phản hồi
            }
        }

        private void BindCatalogGrid(List<ProductDto> items)
        {
            dgvCatalog.DataSource = null;
            dgvCatalog.DataSource = items;

            if (dgvCatalog.Columns.Contains("ProductId")) dgvCatalog.Columns["ProductId"].Visible = false;
            if (dgvCatalog.Columns.Contains("CategoryId")) dgvCatalog.Columns["CategoryId"].Visible = false;
            if (dgvCatalog.Columns.Contains("IsLowStock")) dgvCatalog.Columns["IsLowStock"].Visible = false;
            if (dgvCatalog.Columns.Contains("CategoryName")) dgvCatalog.Columns["CategoryName"].Visible = false;

            if (dgvCatalog.Columns.Contains("Barcode"))
            {
                dgvCatalog.Columns["Barcode"].HeaderText = "Mã vạch";
                dgvCatalog.Columns["Barcode"].FillWeight = 24;
            }
            if (dgvCatalog.Columns.Contains("ProductName"))
            {
                dgvCatalog.Columns["ProductName"].HeaderText = "Tên sản phẩm";
                dgvCatalog.Columns["ProductName"].FillWeight = 46;
            }
            if (dgvCatalog.Columns.Contains("Price"))
            {
                dgvCatalog.Columns["Price"].HeaderText = "Đơn giá";
                dgvCatalog.Columns["Price"].DefaultCellStyle.Format = "N0";
                dgvCatalog.Columns["Price"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvCatalog.Columns["Price"].FillWeight = 16;
            }
            if (dgvCatalog.Columns.Contains("StockQuantity"))
            {
                dgvCatalog.Columns["StockQuantity"].HeaderText = "Tồn kho";
                dgvCatalog.Columns["StockQuantity"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvCatalog.Columns["StockQuantity"].FillWeight = 14;
            }
        }

        private void txtQuickSearch_TextChanged(object? sender, EventArgs e)
        {
            string kw = txtQuickSearch.Text.Trim();
            if (string.IsNullOrEmpty(kw))
            {
                BindCatalogGrid(_catalog);
                return;
            }

            var filtered = _catalog
                .Where(p => p.Barcode.Contains(kw, StringComparison.OrdinalIgnoreCase)
                         || p.ProductName.Contains(kw, StringComparison.OrdinalIgnoreCase))
                .ToList();
            BindCatalogGrid(filtered);
        }

        private void dgvCatalog_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCatalog.Rows[e.RowIndex].DataBoundItem is ProductDto product)
            {
                AddProductObjectToCart(product);
            }
        }

        private void SetupCartGrid()
        {
            dgvCart.AutoGenerateColumns = false;
            dgvCart.Columns.Clear();
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductId", HeaderText = "Mã SP", Width = 70 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Tên Sản Phẩm", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "UnitPrice",
                HeaderText = "Đơn Giá",
                Width = 110,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Quantity",
                HeaderText = "SL",
                Width = 60,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalPrice",
                HeaderText = "Thành Tiền",
                Width = 125,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
        }

        private void FormPOS_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F9)
            {
                e.Handled = true;
                btnCheckout.PerformClick();
            }
        }

        // Bắt sự kiện quét mã Barcode (nhấn Enter)
        private async void txtBarcode_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(txtBarcode.Text))
            {
                e.SuppressKeyPress = true;
                string barcode = txtBarcode.Text.Trim();
                txtBarcode.Clear();
                await AddProductToCartByBarcodeAsync(barcode);
            }
        }

        private async void btnAddBarcode_Click(object? sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtBarcode.Text))
            {
                string barcode = txtBarcode.Text.Trim();
                txtBarcode.Clear();
                await AddProductToCartByBarcodeAsync(barcode);
            }
        }

        private async Task AddProductToCartByBarcodeAsync(string barcode)
        {
            try
            {
                var response = await ApiClientService.Client.GetAsync($"products/barcode/{Uri.EscapeDataString(barcode)}");
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Không tìm thấy sản phẩm có mã vạch này!", "Cảnh báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var product = await response.Content.ReadFromJsonAsync<ProductDto>();
                if (product == null)
                {
                    MessageBox.Show("Không đọc được thông tin sản phẩm!", "Cảnh báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                AddProductObjectToCart(product);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddProductObjectToCart(ProductDto product)
        {
            if (product.StockQuantity <= 0)
            {
                MessageBox.Show($"Sản phẩm '{product.ProductName}' đã hết hàng trong kho!", "Hết hàng",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var existingItem = _cart.FirstOrDefault(c => c.ProductId == product.ProductId);
            if (existingItem != null)
            {
                if (existingItem.Quantity + 1 > product.StockQuantity)
                {
                    MessageBox.Show($"Kho chỉ còn {product.StockQuantity} '{product.ProductName}'!", "Vượt tồn kho",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                existingItem.Quantity++;
            }
            else
            {
                _cart.Add(new CartItemDto
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    UnitPrice = product.Price,
                    Quantity = 1
                });
            }

            UpdateCartDisplay();
        }

        private async void txtCustomerPhone_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await LookupCustomerByPhoneAsync();
            }
        }

        private async void btnFindCustomer_Click(object? sender, EventArgs e)
        {
            await LookupCustomerByPhoneAsync();
        }

        private async Task LookupCustomerByPhoneAsync()
        {
            string phone = txtCustomerPhone.Text.Trim();
            if (string.IsNullOrEmpty(phone))
            {
                lblCustomerName.Text = "Khách vãng lai";
                return;
            }

            try
            {
                var response = await ApiClientService.Client.GetAsync($"customers/phone/{Uri.EscapeDataString(phone)}");
                if (response.IsSuccessStatusCode)
                {
                    var cust = await response.Content.ReadFromJsonAsync<CustomerDto>();
                    if (cust != null)
                    {
                        lblCustomerName.Text = $"{cust.CustomerName} ({cust.MembershipRank} - {cust.RewardPoints} điểm)";
                        return;
                    }
                }
                lblCustomerName.Text = "Không tìm thấy khách hàng!";
            }
            catch
            {
                lblCustomerName.Text = "Lỗi tra cứu khách hàng";
            }
        }

        private void UpdateCartDisplay()
        {
            dgvCart.DataSource = null;
            dgvCart.DataSource = _cart.ToList();
            decimal total = _cart.Sum(x => x.TotalPrice);
            lblTotalAmount.Text = $"{total:N0} đ";
            CalculateChange();
        }

        private void txtCashReceived_TextChanged(object? sender, EventArgs e)
        {
            CalculateChange();
        }

        private void CalculateChange()
        {
            decimal total = _cart.Sum(x => x.TotalPrice);
            if (decimal.TryParse(txtCashReceived.Text.Trim(), out decimal cashReceived))
            {
                decimal change = cashReceived - total;
                lblChange.Text = change >= 0 ? $"{change:N0} đ" : "Chưa đủ tiền!";
                lblChange.ForeColor = change >= 0 ? Color.Black : Color.Red;
            }
            else
            {
                lblChange.Text = "0 đ";
                lblChange.ForeColor = Color.Black;
            }
        }

        private void btnClearCart_Click(object? sender, EventArgs e)
        {
            _cart.Clear();
            UpdateCartDisplay();
            txtCashReceived.Clear();
            txtCustomerPhone.Clear();
            lblCustomerName.Text = "Khách vãng lai";
            txtBarcode.Focus();
        }

        private async void btnCheckout_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var orderRequest = new
            {
                CashierUsername = SessionManager.CurrentUsername,
                CustomerPhone = txtCustomerPhone.Text.Trim(),
                Items = _cart.Select(i => new { i.ProductId, i.Quantity, i.UnitPrice }).ToList()
            };

            btnCheckout.Enabled = false;
            try
            {
                var response = await ApiClientService.Client.PostAsJsonAsync("orders/checkout", orderRequest);
                if (response.IsSuccessStatusCode)
                {
                    var body = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(body);
                    string orderCode = doc.RootElement.TryGetProperty("orderCode", out var oc) ? (oc.GetString() ?? "") : "";
                    decimal finalAmount = doc.RootElement.TryGetProperty("finalAmount", out var fa) ? fa.GetDecimal() : 0m;
                    int points = doc.RootElement.TryGetProperty("rewardPoints", out var rp) ? rp.GetInt32() : 0;

                    MessageBox.Show(
                        $"Thanh toán thành công và đã xuất hóa đơn!\nMã hóa đơn: {orderCode}\nTổng tiền: {finalAmount:N0} đ\nĐiểm thưởng: +{points} điểm",
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    _cart.Clear();
                    UpdateCartDisplay();
                    txtCashReceived.Clear();
                    txtCustomerPhone.Clear();
                    lblCustomerName.Text = "Khách vãng lai";
                    await LoadCatalogAsync();
                    txtBarcode.Focus();
                }
                else
                {
                    string err = await ApiClientService.ReadErrorMessageAsync(response);
                    MessageBox.Show("Thanh toán thất bại: " + err, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCheckout.Enabled = true;
            }
        }
    }

    public class CartItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
    }

    public class ProductDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public bool IsLowStock { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }
}
