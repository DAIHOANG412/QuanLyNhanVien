# TÀI LIỆU ĐẶC TẢ KỸ THUẬT DỰ ÁN: HỆ THỐNG QUẢN LÝ NHÂN VIÊN

> Tài liệu này tổng hợp đầy đủ thông tin kiến trúc, cơ sở dữ liệu (chuẩn 3NF), Use Case, ma trận phân quyền, quy tắc nghiệp vụ và kịch bản kiểm thử của dự án **Quản Lý Nhân Viên** để các thành viên sử dụng viết báo cáo môn Công nghệ / Kỹ thuật Phần mềm (KTPM).

---

## 1. Tổng quan & Công nghệ sử dụng

### 1.1. Mục tiêu hệ thống
Xây dựng ứng dụng web quản lý nhân sự tập trung cho doanh nghiệp vừa và nhỏ, hỗ trợ:
- Quản lý danh mục **Phòng ban**, **Chức vụ** (kèm hệ số phụ cấp) và hồ sơ **Nhân viên**.
- Theo dõi **Chấm công** theo tháng/năm và **tự động tính lương** chính xác trên phía máy chủ.
- Xác thực người dùng bằng **Cookie Authentication** và phân quyền rõ ràng giữa **Admin** (Quản trị viên) và **User** (Nhân viên).
- Bảng điều khiển thống kê trực quan (Dashboard), giao diện responsive (máy tính + điện thoại) và hỗ trợ mở nhanh ở chế độ cửa sổ **Desktop App Mode**.

### 1.2. Ngăn xếp công nghệ (Tech Stack)
| Thành phần | Công nghệ / Phiên bản |
| :--- | :--- |
| Framework Backend | ASP.NET Core MVC (`.NET 8.0`) |
| Ngôn ngữ lập trình | C# 12, Razor Views (`.cshtml`), HTML5, CSS3, JavaScript |
| ORM & Migration | Entity Framework Core `8.0.34` (Code First) |
| Hệ quản trị CSDL | Microsoft SQL Server Express (`.\SQLEXPRESS`, DB: `QuanLyNhanVienDB`) |
| Xác thực & Phân quyền | ASP.NET Core Cookie Authentication (tự xử lý qua bảng `TaiKhoan`, không dùng Identity mặc định) |
| Giao diện Frontend | Bootstrap 5, Bootstrap Icons, Google Fonts (`Inter`), thiết kế theo phong cách ArchitectUI responsive |

### 1.3. Kiến trúc hệ thống (MVC 3 lớp logic)
```mermaid
flowchart LR
    Client["Trình duyệt / Desktop App Mode"] -->|"HTTP/HTTPS + Cookie"| Routing["ASP.NET Core Routing & Auth Middleware"]
    Routing --> Controllers["Controllers (Account, Home, PhongBan, ChucVu, NhanVien, ChamCong, TaiKhoan)"]
    Controllers --> Views["Razor Views (Bootstrap 5 + Layout Responsive)"]
    Controllers --> DbContext["ApplicationDbContext (EF Core 8)"]
    DbContext --> SQL["SQL Server (QuanLyNhanVienDB - 5 bảng 3NF)"]
```

### 1.4. Cấu trúc thư mục mã nguồn chính
- `Data/ApplicationDbContext.cs`: Khai báo 5 `DbSet`, cấu hình Fluent API (quan hệ 1-1, 1-N, hành vi xóa `Restrict`/`Cascade`, Unique Index) và dữ liệu mẫu (`HasData`).
- `Models/`: 5 thực thể `PhongBan`, `ChucVu`, `NhanVien`, `TaiKhoan`, `ChamCong` và `Models/ViewModels/` (`LoginViewModel`, `DashboardViewModel`, `TaiKhoanEditViewModel`).
- `Controllers/`: `AccountController`, `HomeController`, `PhongBanController`, `ChucVuController`, `NhanVienController`, `ChamCongController`, `TaiKhoanController`.
- `Views/`: `Shared/_Layout.cshtml`, `Account/`, `Home/`, `PhongBan/`, `ChucVu/`, `NhanVien/`, `ChamCong/`, `TaiKhoan/`.
- `Migrations/`: Migration `InitialCreate` đồng bộ cấu trúc 5 bảng số ít và dữ liệu khởi tạo.

---

## 2. Đặc tả Cơ sở dữ liệu (Mô hình 5 bảng chuẩn 3NF)

### 2.1. Sơ đồ quan hệ thực thể (ERD)
```mermaid
erDiagram
    PhongBan ||--o{ NhanVien : "1-N (Restrict)"
    ChucVu ||--o{ NhanVien : "1-N (Restrict)"
    NhanVien ||--o| TaiKhoan : "1-1 Unique MaNV (Cascade)"
    NhanVien ||--o{ ChamCong : "1-N (Cascade)"

    PhongBan {
        int MaPB PK "IDENTITY"
        nvarchar(100) TenPB "NOT NULL"
        nvarchar(max) MoTa "NULL"
    }

    ChucVu {
        int MaCV PK "IDENTITY"
        nvarchar(100) TenCV "NOT NULL"
        float HeSoPhuCap "NOT NULL, DEFAULT 1.0"
    }

    NhanVien {
        int MaNV PK "IDENTITY"
        nvarchar(100) HoTen "NOT NULL"
        datetime2 NgaySinh "NOT NULL"
        nvarchar(10) GioiTinh "NULL"
        nvarchar(15) SDT "NULL"
        nvarchar(100) Email "NULL"
        decimal(18_2) LuongCoBan "NOT NULL"
        int MaPB FK "NOT NULL"
        int MaCV FK "NOT NULL"
    }

    TaiKhoan {
        nvarchar(50) TenDangNhap PK
        nvarchar(255) MatKhau "NOT NULL"
        nvarchar(20) QuyenHan "NOT NULL (Admin/User)"
        int MaNV FK "NOT NULL, UNIQUE"
    }

    ChamCong {
        int MaCC PK "IDENTITY"
        int Thang "NOT NULL (1..12)"
        int Nam "NOT NULL"
        float SoNgayCong "NOT NULL"
        decimal(18_2) TongLuong "NOT NULL"
        int MaNV FK "NOT NULL"
    }
```

### 2.2. Từ điển dữ liệu (Data Dictionary)

#### Bảng 1: `PhongBan` (Phòng ban)
| Tên cột | Kiểu dữ liệu SQL | Ràng buộc | Mô tả |
| :--- | :--- | :--- | :--- |
| `MaPB` | `int` | `PK`, `IDENTITY(1,1)` | Mã phòng ban (khóa chính) |
| `TenPB` | `nvarchar(100)` | `NOT NULL` | Tên phòng ban |
| `MoTa` | `nvarchar(max)` | `NULL` | Mô tả chức năng, nhiệm vụ |

#### Bảng 2: `ChucVu` (Chức vụ)
| Tên cột | Kiểu dữ liệu SQL | Ràng buộc | Mô tả |
| :--- | :--- | :--- | :--- |
| `MaCV` | `int` | `PK`, `IDENTITY(1,1)` | Mã chức vụ (khóa chính) |
| `TenCV` | `nvarchar(100)` | `NOT NULL` | Tên chức vụ |
| `HeSoPhuCap` | `float` | `NOT NULL`, `DEFAULT 1.0` (`DF_ChucVu_HeSoPhuCap`) | Hệ số phụ cấp dùng trong công thức tính lương |

#### Bảng 3: `NhanVien` (Nhân viên)
| Tên cột | Kiểu dữ liệu SQL | Ràng buộc | Mô tả |
| :--- | :--- | :--- | :--- |
| `MaNV` | `int` | `PK`, `IDENTITY(1,1)` | Mã nhân viên (khóa chính) |
| `HoTen` | `nvarchar(100)` | `NOT NULL` | Họ và tên nhân viên |
| `NgaySinh` | `datetime2` | `NOT NULL` | Ngày sinh |
| `GioiTinh` | `nvarchar(10)` | `NULL` | Giới tính (`Nam` / `Nữ` / `Khác`) |
| `SDT` | `nvarchar(15)` | `NULL` | Số điện thoại liên hệ |
| `Email` | `nvarchar(100)` | `NULL` | Địa chỉ email |
| `LuongCoBan` | `decimal(18,2)` | `NOT NULL` | Mức lương cơ bản (VNĐ) |
| `MaPB` | `int` | `FK` → `PhongBan(MaPB)`, `ON DELETE NO ACTION` | Phòng ban trực thuộc (Index `IX_NhanVien_MaPB`) |
| `MaCV` | `int` | `FK` → `ChucVu(MaCV)`, `ON DELETE NO ACTION` | Chức vụ đảm nhận (Index `IX_NhanVien_MaCV`) |

#### Bảng 4: `TaiKhoan` (Tài khoản đăng nhập)
| Tên cột | Kiểu dữ liệu SQL | Ràng buộc | Mô tả |
| :--- | :--- | :--- | :--- |
| `TenDangNhap` | `nvarchar(50)` | `PK` | Tên đăng nhập duy nhất |
| `MatKhau` | `nvarchar(255)` | `NOT NULL` | Mật khẩu đăng nhập |
| `QuyenHan` | `nvarchar(20)` | `NOT NULL` | Quyền hạn: `"Admin"` hoặc `"User"` |
| `MaNV` | `int` | `FK` → `NhanVien(MaNV)`, `UNIQUE` (`IX_TaiKhoan_MaNV`), `ON DELETE CASCADE` | Liên kết 1-1 với nhân viên sở hữu tài khoản |

#### Bảng 5: `ChamCong` (Chấm công & Bảng lương)
| Tên cột | Kiểu dữ liệu SQL | Ràng buộc | Mô tả |
| :--- | :--- | :--- | :--- |
| `MaCC` | `int` | `PK`, `IDENTITY(1,1)` | Mã bản ghi chấm công |
| `Thang` | `int` | `NOT NULL`, `Range(1, 12)` | Tháng chấm công (1 đến 12) |
| `Nam` | `int` | `NOT NULL` | Năm chấm công |
| `SoNgayCong` | `float` | `NOT NULL` | Số ngày công thực tế (0 đến 31) |
| `TongLuong` | `decimal(18,2)` | `NOT NULL` | Tổng lương thực lĩnh hệ thống tự tính |
| `MaNV` | `int` | `FK` → `NhanVien(MaNV)`, `ON DELETE CASCADE` | Nhân viên được chấm công (Index `IX_ChamCong_MaNV`) |

### 2.3. Chứng minh chuẩn hóa 3NF & Xử lý toàn vẹn dữ liệu
1. **Đạt 1NF**: Mọi cột đều mang giá trị nguyên tử (atomic), không có thuộc tính đa trị hay nhóm lặp; mọi bảng đều có khóa chính xác định duy nhất bản ghi.
2. **Đạt 2NF**: Toàn bộ các bảng có khóa chính đơn (`MaPB`, `MaCV`, `MaNV`, `TenDangNhap`, `MaCC`), không tồn tại phụ thuộc bộ phận vào một phần của khóa chính.
3. **Đạt 3NF**: Không có phụ thuộc bắc cầu giữa các thuộc tính không khóa:
   - Thông tin mô tả phòng ban (`TenPB`, `MoTa`) tách về `PhongBan` thay vì lưu lặp trong `NhanVien`.
   - Thông tin chức vụ và hệ số phụ cấp (`TenCV`, `HeSoPhuCap`) tách về `ChucVu`.
   - Thông tin tài khoản (`TenDangNhap`, `MatKhau`, `QuyenHan`) tách riêng sang `TaiKhoan` theo quan hệ 1-1 (`UNIQUE MaNV`).
   - Dữ liệu biến động hàng tháng (`Thang`, `Nam`, `SoNgayCong`, `TongLuong`) tách sang `ChamCong`.
4. **Hành vi xóa (`OnDelete`)**:
   - `PhongBan → NhanVien` và `ChucVu → NhanVien` dùng `DeleteBehavior.Restrict` (`ON DELETE NO ACTION`) nhằm tránh lỗi *multiple cascade paths* trên SQL Server và ngăn xóa nhầm danh mục khi còn nhân viên trực thuộc.
   - `NhanVien → TaiKhoan` và `NhanVien → ChamCong` dùng `DeleteBehavior.Cascade` để dọn dữ liệu phụ thuộc khi xóa nhân viên.

### 2.4. Dữ liệu khởi tạo mẫu (Data Seeding)
Khi chạy `dotnet ef database update` trên máy mới, hệ thống tự động nạp:
- **3 Phòng ban**: Kỹ thuật (`MaPB = 1`), Nhân sự (`MaPB = 2`), Kinh doanh (`MaPB = 3`).
- **3 Chức vụ**: Trưởng phòng (`HeSoPhuCap = 1.5`), Nhân viên chính thức (`1.2`), Thực tập sinh (`1.0`).
- **2 Nhân viên mẫu**: `MaNV = 1` (Phòng Kỹ thuật – Trưởng phòng, lương CB 20.000.000 ₫), `MaNV = 2` (Phòng Nhân sự – Nhân viên chính thức, lương CB 12.000.000 ₫).
- **1 Tài khoản Admin mặc định**: `admin` / `123456` (`QuyenHan = "Admin"`, gắn với `MaNV = 1`).

---

## 3. Đặc tả Use Case & Quy tắc nghiệp vụ

### 3.1. Các tác nhân (Actors)
- **Guest (Chưa đăng nhập)**: Chỉ được truy cập trang Đăng nhập (`/Account/Login`); mọi URL khác đều tự chuyển hướng về `/Account/Login?ReturnUrl=...`.
- **User (Nhân viên)**: Xem Dashboard, tra cứu/lọc danh sách nhân viên, xem bảng chấm công & lương **của chính mình**, đăng xuất. Không được thêm/sửa/xóa hoặc truy cập các module quản trị.
- **Admin (Quản trị viên)**: Toàn quyền trên hệ thống — quản lý Phòng ban, Chức vụ, Nhân viên, Chấm công & tính lương cho tất cả nhân viên, cấp/sửa/xóa Tài khoản & Phân quyền.

### 3.2. Sơ đồ tổng quát Use Case
```mermaid
flowchart LR
    Guest((Guest)) --> UC01["UC01: Đăng nhập"]

    User((User)) --> UC02["UC02: Đăng xuất"]
    User --> UC03["UC03: Xem Dashboard Thống kê"]
    User --> UC07["UC07: Xem, tìm kiếm & lọc Nhân viên"]
    User --> UC11["UC11: Xem bảng Chấm công & Lương cá nhân"]

    Admin((Admin)) --> UC02
    Admin --> UC03
    Admin --> UC04["UC04: CRUD Phòng ban"]
    Admin --> UC05["UC05: CRUD Chức vụ"]
    Admin --> UC07
    Admin --> UC08["UC08-10: Thêm / Sửa / Xóa Nhân viên"]
    Admin --> UC12["UC12: Xem Chấm công toàn công ty"]
    Admin --> UC13["UC13-14: Chấm công, tự tính lương & sửa/xóa"]
    Admin --> UC15["UC15-16: Cấp, sửa quyền/mật khẩu & xóa Tài khoản"]
```

### 3.3. Danh sách đặc tả chi tiết Use Case

| Mã UC | Tên Use Case | Tác nhân | Route chính | Mô tả luồng chính & Quy tắc nghiệp vụ |
| :--- | :--- | :--- | :--- | :--- |
| **UC01** | Đăng nhập hệ thống | Guest | `GET/POST /Account/Login` | Kiểm tra `TenDangNhap` & `MatKhau` trong bảng `TaiKhoan` (`Include NhanVien`). Thành công → ghi Cookie chứa Claims (`TenDangNhap`, `HoTen`, `Role`, `MaNV`) và chuyển tới Dashboard (hoặc `ReturnUrl`). Sai thông tin → hiện thông báo lỗi. |
| **UC02** | Đăng xuất | Admin, User | `POST /Account/Logout` | Xóa Cookie phiên đăng nhập (`SignOutAsync`, có `ValidateAntiForgeryToken`) và chuyển về `/Account/Login`. |
| **UC03** | Xem Dashboard Thống kê | Admin, User | `GET /Home/Index` | Hiển thị 4 thẻ KPI tổng quan: Tổng nhân viên, Tổng phòng ban, Tổng chức vụ, Quỹ lương tháng hiện tại (từ `ChamCong`, kèm tham khảo tổng lương cơ bản khi chưa chốt công) và bảng phân bổ nhân sự theo từng phòng ban kèm tỷ lệ `%`. |
| **UC04** | Quản lý Phòng ban (Xem/Thêm/Sửa/Xóa) | Admin | `/PhongBan/Index, Create, Edit, Delete` | CRUD đầy đủ cho `PhongBan`. Hiển thị số lượng nhân viên trực thuộc mỗi phòng ban. Khi xóa phòng ban đang có nhân viên, bắt `DbUpdateException` bằng `try-catch` và trả thông báo thân thiện qua `TempData["ErrorMessage"]` thay vì sập trang. |
| **UC05** | Quản lý Chức vụ (Xem/Thêm/Sửa/Xóa) | Admin | `/ChucVu/Index, Create, Edit, Delete` | CRUD đầy đủ cho `ChucVu`. Validate `HeSoPhuCap > 0`. Khi xóa chức vụ đang có nhân viên đảm nhận, bắt `DbUpdateException` và báo lỗi thân thiện bằng `TempData`. |
| **UC06** | Xử lý từ chối truy cập (403) | User | `GET /Account/AccessDenied` | Khi tài khoản `User` cố truy cập trực tiếp URL chỉ dành cho `Admin`, hệ thống tự chuyển tới trang thông báo 403 có nút quay về Trang chủ hoặc đăng nhập tài khoản khác. |
| **UC07** | Tra cứu, tìm kiếm & lọc Nhân viên | Admin, User | `GET /NhanVien/Index` | Hiển thị danh sách nhân viên kèm `TenPB` và `TenCV` (không hiển thị mã số thô). Hỗ trợ tìm theo từ khóa `HoTen` (`searchString`) và lọc theo `MaPB` (`SelectList`). Các nút Thêm/Sửa/Xóa tự ẩn với `User`. |
| **UC08** | Thêm Nhân viên mới | Admin | `GET/POST /NhanVien/Create` | Nhập thông tin hồ sơ nhân viên, chọn Phòng ban và Chức vụ bằng `SelectList`, kiểm tra `LuongCoBan >= 0` rồi lưu vào SQL Server. |
| **UC09** | Sửa thông tin Nhân viên | Admin | `GET/POST /NhanVien/Edit/{id}` | Cập nhật thông tin nhân viên, thay đổi phòng ban, chức vụ, mức lương cơ bản. |
| **UC10** | Xóa Nhân viên | Admin | `GET/POST /NhanVien/Delete/{id}` | Chặn Admin tự xóa hồ sơ nhân viên gắn với tài khoản đang đăng nhập; khi xóa hợp lệ sẽ cascade xóa tài khoản và lịch sử chấm công liên quan. |
| **UC11** | Xem Chấm công & Lương cá nhân | User | `GET /ChamCong/Index` | Lọc theo `Thang` (1–12 hoặc tất cả) và `Nam`. Hệ thống tự lấy `MaNV` từ Claim của người đăng nhập và chỉ trả về các dòng `ChamCong` thuộc về nhân viên đó. |
| **UC12** | Xem Chấm công & Lương toàn công ty | Admin | `GET /ChamCong/Index` | Lọc theo `Thang`/`Nam`, xem toàn bộ nhân viên kèm tổng quỹ lương thực lĩnh của kỳ đang lọc. |
| **UC13** | Tạo mới Chấm công & Tính lương tự động | Admin | `GET/POST /ChamCong/Create` | Chọn nhân viên, nhập `Thang` (1–12), `Nam`, `SoNgayCong` (0–31). Chặn trùng `(MaNV, Thang, Nam)`. Hiển thị xem trước bằng JS và **tính chính xác trên Server** trước khi lưu. |
| **UC14** | Sửa / Xóa Chấm công | Admin | `/ChamCong/Edit/{id}`, `Delete/{id}` | Cập nhật lại số ngày công/kỳ lương và tự tính lại `TongLuong`; hỗ trợ xóa bản ghi chấm công sai. |
| **UC15** | Xem & Cấp Tài khoản mới | Admin | `/TaiKhoan/Index`, `Create` | `Index` hiển thị danh sách tài khoản kèm họ tên nhân viên, phòng ban, chức vụ, quyền hạn. `Create` chỉ đổ vào Dropdown các nhân viên **chưa có tài khoản** (`Where(nv => nv.TaiKhoan == null)`), kiểm tra trùng `TenDangNhap`, cho chọn `Admin`/`User`. |
| **UC16** | Đổi mật khẩu, đổi quyền & Xóa Tài khoản | Admin | `/TaiKhoan/Edit/{id}`, `Delete/{id}` | `Edit` cho phép đổi quyền (`Admin`/`User`) và đổi mật khẩu (để trống nếu giữ mật khẩu cũ). `Delete` chặn tuyệt đối việc tự xóa tài khoản đang đăng nhập (khóa nút trên giao diện + kiểm tra ở cả GET và POST). |

### 3.4. Quy tắc tính lương (Business Logic)
Công thức tính lương được thực thi thống nhất tại `ChamCongController.TinhTongLuong`:
$$\text{TongLuong} = \text{Round}\!\left(\frac{\text{LuongCoBan}}{26} \times \text{SoNgayCong} \times \text{HeSoPhuCap},\; 2\right)$$
- `26`: số ngày công chuẩn trong tháng.
- `HeSoPhuCap`: lấy từ bảng `ChucVu` tương ứng với `MaCV` của nhân viên (mặc định `1.0`).
- Phía giao diện có xem trước tức thời (JavaScript), nhưng **giá trị lưu xuống SQL Server luôn do Server tính lại** từ `LuongCoBan` và `HeSoPhuCap` trong DB để chống sửa đổi dữ liệu từ phía trình duyệt.

---

## 4. Thiết kế Xác thực & Ma trận Phân quyền

### 4.1. Cơ chế Cookie Authentication & Claims
Cấu hình trong `Program.cs`:
- Scheme: `CookieAuthenticationDefaults.AuthenticationScheme`
- `LoginPath = "/Account/Login"`
- `LogoutPath = "/Account/Logout"`
- `AccessDeniedPath = "/Account/AccessDenied"`
- `ExpireTimeSpan = 8 giờ` (hoặc 7 ngày nếu tích *"Ghi nhớ đăng nhập"*), `SlidingExpiration = true`.

Các **Claims** được cấp sau khi đăng nhập thành công:
| Claim Type | Ý nghĩa | Cách sử dụng |
| :--- | :--- | :--- |
| `ClaimTypes.Name` | `TenDangNhap` | Định danh phiên đăng nhập |
| `"TenDangNhap"` | `TenDangNhap` | Hiển thị trên Sidebar/Header, chặn tự xóa tài khoản |
| `"HoTen"` | Họ tên nhân viên (`NhanVien.HoTen`) | Hiển thị lời chào trên Dashboard & thanh điều hướng |
| `ClaimTypes.Role` | `"Admin"` hoặc `"User"` | Kiểm tra `[Authorize(Roles = "Admin")]` và ẩn/hiện menu |
| `"MaNV"` | Mã nhân viên (`int`) | Cô lập dữ liệu bảng lương của `User` và chặn tự xóa hồ sơ |

### 4.2. Ma trận phân quyền chi tiết (RBAC Matrix)

| Module / Chức năng | Route / Action | Attribute bảo vệ | Guest | User | Admin |
| :--- | :--- | :--- | :---: | :---: | :---: |
| Đăng nhập | `Account/Login` | `[AllowAnonymous]` | ✅ | ↪️ Home | ↪️ Home |
| Đăng xuất | `Account/Logout` | `[Authorize]` + `[HttpPost]` | ❌ | ✅ | ✅ |
| Trang lỗi phân quyền | `Account/AccessDenied` | Mở | ✅ | ✅ | ✅ |
| Dashboard Thống kê | `Home/Index` | `[Authorize]` | ↪️ Login | ✅ | ✅ |
| Nhân viên – Xem, Tìm, Lọc | `NhanVien/Index` | `[Authorize]` | ↪️ Login | ✅ (Chỉ xem) | ✅ |
| Nhân viên – Thêm / Sửa / Xóa | `NhanVien/Create, Edit, Delete` | `[Authorize(Roles = "Admin")]` | ↪️ Login | ⛔ 403 | ✅ |
| Phòng ban – Toàn bộ CRUD | `PhongBan/Index, Create, Edit, Delete` | `[Authorize(Roles = "Admin")]` | ↪️ Login | ⛔ 403 | ✅ |
| Chức vụ – Toàn bộ CRUD | `ChucVu/Index, Create, Edit, Delete` | `[Authorize(Roles = "Admin")]` | ↪️ Login | ⛔ 403 | ✅ |
| Chấm công – Xem bảng lương | `ChamCong/Index` | `[Authorize]` | ↪️ Login | ✅ (Chỉ của mình) | ✅ (Tất cả) |
| Chấm công – Thêm / Sửa / Xóa | `ChamCong/Create, Edit, Delete` | `[Authorize(Roles = "Admin")]` | ↪️ Login | ⛔ 403 | ✅ |
| Tài khoản & Phân quyền – Toàn bộ CRUD | `TaiKhoan/Index, Create, Edit, Delete` | `[Authorize(Roles = "Admin")]` | ↪️ Login | ⛔ 403 (Ẩn menu) | ✅ |

---

## 5. Bộ Kịch bản Kiểm thử mẫu (Test Cases cho Báo cáo)

| Mã TC | Mục tiêu kiểm thử | Thao tác thực hiện | Kết quả mong đợi |
| :--- | :--- | :--- | :--- |
| **TC01** | Truy cập chưa đăng nhập | Mở trực tiếp `/Home/Index` hoặc `/NhanVien` khi chưa login | Tự động chuyển hướng sang `/Account/Login?ReturnUrl=...` |
| **TC02** | Đăng nhập sai mật khẩu | Nhập `admin` / `sai123` tại `/Account/Login` | Ở lại trang Login, hiện thông báo *"Tên đăng nhập hoặc mật khẩu không chính xác."* |
| **TC03** | Đăng nhập thành công (Admin) | Nhập `admin` / `123456` | Chuyển vào Dashboard, hiển thị tên nhân viên, vai trò `Admin`, hiện đủ 6 mục menu gồm *Tài khoản & Phân quyền* |
| **TC04** | Phân quyền User truy cập trái phép | Đăng nhập tài khoản `User`, truy cập `/PhongBan` hoặc `/TaiKhoan` | Tự chuyển tới `/Account/AccessDenied` (403 - Không có quyền truy cập) |
| **TC05** | Ràng buộc xóa Phòng ban có nhân viên | Đăng nhập `Admin`, vào `PhongBan`, bấm Xóa phòng ban đang có nhân viên | Không sập trang, quay về `PhongBan/Index` kèm cảnh báo đỏ qua `TempData` |
| **TC06** | Ràng buộc xóa Chức vụ có nhân viên | Đăng nhập `Admin`, vào `ChucVu`, bấm Xóa chức vụ đang có nhân viên | Không sập trang, hiện cảnh báo lỗi thân thiện qua `TempData` |
| **TC07** | Tìm kiếm & lọc Nhân viên | Vào `NhanVien/Index`, nhập tên + chọn Phòng ban → bấm Lọc | Hiển thị đúng danh sách khớp điều kiện, hiện `TenPB` và `TenCV` |
| **TC08** | Tự động tính lương | Vào `ChamCong/Create`, chọn NV lương CB 10.000.000 ₫, hệ số `1.2`, nhập 26 ngày công | Lưu thành công với `TongLuong = (10.000.000 / 26) * 26 * 1.2 = 12.000.000 ₫` |
| **TC09** | Chặn trùng kỳ chấm công | Tạo thêm 1 bản ghi `ChamCong` cho cùng 1 NV ở cùng Tháng/Năm | Báo lỗi validation trùng kỳ chấm công, không cho lưu |
| **TC10** | Cô lập dữ liệu bảng lương User | Đăng nhập bằng tài khoản `User`, mở `ChamCong/Index` | Chỉ thấy các dòng chấm công của chính mình, ẩn nút Thêm/Sửa/Xóa |
| **TC11** | Cấp tài khoản 1-1 | Vào `TaiKhoan/Create` | Dropdown chỉ liệt kê nhân viên **chưa có tài khoản** |
| **TC12** | Chặn tự xóa tài khoản đang đăng nhập | Đăng nhập `admin`, vào `TaiKhoan/Index` hoặc gõ `/TaiKhoan/Delete/admin` | Nút Xóa bị vô hiệu hóa; nếu truy cập trực tiếp URL thì bị chặn và hiện thông báo lỗi |
| **TC13** | Giao diện Responsive & Mobile | Thu nhỏ cửa sổ trình duyệt xuống 375px (điện thoại) | Sidebar tự ẩn thành menu trượt khi bấm Hamburger, các bảng dữ liệu cuộn ngang mượt (`table-responsive`), trang Login tự xếp dọc |
