# Hệ thống Quản Lý Nhân Viên Đa Nền Tảng (ASP.NET Core MVC + EF Core + SQL Server)

Ứng dụng quản lý nhân sự, phòng ban, chức vụ, chấm công – tự động tính lương và quản lý tài khoản/phân quyền (`Admin` / `User`) xây dựng trên **ASP.NET Core MVC (.NET 8)**, **Entity Framework Core 8 (Code First)**, **SQL Server** và giao diện **Bootstrap 5 (ArchitectUI responsive)**, hỗ trợ vận hành trên cả 3 chế độ **Web**, **Desktop App** và **Mobile**.

---

## 1. Yêu cầu môi trường

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Microsoft SQL Server (mặc định cấu hình instance `.\SQLEXPRESS`) + SQL Server Management Studio (SSMS)
- Trình duyệt Microsoft Edge hoặc Google Chrome (dùng cho chế độ Web và Desktop App)
- *(Tùy chọn – nếu tạo CSDL bằng lệnh EF Core)* Công cụ EF Core CLI phiên bản 8:
  ```powershell
  dotnet tool install --global dotnet-ef --version 8.*
  ```

---

## 2. Hướng dẫn cài đặt & khởi chạy nhanh

### Bước 1: Kiểm tra chuỗi kết nối SQL Server
Mở file `QuanLyNhanVien/appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=QuanLyNhanVienDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```
*(Thay `Server=.\\SQLEXPRESS` nếu máy dùng instance khác, ví dụ `Server=.;` hoặc `(localdb)\\MSSQLLocalDB`.)*

### Bước 2: Khởi tạo Database & nạp dữ liệu mẫu (chọn 1 trong 2 cách)
- **Cách 1 (Khuyên dùng – Chạy file SQL trong SSMS)**:
  Mở file [database/QuanLyNhanVienDB.sql](database/QuanLyNhanVienDB.sql) trong SQL Server Management Studio (SSMS) và nhấn **F5** (tự tạo CSDL `QuanLyNhanVienDB`, 5 bảng chuẩn 3NF, ràng buộc khóa ngoại, dữ liệu mẫu đầy đủ và đồng bộ lịch sử migration).
- **Cách 2 (Dùng EF Core Migration)**:
  Chạy lệnh sau tại thư mục `QuanLyNhanVien`:
  ```powershell
  dotnet ef database update
  ```

### Bước 3: Khởi chạy ứng dụng

- **Chế độ Web (Browser)** — chạy trong thư mục `QuanLyNhanVien`:
  ```powershell
  dotnet run
  ```
  Truy cập trình duyệt tại `http://localhost:5146` (hoặc `https://localhost:7270` nếu chạy `dotnet run --launch-profile https`).

- **Chế độ Desktop App (Windows)**:
  - Nháy đúp file `LaunchDesktopApp.vbs` ở thư mục gốc để mở ứng dụng dưới dạng cửa sổ Desktop độc lập (tự bật server ngầm và tự tắt server khi đóng cửa sổ).
  - Hoặc chạy `CreateDesktopShortcut.ps1` để tạo biểu tượng lối tắt ngoài màn hình Desktop.

- **Chế độ Mobile (Responsive)**:
  - Trên máy tính: mở `http://localhost:5146` -> nhấn `F12` -> bật *Toggle Device Toolbar* (`Ctrl + Shift + M`).
  - Trên điện thoại cùng mạng Wi-Fi: chạy `dotnet run --urls http://0.0.0.0:5146` trong thư mục `QuanLyNhanVien`, sau đó truy cập `http://<IPv4-máy-tính>:5146`.

---

## 3. Tài khoản kiểm thử (có sẵn trong `database/QuanLyNhanVienDB.sql`)

| Vai trò | Tên đăng nhập | Mật khẩu | Nhân viên gắn kết | Quyền hạn |
| :--- | :--- | :--- | :--- | :--- |
| Quản trị viên | `admin` | `123456` | Trần Quang Duy (`MaNV = 1`) | Toàn quyền quản lý Phòng ban, Chức vụ, Nhân viên, Chấm công & Lương, Tài khoản & Phân quyền |
| Nhân viên | `tranhoangdai` | `123456` | Trần Hoàng Đại (`MaNV = 3`) | Xem thông tin công ty, chỉ tra cứu bảng công & lương cá nhân |
| Nhân viên | `tranquangduy` | `123456` | Chu Duy (`MaNV = 2`) | Xem thông tin công ty, chỉ tra cứu bảng công & lương cá nhân |

> Chi tiết hướng dẫn đầy đủ và xử lý lỗi xem trong tài liệu **HUONG_DAN_CHAY_PHAN_MEM.docx**.
