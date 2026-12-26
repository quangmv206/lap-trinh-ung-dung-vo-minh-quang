/*
 * Ho ten sinh vien: Vo Minh Quang
 * Mo ta: Controller ADO.NET thuc thi Stored Procedure xuat bao cao ca ban (Tiet 3)
 */
using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public ReportsController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // =========================================================================
        // GET: api/reports/revenue-by-cashier
        // Chuc nang: Goi Stored Procedure sp_GetRevenueByCashier qua SqlDataReader
        // =========================================================================
        [HttpGet("revenue-by-cashier")]
        public IActionResult GetRevenueByCashier()
        {
            var reportList = new List<CashierRevenueDto>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_GetRevenueByCashier", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                reportList.Add(new CashierRevenueDto
                                {
                                    CashierUsername = reader["CashierUsername"] == DBNull.Value
                                        ? string.Empty
                                        : reader["CashierUsername"].ToString()!,
                                    TotalOrders = reader["TotalOrders"] == DBNull.Value
                                        ? 0
                                        : Convert.ToInt32(reader["TotalOrders"]),
                                    TotalRevenue = reader["TotalRevenue"] == DBNull.Value
                                        ? 0m
                                        : Convert.ToDecimal(reader["TotalRevenue"]),
                                    TotalPointsAwarded = reader["TotalPointsAwarded"] == DBNull.Value
                                        ? 0
                                        : Convert.ToInt32(reader["TotalPointsAwarded"])
                                });
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        return StatusCode(500, new
                        {
                            success = false,
                            message = "Lỗi thực thi Stored Procedure trên SQL Server: " + ex.Message
                        });
                    }
                }
            }

            return Ok(new
            {
                success = true,
                generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                totalCashiers = reportList.Count,
                grandTotalRevenue = reportList.Sum(x => x.TotalRevenue),
                data = reportList
            });
        }

        // =========================================================================
        // BÀI TẬP 3.1: DOANH THU THEO KHOẢNG NGÀY (CO THAM SO)
        // GET: api/reports/revenue-by-date-range?fromDate=2026-12-01&toDate=2026-12-31
        // =========================================================================
        [HttpGet("revenue-by-date-range")]
        public IActionResult GetRevenueByDateRange([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
        {
            DateTime from = (fromDate ?? new DateTime(2026, 12, 1)).Date;
            DateTime to = (toDate ?? DateTime.Now.Date).Date.AddDays(1).AddSeconds(-1);

            if (from > to)
            {
                return BadRequest(new { success = false, message = "fromDate không được lớn hơn toDate!" });
            }

            var reportList = new List<CashierRevenueDto>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_GetRevenueByDateRange", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = from;
                    command.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = to;

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                reportList.Add(new CashierRevenueDto
                                {
                                    CashierUsername = reader["CashierUsername"] == DBNull.Value
                                        ? string.Empty
                                        : reader["CashierUsername"].ToString()!,
                                    TotalOrders = reader["TotalOrders"] == DBNull.Value
                                        ? 0
                                        : Convert.ToInt32(reader["TotalOrders"]),
                                    TotalRevenue = reader["TotalRevenue"] == DBNull.Value
                                        ? 0m
                                        : Convert.ToDecimal(reader["TotalRevenue"]),
                                    TotalPointsAwarded = reader["TotalPointsAwarded"] == DBNull.Value
                                        ? 0
                                        : Convert.ToInt32(reader["TotalPointsAwarded"])
                                });
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        return StatusCode(500, new
                        {
                            success = false,
                            message = "Lỗi thực thi Stored Procedure sp_GetRevenueByDateRange: " + ex.Message
                        });
                    }
                }
            }

            return Ok(new
            {
                success = true,
                fromDate = from.ToString("yyyy-MM-dd HH:mm:ss"),
                toDate = to.ToString("yyyy-MM-dd HH:mm:ss"),
                totalCashiers = reportList.Count,
                grandTotalRevenue = reportList.Sum(x => x.TotalRevenue),
                data = reportList
            });
        }

        // =========================================================================
        // BÀI TẬP 3.2: TOP 5 SẢN PHẨM BÁN CHẠY NHẤT
        // GET: api/reports/top5-selling-products
        // =========================================================================
        [HttpGet("top5-selling-products")]
        public IActionResult GetTop5SellingProducts()
        {
            var topProducts = new List<TopSellingProductDto>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("sp_GetTop5SellingProducts", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                topProducts.Add(new TopSellingProductDto
                                {
                                    ProductId = Convert.ToInt32(reader["ProductId"]),
                                    Barcode = reader["Barcode"] == DBNull.Value ? string.Empty : reader["Barcode"].ToString()!,
                                    ProductName = reader["ProductName"] == DBNull.Value ? string.Empty : reader["ProductName"].ToString()!,
                                    TotalQuantitySold = reader["TotalQuantitySold"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TotalQuantitySold"]),
                                    TotalSalesAmount = reader["TotalSalesAmount"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["TotalSalesAmount"])
                                });
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        return StatusCode(500, new
                        {
                            success = false,
                            message = "Lỗi thực thi Stored Procedure sp_GetTop5SellingProducts: " + ex.Message
                        });
                    }
                }
            }

            return Ok(new
            {
                success = true,
                generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                totalProducts = topProducts.Count,
                data = topProducts
            });
        }
    }
}
