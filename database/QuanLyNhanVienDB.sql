-- =============================================================================
-- Database: QuanLyNhanVienDB (SQL Server - Mo hinh 5 bang chuan 3NF)
-- Huong dan: Mo file nay trong SQL Server Management Studio (SSMS) va nhan F5
-- =============================================================================

IF DB_ID(N'QuanLyNhanVienDB') IS NULL
BEGIN
    CREATE DATABASE [QuanLyNhanVienDB];
END
GO

USE [QuanLyNhanVienDB];
GO

-- =============================================================================
-- 1. TAO BANG __EFMigrationsHistory (Dong bo EF Core 8.0.34)
-- =============================================================================
IF OBJECT_ID(N'[dbo].[__EFMigrationsHistory]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END
GO

-- =============================================================================
-- 2. TAO 5 BANG NGHIEP VU CHUAN 3NF
-- =============================================================================
IF OBJECT_ID(N'[dbo].[PhongBan]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[PhongBan] (
        [MaPB] int NOT NULL IDENTITY(1,1),
        [TenPB] nvarchar(100) NOT NULL,
        [MoTa] nvarchar(max) NULL,
        CONSTRAINT [PK_PhongBan] PRIMARY KEY ([MaPB])
    );
END
GO

IF OBJECT_ID(N'[dbo].[ChucVu]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ChucVu] (
        [MaCV] int NOT NULL IDENTITY(1,1),
        [TenCV] nvarchar(100) NOT NULL,
        [HeSoPhuCap] float NOT NULL CONSTRAINT [DF_ChucVu_HeSoPhuCap] DEFAULT (1.0),
        CONSTRAINT [PK_ChucVu] PRIMARY KEY ([MaCV])
    );
END
GO

IF OBJECT_ID(N'[dbo].[NhanVien]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[NhanVien] (
        [MaNV] int NOT NULL IDENTITY(1,1),
        [HoTen] nvarchar(100) NOT NULL,
        [NgaySinh] datetime2 NOT NULL,
        [GioiTinh] nvarchar(10) NULL,
        [SDT] nvarchar(15) NULL,
        [Email] nvarchar(100) NULL,
        [LuongCoBan] decimal(18,2) NOT NULL,
        [MaPB] int NOT NULL,
        [MaCV] int NOT NULL,
        CONSTRAINT [PK_NhanVien] PRIMARY KEY ([MaNV]),
        CONSTRAINT [FK_NhanVien_PhongBan_MaPB] FOREIGN KEY ([MaPB]) REFERENCES [dbo].[PhongBan] ([MaPB]) ON DELETE NO ACTION,
        CONSTRAINT [FK_NhanVien_ChucVu_MaCV] FOREIGN KEY ([MaCV]) REFERENCES [dbo].[ChucVu] ([MaCV]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_NhanVien_MaPB] ON [dbo].[NhanVien] ([MaPB]);
    CREATE INDEX [IX_NhanVien_MaCV] ON [dbo].[NhanVien] ([MaCV]);
END
GO

IF OBJECT_ID(N'[dbo].[TaiKhoan]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TaiKhoan] (
        [TenDangNhap] nvarchar(50) NOT NULL,
        [MatKhau] nvarchar(255) NOT NULL,
        [QuyenHan] nvarchar(20) NOT NULL,
        [MaNV] int NOT NULL,
        CONSTRAINT [PK_TaiKhoan] PRIMARY KEY ([TenDangNhap]),
        CONSTRAINT [FK_TaiKhoan_NhanVien_MaNV] FOREIGN KEY ([MaNV]) REFERENCES [dbo].[NhanVien] ([MaNV]) ON DELETE CASCADE
    );
    CREATE UNIQUE INDEX [IX_TaiKhoan_MaNV] ON [dbo].[TaiKhoan] ([MaNV]);
END
GO

IF OBJECT_ID(N'[dbo].[ChamCong]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ChamCong] (
        [MaCC] int NOT NULL IDENTITY(1,1),
        [Thang] int NOT NULL,
        [Nam] int NOT NULL,
        [SoNgayCong] float NOT NULL,
        [TongLuong] decimal(18,2) NOT NULL,
        [NgayChamCongGanNhat] datetime2 NULL,
        [MaNV] int NOT NULL,
        CONSTRAINT [PK_ChamCong] PRIMARY KEY ([MaCC]),
        CONSTRAINT [FK_ChamCong_NhanVien_MaNV] FOREIGN KEY ([MaNV]) REFERENCES [dbo].[NhanVien] ([MaNV]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_ChamCong_MaNV] ON [dbo].[ChamCong] ([MaNV]);
END
GO

IF OBJECT_ID(N'[dbo].[ChamCongNgay]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ChamCongNgay] (
        [MaCCN] int NOT NULL IDENTITY(1,1),
        [Ngay] date NOT NULL,
        [GioVao] datetime2 NOT NULL,
        [GioRa] datetime2 NULL,
        [SoGioLam] float NOT NULL,
        [TrangThai] nvarchar(50) NOT NULL,
        [GhiChu] nvarchar(255) NULL,
        [MaNV] int NOT NULL,
        CONSTRAINT [PK_ChamCongNgay] PRIMARY KEY ([MaCCN]),
        CONSTRAINT [FK_ChamCongNgay_NhanVien_MaNV] FOREIGN KEY ([MaNV]) REFERENCES [dbo].[NhanVien] ([MaNV]) ON DELETE CASCADE
    );
    CREATE UNIQUE INDEX [IX_ChamCongNgay_MaNV_Ngay] ON [dbo].[ChamCongNgay] ([MaNV], [Ngay]);
END
GO

-- =============================================================================
-- 3. DU LIEU HIEN TAI TRONG CO SO DU LIEU
-- =============================================================================
IF NOT EXISTS (SELECT 1 FROM [dbo].[PhongBan])
BEGIN
    SET IDENTITY_INSERT [dbo].[PhongBan] ON;
    INSERT INTO [dbo].[PhongBan] ([MaPB], [TenPB], [MoTa]) VALUES (1, N'Kỹ thuật', N'Phòng Kỹ thuật và Phát triển phần mềm');
    INSERT INTO [dbo].[PhongBan] ([MaPB], [TenPB], [MoTa]) VALUES (2, N'Nhân sự', N'Phòng Hành chính và Quản trị nhân sự');
    INSERT INTO [dbo].[PhongBan] ([MaPB], [TenPB], [MoTa]) VALUES (3, N'Kinh doanh', N'Phòng Kinh doanh và Phát triển thị trường');
    SET IDENTITY_INSERT [dbo].[PhongBan] OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[ChucVu])
BEGIN
    SET IDENTITY_INSERT [dbo].[ChucVu] ON;
    INSERT INTO [dbo].[ChucVu] ([MaCV], [TenCV], [HeSoPhuCap]) VALUES (1, N'Trưởng phòng', 1.5);
    INSERT INTO [dbo].[ChucVu] ([MaCV], [TenCV], [HeSoPhuCap]) VALUES (2, N'Nhân viên chính thức', 1.2);
    INSERT INTO [dbo].[ChucVu] ([MaCV], [TenCV], [HeSoPhuCap]) VALUES (3, N'Thực tập sinh', 1);
    SET IDENTITY_INSERT [dbo].[ChucVu] OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[NhanVien])
BEGIN
    SET IDENTITY_INSERT [dbo].[NhanVien] ON;
    INSERT INTO [dbo].[NhanVien] ([MaNV], [HoTen], [NgaySinh], [GioiTinh], [SDT], [Email], [LuongCoBan], [MaPB], [MaCV]) VALUES (1, N'Trần Quang Duy', '1990-05-15T00:00:00.0000000', N'Nữ', N'0901234567', N'an.nguyen@company.com', 20000000.00, 1, 1);
    INSERT INTO [dbo].[NhanVien] ([MaNV], [HoTen], [NgaySinh], [GioiTinh], [SDT], [Email], [LuongCoBan], [MaPB], [MaCV]) VALUES (2, N'Chu Duy', '2005-02-01T00:00:00.0000000', N'Nữ', N'0912345678', N'23A1701D0062@students.hou.edu.vn', 19000000.00, 2, 3);
    INSERT INTO [dbo].[NhanVien] ([MaNV], [HoTen], [NgaySinh], [GioiTinh], [SDT], [Email], [LuongCoBan], [MaPB], [MaCV]) VALUES (3, N'Trần Hoàng Đại', '2005-04-12T00:00:00.0000000', N'Nam', N'0911069144', N'trandai.hoang05@gmail.com', 10000000.00, 1, 2);
    INSERT INTO [dbo].[NhanVien] ([MaNV], [HoTen], [NgaySinh], [GioiTinh], [SDT], [Email], [LuongCoBan], [MaPB], [MaCV]) VALUES (6, N'Trần Mạnh Dũng', '2005-08-06T00:00:00.0000000', N'Nam', N'0983798605', N'Cter2k5@gmail.com', 15000000.00, 3, 1);
    INSERT INTO [dbo].[NhanVien] ([MaNV], [HoTen], [NgaySinh], [GioiTinh], [SDT], [Email], [LuongCoBan], [MaPB], [MaCV]) VALUES (7, N'Đỗ Đức Công', '2005-01-12T00:00:00.0000000', N'Nam', N'0778216286', N'Congdo1122005@gmail.com', 25000000.00, 3, 2);
    SET IDENTITY_INSERT [dbo].[NhanVien] OFF;
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[TaiKhoan])
BEGIN
    INSERT INTO [dbo].[TaiKhoan] ([TenDangNhap], [MatKhau], [QuyenHan], [MaNV]) VALUES (N'admin', N'123456', N'Admin', 1);
    INSERT INTO [dbo].[TaiKhoan] ([TenDangNhap], [MatKhau], [QuyenHan], [MaNV]) VALUES (N'tranhoangdai', N'123456', N'User', 3);
    INSERT INTO [dbo].[TaiKhoan] ([TenDangNhap], [MatKhau], [QuyenHan], [MaNV]) VALUES (N'tranquangduy', N'123456', N'User', 2);
END
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[ChamCong])
BEGIN
    SET IDENTITY_INSERT [dbo].[ChamCong] ON;
    INSERT INTO [dbo].[ChamCong] ([MaCC], [Thang], [Nam], [SoNgayCong], [TongLuong], [NgayChamCongGanNhat], [MaNV]) VALUES (1, 11, 2026, 27, 12461538.46, '2026-11-30T18:20:58.0000000', 3);
    INSERT INTO [dbo].[ChamCong] ([MaCC], [Thang], [Nam], [SoNgayCong], [TongLuong], [NgayChamCongGanNhat], [MaNV]) VALUES (2, 11, 2026, 11, 6092307.69, NULL, 2);
    INSERT INTO [dbo].[ChamCong] ([MaCC], [Thang], [Nam], [SoNgayCong], [TongLuong], [NgayChamCongGanNhat], [MaNV]) VALUES (3, 11, 2026, 18, 15576923.08, NULL, 6);
    INSERT INTO [dbo].[ChamCong] ([MaCC], [Thang], [Nam], [SoNgayCong], [TongLuong], [NgayChamCongGanNhat], [MaNV]) VALUES (4, 10, 2026, 11, 12692307.69, NULL, 1);
    INSERT INTO [dbo].[ChamCong] ([MaCC], [Thang], [Nam], [SoNgayCong], [TongLuong], [NgayChamCongGanNhat], [MaNV]) VALUES (5, 11, 2026, 27, 31153846.15, '2026-11-30T18:20:33.0000000', 1);
    SET IDENTITY_INSERT [dbo].[ChamCong] OFF;
END
GO

-- Dong bo lich su Migration cho EF Core
IF NOT EXISTS (SELECT 1 FROM [dbo].[__EFMigrationsHistory] WHERE [MigrationId] = N'20261129163839_InitialCreate')
    INSERT INTO [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20261129163839_InitialCreate', N'8.0.34');
IF NOT EXISTS (SELECT 1 FROM [dbo].[__EFMigrationsHistory] WHERE [MigrationId] = N'20261130111635_AddNgayChamCongGanNhat')
    INSERT INTO [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20261130111635_AddNgayChamCongGanNhat', N'8.0.34');
IF NOT EXISTS (SELECT 1 FROM [dbo].[__EFMigrationsHistory] WHERE [MigrationId] = N'20261130112420_AddChamCongNgayCheckInOut')
    INSERT INTO [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20261130112420_AddChamCongNgayCheckInOut', N'8.0.34');
GO
