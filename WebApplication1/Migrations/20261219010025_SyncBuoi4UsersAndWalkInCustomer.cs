using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class SyncBuoi4UsersAndWalkInCustomer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[] { 16, "Tại quầy Bách hóa Gia đình Bà Tư", "Khách vãng lai", "Chuẩn", "0000000000", 0 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                columns: new[] { "FullName", "Username" },
                values: new object[] { "Bà Tư - Nguyễn Quản Trị", "admin01" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                columns: new[] { "FullName", "PasswordHash", "Username" },
                values: new object[] { "Võ Minh Quang - Giám Đốc", "123456", "admin02" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                columns: new[] { "FullName", "PasswordHash" },
                values: new object[] { "Lê Thu Ngân", "123456" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4,
                columns: new[] { "FullName", "PasswordHash" },
                values: new object[] { "Phạm Bán Hàng", "123456" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5,
                columns: new[] { "FullName", "PasswordHash" },
                values: new object[] { "Hoàng Thu Ngân", "123456" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6,
                columns: new[] { "FullName", "PasswordHash" },
                values: new object[] { "Vũ Thị Quầy", "123456" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7,
                columns: new[] { "FullName", "PasswordHash" },
                values: new object[] { "Đỗ Bán Lẻ", "123456" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8,
                columns: new[] { "FullName", "PasswordHash", "Role", "Username" },
                values: new object[] { "Ngô Quản Kho Tầng 1", "123456", "Warehouse", "ware01" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9,
                columns: new[] { "FullName", "PasswordHash", "Role", "Username" },
                values: new object[] { "Bùi Kiểm Kê Kho", "123456", "Warehouse", "ware02" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10,
                columns: new[] { "FullName", "PasswordHash", "Role", "Username" },
                values: new object[] { "Dương Thủ Kho Tầng 2", "123456", "Warehouse", "ware03" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11,
                columns: new[] { "FullName", "PasswordHash", "Role", "Username" },
                values: new object[] { "Lý Nhập Hàng", "123456", "Warehouse", "ware04" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 12,
                columns: new[] { "FullName", "PasswordHash", "Role", "Username" },
                values: new object[] { "Đặng Hỗ Trợ Quản Trị", "123456", "Admin", "admin_backup" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 13,
                columns: new[] { "FullName", "PasswordHash", "Role", "Username" },
                values: new object[] { "Hồ Ca Chiều", "123456", "Cashier", "cashier06" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 14,
                columns: new[] { "FullName", "PasswordHash", "Username" },
                values: new object[] { "Trương Vận Chuyển", "123456", "ware05" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 15,
                columns: new[] { "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[] { "Mai Giám Sát", true, "123456", "Admin", "supervisor" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 16);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                columns: new[] { "FullName", "Username" },
                values: new object[] { "Bà Tư (Chủ tiệm - Quản trị)", "admin" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                columns: new[] { "FullName", "PasswordHash", "Username" },
                values: new object[] { "Võ Minh Quang (Quản lý cửa hàng)", "manager@123", "manager01" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                columns: new[] { "FullName", "PasswordHash" },
                values: new object[] { "Lê Thị Thu Ngân 1", "cashier@123" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4,
                columns: new[] { "FullName", "PasswordHash" },
                values: new object[] { "Phạm Văn Thu Ngân 2", "cashier@123" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5,
                columns: new[] { "FullName", "PasswordHash" },
                values: new object[] { "Hoàng Thị Thu Ngân 3", "cashier@123" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6,
                columns: new[] { "FullName", "PasswordHash" },
                values: new object[] { "Vũ Minh Thu Ngân 4", "cashier@123" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7,
                columns: new[] { "FullName", "PasswordHash" },
                values: new object[] { "Đỗ Ngọc Thu Ngân 5", "cashier@123" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8,
                columns: new[] { "FullName", "PasswordHash", "Role", "Username" },
                values: new object[] { "Ngô Thị Thu Ngân 6", "cashier@123", "Cashier", "cashier06" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9,
                columns: new[] { "FullName", "PasswordHash", "Role", "Username" },
                values: new object[] { "Bùi Thanh Thu Ngân 7", "cashier@123", "Cashier", "cashier07" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10,
                columns: new[] { "FullName", "PasswordHash", "Role", "Username" },
                values: new object[] { "Mai Thị Thu Ngân 8", "cashier@123", "Cashier", "cashier08" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11,
                columns: new[] { "FullName", "PasswordHash", "Role", "Username" },
                values: new object[] { "Dương Văn Thu Ngân 9", "cashier@123", "Cashier", "cashier09" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 12,
                columns: new[] { "FullName", "PasswordHash", "Role", "Username" },
                values: new object[] { "Đặng Thủ Kho Tầng 1", "wh@123", "Warehouse", "warehouse01" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 13,
                columns: new[] { "FullName", "PasswordHash", "Role", "Username" },
                values: new object[] { "Trương Thủ Kho Tầng 2", "wh@123", "Warehouse", "warehouse02" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 14,
                columns: new[] { "FullName", "PasswordHash", "Username" },
                values: new object[] { "Lý Nhân Viên Kiểm Kê", "wh@123", "warehouse03" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 15,
                columns: new[] { "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[] { "Hồ Nhân Viên Nghỉ Việc", false, "lock@123", "Cashier", "staff_lock" });
        }
    }
}
