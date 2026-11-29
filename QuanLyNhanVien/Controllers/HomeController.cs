using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyNhanVien.Data;
using QuanLyNhanVien.Models;
using QuanLyNhanVien.Models.ViewModels;

namespace QuanLyNhanVien.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var now = DateTime.Now;

        var tongNhanVien = await _context.NhanVien.CountAsync();
        var tongPhongBan = await _context.PhongBan.CountAsync();
        var tongChucVu = await _context.ChucVu.CountAsync();

        var coDuLieuChamCong = await _context.ChamCong
            .AnyAsync(c => c.Thang == now.Month && c.Nam == now.Year);

        var quyLuongThangHienTai = coDuLieuChamCong
            ? await _context.ChamCong
                .Where(c => c.Thang == now.Month && c.Nam == now.Year)
                .SumAsync(c => (decimal?)c.TongLuong) ?? 0m
            : 0m;

        var tongLuongCoBan = await _context.NhanVien
            .SumAsync(nv => (decimal?)nv.LuongCoBan) ?? 0m;

        var thongKePhongBan = await _context.PhongBan
            .Select(pb => new ThongKePhongBanViewModel
            {
                MaPB = pb.MaPB,
                TenPB = pb.TenPB,
                MoTa = pb.MoTa,
                SoLuongNhanVien = pb.NhanVien.Count(),
                TongLuongCoBan = pb.NhanVien.Sum(nv => (decimal?)nv.LuongCoBan) ?? 0m
            })
            .OrderByDescending(x => x.SoLuongNhanVien)
            .ThenBy(x => x.TenPB)
            .ToListAsync();

        foreach (var item in thongKePhongBan)
        {
            item.TyLePhanTram = tongNhanVien > 0
                ? Math.Round((double)item.SoLuongNhanVien * 100.0 / tongNhanVien, 1)
                : 0;
        }

        var viewModel = new DashboardViewModel
        {
            TongNhanVien = tongNhanVien,
            TongPhongBan = tongPhongBan,
            TongChucVu = tongChucVu,
            QuyLuongThangHienTai = quyLuongThangHienTai,
            TongLuongCoBan = tongLuongCoBan,
            CoDuLieuChamCongThangHienTai = coDuLieuChamCong,
            ThangHienTai = now.Month,
            NamHienTai = now.Year,
            ThongKePhongBan = thongKePhongBan
        };

        return View(viewModel);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
