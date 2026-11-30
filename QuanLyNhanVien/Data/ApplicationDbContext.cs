using Microsoft.EntityFrameworkCore;
using QuanLyNhanVien.Models;

namespace QuanLyNhanVien.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<PhongBan> PhongBan { get; set; } = default!;
    public DbSet<ChucVu> ChucVu { get; set; } = default!;
    public DbSet<NhanVien> NhanVien { get; set; } = default!;
    public DbSet<TaiKhoan> TaiKhoan { get; set; } = default!;
    public DbSet<ChamCong> ChamCong { get; set; } = default!;
    public DbSet<ChamCongNgay> ChamCongNgay { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Ánh xạ tên bảng số ít trong SQL Server
        modelBuilder.Entity<PhongBan>().ToTable("PhongBan");
        modelBuilder.Entity<ChucVu>().ToTable("ChucVu");
        modelBuilder.Entity<NhanVien>().ToTable("NhanVien");
        modelBuilder.Entity<TaiKhoan>().ToTable("TaiKhoan");
        modelBuilder.Entity<ChamCong>().ToTable("ChamCong");
        modelBuilder.Entity<ChamCongNgay>().ToTable("ChamCongNgay");

        // Cấu hình mặc định cho ChucVu
        modelBuilder.Entity<ChucVu>()
            .Property(cv => cv.HeSoPhuCap)
            .HasDefaultValue(1.0);

        // Quan hệ 1-N: PhongBan - NhanVien (Restrict để tránh multiple cascade paths)
        modelBuilder.Entity<NhanVien>()
            .HasOne(nv => nv.PhongBan)
            .WithMany(pb => pb.NhanVien)
            .HasForeignKey(nv => nv.MaPB)
            .OnDelete(DeleteBehavior.Restrict);

        // Quan hệ 1-N: ChucVu - NhanVien (Restrict để tránh multiple cascade paths)
        modelBuilder.Entity<NhanVien>()
            .HasOne(nv => nv.ChucVu)
            .WithMany(cv => cv.NhanVien)
            .HasForeignKey(nv => nv.MaCV)
            .OnDelete(DeleteBehavior.Restrict);

        // Quan hệ 1-1: NhanVien - TaiKhoan với Unique Index trên MaNV
        modelBuilder.Entity<NhanVien>()
            .HasOne(nv => nv.TaiKhoan)
            .WithOne(tk => tk.NhanVien)
            .HasForeignKey<TaiKhoan>(tk => tk.MaNV)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TaiKhoan>()
            .HasIndex(tk => tk.MaNV)
            .IsUnique();

        // Quan hệ 1-N: NhanVien - ChamCong
        modelBuilder.Entity<ChamCong>()
            .HasOne(cc => cc.NhanVien)
            .WithMany(nv => nv.ChamCong)
            .HasForeignKey(cc => cc.MaNV)
            .OnDelete(DeleteBehavior.Cascade);

        // Quan hệ 1-N: NhanVien - ChamCongNgay (mỗi nhân viên 1 bản ghi Check-in/Check-out mỗi ngày)
        modelBuilder.Entity<ChamCongNgay>()
            .HasOne(ccn => ccn.NhanVien)
            .WithMany(nv => nv.ChamCongNgay)
            .HasForeignKey(ccn => ccn.MaNV)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ChamCongNgay>()
            .HasIndex(ccn => new { ccn.MaNV, ccn.Ngay })
            .IsUnique();

        // Data Seeding: 3 Phòng ban
        modelBuilder.Entity<PhongBan>().HasData(
            new PhongBan { MaPB = 1, TenPB = "Kỹ thuật", MoTa = "Phòng Kỹ thuật và Phát triển phần mềm" },
            new PhongBan { MaPB = 2, TenPB = "Nhân sự", MoTa = "Phòng Hành chính và Quản trị nhân sự" },
            new PhongBan { MaPB = 3, TenPB = "Kinh doanh", MoTa = "Phòng Kinh doanh và Phát triển thị trường" }
        );

        // Data Seeding: 3 Chức vụ
        modelBuilder.Entity<ChucVu>().HasData(
            new ChucVu { MaCV = 1, TenCV = "Trưởng phòng", HeSoPhuCap = 1.5 },
            new ChucVu { MaCV = 2, TenCV = "Nhân viên chính thức", HeSoPhuCap = 1.2 },
            new ChucVu { MaCV = 3, TenCV = "Thực tập sinh", HeSoPhuCap = 1.0 }
        );

        // Data Seeding: 2 Nhân viên mẫu
        modelBuilder.Entity<NhanVien>().HasData(
            new NhanVien
            {
                MaNV = 1,
                HoTen = "Nguyễn Văn An",
                NgaySinh = new DateTime(1990, 5, 15),
                GioiTinh = "Nam",
                SDT = "0901234567",
                Email = "an.nguyen@company.com",
                LuongCoBan = 20000000m,
                MaPB = 1,
                MaCV = 1
            },
            new NhanVien
            {
                MaNV = 2,
                HoTen = "Trần Thị Bình",
                NgaySinh = new DateTime(1996, 8, 20),
                GioiTinh = "Nữ",
                SDT = "0912345678",
                Email = "binh.tran@company.com",
                LuongCoBan = 12000000m,
                MaPB = 2,
                MaCV = 2
            }
        );

        // Data Seeding: 1 Tài khoản Admin mặc định
        modelBuilder.Entity<TaiKhoan>().HasData(
            new TaiKhoan
            {
                TenDangNhap = "admin",
                MatKhau = "123456",
                QuyenHan = "Admin",
                MaNV = 1
            }
        );
    }
}
