using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyNhanVien.Data;
using QuanLyNhanVien.Models;

namespace QuanLyNhanVien.Controllers;

[Authorize(Roles = "Admin")]
public class ChucVuController : Controller
{
    private readonly ApplicationDbContext _context;

    public ChucVuController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var danhSachChucVu = await _context.ChucVu
            .Include(c => c.NhanVien)
            .OrderBy(c => c.MaCV)
            .ToListAsync();

        return View(danhSachChucVu);
    }

    public IActionResult Create()
    {
        return View(new ChucVu { HeSoPhuCap = 1.0 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("TenCV,HeSoPhuCap")] ChucVu chucVu)
    {
        if (chucVu.HeSoPhuCap <= 0)
        {
            ModelState.AddModelError(nameof(chucVu.HeSoPhuCap), "Hệ số phụ cấp phải lớn hơn 0.");
        }

        if (!ModelState.IsValid)
        {
            return View(chucVu);
        }

        _context.Add(chucVu);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Đã thêm chức vụ \"{chucVu.TenCV}\" thành công.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var chucVu = await _context.ChucVu.FindAsync(id);
        if (chucVu == null)
        {
            return NotFound();
        }

        return View(chucVu);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("MaCV,TenCV,HeSoPhuCap")] ChucVu chucVu)
    {
        if (id != chucVu.MaCV)
        {
            return NotFound();
        }

        if (chucVu.HeSoPhuCap <= 0)
        {
            ModelState.AddModelError(nameof(chucVu.HeSoPhuCap), "Hệ số phụ cấp phải lớn hơn 0.");
        }

        if (!ModelState.IsValid)
        {
            return View(chucVu);
        }

        try
        {
            _context.Update(chucVu);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã cập nhật chức vụ \"{chucVu.TenCV}\" thành công.";
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.ChucVu.AnyAsync(e => e.MaCV == chucVu.MaCV))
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

        var chucVu = await _context.ChucVu
            .Include(c => c.NhanVien)
            .FirstOrDefaultAsync(m => m.MaCV == id);

        if (chucVu == null)
        {
            return NotFound();
        }

        return View(chucVu);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var chucVu = await _context.ChucVu.FindAsync(id);
        if (chucVu == null)
        {
            TempData["ErrorMessage"] = "Không tìm thấy chức vụ cần xóa.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            _context.ChucVu.Remove(chucVu);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã xóa chức vụ \"{chucVu.TenCV}\" thành công.";
        }
        catch (DbUpdateException)
        {
            TempData["ErrorMessage"] = $"Không thể xóa chức vụ \"{chucVu.TenCV}\" vì đang có nhân viên giữ chức vụ này. Vui lòng cập nhật chức vụ cho nhân viên trước khi xóa.";
        }
        catch (Exception)
        {
            TempData["ErrorMessage"] = $"Đã xảy ra lỗi khi xóa chức vụ \"{chucVu.TenCV}\".";
        }

        return RedirectToAction(nameof(Index));
    }
}
