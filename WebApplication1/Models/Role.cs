using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Models
{
    // Thực thể Vai trò nhân sự trong siêu thị mini
    public class Role
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên vai trò không được để trống!")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Tên vai trò phải từ 2 đến 50 ký tự!")]
        public string RoleName { get; set; } = string.Empty;

        [StringLength(250, ErrorMessage = "Mô tả không được vượt quá 250 ký tự!")]
        public string? Description { get; set; }
    }
}
