using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyNhanVien.Models;

public class NhanVien
{
    [Key]
    public int MaNV { get; set; }

    [Required]
    [MaxLength(100)]
    public string HoTen { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime NgaySinh { get; set; }

    [MaxLength(10)]
    public string? GioiTinh { get; set; }

    [MaxLength(15)]
    public string? SDT { get; set; }

    [EmailAddress]
    [MaxLength(100)]
    public string? Email { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal LuongCoBan { get; set; }

    [ForeignKey(nameof(PhongBan))]
    public int MaPB { get; set; }

    public PhongBan? PhongBan { get; set; }

    [ForeignKey(nameof(ChucVu))]
    public int MaCV { get; set; }

    public ChucVu? ChucVu { get; set; }

    public TaiKhoan? TaiKhoan { get; set; }

    public ICollection<ChamCong> ChamCong { get; set; } = new List<ChamCong>();

    public ICollection<ChamCongNgay> ChamCongNgay { get; set; } = new List<ChamCongNgay>();
}
