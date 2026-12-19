using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MiniSupermarket.API.Data;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/auth
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly SupermarketDbContext _context;

        public AuthController(IConfiguration configuration, SupermarketDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }

        // Endpoint Đăng nhập: POST /api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            string username = request.Username.Trim();
            string password = request.Password.Trim();

            // 1. Xác thực trực tiếp từ bảng Users trong SQL Server
            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user != null)
            {
                if (!user.IsActive)
                {
                    return StatusCode(StatusCodes.Status403Forbidden,
                        new { success = false, message = "Tài khoản đã bị khóa! Vui lòng liên hệ Quản trị viên." });
                }

                if (user.PasswordHash != password)
                {
                    return Unauthorized(new { success = false, message = "Sai tài khoản hoặc mật khẩu!" });
                }

                var token = GenerateJwtToken(user.Username, user.Role);
                return Ok(new
                {
                    success = true,
                    token = token,
                    role = user.Role,
                    username = user.Username,
                    fullName = user.FullName
                });
            }

            // 2. Tài khoản tương thích ngược từ Buổi 2 (admin / cashier)
            if (username == "admin" && password == "123456")
            {
                var token = GenerateJwtToken(username, "Admin");
                return Ok(new { success = true, token = token, role = "Admin", username = username, fullName = "Bà Tư (Quản trị viên)" });
            }
            if (username == "cashier" && password == "123456")
            {
                var token = GenerateJwtToken(username, "Cashier");
                return Ok(new { success = true, token = token, role = "Cashier", username = username, fullName = "Thu ngân mặc định" });
            }

            return Unauthorized(new { success = false, message = "Sai tài khoản hoặc mật khẩu!" });
        }

        // Hàm phụ trợ: Sinh chuỗi JWT Token có chữ ký bảo mật HS256
        private string GenerateJwtToken(string username, string role)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(
                _configuration["JwtSettings:Secret"] ?? "SupermarketSecretKeyDoAnMonHoc2026SecureString!!");

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, username),
                    new Claim(ClaimTypes.Role, role)
                }),
                Expires = DateTime.UtcNow.AddHours(4),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }

    // Lớp DTO hứng dữ liệu đăng nhập từ Client gửi lên
    public class LoginRequestDto
    {
        [Required(ErrorMessage = "Tên đăng nhập không được để trống!")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mật khẩu không được để trống!")]
        public string Password { get; set; } = string.Empty;
    }
}
