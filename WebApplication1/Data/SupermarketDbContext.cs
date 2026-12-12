using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    /// <summary>
    /// DbContext đại diện cho phiên làm việc với CSDL SQL Server của hệ thống Bách hóa Gia đình Bà Tư.
    /// </summary>
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Nạp sẵn 15 danh mục hàng hóa phù hợp đề tài:
            // "Thiết kế và Lập trình Phần mềm Quản lý Kho hàng và Bán hàng đa tầng – Bách hóa Gia đình Bà Tư"
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Gạo, Ngũ cốc & Đậu hạt", Description = "Gạo tẻ, gạo nếp, yến mạch, các loại đậu khô" },
                new Category { CategoryId = 2, CategoryName = "Mì gói, Bún & Thực phẩm ăn liền", Description = "Mì ăn liền, phở khô, miến, hủ tiếu, cháo gói" },
                new Category { CategoryId = 3, CategoryName = "Gia vị, Nước chấm & Dầu ăn", Description = "Nước mắm, nước tương, hạt nêm, đường, muối, dầu ăn" },
                new Category { CategoryId = 4, CategoryName = "Đồ hộp & Thực phẩm chế biến sẵn", Description = "Cá hộp, thịt hộp, pate, xúc xích tiệt trùng" },
                new Category { CategoryId = 5, CategoryName = "Bánh kẹo & Đồ ăn vặt", Description = "Bánh quy, snack, kẹo dẻo, socola, hạt dinh dưỡng" },
                new Category { CategoryId = 6, CategoryName = "Sữa & Sản phẩm từ sữa", Description = "Sữa tươi, sữa đặc, sữa bột, sữa chua, phô mai" },
                new Category { CategoryId = 7, CategoryName = "Nước giải khát, Trà & Cà phê", Description = "Nước ngọt, nước khoáng, trà đóng chai, cà phê hòa tan" },
                new Category { CategoryId = 8, CategoryName = "Bia, Rượu & Đồ uống có cồn", Description = "Bia lon, bia chai, rượu nấu ăn, rượu vang" },
                new Category { CategoryId = 9, CategoryName = "Thực phẩm đông lạnh & Kem", Description = "Chả giò, cá viên, thịt đông lạnh, kem hộp, kem que" },
                new Category { CategoryId = 10, CategoryName = "Rau củ & Trái cây tươi", Description = "Rau xanh theo mùa, củ quả, trái cây tươi mỗi ngày" },
                new Category { CategoryId = 11, CategoryName = "Hóa mỹ phẩm & Chăm sóc cá nhân", Description = "Dầu gội, sữa tắm, kem đánh răng, xà phòng" },
                new Category { CategoryId = 12, CategoryName = "Giặt giũ & Tẩy rửa gia dụng", Description = "Nước giặt, bột giặt, nước rửa chén, nước lau sàn" },
                new Category { CategoryId = 13, CategoryName = "Giấy vệ sinh, Khăn giấy & Tã bỉm", Description = "Giấy cuộn, khăn giấy hộp, khăn ướt, tã em bé" },
                new Category { CategoryId = 14, CategoryName = "Đồ dùng nhà bếp & Gia dụng nhỏ", Description = "Màng bọc thực phẩm, túi rác, chén đũa, pin, bật lửa" },
                new Category { CategoryId = 15, CategoryName = "Văn phòng phẩm & Tạp hóa tiện ích", Description = "Bút viết, tập vở, băng keo, khẩu trang, đồ dùng học tập" }
            );

            // Nạp sẵn 3 khách hàng thân thiết mẫu (theo bài tập mở rộng Buổi 3)
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "Quận 1, TP. HCM", MembershipRank = "Vàng", RewardPoints = 150 },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "Quận 3, TP. HCM", MembershipRank = "Bạc", RewardPoints = 50 },
                new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "Quận Gò Vấp, TP. HCM", MembershipRank = "Chuẩn", RewardPoints = 10 }
            );
        }
    }
}
