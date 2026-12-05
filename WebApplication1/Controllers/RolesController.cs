using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // /api/roles
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class RolesController : ControllerBase
    {
        private static readonly List<Role> _roles = new()
        {
            new Role { Id = 1, RoleName = "Admin", Description = "Quản trị viên toàn quyền hệ thống" },
            new Role { Id = 2, RoleName = "Cashier", Description = "Nhân viên thu ngân bán hàng và chăm sóc khách hàng" },
            new Role { Id = 3, RoleName = "Warehouse", Description = "Nhân viên quản lý kho hàng và nhập xuất" }
        };

        // 1. READ: GET /api/roles
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_roles);
        }

        // 2. READ: GET /api/roles/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var role = _roles.FirstOrDefault(r => r.Id == id);
            if (role == null)
            {
                return NotFound(new { message = "Không tìm thấy vai trò!" });
            }
            return Ok(role);
        }

        // 3. SEARCH: GET /api/roles/search?keyword=...
        [HttpGet("search")]
        public IActionResult Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập từ khóa tìm kiếm!" });
            }

            var result = _roles
                .Where(r => r.RoleName.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                         || (r.Description != null && r.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            return Ok(result);
        }

        // 4. CREATE: POST /api/roles (Chỉ Admin)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create([FromBody] Role newRole)
        {
            if (_roles.Any(r => r.RoleName.Equals(newRole.RoleName, StringComparison.OrdinalIgnoreCase)))
            {
                return Conflict(new { message = "Tên vai trò này đã tồn tại!" });
            }

            newRole.Id = _roles.Count > 0 ? _roles.Max(r => r.Id) + 1 : 1;
            _roles.Add(newRole);

            return CreatedAtAction(nameof(GetById), new { id = newRole.Id }, newRole);
        }

        // 5. UPDATE: PUT /api/roles/{id} (Chỉ Admin)
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Update(int id, [FromBody] Role updateRole)
        {
            var role = _roles.FirstOrDefault(r => r.Id == id);
            if (role == null)
            {
                return NotFound(new { message = "Không tìm thấy vai trò cần sửa!" });
            }

            role.RoleName = updateRole.RoleName;
            role.Description = updateRole.Description;

            return NoContent();
        }

        // 6. DELETE: DELETE /api/roles/{id} (Chỉ Admin)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var role = _roles.FirstOrDefault(r => r.Id == id);
            if (role == null)
            {
                return NotFound(new { message = "Không tìm thấy vai trò cần xóa!" });
            }

            _roles.Remove(role);
            return NoContent();
        }
    }
}
