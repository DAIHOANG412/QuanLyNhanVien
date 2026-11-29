using System.ComponentModel.DataAnnotations;

namespace QuanLyNhanVien.Models.ViewModels;

public class TaiKhoanEditViewModel
{
    [Required]
    [Display(Name = "Tên đăng nhập")]
    public string TenDangNhap { get; set; } = string.Empty;

    [Display(Name = "Nhân viên")]
    public string HoTenNhanVien { get; set; } = string.Empty;

    public int MaNV { get; set; }

    [MaxLength(255, ErrorMessage = "Mật khẩu tối đa 255 ký tự.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mật khẩu mới")]
    public string? MatKhauMoi { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn quyền hạn.")]
    [MaxLength(20)]
    [Display(Name = "Quyền hạn")]
    public string QuyenHan { get; set; } = "User";
}
