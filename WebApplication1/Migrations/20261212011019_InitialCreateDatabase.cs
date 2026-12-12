using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    RewardPoints = table.Column<int>(type: "int", nullable: false),
                    MembershipRank = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Barcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Gạo, Ngũ cốc & Đậu hạt", "Gạo tẻ, gạo nếp, yến mạch, các loại đậu khô" },
                    { 2, "Mì gói, Bún & Thực phẩm ăn liền", "Mì ăn liền, phở khô, miến, hủ tiếu, cháo gói" },
                    { 3, "Gia vị, Nước chấm & Dầu ăn", "Nước mắm, nước tương, hạt nêm, đường, muối, dầu ăn" },
                    { 4, "Đồ hộp & Thực phẩm chế biến sẵn", "Cá hộp, thịt hộp, pate, xúc xích tiệt trùng" },
                    { 5, "Bánh kẹo & Đồ ăn vặt", "Bánh quy, snack, kẹo dẻo, socola, hạt dinh dưỡng" },
                    { 6, "Sữa & Sản phẩm từ sữa", "Sữa tươi, sữa đặc, sữa bột, sữa chua, phô mai" },
                    { 7, "Nước giải khát, Trà & Cà phê", "Nước ngọt, nước khoáng, trà đóng chai, cà phê hòa tan" },
                    { 8, "Bia, Rượu & Đồ uống có cồn", "Bia lon, bia chai, rượu nấu ăn, rượu vang" },
                    { 9, "Thực phẩm đông lạnh & Kem", "Chả giò, cá viên, thịt đông lạnh, kem hộp, kem que" },
                    { 10, "Rau củ & Trái cây tươi", "Rau xanh theo mùa, củ quả, trái cây tươi mỗi ngày" },
                    { 11, "Hóa mỹ phẩm & Chăm sóc cá nhân", "Dầu gội, sữa tắm, kem đánh răng, xà phòng" },
                    { 12, "Giặt giũ & Tẩy rửa gia dụng", "Nước giặt, bột giặt, nước rửa chén, nước lau sàn" },
                    { 13, "Giấy vệ sinh, Khăn giấy & Tã bỉm", "Giấy cuộn, khăn giấy hộp, khăn ướt, tã em bé" },
                    { 14, "Đồ dùng nhà bếp & Gia dụng nhỏ", "Màng bọc thực phẩm, túi rác, chén đũa, pin, bật lửa" },
                    { 15, "Văn phòng phẩm & Tạp hóa tiện ích", "Bút viết, tập vở, băng keo, khẩu trang, đồ dùng học tập" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 1, "Quận 1, TP. HCM", "Nguyễn Văn A", "Vàng", "0901122334", 150 },
                    { 2, "Quận 3, TP. HCM", "Trần Thị B", "Bạc", "0918877665", 50 },
                    { 3, "Quận Gò Vấp, TP. HCM", "Lê Văn C", "Chuẩn", "0983344556", 10 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
