using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyNhanVien.Models;

public class ChamCong
{
    [Key]
    public int MaCC { get; set; }

    [Range(1, 12)]
    public int Thang { get; set; }

    public int Nam { get; set; }

    public double SoNgayCong { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TongLuong { get; set; }

    [DataType(DataType.DateTime)]
    public DateTime? NgayChamCongGanNhat { get; set; }

    [ForeignKey(nameof(NhanVien))]
    public int MaNV { get; set; }

    public NhanVien? NhanVien { get; set; }
}
