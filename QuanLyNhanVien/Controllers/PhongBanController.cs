using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyNhanVien.Data;
using QuanLyNhanVien.Models;

namespace QuanLyNhanVien.Controllers;

[Authorize(Roles = "Admin")]
public class PhongBanController : Controller
{
    private readonly ApplicationDbContext _context;

    public PhongBanController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var danhSachPhongBan = await _context.PhongBan
            .Include(p => p.NhanVien)
            .OrderBy(p => p.MaPB)
            .ToListAsync();

        return View(danhSachPhongBan);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("TenPB,MoTa")] PhongBan phongBan)
    {
        if (!ModelState.IsValid)
        {
            return View(phongBan);
        }

        _context.Add(phongBan);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Đã thêm phòng ban \"{phongBan.TenPB}\" thành công.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var phongBan = await _context.PhongBan.FindAsync(id);
        if (phongBan == null)
        {
            return NotFound();
        }

        return View(phongBan);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("MaPB,TenPB,MoTa")] PhongBan phongBan)
    {
        if (id != phongBan.MaPB)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(phongBan);
        }

        try
        {
            _context.Update(phongBan);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã cập nhật phòng ban \"{phongBan.TenPB}\" thành công.";
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.PhongBan.AnyAsync(e => e.MaPB == phongBan.MaPB))
            {
                return NotFound();
            }
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var phongBan = await _context.PhongBan
            .Include(p => p.NhanVien)
            .FirstOrDefaultAsync(m => m.MaPB == id);

        if (phongBan == null)
        {
            return NotFound();
        }

        return View(phongBan);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var phongBan = await _context.PhongBan.FindAsync(id);
        if (phongBan == null)
        {
            TempData["ErrorMessage"] = "Không tìm thấy phòng ban cần xóa.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            _context.PhongBan.Remove(phongBan);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã xóa phòng ban \"{phongBan.TenPB}\" thành công.";
        }
        catch (DbUpdateException)
        {
            TempData["ErrorMessage"] = $"Không thể xóa phòng ban \"{phongBan.TenPB}\" vì đang có nhân viên trực thuộc. Vui lòng chuyển nhân viên sang phòng ban khác trước khi xóa.";
        }
        catch (Exception)
        {
            TempData["ErrorMessage"] = $"Đã xảy ra lỗi khi xóa phòng ban \"{phongBan.TenPB}\".";
        }

        return RedirectToAction(nameof(Index));
    }
}
