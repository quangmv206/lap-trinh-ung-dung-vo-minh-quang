using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public OrdersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // POST /api/orders/checkout (Dành cho Cashier và Admin tại quầy POS)
        [HttpPost("checkout")]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequestDto request)
        {
            if (request.Items == null || request.Items.Count == 0)
            {
                return BadRequest(new { message = "Giỏ hàng đang trống!" });
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 1. Xác định khách hàng (nếu có SĐT thì tìm khách thành viên, ngược lại gắn Khách vãng lai)
                Customer? customer = null;
                bool isWalkIn = string.IsNullOrWhiteSpace(request.CustomerPhone);

                if (!isWalkIn)
                {
                    string phone = request.CustomerPhone!.Trim();
                    customer = await _context.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == phone);
                    if (customer == null)
                    {
                        return NotFound(new { message = $"Không tìm thấy khách hàng có SĐT '{phone}'!" });
                    }
                }
                else
                {
                    customer = await _context.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == "0000000000")
                        ?? await _context.Customers.OrderBy(c => c.CustomerId).FirstOrDefaultAsync();

                    if (customer == null)
                    {
                        return BadRequest(new { message = "Hệ thống chưa có dữ liệu khách hàng mặc định!" });
                    }
                }

                // 2. Kiểm tra tồn kho và trừ kho từng sản phẩm trong Transaction
                var orderDetails = new List<OrderDetail>();
                int totalItems = 0;
                decimal finalAmount = 0m;

                foreach (var item in request.Items)
                {
                    if (item.Quantity <= 0)
                    {
                        return BadRequest(new { message = "Số lượng mua mỗi mặt hàng phải lớn hơn 0!" });
                    }

                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product == null)
                    {
                        return NotFound(new { message = $"Sản phẩm ID = {item.ProductId} không tồn tại!" });
                    }

                    if (product.StockQuantity < item.Quantity)
                    {
                        return BadRequest(new
                        {
                            message = $"Sản phẩm '{product.ProductName}' chỉ còn {product.StockQuantity} trong kho, không đủ bán {item.Quantity}!"
                        });
                    }

                    product.StockQuantity -= item.Quantity;

                    decimal unitPrice = item.UnitPrice > 0 ? item.UnitPrice : product.Price;
                    decimal lineTotal = unitPrice * item.Quantity;

                    totalItems += item.Quantity;
                    finalAmount += lineTotal;

                    orderDetails.Add(new OrderDetail
                    {
                        ProductId = product.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = unitPrice,
                        LineTotal = lineTotal
                    });
                }

                // 3. Tính điểm thưởng (10.000đ = 1 điểm)
                int earnedPoints = (int)(finalAmount / 10000m);
                if (!isWalkIn)
                {
                    customer.RewardPoints += earnedPoints;
                    customer.MembershipRank = customer.RewardPoints switch
                    {
                        >= 500 => "Bạch Kim",
                        >= 300 => "Vàng",
                        >= 100 => "Bạc",
                        _ => "Chuẩn"
                    };
                }

                // 4. Tạo mã hóa đơn duy nhất theo ngày
                var now = DateTime.Now;
                string prefix = $"HD{now:yyyyMMdd}-";
                int todayCount = await _context.Orders.CountAsync(o => o.OrderCode.StartsWith(prefix));
                string orderCode = $"{prefix}{(todayCount + 1):D3}";
                if (await _context.Orders.AnyAsync(o => o.OrderCode == orderCode))
                {
                    orderCode = $"{prefix}{now:HHmmss}";
                }

                string cashier = string.IsNullOrWhiteSpace(request.CashierUsername)
                    ? (User.Identity?.Name ?? "cashier")
                    : request.CashierUsername.Trim();

                var order = new Order
                {
                    OrderCode = orderCode,
                    CreatedDate = now,
                    CustomerId = customer.CustomerId,
                    CashierUsername = cashier,
                    TotalItems = totalItems,
                    FinalAmount = finalAmount,
                    RewardPoints = earnedPoints,
                    OrderDetails = orderDetails
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new
                {
                    message = "Thanh toán thành công!",
                    orderId = order.OrderId,
                    orderCode = order.OrderCode,
                    totalItems = order.TotalItems,
                    finalAmount = order.FinalAmount,
                    rewardPoints = order.RewardPoints,
                    customerName = customer.CustomerName
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { message = "Lỗi xử lý thanh toán: " + ex.Message });
            }
        }

        // GET /api/orders/quick-report?date=2026-12-01&allTime=false (Chỉ Admin)
        [HttpGet("quick-report")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetQuickReport([FromQuery] DateTime? date, [FromQuery] bool allTime = false)
        {
            var ordersQuery = _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .AsNoTracking()
                .AsQueryable();

            if (!allTime)
            {
                var targetDate = (date ?? DateTime.Today).Date;
                var nextDate = targetDate.AddDays(1);
                ordersQuery = ordersQuery.Where(o => o.CreatedDate >= targetDate && o.CreatedDate < nextDate);
            }

            var orders = await ordersQuery
                .OrderByDescending(o => o.CreatedDate)
                .ToListAsync();

            int totalOrders = orders.Count;
            decimal totalRevenue = orders.Sum(o => o.FinalAmount);

            var bestSeller = orders
                .SelectMany(o => o.OrderDetails)
                .GroupBy(od => new { od.ProductId, Name = od.Product != null ? od.Product.ProductName : $"SP #{od.ProductId}" })
                .Select(g => new
                {
                    ProductName = g.Key.Name,
                    TotalQuantity = g.Sum(x => x.Quantity),
                    TotalSales = g.Sum(x => x.LineTotal)
                })
                .OrderByDescending(x => x.TotalQuantity)
                .FirstOrDefault();

            var orderList = orders.Select(o => new
            {
                o.OrderId,
                o.OrderCode,
                o.CreatedDate,
                o.CashierUsername,
                CustomerName = o.Customer != null ? o.Customer.CustomerName : string.Empty,
                o.TotalItems,
                o.FinalAmount,
                o.RewardPoints
            }).ToList();

            return Ok(new
            {
                totalOrders,
                totalRevenue,
                bestSellerName = bestSeller != null ? $"{bestSeller.ProductName} ({bestSeller.TotalQuantity} SP)" : "Chưa có dữ liệu",
                orders = orderList
            });
        }
    }

    public class CheckoutRequestDto
    {
        public string CashierUsername { get; set; } = string.Empty;
        public string? CustomerPhone { get; set; }

        [Required]
        public List<CheckoutItemDto> Items { get; set; } = new();
    }

    public class CheckoutItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
