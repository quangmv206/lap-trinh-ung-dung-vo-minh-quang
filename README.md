# Mini-SuperMarket-VoMinhQuang

## 1. Giới thiệu

Đồ án thực hành **Hệ thống Quản lý Bán lẻ & Tồn kho Siêu thị Mini (MiniSupermarket System)** – Hoàn thành **Buổi 1 & Buổi 2**, môn Lập trình ứng dụng .NET Core.

Solution gồm 2 project hoạt động theo mô hình Client – Server có bảo mật **JWT (JSON Web Token)** và phân quyền theo vai trò (**Admin** / **Cashier**):

- **MiniSupermarket.API**: Backend ASP.NET Core Web API (.NET 8), cung cấp API xác thực JWT (`AuthController`), các chức năng CRUD & Tìm kiếm được bảo vệ bằng `[Authorize]` và kiểm tra dữ liệu đầu vào bằng **Data Annotations**, dữ liệu lưu tạm trên bộ nhớ (In-Memory).
- **MiniSupermarket.WinForms**: Frontend Windows Forms, khởi chạy với màn hình đăng nhập (`FormLogin`), lưu phiên làm việc tại `SessionManager`, gọi API có đính kèm `Bearer Token` thông qua `HttpClient` và phân quyền giao diện theo vai trò người dùng.

## 2. Công nghệ sử dụng

- Ngôn ngữ: C#
- Framework: .NET 8.0
- Backend: ASP.NET Core Web API, `Microsoft.AspNetCore.Authentication.JwtBearer`, `System.IdentityModel.Tokens.Jwt`, Data Annotations, Swagger UI (Swashbuckle có cấu hình Bearer Auth)
- Frontend: Windows Forms, `System.Net.Http.Json` (`HttpClient` + `Bearer Token`)
- Công cụ: Visual Studio 2022, Git/GitHub

## 3. Cấu trúc Solution & Các phân hệ đã hoàn thành

```text
Mini-SuperMarket-VoMinhQuang/
├── WebApplication1/ (MiniSupermarket.API)   # Dự án Backend Web API
│   ├── Models/
│   │   ├── Category.cs                       # Thực thể Nhóm hàng (có Data Annotations)
│   │   ├── Customer.cs                       # Thực thể Khách hàng (có Data Annotations)
│   │   └── Role.cs                           # Thực thể Vai trò nhân sự (Id, RoleName, Description)
│   ├── Controllers/
│   │   ├── AuthController.cs                 # API Đăng nhập & cấp phát JWT Token (/api/auth/login)
│   │   ├── CategoriesController.cs           # API CRUD Nhóm hàng + /admin-dashboard + /staff-pos
│   │   ├── CustomersController.cs            # API CRUD Khách hàng + Phân quyền Admin/Cashier
│   │   └── RolesController.cs                # API CRUD Vai trò nhân sự (Phân quyền Admin)
│   ├── appsettings.json                      # Cấu hình JwtSettings:Secret
│   └── Program.cs                            # Cấu hình JwtBearer, Middleware & Swagger Bearer
├── MiniSupermarket.WinForms/                 # Dự án Frontend Windows Forms
│   ├── SessionManager.cs                     # Lưu JwtToken, CurrentRole & ApiClientService
│   ├── FormLogin.cs                          # Giao diện Đăng nhập hệ thống
│   ├── FormMain.cs                           # Menu chính (mở Categories, Customers, Roles & Đăng xuất)
│   ├── FormCategoryManagement.cs             # Quản lý Nhóm hàng (gắn Bearer Token)
│   ├── FormCustomerManagement.cs             # Quản lý Khách hàng (gắn Token & khóa nút Xóa với Cashier)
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

## 5. Tác giả

- **Họ tên sinh viên:** Võ Minh Quang
- **Mã sinh viên:** 2124110166
- **Lớp học phần:** CCQ2411E
