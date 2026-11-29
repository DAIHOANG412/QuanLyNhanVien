# KẾ HOẠCH BẢNG TRELLO — DỰ ÁN QUẢN LÝ NHÂN VIÊN

> Tài liệu này thiết kế sẵn toàn bộ cấu trúc bảng **Trello** theo mô hình Agile/Scrum (chia 4 Sprint), giúp thành viên quản lý dự án copy trực tiếp lên Trello để theo dõi tiến độ và chụp ảnh đưa vào báo cáo KTPM.

---

## 1. Cấu trúc Bảng Trello (Lists & Labels)

### 1.1. Các cột (Lists) nên tạo trên Board
1. **`Product Backlog`** — Danh sách tổng yêu cầu ban đầu
2. **`Sprint To Do`** — Công việc cần làm trong Sprint hiện tại
3. **`In Progress`** — Công việc đang thực hiện
4. **`Testing / Review`** — Đang kiểm thử & kiểm tra code
5. **`Done`** — Đã hoàn thành và nghiệm thu

### 1.2. Hệ thống Nhãn màu (Labels)
| Màu | Tên nhãn | Mục đích |
| :--- | :--- | :--- |
| 🟦 Xanh dương | `Backend` | Controllers, nghiệp vụ C#, tính lương, EF Core |
| 🟩 Xanh lá | `Frontend / UI` | Razor Views, Bootstrap 5, CSS responsive, ArchitectUI |
| 🟪 Tím | `Database` | Thiết kế CSDL 3NF, Models, Migrations, Seeding |
| 🟥 Đỏ | `Security` | Cookie Authentication, Claims, phân quyền Admin/User |
| 🟧 Cam | `Testing` | Kiểm thử chức năng, kiểm thử phân quyền & lỗi ràng buộc |
| 🟨 Vàng | `Docs / Report` | Viết báo cáo KTPM, sơ đồ ERD/Use Case, slide thuyết trình |

---

## 2. Danh sách Thẻ công việc (Trello Cards) chi tiết theo từng Sprint

### SPRINT 1: Khởi tạo dự án & Thiết kế CSDL chuẩn 3NF

#### Card 1.1: Khởi tạo project ASP.NET Core MVC (.NET 8) & cấu hình EF Core
- **Label**: `Backend`, `Database`
- **Trạng thái hiện tại**: `Done`
- **Mô tả**: Tạo project `QuanLyNhanVien` (.NET 8), cài đặt gói `Microsoft.EntityFrameworkCore.SqlServer` và `Microsoft.EntityFrameworkCore.Tools` phiên bản `8.0.34`, cấu hình chuỗi kết nối `DefaultConnection` tới `.\SQLEXPRESS / QuanLyNhanVienDB` trong `appsettings.json` và đăng ký `ApplicationDbContext` trong `Program.cs`.
- **Checklist**:
  - [x] Khởi tạo project ASP.NET Core MVC `net8.0`
  - [x] Cài đặt đồng bộ EF Core `8.0.34` + `dotnet-ef` `8.0.34`
  - [x] Cấu hình `ConnectionStrings:DefaultConnection` trong `appsettings.json`
  - [x] Đăng ký `AddDbContext<ApplicationDbContext>` trong `Program.cs`

#### Card 1.2: Thiết kế 5 Model đạt chuẩn 3NF & Cấu hình Fluent API + Seeding
- **Label**: `Database`
- **Trạng thái hiện tại**: `Done`
- **Mô tả**: Xây dựng 5 thực thể `PhongBan`, `ChucVu`, `NhanVien`, `TaiKhoan`, `ChamCong` (tên bảng số ít đồng nhất), cấu hình Fluent API cho quan hệ 1-1 (`NhanVien`–`TaiKhoan` Unique `MaNV`), `DeleteBehavior.Restrict` cho `PhongBan`/`ChucVu`, `Cascade` cho `TaiKhoan`/`ChamCong`, và nạp dữ liệu mẫu ban đầu.
- **Checklist**:
  - [x] Tạo 5 Model trong `Models/` đúng ràng buộc Data Annotations (`[Key]`, `[Required]`, `[MaxLength]`, `[Column(TypeName = "decimal(18,2)")]`, `[Range(1,12)]`)
  - [x] Cấu hình `OnModelCreating` trong `ApplicationDbContext.cs` (`.ToTable(...)`, quan hệ 1-1 & 1-N, `Restrict`/`Cascade`)
  - [x] Data Seeding: 3 Phòng ban, 3 Chức vụ, 2 Nhân viên mẫu, 1 tài khoản `admin / 123456`
  - [x] Tạo migration `InitialCreate` sạch và cập nhật thành công lên SQL Server
  - [x] Kiểm tra Database Diagram trong SSMS đúng 5 bảng chuẩn 3NF

---

### SPRINT 2: Xác thực, Phân quyền & Dashboard Thống kê

#### Card 2.1: Xây dựng Cookie Authentication & `AccountController`
- **Label**: `Security`, `Backend`
- **Trạng thái hiện tại**: `Done`
- **Mô tả**: Cấu hình Cookie Authentication tự xử lý qua bảng `TaiKhoan` (không dùng Identity mặc định). Tạo các action `Login` (GET/POST), `Logout` (POST) và `AccessDenied` (GET).
- **Checklist**:
  - [x] Cấu hình `AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)` & `app.UseAuthentication()` trong `Program.cs`
  - [x] Xác thực `TenDangNhap`/`MatKhau` từ `TaiKhoan` kèm `Include(t => t.NhanVien)`
  - [x] Lưu đủ Claims: `TenDangNhap`, `HoTen`, `ClaimTypes.Role`, `MaNV`
  - [x] Thiết kế trang `Login.cshtml` (Split-screen responsive) & `AccessDenied.cshtml` (403)

#### Card 2.2: Xây dựng Trang chủ Thống kê (Dashboard)
- **Label**: `Backend`, `Frontend / UI`
- **Trạng thái hiện tại**: `Done`
- **Mô tả**: Cập nhật `HomeController` (`[Authorize]`) và `Views/Home/Index.cshtml` hiển thị 4 thẻ KPI tổng quan và bảng phân bổ nhân sự theo từng phòng ban.
- **Checklist**:
  - [x] Truy vấn Tổng số nhân viên, Tổng phòng ban, Tổng chức vụ, Quỹ lương tháng hiện tại
  - [x] Thống kê số lượng nhân viên, tỷ lệ `%` và tổng lương cơ bản theo từng phòng ban
  - [x] Hiển thị 4 thẻ Gradient chuẩn ArchitectUI + bảng `table-responsive` có thanh tiến trình

---

### SPRINT 3: Các Module Quản lý Nghiệp vụ (CRUD & Tính lương)

#### Card 3.1: Module Quản lý Phòng ban & Chức vụ (Chỉ Admin)
- **Label**: `Backend`, `Frontend / UI`, `Security`
- **Trạng thái hiện tại**: `Done`
- **Mô tả**: Xây dựng `PhongBanController` và `ChucVuController` gắn `[Authorize(Roles = "Admin")]`, đầy đủ `Index`, `Create`, `Edit`, `Delete` và bắt lỗi `try-catch DbUpdateException` khi xóa danh mục còn nhân viên.
- **Checklist**:
  - [x] Hoàn thiện CRUD `PhongBanController` & 4 View trong `Views/PhongBan/`
  - [x] Hoàn thiện CRUD `ChucVuController` & 4 View trong `Views/ChucVu/`
  - [x] Bắt lỗi ràng buộc khóa ngoại khi xóa và hiển thị thông báo thân thiện bằng `TempData`

#### Card 3.2: Module Quản lý Nhân viên (Tìm kiếm, Lọc & Phân quyền)
- **Label**: `Backend`, `Frontend / UI`, `Security`
- **Trạng thái hiện tại**: `Done`
- **Mô tả**: Xây dựng `NhanVienController` cho phép Admin và User xem danh sách kèm `TenPB`, `TenCV`, tìm kiếm theo Họ tên và lọc theo Phòng ban; giới hạn Create/Edit/Delete chỉ cho Admin.
- **Checklist**:
  - [x] Trang `Index` hiển thị `TenPB`, `TenCV`, thanh tìm kiếm Họ tên + lọc Phòng ban
  - [x] Form `Create` / `Edit` sử dụng `SelectList` cho Phòng ban và Chức vụ
  - [x] Gắn `[Authorize(Roles = "Admin")]` cho Create/Edit/Delete và ẩn nút thao tác với `User`
  - [x] Chặn Admin tự xóa hồ sơ của tài khoản đang đăng nhập

#### Card 3.3: Module Chấm công & Tự động Tính lương
- **Label**: `Backend`, `Frontend / UI`, `Security`
- **Trạng thái hiện tại**: `Done`
- **Mô tả**: Xây dựng `ChamCongController` với bộ lọc Tháng/Năm, cô lập dữ liệu cá nhân cho `User`, và tự động tính `TongLuong = (LuongCoBan / 26) * SoNgayCong * HeSoPhuCap` phía Server cho `Admin`.
- **Checklist**:
  - [x] Lọc bảng công theo Tháng & Năm + hiển thị tổng thực lĩnh kỳ lọc
  - [x] `User` chỉ thấy bản ghi có `MaNV` trùng Claim; `Admin` xem được toàn bộ
  - [x] Tự tính `TongLuong` trên Server (kèm JS xem trước trên form Create/Edit)
  - [x] Kiểm tra chống trùng `(MaNV, Thang, Nam)`

#### Card 3.4: Module Quản lý Tài khoản & Phân quyền (Chỉ Admin)
- **Label**: `Security`, `Backend`, `Frontend / UI`
- **Trạng thái hiện tại**: `Done`
- **Mô tả**: Xây dựng `TaiKhoanController` (`[Authorize(Roles = "Admin")]`) cho phép cấp tài khoản 1-1 cho nhân viên chưa có tài khoản, đổi mật khẩu/quyền hạn và xóa tài khoản (chặn tự xóa bản thân).
- **Checklist**:
  - [x] Trang `Index` liệt kê tài khoản kèm Họ tên nhân viên (`Include NhanVien`)
  - [x] Form `Create` chỉ liệt kê nhân viên chưa có tài khoản (`Where(nv => nv.TaiKhoan == null)`)
  - [x] Form `Edit` đổi `MatKhau` (tùy chọn) và `QuyenHan` (`Admin`/`User`)
  - [x] Chặn tự xóa tài khoản đang đăng nhập cả trên UI lẫn Controller
  - [x] Ẩn mục menu *Tài khoản & Phân quyền* trên Sidebar nếu không phải Admin

---

### SPRINT 4: Hoàn thiện Giao diện, Kiểm thử & Tài liệu Báo cáo

#### Card 4.1: Thiết kế giao diện ArchitectUI Responsive & Desktop App Mode
- **Label**: `Frontend / UI`
- **Trạng thái hiện tại**: `Done`
- **Mô tả**: Hoàn thiện `_Layout.cshtml`, `site.css`, `site.js` theo phong cách ArchitectUI (Bootstrap 5, font Inter), tăng tương phản & cỡ chữ Sidebar (`15.5px`), đảm bảo `table-responsive` trên điện thoại và tạo shortcut chạy Desktop App Mode.
- **Checklist**:
  - [x] Top Header cố định 60px + nút Hamburger thu gọn/mở rộng Sidebar mượt trên desktop & mobile
  - [x] Sidebar nền trắng, chữ đậm dễ đọc (`15.5px`), khung user nền `#f1f5f9`, active `#dbeafe`/`#1d4ed8`
  - [x] Toàn bộ bảng CRUD nằm trong Card chuẩn ArchitectUI có `table-responsive`
  - [x] Tạo bộ script `RunDesktopApp.ps1`, `LaunchDesktopApp.vbs` và shortcut ngoài Desktop

#### Card 4.2: Kiểm thử tích hợp, phân quyền & ràng buộc CSDL (13 Test Cases)
- **Label**: `Testing`, `Security`
- **Trạng thái hiện tại**: `Testing / Review` *(nhóm chạy thử & chụp ảnh minh chứng)*
- **Mô tả**: Thực thi đầy đủ 13 kịch bản kiểm thử (TC01–TC13 trong `docs/BAO_CAO_KY_THUAT.md`) trên cả tài khoản `Admin` và `User`, kiểm tra trên máy tính và màn hình điện thoại.
- **Checklist**:
  - [ ] Chạy TC01–TC04: Kiểm thử Đăng nhập, Đăng xuất, AccessDenied (403)
  - [ ] Chạy TC05–TC06: Kiểm thử bắt lỗi xóa Phòng ban/Chức vụ có nhân viên
  - [ ] Chạy TC07–TC10: Kiểm thử lọc Nhân viên, công thức tính lương & cô lập dữ liệu User
  - [ ] Chạy TC11–TC13: Kiểm thử cấp/sửa/xóa Tài khoản và giao diện Responsive
  - [ ] Chụp ảnh màn hình kết quả thực tế đính kèm vào báo cáo

#### Card 4.3: Viết Báo cáo KTPM & Làm Slide thuyết trình
- **Label**: `Docs / Report`
- **Trạng thái hiện tại**: `In Progress`
- **Mô tả**: Tổng hợp nội dung từ `docs/BAO_CAO_KY_THUAT.md`, ảnh chụp Database Diagram trong SSMS, ảnh chụp giao diện thực tế (Login, Dashboard, 5 module CRUD, trang 403, giao diện Mobile) và ảnh chụp bảng Trello vào báo cáo cuối kỳ.
- **Checklist**:
  - [ ] Chương 1: Giới thiệu đề tài, mục tiêu, phạm vi & công nghệ sử dụng
  - [ ] Chương 2: Phân tích yêu cầu (Actors, sơ đồ Use Case, đặc tả UC01–UC16, phân quyền)
  - [ ] Chương 3: Thiết kế hệ thống (Kiến trúc MVC, ERD 5 bảng 3NF, từ điển dữ liệu)
  - [ ] Chương 4: Kết quả triển khai (ảnh chụp các màn hình chính trên Desktop & Mobile)
  - [ ] Chương 5: Kiểm thử (bảng kết quả 13 Test Cases) & Kết luận, hướng phát triển
  - [ ] Chuẩn bị Slide thuyết trình + kịch bản demo trực tiếp (Admin & User)

---

## 3. Gợi ý phân công nhóm (tham khảo cho mục Quản lý dự án trong báo cáo)

| Vai trò thành viên | Nhiệm vụ chính trên Trello |
| :--- | :--- |
| **Thành viên 1 (Nhóm trưởng / Backend & DB)** | Khởi tạo dự án, thiết kế CSDL 5 bảng 3NF, EF Core Migrations, Cookie Authentication & Phân quyền, quản lý GitHub |
| **Thành viên 2 (Backend Nghiệp vụ)** | Xây dựng `PhongBanController`, `ChucVuController`, `NhanVienController`, `ChamCongController` (công thức tính lương), `TaiKhoanController` |
| **Thành viên 3 (Frontend / UI)** | Thiết kế giao diện Bootstrap 5 (ArchitectUI), `_Layout.cshtml` responsive, trang Login Split-screen, Dashboard & tối ưu hiển thị mobile |
| **Thành viên 4 (QA / Tester & Tài liệu)** | Lập & cập nhật bảng Trello, chạy 13 Test Cases (TC01–TC13), chụp ảnh minh chứng, biên soạn Báo cáo KTPM & Slide thuyết trình |
