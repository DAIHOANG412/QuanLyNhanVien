using System.ComponentModel.DataAnnotations;

namespace QuanLyNhanVien.Models;

public class ChucVu
{
    [Key]
    public int MaCV { get; set; }

    [Required]
    [MaxLength(100)]
    public string TenCV { get; set; } = string.Empty;

    public double HeSoPhuCap { get; set; } = 1.0;

    public ICollection<NhanVien> NhanVien { get; set; } = new List<NhanVien>();
}
