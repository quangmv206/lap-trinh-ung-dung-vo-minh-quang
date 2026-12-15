using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class AddFull6EntitiesAndSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Barcode",
                table: "Products",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Categories",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderCode = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    CashierUsername = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TotalItems = table.Column<int>(type: "int", nullable: false),
                    FinalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RewardPoints = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LineTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                column: "Address",
                value: "12 Lê Lợi, Quận 1, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2,
                column: "Address",
                value: "45 Cách Mạng Tháng 8, Quận 3, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                column: "Address",
                value: "102 Quang Trung, Quận Gò Vấp, TP. HCM");

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 4, "88 Nguyễn Oanh, Quận Gò Vấp, TP. HCM", "Phạm Hồng Nhung", "Bạch Kim", "0988456789", 520 },
                    { 5, "15 Phan Xích Long, Quận Phú Nhuận, TP. HCM", "Võ Thành Nam", "Chuẩn", "0909567890", 80 },
                    { 6, "234 Hoàng Văn Thụ, Quận Tân Bình, TP. HCM", "Đỗ Thị Mỹ Duyên", "Bạc", "0933678901", 210 },
                    { 7, "312 Ba Tháng Hai, Quận 10, TP. HCM", "Hoàng Quốc Bảo", "Chuẩn", "0944789012", 15 },
                    { 8, "56 Nguyễn Thị Thập, Quận 7, TP. HCM", "Bùi Lan Hương", "Vàng", "0966890123", 410 },
                    { 9, "79 Kinh Dương Vương, Quận Bình Tân, TP. HCM", "Đặng Tuấn Kiệt", "Chuẩn", "0922901234", 95 },
                    { 10, "18 Hoàng Diệu, Quận 4, TP. HCM", "Ngô Thanh Vân", "Bạch Kim", "0971012345", 650 },
                    { 11, "405 Lê Văn Khương, Quận 12, TP. HCM", "Trương Đình Trọng", "Chuẩn", "0982123456", 30 },
                    { 12, "123 Võ Văn Ngân, TP. Thủ Đức, TP. HCM", "Lý Mỹ Lệ", "Bạc", "0904234567", 180 },
                    { 13, "67 Lũy Bán Bích, Quận Tân Phú, TP. HCM", "Vũ Đức Thịnh", "Bạc", "0915345678", 290 },
                    { 14, "142 Phạm Thế Hiển, Quận 8, TP. HCM", "Phan Bích Thủy", "Vàng", "0936456789", 480 },
                    { 15, "89 An Dương Vương, Quận 5, TP. HCM", "Dương Gia Huy", "Chuẩn", "0977567890", 0 }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CreatedDate", "CustomerId", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[,]
                {
                    { 1, "cashier01", new DateTime(2026, 12, 1, 8, 30, 0, 0, DateTimeKind.Unspecified), 1, 205000m, "HD20261201-001", 20, 3 },
                    { 2, "cashier01", new DateTime(2026, 12, 1, 9, 15, 0, 0, DateTimeKind.Unspecified), 2, 155000m, "HD20261201-002", 15, 2 },
                    { 3, "cashier02", new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), 3, 45000m, "HD20261201-003", 4, 10 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "893456789001", 1, 185000m, "Gạo ST25 Ông Cua Túi 5kg", 60 },
                    { 2, "893456789002", 1, 28000m, "Đậu Xanh Cà Vỏ Túi 500g", 90 },
                    { 3, "893456789003", 2, 4500m, "Mì Tôm Hảo Hảo Chua Cay Gói 75g", 500 },
                    { 4, "893456789004", 2, 8500m, "Phở Bò Đệ Nhất Gói 68g", 180 },
                    { 5, "893456789005", 3, 125000m, "Dầu Ăn Simply Nguyên Chất Can 2L", 45 },
                    { 6, "893456789006", 3, 30000m, "Nước Mắm Nam Ngư Đệ Nhị Chai 900ml", 95 },
                    { 7, "893456789007", 3, 36000m, "Hạt Nêm Knorr Thịt Thăn Gói 400g", 80 },
                    { 8, "893456789008", 4, 19000m, "Cá Nục Sốt Cà Ba Cô Gái Hộp 155g", 130 },
                    { 9, "893456789009", 5, 12500m, "Snack Khoai Tây O'Star Gói 60g", 150 },
                    { 10, "893456789010", 5, 54000m, "Bánh Chocopie Orion Hộp 12 Cái", 65 },
                    { 11, "893456789011", 6, 34500m, "Sữa Tươi Vinamilk Có Đường Hộp 1L", 85 },
                    { 12, "893456789012", 6, 26000m, "Sữa Đặc Có Đường Ông Thọ Lon 380g", 110 },
                    { 13, "893456789013", 7, 10000m, "Nước Ngọt Coca Cola Lon 320ml", 320 },
                    { 14, "893456789014", 7, 6000m, "Nước Khoáng Lavie Chai 500ml", 240 },
                    { 15, "893456789015", 8, 14000m, "Bia 333 Lon 330ml", 200 },
                    { 16, "893456789016", 9, 52000m, "Chả Giò Rế Cầu Tre Gói 500g", 40 },
                    { 17, "893456789017", 10, 15000m, "Cải Thìa Tươi Sạch Bó 500g", 35 },
                    { 18, "893456789018", 11, 165000m, "Dầu Gội Clear Bạc Hà Chai 630g", 30 },
                    { 19, "893456789019", 12, 189000m, "Nước Giặt Omo Matic Túi 3.6kg", 25 },
                    { 20, "893456789020", 13, 72000m, "Giấy Vệ Sinh Pulppy Lốc 10 Cuộn", 55 },
                    { 21, "893456789021", 14, 32000m, "Màng Bọc Thực Phẩm Ringo 30cm", 50 },
                    { 22, "893456789022", 15, 5000m, "Bút Bi Thiên Long TL-027", 300 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Bà Tư (Chủ tiệm - Quản trị)", true, "123456", "Admin", "admin" },
                    { 2, "Võ Minh Quang (Quản lý cửa hàng)", true, "manager@123", "Admin", "manager01" },
                    { 3, "Lê Thị Thu Ngân 1", true, "cashier@123", "Cashier", "cashier01" },
                    { 4, "Phạm Văn Thu Ngân 2", true, "cashier@123", "Cashier", "cashier02" },
                    { 5, "Hoàng Thị Thu Ngân 3", true, "cashier@123", "Cashier", "cashier03" },
                    { 6, "Vũ Minh Thu Ngân 4", true, "cashier@123", "Cashier", "cashier04" },
                    { 7, "Đỗ Ngọc Thu Ngân 5", true, "cashier@123", "Cashier", "cashier05" },
                    { 8, "Ngô Thị Thu Ngân 6", true, "cashier@123", "Cashier", "cashier06" },
                    { 9, "Bùi Thanh Thu Ngân 7", true, "cashier@123", "Cashier", "cashier07" },
                    { 10, "Mai Thị Thu Ngân 8", true, "cashier@123", "Cashier", "cashier08" },
                    { 11, "Dương Văn Thu Ngân 9", true, "cashier@123", "Cashier", "cashier09" },
                    { 12, "Đặng Thủ Kho Tầng 1", true, "wh@123", "Warehouse", "warehouse01" },
                    { 13, "Trương Thủ Kho Tầng 2", true, "wh@123", "Warehouse", "warehouse02" },
                    { 14, "Lý Nhân Viên Kiểm Kê", true, "wh@123", "Warehouse", "warehouse03" },
                    { 15, "Hồ Nhân Viên Nghỉ Việc", false, "lock@123", "Cashier", "staff_lock" }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 185000m, 1, 1, 1, 185000m },
                    { 2, 20000m, 1, 13, 2, 10000m },
                    { 3, 125000m, 2, 5, 1, 125000m },
                    { 4, 30000m, 2, 6, 1, 30000m },
                    { 5, 45000m, 3, 3, 10, 4500m }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CreatedDate", "CustomerId", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[,]
                {
                    { 4, "cashier02", new DateTime(2026, 12, 2, 8, 45, 0, 0, DateTimeKind.Unspecified), 4, 138000m, "HD20261202-001", 13, 4 },
                    { 5, "cashier03", new DateTime(2026, 12, 2, 11, 20, 0, 0, DateTimeKind.Unspecified), 5, 64500m, "HD20261202-002", 6, 3 },
                    { 6, "cashier03", new DateTime(2026, 12, 3, 14, 10, 0, 0, DateTimeKind.Unspecified), 6, 66000m, "HD20261203-001", 6, 3 },
                    { 7, "cashier04", new DateTime(2026, 12, 3, 16, 40, 0, 0, DateTimeKind.Unspecified), 7, 30000m, "HD20261203-002", 3, 5 },
                    { 8, "cashier04", new DateTime(2026, 12, 4, 9, 5, 0, 0, DateTimeKind.Unspecified), 8, 354000m, "HD20261204-001", 35, 2 },
                    { 9, "cashier05", new DateTime(2026, 12, 4, 13, 30, 0, 0, DateTimeKind.Unspecified), 9, 74000m, "HD20261204-002", 7, 3 },
                    { 10, "cashier05", new DateTime(2026, 12, 5, 10, 50, 0, 0, DateTimeKind.Unspecified), 10, 136000m, "HD20261205-001", 13, 7 },
                    { 11, "cashier06", new DateTime(2026, 12, 5, 17, 15, 0, 0, DateTimeKind.Unspecified), 11, 34000m, "HD20261205-002", 3, 4 },
                    { 12, "cashier06", new DateTime(2026, 12, 6, 8, 20, 0, 0, DateTimeKind.Unspecified), 12, 104000m, "HD20261206-001", 10, 2 },
                    { 13, "cashier07", new DateTime(2026, 12, 6, 15, 0, 0, 0, DateTimeKind.Unspecified), 13, 58000m, "HD20261206-002", 5, 3 },
                    { 14, "cashier08", new DateTime(2026, 12, 7, 12, 10, 0, 0, DateTimeKind.Unspecified), 14, 50000m, "HD20261207-001", 5, 10 },
                    { 15, "cashier09", new DateTime(2026, 12, 7, 18, 45, 0, 0, DateTimeKind.Unspecified), 15, 185000m, "HD20261207-002", 18, 1 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 6, 138000m, 4, 11, 4, 34500m },
                    { 7, 52000m, 5, 12, 2, 26000m },
                    { 8, 12500m, 5, 9, 1, 12500m },
                    { 9, 54000m, 6, 10, 1, 54000m },
                    { 10, 12000m, 6, 14, 2, 6000m },
                    { 11, 30000m, 7, 14, 5, 6000m },
                    { 12, 165000m, 8, 18, 1, 165000m },
                    { 13, 189000m, 8, 19, 1, 189000m },
                    { 14, 38000m, 9, 8, 2, 19000m },
                    { 15, 36000m, 9, 7, 1, 36000m },
                    { 16, 84000m, 10, 15, 6, 14000m },
                    { 17, 52000m, 10, 16, 1, 52000m },
                    { 18, 34000m, 11, 4, 4, 8500m },
                    { 19, 72000m, 12, 20, 1, 72000m },
                    { 20, 32000m, 12, 21, 1, 32000m },
                    { 21, 30000m, 13, 17, 2, 15000m },
                    { 22, 28000m, 13, 2, 1, 28000m },
                    { 23, 50000m, 14, 22, 10, 5000m },
                    { 24, 185000m, 15, 1, 1, 185000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_Barcode",
                table: "Products",
                column: "Barcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_PhoneNumber",
                table: "Customers",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Categories_CategoryName",
                table: "Categories",
                column: "CategoryName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderCode",
                table: "Orders",
                column: "OrderCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Products_Barcode",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Customers_PhoneNumber",
                table: "Customers");

            migrationBuilder.DropIndex(
                name: "IX_Categories_CategoryName",
                table: "Categories");

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 22);

            migrationBuilder.AlterColumn<string>(
                name: "Barcode",
                table: "Products",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Categories",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                column: "Address",
                value: "Quận 1, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2,
                column: "Address",
                value: "Quận 3, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                column: "Address",
                value: "Quận Gò Vấp, TP. HCM");
        }
    }
}
