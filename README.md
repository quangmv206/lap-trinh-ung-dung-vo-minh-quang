# Mini-SuperMarket-VoMinhQuang

## 1. Giới thiệu

Đồ án thực hành **Thiết kế và Lập trình Phần mềm Quản lý Kho hàng và Bán hàng đa tầng – Bách hóa Gia đình Bà Tư** (môn Lập trình ứng dụng .NET Core) – Đã hoàn thành **Buổi 1, Buổi 2 & Buổi 3**.

Solution gồm 2 project hoạt động theo mô hình Client – Server có bảo mật **JWT (JSON Web Token)**, phân quyền theo vai trò (**Admin** / **Cashier**) và lưu trữ dữ liệu bền vững trên **Microsoft SQL Server** bằng **Entity Framework Core Code-First**:

- **MiniSupermarket.API**: Backend ASP.NET Core Web API (.NET 8), tích hợp **EF Core Code-First** & **Migrations** kết nối **SQL Server** (`SupermarketDbContext`), cung cấp API xác thực JWT (`AuthController`), các chức năng CRUD & Tìm kiếm bất đồng bộ (`async/await`, LINQ) cho `Categories` (nạp sẵn **15 danh mục** phù hợp đề tài Bách hóa Gia đình Bà Tư) và `Customers` (nạp sẵn 3 khách hàng mẫu), kèm thực thể `Products` liên kết khóa ngoại 1-N với `Categories`.
- **MiniSupermarket.WinForms**: Frontend Windows Forms, khởi chạy với màn hình đăng nhập (`FormLogin`), lưu phiên làm việc tại `SessionManager`, gọi API có đính kèm `Bearer Token` thông qua `HttpClient` và đồng bộ dữ liệu trực tiếp với SQL Server.

## 2. Công nghệ sử dụng

- Ngôn ngữ: C#
- Framework: .NET 8.0
- Cơ sở dữ liệu & ORM: Microsoft SQL Server (LocalDB / SQLEXPRESS), **Entity Framework Core 8.0.11** (`SqlServer`, `Tools`, `Design`), Code-First Migrations, Data Seeding
- Backend: ASP.NET Core Web API, `Microsoft.AspNetCore.Authentication.JwtBearer`, `System.IdentityModel.Tokens.Jwt`, Data Annotations, Swagger UI (Swashbuckle có cấu hình Bearer Auth)
- Frontend: Windows Forms, `System.Net.Http.Json` (`HttpClient` + `Bearer Token`)
- Công cụ: Visual Studio 2022, SSMS, Git/GitHub

## 3. Cấu trúc Solution & Các phân hệ đã hoàn thành

```text
Mini-SuperMarket-VoMinhQuang/
├── WebApplication1/ (MiniSupermarket.API)   # Dự án Backend Web API
│   ├── Data/
│   │   └── SupermarketDbContext.cs           # DbContext & Data Seeding (15 Categories, 3 Customers)
│   ├── Migrations/                           # Mã EF Core Migrations sinh bảng SQL Server
│   ├── Models/
│   │   ├── Category.cs                       # Thực thể Nhóm hàng (ánh xạ bảng Categories, quan hệ 1-N Product)
│   │   ├── Product.cs                        # Thực thể Sản phẩm (ánh xạ bảng Products, FK CategoryId)
│   │   ├── Customer.cs                       # Thực thể Khách hàng (ánh xạ bảng Customers)
│   │   └── Role.cs                           # Thực thể Vai trò nhân sự (Id, RoleName, Description)
│   ├── Controllers/
│   │   ├── AuthController.cs                 # API Đăng nhập & cấp phát JWT Token (/api/auth/login)
│   │   ├── CategoriesController.cs           # API CRUD Nhóm hàng dùng EF Core async/await
│   │   ├── CustomersController.cs            # API CRUD Khách hàng dùng EF Core async/await + Phân quyền Admin/Cashier
│   │   └── RolesController.cs                # API CRUD Vai trò nhân sự (Phân quyền Admin)
│   ├── appsettings.json                      # Cấu hình ConnectionStrings & JwtSettings:Secret
│   └── Program.cs                            # Đăng ký DbContext (DI), JwtBearer & Swagger Bearer
├── MiniSupermarket.WinForms/                 # Dự án Frontend Windows Forms
│   ├── SessionManager.cs                     # Lưu JwtToken, CurrentRole & ApiClientService
│   ├── FormLogin.cs                          # Giao diện Đăng nhập hệ thống
│   ├── FormMain.cs                           # Menu chính (mở Categories, Customers, Roles & Đăng xuất)
│   ├── FormCategoryManagement.cs             # Quản lý Nhóm hàng (gắn Bearer Token, đồng bộ SQL Server)
│   ├── FormCustomerManagement.cs             # Quản lý Khách hàng (gắn Token, khóa nút Xóa với Cashier, đồng bộ SQL Server)
│   ├── FormRoleManagement.cs                 # Quản lý Vai trò nhân sự (gắn Token & phân quyền Admin)
│   └── Program.cs                            # Điểm khởi chạy ứng dụng (FormLogin)
└── README.md                                 # Tài liệu mô tả dự án
```

## 4. Hướng dẫn chạy & Kiểm thử dự án

**Cách chạy đồng thời cả 2 Project trên Visual Studio:**

1. Mở tệp `Mini-SuperMarket-VoMinhQuang.sln` bằng Visual Studio.
2. Nhấp chuột phải vào **Solution** (trên cùng) → chọn **Properties**.
3. Chọn **Startup Project** → tích chọn **Multiple startup projects**.
4. Thiết lập cột **Action** cho cả 2 project thành **Start** (đặt `MiniSupermarket.API` lên trên):
   - `MiniSupermarket.API` → Start
   - `MiniSupermarket.WinForms` → Start
5. Nhấn **Apply**, **OK**, sau đó nhấn **F5** để khởi chạy đồng thời Web API (Swagger UI tại `https://localhost:7251/swagger`) và giao diện WinForms (`FormLogin`).

### Tài khoản kiểm thử (Buổi 2 - JWT & Phân quyền)

| Tài khoản | Mật khẩu | Vai trò (`Role`) | Quyền hạn |
| :--- | :--- | :--- | :--- |
| `admin` | `123456` | `Admin` | Toàn quyền trên Categories, Customers, Roles và `/api/categories/admin-dashboard` |
| `cashier` | `123456` | `Cashier` | Xem/Thêm/Sửa/Tìm kiếm Customers & Categories, `/api/categories/staff-pos`; bị chặn Xóa Customer (`403 Forbidden`) và bị khóa nút Xóa trên WinForms |

> **Lưu ý:** Đảm bảo số cổng (Port) trong `ApiClientService.ApiBaseUrl` (`https://localhost:7251/api/`) tại `SessionManager.cs` khớp với cổng HTTPS mà `MiniSupermarket.API` đang chạy (xem trong `Properties/launchSettings.json`).

### Tích hợp SQL Server & EF Core Code-First (Buổi 3)

- **Chuỗi kết nối (`WebApplication1/appsettings.json`):** Mặc định sử dụng SQL Server LocalDB (`Server=(localdb)\MSSQLLocalDB;Database=VoMinhQuang_BachHoaBaTuDb;Trusted_Connection=True;TrustServerCertificate=True;`). Nếu chạy trên máy phòng thực hành dùng tài khoản `sa`, đổi `DefaultConnection` sang `Server=.;Database=VoMinhQuang_BachHoaBaTuDb;User Id=sa;Password=123456;MultipleActiveResultSets=true;TrustServerCertificate=True`.
- **Cập nhật CSDL:** Chạy `Update-Database` trong Package Manager Console (hoặc `dotnet ef database update` trong thư mục `WebApplication1`) để tự động tạo các bảng `Categories`, `Products`, `Customers` cùng **15 danh mục hàng hóa** đặc thù cho **Bách hóa Gia đình Bà Tư** và **3 khách hàng mẫu**.

## 5. Tác giả

- **Họ tên sinh viên:** Võ Minh Quang
- **Mã sinh viên:** 2124110166
- **Lớp học phần:** CCQ2411E
