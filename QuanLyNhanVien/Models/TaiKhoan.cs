using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QuanLyNhanVien.Models;

[Index(nameof(MaNV), IsUnique = true)]
public class TaiKhoan
{
    [Key]
    [MaxLength(50)]
    public string TenDangNhap { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string MatKhau { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string QuyenHan { get; set; } = "User";

    [ForeignKey(nameof(NhanVien))]
    public int MaNV { get; set; }

    public NhanVien? NhanVien { get; set; }
}
