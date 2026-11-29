using System.ComponentModel.DataAnnotations;

namespace QuanLyNhanVien.Models;

public class PhongBan
{
    [Key]
    public int MaPB { get; set; }

    [Required]
    [MaxLength(100)]
    public string TenPB { get; set; } = string.Empty;

    public string? MoTa { get; set; }

    public ICollection<NhanVien> NhanVien { get; set; } = new List<NhanVien>();
}
