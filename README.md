# Hệ thống Quản Lý Nhân Viên (ASP.NET Core MVC + EF Core + SQL Server)

Ứng dụng web quản lý nhân sự, phòng ban, chức vụ, chấm công – tự động tính lương và quản lý tài khoản/phân quyền (`Admin` / `User`) xây dựng trên **ASP.NET Core MVC (.NET 8)**, **Entity Framework Core 8 (Code First)**, **SQL Server** và giao diện **Bootstrap 5 (ArchitectUI responsive)**.

---

## 1. Yêu cầu môi trường (cho thành viên chạy trên máy cá nhân)

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Microsoft SQL Server (mặc định đang cấu hình instance `.\SQLEXPRESS`)
- Công cụ EF Core CLI phiên bản 8:
  ```powershell
  dotnet tool install --global dotnet-ef --version 8.*
  ```

---

## 2. Hướng dẫn cài đặt & chạy nhanh

1. **Kiểm tra chuỗi kết nối SQL Server** trong `QuanLyNhanVien/appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=.\\SQLEXPRESS;Database=QuanLyNhanVienDB;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```
   *(Sửa `Server=.\\SQLEXPRESS` nếu máy bạn dùng instance khác, ví dụ `Server=.;` hoặc `(localdb)\\MSSQLLocalDB`.)*

2. **Tạo Database & nạp dữ liệu mẫu** (chọn 1 trong 2 cách):
   - **Cách A — Dùng EF Core Migration** (chạy từ thư mục `QuanLyNhanVien/QuanLyNhanVien`):
     ```powershell
     dotnet ef database update
     ```
   - **Cách B — Chạy trực tiếp file SQL trong SSMS**:
     Mở file [database/QuanLyNhanVienDB.sql](database/QuanLyNhanVienDB.sql) trong SQL Server Management Studio (SSMS) và nhấn **F5** (tự tạo database `QuanLyNhanVienDB`, 5 bảng chuẩn 3NF, khóa ngoại, dữ liệu mẫu và đồng bộ lịch sử migration).

3. **Chạy ứng dụng Web**:
   ```powershell
   dotnet run --launch-profile https
   ```
   Truy cập trình duyệt tại:
   - `https://localhost:7270`
   - `http://localhost:5146`

4. **Chạy ở chế độ cửa sổ Desktop App Mode (Windows)**:
   - Chạy `CreateDesktopShortcut.ps1` để tạo shortcut **Quan Ly Nhan Vien** ngoài Desktop, sau đó click đúp để mở như phần mềm desktop độc lập.

---

## 3. Tài khoản mặc định (Data Seeding)

| Vai trò | Tên đăng nhập | Mật khẩu | Quyền hạn |
| :--- | :--- | :--- | :--- |
| Quản trị viên | `admin` | `123456` | Toàn quyền quản lý Phòng ban, Chức vụ, Nhân viên, Chấm công & Lương, Tài khoản & Phân quyền |

> Từ tài khoản `admin`, bạn có thể vào mục **Tài khoản & Phân quyền** để cấp thêm tài khoản `User` cho nhân viên khác và kiểm thử chức năng phân quyền.
