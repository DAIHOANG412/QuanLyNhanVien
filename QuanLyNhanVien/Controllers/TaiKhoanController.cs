using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyNhanVien.Data;
using QuanLyNhanVien.Models;
using QuanLyNhanVien.Models.ViewModels;

namespace QuanLyNhanVien.Controllers;

[Authorize(Roles = "Admin")]
public class TaiKhoanController : Controller
{
    private readonly ApplicationDbContext _context;

    public TaiKhoanController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var danhSachTaiKhoan = await _context.TaiKhoan
            .Include(t => t.NhanVien)
                .ThenInclude(nv => nv!.PhongBan)
            .Include(t => t.NhanVien)
                .ThenInclude(nv => nv!.ChucVu)
            .OrderBy(t => t.QuyenHan)
            .ThenBy(t => t.TenDangNhap)
            .ToListAsync();

        ViewBag.CurrentUsername = User.FindFirst("TenDangNhap")?.Value ?? User.Identity?.Name ?? "";
        return View(danhSachTaiKhoan);
    }

    public async Task<IActionResult> Create()
    {
        await PopulateAvailableNhanVienAsync();
        return View(new TaiKhoan { QuyenHan = "User" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("TenDangNhap,MatKhau,QuyenHan,MaNV")] TaiKhoan taiKhoan)
    {
        taiKhoan.TenDangNhap = (taiKhoan.TenDangNhap ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(taiKhoan.TenDangNhap))
        {
            ModelState.AddModelError(nameof(taiKhoan.TenDangNhap), "Vui lòng nhập tên đăng nhập.");
        }
        else if (await _context.TaiKhoan.AnyAsync(t => t.TenDangNhap == taiKhoan.TenDangNhap))
        {
            ModelState.AddModelError(nameof(taiKhoan.TenDangNhap), $"Tên đăng nhập \"{taiKhoan.TenDangNhap}\" đã tồn tại.");
        }

        if (taiKhoan.QuyenHan != "Admin" && taiKhoan.QuyenHan != "User")
        {
            ModelState.AddModelError(nameof(taiKhoan.QuyenHan), "Quyền hạn chỉ được chọn \"Admin\" hoặc \"User\".");
        }

        var nhanVien = await _context.NhanVien
            .Include(nv => nv.TaiKhoan)
            .FirstOrDefaultAsync(nv => nv.MaNV == taiKhoan.MaNV);

        if (nhanVien == null)
        {
            ModelState.AddModelError(nameof(taiKhoan.MaNV), "Vui lòng chọn nhân viên hợp lệ.");
        }
        else if (nhanVien.TaiKhoan != null)
        {
            ModelState.AddModelError(nameof(taiKhoan.MaNV), $"Nhân viên \"{nhanVien.HoTen}\" đã có tài khoản đăng nhập.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateAvailableNhanVienAsync(taiKhoan.MaNV);
            return View(taiKhoan);
        }

        _context.TaiKhoan.Add(taiKhoan);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Đã cấp tài khoản \"{taiKhoan.TenDangNhap}\" ({taiKhoan.QuyenHan}) cho nhân viên \"{nhanVien!.HoTen}\".";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return NotFound();
        }

        var taiKhoan = await _context.TaiKhoan
            .Include(t => t.NhanVien)
            .FirstOrDefaultAsync(t => t.TenDangNhap == id);

        if (taiKhoan == null)
        {
            return NotFound();
        }

        var viewModel = new TaiKhoanEditViewModel
        {
            TenDangNhap = taiKhoan.TenDangNhap,
            HoTenNhanVien = taiKhoan.NhanVien?.HoTen ?? $"NV #{taiKhoan.MaNV}",
            MaNV = taiKhoan.MaNV,
            QuyenHan = taiKhoan.QuyenHan
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, TaiKhoanEditViewModel model)
    {
        if (!string.Equals(id, model.TenDangNhap, StringComparison.Ordinal))
        {
            return NotFound();
        }

        if (model.QuyenHan != "Admin" && model.QuyenHan != "User")
        {
            ModelState.AddModelError(nameof(model.QuyenHan), "Quyền hạn chỉ được chọn \"Admin\" hoặc \"User\".");
        }

        var taiKhoan = await _context.TaiKhoan
            .Include(t => t.NhanVien)
            .FirstOrDefaultAsync(t => t.TenDangNhap == id);

        if (taiKhoan == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            model.HoTenNhanVien = taiKhoan.NhanVien?.HoTen ?? $"NV #{taiKhoan.MaNV}";
            model.MaNV = taiKhoan.MaNV;
            return View(model);
        }

        if (!string.IsNullOrWhiteSpace(model.MatKhauMoi))
        {
            taiKhoan.MatKhau = model.MatKhauMoi;
        }

        taiKhoan.QuyenHan = model.QuyenHan;

        _context.Update(taiKhoan);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Đã cập nhật tài khoản \"{taiKhoan.TenDangNhap}\" thành công.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return NotFound();
        }

        var currentUsername = User.FindFirst("TenDangNhap")?.Value ?? User.Identity?.Name;
        if (string.Equals(id, currentUsername, StringComparison.OrdinalIgnoreCase))
        {
            TempData["ErrorMessage"] = "Bạn không thể tự xóa tài khoản đang đăng nhập.";
            return RedirectToAction(nameof(Index));
        }

        var taiKhoan = await _context.TaiKhoan
            .Include(t => t.NhanVien)
                .ThenInclude(nv => nv!.PhongBan)
            .FirstOrDefaultAsync(t => t.TenDangNhap == id);

        if (taiKhoan == null)
        {
            return NotFound();
        }

        return View(taiKhoan);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var currentUsername = User.FindFirst("TenDangNhap")?.Value ?? User.Identity?.Name;
        if (string.Equals(id, currentUsername, StringComparison.OrdinalIgnoreCase))
        {
            TempData["ErrorMessage"] = "Bạn không thể tự xóa tài khoản đang đăng nhập.";
            return RedirectToAction(nameof(Index));
        }

        var taiKhoan = await _context.TaiKhoan.FindAsync(id);
        if (taiKhoan == null)
        {
            TempData["ErrorMessage"] = "Không tìm thấy tài khoản cần xóa.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            _context.TaiKhoan.Remove(taiKhoan);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã xóa tài khoản \"{taiKhoan.TenDangNhap}\" thành công.";
        }
        catch (DbUpdateException)
        {
            TempData["ErrorMessage"] = $"Không thể xóa tài khoản \"{taiKhoan.TenDangNhap}\" do lỗi ràng buộc dữ liệu.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateAvailableNhanVienAsync(int? selectedMaNV = null)
    {
        var nhanVienChuaCoTK = await _context.NhanVien
            .Include(nv => nv.PhongBan)
            .Where(nv => nv.TaiKhoan == null)
            .OrderBy(nv => nv.HoTen)
            .Select(nv => new
            {
                nv.MaNV,
                DisplayText = $"{nv.HoTen} (#{nv.MaNV} - {(nv.PhongBan != null ? nv.PhongBan.TenPB : "Chưa có PB")})"
            })
            .ToListAsync();

        ViewBag.HasAvailableNhanVien = nhanVienChuaCoTK.Any();
        ViewBag.MaNV = new SelectList(nhanVienChuaCoTK, "MaNV", "DisplayText", selectedMaNV);
    }
}
