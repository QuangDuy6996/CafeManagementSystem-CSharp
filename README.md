# Hệ Thống Quản Lý Quán Cà Phê (Cafe Management System)

Đồ án môn **Ngôn ngữ lập trình C#** — Ngành Công nghệ thông tin (Đại học Sài Gòn).  
Giảng viên hướng dẫn: **TS. Đỗ Như Tài**.

## 1. Kiến trúc & Công nghệ sử dụng
- **Ngôn ngữ & Nền tảng:** C# / .NET 8.0 LTS.
- **Phân hệ Quản trị Desktop:** Windows Forms (`CafeManagement.Desktop`) — đăng nhập, phân quyền Admin/Staff, CRUD Danh mục/Sản phẩm/Bàn/Nhân viên, xử lý đơn hàng đồng bộ từ Web, thống kê doanh thu & xuất CSV.
- **Phân hệ Người dùng Web:** ASP.NET Core MVC (`CafeManagement.Web`) — giao diện Responsive (Bootstrap 5), trang chủ, thực đơn theo danh mục, tìm kiếm, chi tiết món, giỏ hàng Session, đặt hàng & tra cứu mã đơn.
- **Tầng Nghiệp vụ & Dữ liệu dùng chung:** `CafeManagement.Core`, `CafeManagement.Data` (Entity Framework Core 8 + Generic Repository + Unit of Work), `CafeManagement.Business` (Service Layer + Dependency Injection).
- **Cơ sở dữ liệu:** Microsoft SQL Server (`CafeManagementDB` đạt chuẩn 3NF, 7 bảng dùng chung cho cả Web và Desktop).
- **Kiểm thử đơn vị:** xUnit (`CafeManagement.Tests`).

## 2. Phần mềm cần cài đặt
1. **Visual Studio 2022** (bản Community 17.8 trở lên) với 2 workload:
   - *ASP.NET and web development*
   - *.NET desktop development*
2. **.NET 8.0 SDK**.
3. **Microsoft SQL Server 2019 / 2022** (Express hoặc Developer) hoặc **SQL Server LocalDB** đi kèm Visual Studio, kèm **SQL Server Management Studio (SSMS)**.

## 3. Hướng dẫn cài đặt & chạy chương trình
### Bước 1: Tạo Cơ sở dữ liệu SQL Server
1. Mở **SSMS** và kết nối tới SQL Server (hoặc `(localdb)\MSSQLLocalDB`).
2. Mở file `Database/CafeManagement_SQLServer.sql` và nhấn **Execute (F5)** để tạo CSDL `CafeManagementDB` cùng dữ liệu mẫu, View và Stored Procedures.

### Bước 2: Cấu hình chuỗi kết nối
Kiểm tra `ConnectionStrings:DefaultConnection` trong **cả 2 file** sau để đảm bảo Web và Desktop trỏ cùng 1 máy chủ SQL Server:
- `src/CafeManagement.Web/appsettings.json`
- `src/CafeManagement.Desktop/appsettings.json`

Ví dụ nếu dùng SQL Server Express:
```json
"DefaultConnection": "Server=.\\SQLEXPRESS;Database=CafeManagementDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True"
```

### Bước 3: Mở Solution và Chạy đồng thời Web + Desktop
1. Mở file `CafeManagement.sln` bằng Visual Studio 2022.
2. Nhấn chuột phải vào Solution -> **Restore NuGet Packages**, sau đó **Build Solution (`Ctrl+Shift+B`)**.
3. Để demo sự đồng bộ dữ liệu: chuột phải vào Solution -> **Configure Startup Projects** -> chọn **Multiple startup projects** -> đặt `CafeManagement.Web` và `CafeManagement.Desktop` ở trạng thái **Start**.
4. Nhấn **F5** để chạy song song cả hai ứng dụng.

### Bước 4: Chạy Unit Tests
Trong Visual Studio, mở **Test -> Test Explorer** -> nhấn **Run All Tests** (hoặc chạy `dotnet test` trong PowerShell).

## 4. Tài khoản đăng nhập mẫu (Ứng dụng Desktop)
| Vai trò | Tên đăng nhập | Mật khẩu | Quyền hạn |
| :--- | :--- | :--- | :--- |
| Admin | `admin` | `Admin@123` | Toàn quyền (Đơn hàng, Sản phẩm, Danh mục, Bàn, Nhân viên, Báo cáo) |
| Staff | `nhanvien01` | `Staff@123` | Xử lý Đơn hàng, xem/cập nhật Sản phẩm và Bàn |

## 5. Xử lý một số lỗi phổ biến
- **Lỗi `A network-related or instance-specific error occurred`**: Kiểm tra dịch vụ SQL Server đang chạy trong *SQL Server Configuration Manager* và sửa tên `Server=` trong `appsettings.json`.
- **Lỗi chứng chỉ SSL SQL Server**: Đảm bảo chuỗi kết nối có `TrustServerCertificate=True`.
- **Lỗi không thấy gói NuGet**: Kiểm tra kết nối Internet và chạy `dotnet restore` tại thư mục gốc Solution.
