# Mini-SuperMarket-VoMinhQuang

## 1. Giới thiệu

Đồ án thực hành **Hệ thống Quản lý Bán lẻ & Tồn kho Siêu thị Mini (MiniSupermarket System)** – Buổi thực hành 1, môn Lập trình ứng dụng .NET Core.

Solution gồm 2 project hoạt động theo mô hình Client – Server:

- **MiniSupermarket.API**: Backend ASP.NET Core Web API, cung cấp các chức năng CRUD & Tìm kiếm, dữ liệu lưu tạm trên bộ nhớ (In-Memory).
- **MiniSupermarket.WinForms**: Frontend Windows Forms, gọi API thông qua `HttpClient` và hiển thị dữ liệu lên `DataGridView`.

## 2. Công nghệ sử dụng

- Ngôn ngữ: C#
- Framework: .NET 8.0
- Backend: ASP.NET Core Web API, Swagger UI (Swashbuckle)
- Frontend: Windows Forms, `System.Net.Http.Json` (`HttpClient`)
- Công cụ: Visual Studio 2022, Git/GitHub

## 3. Cấu trúc Solution & Các phân hệ đã hoàn thành

```text
Mini-SuperMarket-VoMinhQuang/
├── MiniSupermarket.API/                  # Dự án Backend Web API
│   ├── Models/
│   │   ├── Category.cs                   # Thực thể Nhóm hàng
│   │   └── Customer.cs                   # Thực thể Khách hàng thân thiết
│   ├── Controllers/
│   │   ├── CategoriesController.cs       # API CRUD & Tìm kiếm Nhóm hàng
│   │   └── CustomersController.cs        # API CRUD, Tìm kiếm & Kiểm tra trùng SĐT
│   └── Program.cs                        # Cấu hình dịch vụ & Swagger UI
├── MiniSupermarket.WinForms/             # Dự án Frontend Windows Forms
│   ├── FormCategoryManagement.cs         # Giao diện Quản lý Nhóm hàng (CRUD & Search)
│   └── FormCustomerManagement.cs         # Giao diện Quản lý Khách hàng (CRUD & Search)
└── README.md                             # Tài liệu mô tả dự án
```

## 4. Hướng dẫn chạy & Kiểm thử dự án

**Cách chạy đồng thời cả 2 Project trên Visual Studio:**

1. Mở tệp `.sln` bằng Visual Studio.
2. Nhấp chuột phải vào **Solution** (trên cùng) → chọn **Properties**.
3. Chọn **Startup Project** → tích chọn **Multiple startup projects**.
4. Thiết lập cột **Action** cho cả 2 project thành **Start**:
   - `MiniSupermarket.API` → Start
   - `MiniSupermarket.WinForms` → Start
5. Nhấn **Apply**, **OK**, sau đó nhấn **F5** để khởi chạy đồng thời Web API (Swagger UI) và giao diện WinForms.

> **Lưu ý:** Đảm bảo số cổng (Port) trong `BaseAddress` (ví dụ: `https://localhost:7251/api/`) tại `FormCategoryManagement.cs` và `FormCustomerManagement.cs` khớp với cổng mà Web API đang chạy (xem trong `Properties/launchSettings.json` của `MiniSupermarket.API`).

## 5. Tác giả

- **Họ tên sinh viên:** Võ Minh Quang
- **Mã sinh viên:** 2124110166
- **Lớp học phần:** CCQ2411E
