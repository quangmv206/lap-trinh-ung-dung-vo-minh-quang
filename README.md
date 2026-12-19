# Mini-SuperMarket-VoMinhQuang

## 1. Giới thiệu

Đồ án thực hành **Thiết kế và Lập trình Phần mềm Quản lý Kho hàng và Bán hàng đa tầng – Bách hóa Gia đình Bà Tư** (môn Lập trình ứng dụng .NET Core) – Đã hoàn thành **Buổi 1, Buổi 2, Buổi 3 & Buổi 4**.

Solution gồm 2 project hoạt động theo mô hình Client – Server có bảo mật **JWT (JSON Web Token)**, phân quyền 3 vai trò (**Admin** / **Cashier** / **Warehouse**), lưu trữ bền vững trên **Microsoft SQL Server** bằng **Entity Framework Core Code-First** và giao diện WinForms theo kiến trúc **Single-Form Shell**:

- **MiniSupermarket.API**: Backend ASP.NET Core Web API (.NET 8), sử dụng **EF Core Code-First** & **Migrations** kết nối **SQL Server** (`SupermarketDbContext` với đủ 6 thực thể chuẩn hóa 3NF: `Users`, `Categories`, `Products`, `Customers`, `Orders`, `OrderDetails`, nạp sẵn $\ge 15$ bản ghi/bảng), xác thực JWT theo bảng `Users` (`AuthController`), cung cấp API CRUD/Tìm kiếm/POS Checkout/Báo cáo nhanh (`CategoriesController`, `ProductsController`, `CustomersController`, `UsersController`, `OrdersController`, `RolesController`).
- **MiniSupermarket.WinForms**: Frontend Windows Forms theo kiến trúc **Single-Form Shell** (`FormMainShell`: Left Sidebar + Top Header + Dynamic Main Content), khởi chạy với `FormLogin`, tự động phân quyền giao diện và điều hướng màn hình mặc định theo vai trò **Admin / Cashier / Warehouse**, bảo vệ phân quyền hai lớp (ẩn nút Sidebar + chặn tại Action).

## 2. Công nghệ sử dụng

- Ngôn ngữ: C#
- Framework: .NET 8.0
- Cơ sở dữ liệu & ORM: Microsoft SQL Server LocalDB (`VoMinhQuang_BachHoaBaTuDb`), **Entity Framework Core 8.0.11** (`SqlServer`, `Tools`, `Design`), Code-First Migrations, Data Seeding (6 bảng $\ge 15$ dòng/bảng)
- Backend: ASP.NET Core Web API, `Microsoft.AspNetCore.Authentication.JwtBearer`, `System.IdentityModel.Tokens.Jwt`, Data Annotations, Swagger UI (Swashbuckle có cấu hình Bearer Auth)
- Frontend: Windows Forms (`Single-Form Shell`), `System.Net.Http.Json` (`HttpClient` + `Bearer Token`)
- Công cụ: Visual Studio 2022, SQL Server Object Explorer / SSMS, Git/GitHub

## 3. Cấu trúc Solution & Các phân hệ đã hoàn thành

```text
Mini-SuperMarket-VoMinhQuang/
├── WebApplication1/ (MiniSupermarket.API)     # Dự án Backend Web API
│   ├── Data/
│   │   └── SupermarketDbContext.cs             # DbContext & Seed Data toàn diện 6 bảng (>=15 dòng/bảng)
│   ├── Migrations/                             # EF Core Migrations đồng bộ 6 bảng SQL Server
│   ├── Models/
│   │   ├── User.cs                             # Tài khoản nhân viên & phân quyền
│   │   ├── Category.cs                         # Nhóm hàng hóa (1-N Product)
│   │   ├── Product.cs                          # Sản phẩm, giá bán, tồn kho, IsLowStock
│   │   ├── Customer.cs                         # Khách hàng thân thiết & điểm thưởng
│   │   ├── Order.cs                            # Hóa đơn bán lẻ tại quầy POS
│   │   ├── OrderDetail.cs                      # Chi tiết hóa đơn (SL, đơn giá, thành tiền)
│   │   └── Role.cs                             # Vai trò nhân sự
│   ├── Controllers/
│   │   ├── AuthController.cs                   # Đăng nhập JWT đối chiếu bảng Users SQL Server
│   │   ├── CategoriesController.cs             # API CRUD Nhóm hàng (Admin, Warehouse thêm/sửa; Admin xóa)
│   │   ├── ProductsController.cs               # API CRUD, tìm kiếm, tra cứu Barcode, with-category
│   │   ├── CustomersController.cs              # API CRUD, tìm kiếm, tra cứu SĐT khách hàng
│   │   ├── UsersController.cs                  # API Quản trị tài khoản (Tạo mới, Reset MK, Khóa/Mở)
│   │   ├── OrdersController.cs                 # API Thanh toán POS (Transaction trừ kho) & Báo cáo nhanh
│   │   └── RolesController.cs                  # API Quản lý vai trò nhân sự
│   ├── appsettings.json                        # Cấu hình ConnectionStrings & JwtSettings:Secret
│   └── Program.cs                              # Đăng ký DbContext (DI), JwtBearer & Swagger Bearer
├── MiniSupermarket.WinForms/                   # Dự án Frontend Windows Forms
│   ├── SessionManager.cs                       # Lưu JwtToken, CurrentRole, CurrentUsername & ApiClientService
│   ├── FormLogin.cs                            # Giao diện Đăng nhập hệ thống
│   ├── FormMainShell.cs                        # Khung Shell trung tâm (Sidebar + Top Header + panelMainContent)
│   ├── FormPOS.cs                              # Form con động: Quầy bán hàng POS (Quét Barcode, tích điểm, thanh toán)
│   ├── FormCategoryManagement.cs               # Form con động: Quản lý Danh mục nhóm hàng
│   ├── FormProductManagement.cs                # Form con động: Quản lý Sản phẩm & Kho hàng đa tầng
│   ├── FormCustomerManagement.cs               # Form con động: Quản lý Khách hàng thân thiết
│   ├── FormQuickReport.cs                      # Form con động: Báo cáo doanh thu nhanh & 3 thẻ KPI (Admin)
│   ├── FormUserManagement.cs                   # Form con động: Quản trị Tài khoản & Phân quyền (Admin)
│   └── Program.cs                              # Điểm khởi chạy ứng dụng (FormLogin)
└── README.md                                   # Tài liệu mô tả dự án
```

## 4. Kiến trúc FormMainShell & Bảng phân quyền 3 vai trò (Buổi 4)

### Kiến trúc Single-Form Shell (`FormMainShell.cs`)

- **Left Sidebar (`panelSidebar`)**: Chứa logo *Bách hóa Bà Tư*, 6 nút điều hướng (`btnPOS`, `btnCategory`, `btnProduct`, `btnCustomer`, `btnReports`, `btnUserManage`) và nút `btnLogout` ở đáy. Tự động tô màu nổi bật nút đang chọn (`HighlightActiveButton`) và sắp xếp gọn các nút theo quyền.
- **Top Header (`panelTopHeader`)**: Hiển thị tiêu đề màn hình đang mở (`lblTitle`) và thông tin nhân viên đăng nhập (`lblUserInfo`).
- **Dynamic Workspace (`panelMainContent`)**: Nhúng động các Form con (`TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill`), tự động đóng Form cũ trước khi mở Form mới.
- **Phân quyền hai lớp (Defense-in-Depth)**: Vừa ẩn nút chức năng trên `panelSidebar` (`ApplyRolePermissions`), vừa kiểm tra lại `SessionManager.CurrentRole` trực tiếp ở sự kiện nhấn nút (`btnReports_Click`, `btnUserManage_Click`, v.v.).

### Bảng phân quyền 3 vai trò (Admin / Cashier / Warehouse)

| Vai trò (`Role`) | Màn hình mặc định khi đăng nhập | Các Form được cấp phép mở | Chức năng bị chặn |
| :--- | :--- | :--- | :--- |
| `Admin` | `FormCategoryManagement` | `FormPOS`, `FormCategoryManagement`, `FormProductManagement`, `FormCustomerManagement`, `FormQuickReport`, `FormUserManagement` | Không bị chặn (Toàn quyền hệ thống) |
| `Cashier` | `FormPOS` | `FormPOS`, `FormCustomerManagement` | Quản lý kho, Danh mục, Sửa/Xóa sản phẩm, Báo cáo doanh thu, Quản trị tài khoản |
| `Warehouse` | `FormProductManagement` | `FormProductManagement`, `FormCategoryManagement` | Bán hàng POS, Quản lý khách hàng, Báo cáo doanh thu, Quản trị tài khoản, Xóa danh mục |

### Bộ 15 tài khoản kiểm thử (Mật khẩu mặc định: `123456`)

| STT | Username | Vai trò | Phạm vi kiểm thử |
| :--- | :--- | :--- | :--- |
| 1–2, 12, 15 | `admin01`, `admin02`, `admin_backup`, `supervisor` | `Admin` | Mở đủ 6 nút Sidebar, xem `FormQuickReport` & `FormUserManagement` |
| 3–7, 13 | `cashier01` .. `cashier06` | `Cashier` | Mở `FormPOS` mặc định; Sidebar chỉ hiện `POS` & `Khách hàng` |
| 8–11, 14 | `ware01` .. `ware05` | `Warehouse` | Mở `FormProductManagement` mặc định; Sidebar chỉ hiện `Danh mục` & `Sản phẩm` |

*(Các tài khoản tương thích từ Buổi 2 gồm `admin`/`123456` và `cashier`/`123456` vẫn hoạt động bình thường).*

## 5. Hướng dẫn chạy & Kiểm thử dự án

1. Mở tệp `Mini-SuperMarket-VoMinhQuang.sln` bằng Visual Studio.
2. Chuột phải vào **Solution** → **Properties** → **Startup Project** → chọn **Multiple startup projects**: đặt `MiniSupermarket.API` và `MiniSupermarket.WinForms` thành **Start** (`MiniSupermarket.API` ở trên).
3. Nhấn **F5** để chạy đồng thời API (`https://localhost:7251/swagger`) và ứng dụng WinForms (`FormLogin`).
4. Kiểm tra lần lượt đăng nhập với `admin01`, `cashier01`, `ware01` (mật khẩu `123456`), thao tác quét mã vạch ở `FormPOS` (ví dụ `893456789001`), kiểm tra `FormQuickReport` và nhấn **Đăng xuất** để quay lại `FormLogin`.

## 6. Tác giả

- **Họ tên sinh viên:** Võ Minh Quang
- **Mã sinh viên:** 2124110166
- **Lớp học phần:** CCQ2411E
