namespace QuanLyNhanVien.Models.ViewModels;

public class DashboardViewModel
{
    public int TongNhanVien { get; set; }
    public int TongPhongBan { get; set; }
    public int TongChucVu { get; set; }
    public decimal QuyLuongThangHienTai { get; set; }
    public decimal TongLuongCoBan { get; set; }
    public bool CoDuLieuChamCongThangHienTai { get; set; }
    public int ThangHienTai { get; set; }
    public int NamHienTai { get; set; }
    public List<ThongKePhongBanViewModel> ThongKePhongBan { get; set; } = new();
}

public class ThongKePhongBanViewModel
{
    public int MaPB { get; set; }
    public string TenPB { get; set; } = string.Empty;
    public string? MoTa { get; set; }
    public int SoLuongNhanVien { get; set; }
    public double TyLePhanTram { get; set; }
    public decimal TongLuongCoBan { get; set; }
}
