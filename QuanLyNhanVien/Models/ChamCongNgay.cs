using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyNhanVien.Models;

public class ChamCongNgay
{
    [Key]
    public int MaCCN { get; set; }

    [Column(TypeName = "date")]
    [DataType(DataType.Date)]
    public DateTime Ngay { get; set; }

    [DataType(DataType.DateTime)]
    public DateTime GioVao { get; set; }

    [DataType(DataType.DateTime)]
    public DateTime? GioRa { get; set; }

    public double SoGioLam { get; set; }

    [Required]
    [MaxLength(50)]
    public string TrangThai { get; set; } = "Đang làm việc";

    [MaxLength(255)]
    public string? GhiChu { get; set; }

    [ForeignKey(nameof(NhanVien))]
    public int MaNV { get; set; }

    public NhanVien? NhanVien { get; set; }
}
