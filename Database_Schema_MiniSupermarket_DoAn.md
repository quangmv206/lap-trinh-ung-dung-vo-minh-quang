# **THIẾT KẾ CƠ SỞ DỮ LIỆU ĐỒ ÁN: QUẢN LÝ BÁN LẺ & TỒN KHO SIÊU THỊ MINI**

**Mã đề tài mẫu:** MiniSupermarketDb (Áp dụng xuyên suốt cho sinh viên Cao đẳng CNTT)

## **1\. Tổng quan mô hình dữ liệu (Database Schema)**

Để đảm bảo sinh viên dễ học, dễ hiểu và hoàn thành đồ án đúng tiến độ trong 6 tuần, cơ sở dữ liệu được thiết kế tối giản gồm **6 bảng chính** tuân thủ chuẩn hóa 3NF, đáp ứng đầy đủ các quan hệ 1-N (Một \- Nhiều) :

> * **Users:** Lưu thông tin tài khoản nhân viên và phân quyền hệ thống (Admin, Cashier, Warehouse) .  
> * **Categories:** Lưu danh mục các nhóm hàng hóa trong siêu thị (Đồ uống, Bánh kẹo, Hóa phẩm...) .  
> * **Products:** Lưu thông tin mặt hàng, giá vốn, giá bán, số lượng tồn kho và mã vạch (Barcode) .  
> * **Customers:** Lưu thông tin khách hàng thành viên và điểm tích lũy .  
> * **Orders:** Lưu thông tin hóa đơn bán lẻ tại quầy POS (Mã hóa đơn, ngày lập, tổng tiền, nhân viên lập) .  
> * **OrderDetails:** Lưu chi tiết các sản phẩm có trong từng hóa đơn (Số lượng, đơn giá, thành tiền) .

## **2\. Chi tiết cấu trúc các Table, Khóa chính, Khóa ngoại và Kiểu dữ liệu**

### **2.1. Table: Users (Quản lý Nhân viên & Phân quyền)** 

| Tên Field (Column) | Kiểu dữ liệu (Data Type) | Khóa (Key) | Ràng buộc (Constraints) | Mô tả chi tiết |
| :---- | :---- | :---- | :---- | :---- |
| **UserId** | INT | **PK** (Primary Key) | IDENTITY(1,1), NOT NULL | Mã định danh nhân viên (Tự tăng) |
| Username | NVARCHAR(50) | \- | NOT NULL, UNIQUE | Tên tài khoản đăng nhập (VD: cashier01) |
| PasswordHash | NVARCHAR(MAX) | \- | NOT NULL | Mật khẩu đã mã hóa |
| FullName | NVARCHAR(100) | \- | NOT NULL | Họ và tên nhân viên |
| Role | NVARCHAR(50) | \- | NOT NULL | Phân quyền (Admin, Cashier, Warehouse) |
| IsActive | BIT | \- | DEFAULT (1) | Trạng thái hoạt động (1: Hoạt động, 0: Khóa) |

### **2.2. Table: Categories (Quản lý Nhóm hàng)** 

| Tên Field (Column) | Kiểu dữ liệu (Data Type) | Khóa (Key) | Ràng buộc (Constraints) | Mô tả chi tiết |
| :---- | :---- | :---- | :---- | :---- |
| **CategoryId** | INT | **PK** | IDENTITY(1,1), NOT NULL | Mã nhóm hàng (Tự tăng) |
| CategoryName | NVARCHAR(100) | \- | NOT NULL, UNIQUE | Tên nhóm hàng (VD: Đồ uống, Bánh kẹo) |
| Description | NVARCHAR(255) | \- | NULL | Mô tả chi tiết nhóm hàng |

### **2.3. Table: Products (Quản lý Hàng hóa & Tồn kho)** 

| Tên Field (Column) | Kiểu dữ liệu (Data Type) | Khóa (Key) | Ràng buộc (Constraints) | Mô tả chi tiết |
| :---- | :---- | :---- | :---- | :---- |
| **ProductId** | INT | **PK** | IDENTITY(1,1), NOT NULL | Mã sản phẩm (Tự tăng) |
| Barcode | VARCHAR(50) | \- | NOT NULL, UNIQUE | Mã vạch quét sản phẩm (VD: 893456789001\) |
| ProductName | NVARCHAR(150) | \- | NOT NULL | Tên sản phẩm hàng hóa |
| **CategoryId** | INT | **FK** (Foreign Key) | NOT NULL (Tham chiếu Categories.CategoryId) | Thuộc nhóm hàng nào |
| CostPrice | DECIMAL(18,2) | \- | NOT NULL, CHECK (CostPrice \>= 0\) | Giá nhập kho |
| SellingPrice | DECIMAL(18,2) | \- | NOT NULL, CHECK (SellingPrice \>= 0\) | Giá bán lẻ |
| StockQuantity | INT | \- | NOT NULL, CHECK (StockQuantity \>= 0\) | Số lượng tồn kho hiện tại |
| Unit | NVARCHAR(20) | \- | NOT NULL | Đơn vị tính (Gói, Hộp, Chai, Lon...) |

### **2.4. Table: Customers (Quản lý Khách hàng thân thiết)** 

| Tên Field (Column) | Kiểu dữ liệu (Data Type) | Khóa (Key) | Ràng buộc (Constraints) | Mô tả chi tiết |
| :---- | :---- | :---- | :---- | :---- |
| **CustomerId** | INT | **PK** | IDENTITY(1,1), NOT NULL | Mã khách hàng (Tự tăng) |
| CustomerName | NVARCHAR(100) | \- | NOT NULL | Họ và tên khách hàng |
| PhoneNumber | VARCHAR(15) | \- | NOT NULL, UNIQUE | Số điện thoại liên hệ |
| Address | NVARCHAR(200) | \- | NULL | Địa chỉ khách hàng |
| RewardPoints | INT | \- | DEFAULT (0) | Điểm tích lũy khi mua hàng |
| MembershipRank | NVARCHAR(50) | \- | DEFAULT ('Chuẩn') | Hạng thẻ (Chuẩn, Bạc, Vàng, Bạch Kim) |

### **2.5. Table: Orders (Quản lý Hóa đơn bán hàng)** 

| Tên Field (Column) | Kiểu dữ liệu (Data Type) | Khóa (Key) | Ràng buộc (Constraints) | Mô tả chi tiết |
| :---- | :---- | :---- | :---- | :---- |
| **OrderId** | INT | **PK** | IDENTITY(1,1), NOT NULL | Mã hóa đơn (Tự tăng) |
| OrderCode | VARCHAR(50) | \- | NOT NULL, UNIQUE | Mã hóa đơn hiển thị (VD: HD-20260607-001) |
| CreatedDate | DATETIME | \- | DEFAULT (GETDATE()) | Thời điểm lập hóa đơn |
| CashierUsername | NVARCHAR(50) | \- | NOT NULL | Tên nhân viên thu ngân lập đơn |
| **CustomerId** | INT | **FK** | NOT NULL (Tham chiếu Customers.CustomerId) | Khách hàng mua hàng |
| TotalItems | INT | \- | NOT NULL | Tổng số lượng sản phẩm trong đơn |
| FinalAmount | DECIMAL(18,2) | \- | NOT NULL | Tổng tiền thanh toán cuối cùng |
| RewardPoints | INT | \- | DEFAULT (0) | Số điểm thưởng nhận được từ đơn này |

### **2.6. Table: OrderDetails (Chi tiết Hóa đơn bán hàng)** 

| Tên Field (Column) | Kiểu dữ liệu (Data Type) | Khóa (Key) | Ràng buộc (Constraints) | Mô tả chi tiết |
| :---- | :---- | :---- | :---- | :---- |
| **OrderDetailId** | INT | **PK** | IDENTITY(1,1), NOT NULL | Mã chi tiết hóa đơn (Tự tăng) |
| **OrderId** | INT | **FK** | NOT NULL (Tham chiếu Orders.OrderId) | Thuộc hóa đơn nào |
| **ProductId** | INT | **FK** | NOT NULL (Tham chiếu Products.ProductId) | Sản phẩm mua trong đơn |
| Quantity | INT | \- | NOT NULL, CHECK (Quantity \> 0\) | Số lượng mua |
| UnitPrice | DECIMAL(18,2) | \- | NOT NULL | Giá bán tại thời điểm mua |
| LineTotal | DECIMAL(18,2) | \- | NOT NULL | Thành tiền (Quantity \* UnitPrice) |

## **3\. Kết luận**

Mô hình CSDL 6 bảng trên được thiết kế tối ưu riêng cho đối tượng sinh viên Cao đẳng CNTT: đủ độ phức tạp để áp dụng đồng thời cả **EF Core** (quản lý CRUD danh mục, sản phẩm, khách hàng) và **ADO.NET Transaction** (xử lý nghiệp vụ thanh toán trừ kho tại quầy POS), nhưng vẫn gọn gàng để sinh viên dễ dàng hoàn thành báo cáo đồ án đúng tiến độ .