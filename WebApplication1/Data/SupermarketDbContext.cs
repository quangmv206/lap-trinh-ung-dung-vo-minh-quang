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

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
            modelBuilder.Entity<Category>().HasIndex(c => c.CategoryName).IsUnique();
            modelBuilder.Entity<Product>().HasIndex(p => p.Barcode).IsUnique();
            modelBuilder.Entity<Customer>().HasIndex(c => c.PhoneNumber).IsUnique();
            modelBuilder.Entity<Order>().HasIndex(o => o.OrderCode).IsUnique();

            // 1. DATA SEEDING: BẢNG USERS (15+ Nhân viên Bách hóa Gia đình Bà Tư: Admin, Cashier, Warehouse)
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "admin01", PasswordHash = "123456", FullName = "Bà Tư - Nguyễn Quản Trị", Role = "Admin", IsActive = true },
                new User { UserId = 2, Username = "admin02", PasswordHash = "123456", FullName = "Võ Minh Quang - Giám Đốc", Role = "Admin", IsActive = true },
                new User { UserId = 3, Username = "cashier01", PasswordHash = "123456", FullName = "Lê Thu Ngân", Role = "Cashier", IsActive = true },
                new User { UserId = 4, Username = "cashier02", PasswordHash = "123456", FullName = "Phạm Bán Hàng", Role = "Cashier", IsActive = true },
                new User { UserId = 5, Username = "cashier03", PasswordHash = "123456", FullName = "Hoàng Thu Ngân", Role = "Cashier", IsActive = true },
                new User { UserId = 6, Username = "cashier04", PasswordHash = "123456", FullName = "Vũ Thị Quầy", Role = "Cashier", IsActive = true },
                new User { UserId = 7, Username = "cashier05", PasswordHash = "123456", FullName = "Đỗ Bán Lẻ", Role = "Cashier", IsActive = true },
                new User { UserId = 8, Username = "ware01", PasswordHash = "123456", FullName = "Ngô Quản Kho Tầng 1", Role = "Warehouse", IsActive = true },
                new User { UserId = 9, Username = "ware02", PasswordHash = "123456", FullName = "Bùi Kiểm Kê Kho", Role = "Warehouse", IsActive = true },
                new User { UserId = 10, Username = "ware03", PasswordHash = "123456", FullName = "Dương Thủ Kho Tầng 2", Role = "Warehouse", IsActive = true },
                new User { UserId = 11, Username = "ware04", PasswordHash = "123456", FullName = "Lý Nhập Hàng", Role = "Warehouse", IsActive = true },
                new User { UserId = 12, Username = "admin_backup", PasswordHash = "123456", FullName = "Đặng Hỗ Trợ Quản Trị", Role = "Admin", IsActive = true },
                new User { UserId = 13, Username = "cashier06", PasswordHash = "123456", FullName = "Hồ Ca Chiều", Role = "Cashier", IsActive = true },
                new User { UserId = 14, Username = "ware05", PasswordHash = "123456", FullName = "Trương Vận Chuyển", Role = "Warehouse", IsActive = true },
                new User { UserId = 15, Username = "supervisor", PasswordHash = "123456", FullName = "Mai Giám Sát", Role = "Admin", IsActive = true }
            );

            // 2. DATA SEEDING: BẢNG CATEGORIES (15 Nhóm hàng Bách hóa Gia đình Bà Tư)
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

            // 3. DATA SEEDING: BẢNG PRODUCTS (22 Mặt hàng thiết yếu phủ đủ 15 nhóm hàng Bách hóa Bà Tư)
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "893456789001", ProductName = "Gạo ST25 Ông Cua Túi 5kg", Price = 185000m, StockQuantity = 60, CategoryId = 1 },
                new Product { ProductId = 2, Barcode = "893456789002", ProductName = "Đậu Xanh Cà Vỏ Túi 500g", Price = 28000m, StockQuantity = 90, CategoryId = 1 },
                new Product { ProductId = 3, Barcode = "893456789003", ProductName = "Mì Tôm Hảo Hảo Chua Cay Gói 75g", Price = 4500m, StockQuantity = 500, CategoryId = 2 },
                new Product { ProductId = 4, Barcode = "893456789004", ProductName = "Phở Bò Đệ Nhất Gói 68g", Price = 8500m, StockQuantity = 180, CategoryId = 2 },
                new Product { ProductId = 5, Barcode = "893456789005", ProductName = "Dầu Ăn Simply Nguyên Chất Can 2L", Price = 125000m, StockQuantity = 45, CategoryId = 3 },
                new Product { ProductId = 6, Barcode = "893456789006", ProductName = "Nước Mắm Nam Ngư Đệ Nhị Chai 900ml", Price = 30000m, StockQuantity = 95, CategoryId = 3 },
                new Product { ProductId = 7, Barcode = "893456789007", ProductName = "Hạt Nêm Knorr Thịt Thăn Gói 400g", Price = 36000m, StockQuantity = 80, CategoryId = 3 },
                new Product { ProductId = 8, Barcode = "893456789008", ProductName = "Cá Nục Sốt Cà Ba Cô Gái Hộp 155g", Price = 19000m, StockQuantity = 130, CategoryId = 4 },
                new Product { ProductId = 9, Barcode = "893456789009", ProductName = "Snack Khoai Tây O'Star Gói 60g", Price = 12500m, StockQuantity = 150, CategoryId = 5 },
                new Product { ProductId = 10, Barcode = "893456789010", ProductName = "Bánh Chocopie Orion Hộp 12 Cái", Price = 54000m, StockQuantity = 65, CategoryId = 5 },
                new Product { ProductId = 11, Barcode = "893456789011", ProductName = "Sữa Tươi Vinamilk Có Đường Hộp 1L", Price = 34500m, StockQuantity = 85, CategoryId = 6 },
                new Product { ProductId = 12, Barcode = "893456789012", ProductName = "Sữa Đặc Có Đường Ông Thọ Lon 380g", Price = 26000m, StockQuantity = 110, CategoryId = 6 },
                new Product { ProductId = 13, Barcode = "893456789013", ProductName = "Nước Ngọt Coca Cola Lon 320ml", Price = 10000m, StockQuantity = 320, CategoryId = 7 },
                new Product { ProductId = 14, Barcode = "893456789014", ProductName = "Nước Khoáng Lavie Chai 500ml", Price = 6000m, StockQuantity = 240, CategoryId = 7 },
                new Product { ProductId = 15, Barcode = "893456789015", ProductName = "Bia 333 Lon 330ml", Price = 14000m, StockQuantity = 200, CategoryId = 8 },
                new Product { ProductId = 16, Barcode = "893456789016", ProductName = "Chả Giò Rế Cầu Tre Gói 500g", Price = 52000m, StockQuantity = 40, CategoryId = 9 },
                new Product { ProductId = 17, Barcode = "893456789017", ProductName = "Cải Thìa Tươi Sạch Bó 500g", Price = 15000m, StockQuantity = 35, CategoryId = 10 },
                new Product { ProductId = 18, Barcode = "893456789018", ProductName = "Dầu Gội Clear Bạc Hà Chai 630g", Price = 165000m, StockQuantity = 30, CategoryId = 11 },
                new Product { ProductId = 19, Barcode = "893456789019", ProductName = "Nước Giặt Omo Matic Túi 3.6kg", Price = 189000m, StockQuantity = 25, CategoryId = 12 },
                new Product { ProductId = 20, Barcode = "893456789020", ProductName = "Giấy Vệ Sinh Pulppy Lốc 10 Cuộn", Price = 72000m, StockQuantity = 55, CategoryId = 13 },
                new Product { ProductId = 21, Barcode = "893456789021", ProductName = "Màng Bọc Thực Phẩm Ringo 30cm", Price = 32000m, StockQuantity = 50, CategoryId = 14 },
                new Product { ProductId = 22, Barcode = "893456789022", ProductName = "Bút Bi Thiên Long TL-027", Price = 5000m, StockQuantity = 300, CategoryId = 15 }
            );

            // 4. DATA SEEDING: BẢNG CUSTOMERS (15 Khách hàng thân thiết Bách hóa Gia đình Bà Tư)
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "12 Lê Lợi, Phường Sài Gòn, TP. HCM", MembershipRank = "Vàng", RewardPoints = 150 },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "45 Cách Mạng Tháng 8, Phường Bàn Cờ, TP. HCM", MembershipRank = "Bạc", RewardPoints = 50 },
                new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "102 Quang Trung, Phường Gò Vấp, TP. HCM", MembershipRank = "Chuẩn", RewardPoints = 10 },
                new Customer { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "88 Nguyễn Oanh, Phường An Nhơn, TP. HCM", MembershipRank = "Bạch Kim", RewardPoints = 520 },
                new Customer { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "15 Phan Xích Long, Phường Cầu Kiệu, TP. HCM", MembershipRank = "Chuẩn", RewardPoints = 80 },
                new Customer { CustomerId = 6, CustomerName = "Đỗ Thị Mỹ Duyên", PhoneNumber = "0933678901", Address = "234 Hoàng Văn Thụ, Phường Tân Sơn Nhất, TP. HCM", MembershipRank = "Bạc", RewardPoints = 210 },
                new Customer { CustomerId = 7, CustomerName = "Hoàng Quốc Bảo", PhoneNumber = "0944789012", Address = "312 Ba Tháng Hai, Phường Hòa Hưng, TP. HCM", MembershipRank = "Chuẩn", RewardPoints = 15 },
                new Customer { CustomerId = 8, CustomerName = "Bùi Lan Hương", PhoneNumber = "0966890123", Address = "56 Nguyễn Thị Thập, Phường Tân Thuận, TP. HCM", MembershipRank = "Vàng", RewardPoints = 410 },
                new Customer { CustomerId = 9, CustomerName = "Đặng Tuấn Kiệt", PhoneNumber = "0922901234", Address = "79 Kinh Dương Vương, Phường An Lạc, TP. HCM", MembershipRank = "Chuẩn", RewardPoints = 95 },
                new Customer { CustomerId = 10, CustomerName = "Ngô Thanh Vân", PhoneNumber = "0971012345", Address = "18 Hoàng Diệu, Phường Xóm Chiếu, TP. HCM", MembershipRank = "Bạch Kim", RewardPoints = 650 },
                new Customer { CustomerId = 11, CustomerName = "Trương Đình Trọng", PhoneNumber = "0982123456", Address = "405 Lê Văn Khương, Phường Tân Thới Hiệp, TP. HCM", MembershipRank = "Chuẩn", RewardPoints = 30 },
                new Customer { CustomerId = 12, CustomerName = "Lý Mỹ Lệ", PhoneNumber = "0904234567", Address = "123 Võ Văn Ngân, Phường Thủ Đức, TP. HCM", MembershipRank = "Bạc", RewardPoints = 180 },
                new Customer { CustomerId = 13, CustomerName = "Vũ Đức Thịnh", PhoneNumber = "0915345678", Address = "67 Lũy Bán Bích, Phường Phú Thạnh, TP. HCM", MembershipRank = "Bạc", RewardPoints = 290 },
                new Customer { CustomerId = 14, CustomerName = "Phan Bích Thủy", PhoneNumber = "0936456789", Address = "142 Phạm Thế Hiển, Phường Chánh Hưng, TP. HCM", MembershipRank = "Vàng", RewardPoints = 480 },
                new Customer { CustomerId = 15, CustomerName = "Dương Gia Huy", PhoneNumber = "0977567890", Address = "89 An Dương Vương, Phường An Đông, TP. HCM", MembershipRank = "Chuẩn", RewardPoints = 0 },
                new Customer { CustomerId = 16, CustomerName = "Khách vãng lai", PhoneNumber = "0000000000", Address = "Tại quầy Bách hóa Gia đình Bà Tư", MembershipRank = "Chuẩn", RewardPoints = 0 }
            );

            // 5. DATA SEEDING: BẢNG ORDERS (15 Hóa đơn bán lẻ tại Bách hóa Gia đình Bà Tư)
            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderCode = "HD20261201-001", CreatedDate = new DateTime(2026, 12, 1, 8, 30, 0), CustomerId = 1, CashierUsername = "cashier01", TotalItems = 3, FinalAmount = 205000m, RewardPoints = 20 },
                new Order { OrderId = 2, OrderCode = "HD20261201-002", CreatedDate = new DateTime(2026, 12, 1, 9, 15, 0), CustomerId = 2, CashierUsername = "cashier01", TotalItems = 2, FinalAmount = 155000m, RewardPoints = 15 },
                new Order { OrderId = 3, OrderCode = "HD20261201-003", CreatedDate = new DateTime(2026, 12, 1, 10, 0, 0), CustomerId = 3, CashierUsername = "cashier02", TotalItems = 10, FinalAmount = 45000m, RewardPoints = 4 },
                new Order { OrderId = 4, OrderCode = "HD20261202-001", CreatedDate = new DateTime(2026, 12, 2, 8, 45, 0), CustomerId = 4, CashierUsername = "cashier02", TotalItems = 4, FinalAmount = 138000m, RewardPoints = 13 },
                new Order { OrderId = 5, OrderCode = "HD20261202-002", CreatedDate = new DateTime(2026, 12, 2, 11, 20, 0), CustomerId = 5, CashierUsername = "cashier03", TotalItems = 3, FinalAmount = 64500m, RewardPoints = 6 },
                new Order { OrderId = 6, OrderCode = "HD20261203-001", CreatedDate = new DateTime(2026, 12, 3, 14, 10, 0), CustomerId = 6, CashierUsername = "cashier03", TotalItems = 3, FinalAmount = 66000m, RewardPoints = 6 },
                new Order { OrderId = 7, OrderCode = "HD20261203-002", CreatedDate = new DateTime(2026, 12, 3, 16, 40, 0), CustomerId = 7, CashierUsername = "cashier04", TotalItems = 5, FinalAmount = 30000m, RewardPoints = 3 },
                new Order { OrderId = 8, OrderCode = "HD20261204-001", CreatedDate = new DateTime(2026, 12, 4, 9, 5, 0), CustomerId = 8, CashierUsername = "cashier04", TotalItems = 2, FinalAmount = 354000m, RewardPoints = 35 },
                new Order { OrderId = 9, OrderCode = "HD20261204-002", CreatedDate = new DateTime(2026, 12, 4, 13, 30, 0), CustomerId = 9, CashierUsername = "cashier05", TotalItems = 3, FinalAmount = 74000m, RewardPoints = 7 },
                new Order { OrderId = 10, OrderCode = "HD20261205-001", CreatedDate = new DateTime(2026, 12, 5, 10, 50, 0), CustomerId = 10, CashierUsername = "cashier05", TotalItems = 7, FinalAmount = 136000m, RewardPoints = 13 },
                new Order { OrderId = 11, OrderCode = "HD20261205-002", CreatedDate = new DateTime(2026, 12, 5, 17, 15, 0), CustomerId = 11, CashierUsername = "cashier06", TotalItems = 4, FinalAmount = 34000m, RewardPoints = 3 },
                new Order { OrderId = 12, OrderCode = "HD20261206-001", CreatedDate = new DateTime(2026, 12, 6, 8, 20, 0), CustomerId = 12, CashierUsername = "cashier06", TotalItems = 2, FinalAmount = 104000m, RewardPoints = 10 },
                new Order { OrderId = 13, OrderCode = "HD20261206-002", CreatedDate = new DateTime(2026, 12, 6, 15, 0, 0), CustomerId = 13, CashierUsername = "cashier07", TotalItems = 3, FinalAmount = 58000m, RewardPoints = 5 },
                new Order { OrderId = 14, OrderCode = "HD20261207-001", CreatedDate = new DateTime(2026, 12, 7, 12, 10, 0), CustomerId = 14, CashierUsername = "cashier08", TotalItems = 10, FinalAmount = 50000m, RewardPoints = 5 },
                new Order { OrderId = 15, OrderCode = "HD20261207-002", CreatedDate = new DateTime(2026, 12, 7, 18, 45, 0), CustomerId = 15, CashierUsername = "cashier09", TotalItems = 1, FinalAmount = 185000m, RewardPoints = 18 }
            );

            // 6. DATA SEEDING: BẢNG ORDERDETAILS (22 Dòng chi tiết khớp hoàn toàn với 15 hóa đơn và 22 sản phẩm)
            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 1, UnitPrice = 185000m, LineTotal = 185000m },
                new OrderDetail { OrderDetailId = 2, OrderId = 1, ProductId = 13, Quantity = 2, UnitPrice = 10000m, LineTotal = 20000m },
                new OrderDetail { OrderDetailId = 3, OrderId = 2, ProductId = 5, Quantity = 1, UnitPrice = 125000m, LineTotal = 125000m },
                new OrderDetail { OrderDetailId = 4, OrderId = 2, ProductId = 6, Quantity = 1, UnitPrice = 30000m, LineTotal = 30000m },
                new OrderDetail { OrderDetailId = 5, OrderId = 3, ProductId = 3, Quantity = 10, UnitPrice = 4500m, LineTotal = 45000m },
                new OrderDetail { OrderDetailId = 6, OrderId = 4, ProductId = 11, Quantity = 4, UnitPrice = 34500m, LineTotal = 138000m },
                new OrderDetail { OrderDetailId = 7, OrderId = 5, ProductId = 12, Quantity = 2, UnitPrice = 26000m, LineTotal = 52000m },
                new OrderDetail { OrderDetailId = 8, OrderId = 5, ProductId = 9, Quantity = 1, UnitPrice = 12500m, LineTotal = 12500m },
                new OrderDetail { OrderDetailId = 9, OrderId = 6, ProductId = 10, Quantity = 1, UnitPrice = 54000m, LineTotal = 54000m },
                new OrderDetail { OrderDetailId = 10, OrderId = 6, ProductId = 14, Quantity = 2, UnitPrice = 6000m, LineTotal = 12000m },
                new OrderDetail { OrderDetailId = 11, OrderId = 7, ProductId = 14, Quantity = 5, UnitPrice = 6000m, LineTotal = 30000m },
                new OrderDetail { OrderDetailId = 12, OrderId = 8, ProductId = 18, Quantity = 1, UnitPrice = 165000m, LineTotal = 165000m },
                new OrderDetail { OrderDetailId = 13, OrderId = 8, ProductId = 19, Quantity = 1, UnitPrice = 189000m, LineTotal = 189000m },
                new OrderDetail { OrderDetailId = 14, OrderId = 9, ProductId = 8, Quantity = 2, UnitPrice = 19000m, LineTotal = 38000m },
                new OrderDetail { OrderDetailId = 15, OrderId = 9, ProductId = 7, Quantity = 1, UnitPrice = 36000m, LineTotal = 36000m },
                new OrderDetail { OrderDetailId = 16, OrderId = 10, ProductId = 15, Quantity = 6, UnitPrice = 14000m, LineTotal = 84000m },
                new OrderDetail { OrderDetailId = 17, OrderId = 10, ProductId = 16, Quantity = 1, UnitPrice = 52000m, LineTotal = 52000m },
                new OrderDetail { OrderDetailId = 18, OrderId = 11, ProductId = 4, Quantity = 4, UnitPrice = 8500m, LineTotal = 34000m },
                new OrderDetail { OrderDetailId = 19, OrderId = 12, ProductId = 20, Quantity = 1, UnitPrice = 72000m, LineTotal = 72000m },
                new OrderDetail { OrderDetailId = 20, OrderId = 12, ProductId = 21, Quantity = 1, UnitPrice = 32000m, LineTotal = 32000m },
                new OrderDetail { OrderDetailId = 21, OrderId = 13, ProductId = 17, Quantity = 2, UnitPrice = 15000m, LineTotal = 30000m },
                new OrderDetail { OrderDetailId = 22, OrderId = 13, ProductId = 2, Quantity = 1, UnitPrice = 28000m, LineTotal = 28000m },
                new OrderDetail { OrderDetailId = 23, OrderId = 14, ProductId = 22, Quantity = 10, UnitPrice = 5000m, LineTotal = 50000m },
                new OrderDetail { OrderDetailId = 24, OrderId = 15, ProductId = 1, Quantity = 1, UnitPrice = 185000m, LineTotal = 185000m }
            );
        }
    }
}
