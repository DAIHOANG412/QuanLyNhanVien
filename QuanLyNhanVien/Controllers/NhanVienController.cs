using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyNhanVien.Data;
using QuanLyNhanVien.Models;

namespace QuanLyNhanVien.Controllers;

[Authorize]
public class NhanVienController : Controller
{
    private readonly ApplicationDbContext _context;

    public NhanVienController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? searchString, int? maPB)
    {
        var query = _context.NhanVien
            .Include(n => n.PhongBan)
            .Include(n => n.ChucVu)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            var keyword = searchString.Trim();
            query = query.Where(n => n.HoTen.Contains(keyword));
        }

        if (maPB.HasValue && maPB.Value > 0)
        {
            query = query.Where(n => n.MaPB == maPB.Value);
        }

        ViewBag.SearchString = searchString;
        ViewBag.SelectedMaPB = maPB;
        ViewBag.PhongBan = new SelectList(
            await _context.PhongBan.OrderBy(p => p.TenPB).ToListAsync(),
            "MaPB",
            "TenPB",
            maPB);

        var danhSachNhanVien = await query
            .OrderBy(n => n.MaNV)
            .ToListAsync();

        return View(danhSachNhanVien);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        await PopulateDropdownsAsync();
        return View(new NhanVien { NgaySinh = new DateTime(1998, 1, 1) });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("HoTen,NgaySinh,GioiTinh,SDT,Email,LuongCoBan,MaPB,MaCV")] NhanVien nhanVien)
    {
        if (nhanVien.LuongCoBan < 0)
        {
            ModelState.AddModelError(nameof(nhanVien.LuongCoBan), "Lương cơ bản không được nhỏ hơn 0.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync(nhanVien.MaPB, nhanVien.MaCV);
            return View(nhanVien);
        }

        _context.Add(nhanVien);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Đã thêm nhân viên \"{nhanVien.HoTen}\" thành công.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var nhanVien = await _context.NhanVien.FindAsync(id);
        if (nhanVien == null)
        {
            return NotFound();
        }

        await PopulateDropdownsAsync(nhanVien.MaPB, nhanVien.MaCV);
        return View(nhanVien);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("MaNV,HoTen,NgaySinh,GioiTinh,SDT,Email,LuongCoBan,MaPB,MaCV")] NhanVien nhanVien)
    {
        if (id != nhanVien.MaNV)
        {
            return NotFound();
        }

        if (nhanVien.LuongCoBan < 0)
        {
            ModelState.AddModelError(nameof(nhanVien.LuongCoBan), "Lương cơ bản không được nhỏ hơn 0.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync(nhanVien.MaPB, nhanVien.MaCV);
            return View(nhanVien);
        }

        try
        {
            _context.Update(nhanVien);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã cập nhật nhân viên \"{nhanVien.HoTen}\" thành công.";
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.NhanVien.AnyAsync(e => e.MaNV == nhanVien.MaNV))
            {
                return NotFound();
            }
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var nhanVien = await _context.NhanVien
            .Include(n => n.PhongBan)
            .Include(n => n.ChucVu)
            .Include(n => n.TaiKhoan)
            .FirstOrDefaultAsync(m => m.MaNV == id);

        if (nhanVien == null)
        {
            return NotFound();
        }

        return View(nhanVien);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var nhanVien = await _context.NhanVien.FindAsync(id);
        if (nhanVien == null)
        {
            TempData["ErrorMessage"] = "Không tìm thấy nhân viên cần xóa.";
            return RedirectToAction(nameof(Index));
        }

        var currentMaNV = User.FindFirst("MaNV")?.Value;
        if (currentMaNV == nhanVien.MaNV.ToString())
        {
            TempData["ErrorMessage"] = "Bạn không thể tự xóa hồ sơ nhân viên của tài khoản đang đăng nhập.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            _context.NhanVien.Remove(nhanVien);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã xóa nhân viên \"{nhanVien.HoTen}\" thành công.";
        }
        catch (DbUpdateException)
        {
            TempData["ErrorMessage"] = $"Không thể xóa nhân viên \"{nhanVien.HoTen}\" do ràng buộc dữ liệu.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDropdownsAsync(int? selectedMaPB = null, int? selectedMaCV = null)
    {
        ViewBag.MaPB = new SelectList(
            await _context.PhongBan.OrderBy(p => p.TenPB).ToListAsync(),
            "MaPB",
            "TenPB",
            selectedMaPB);

        ViewBag.MaCV = new SelectList(
            await _context.ChucVu.OrderBy(c => c.TenCV).ToListAsync(),
            "MaCV",
            "TenCV",
            selectedMaCV);
    }
}
