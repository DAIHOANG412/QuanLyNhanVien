using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyNhanVien.Data;
using QuanLyNhanVien.Models;

namespace QuanLyNhanVien.Controllers;

[Authorize]
public class ChamCongController : Controller
{
    private readonly ApplicationDbContext _context;

    public ChamCongController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? thang, int? nam)
    {
        var now = DateTime.Now;
        var selectedThang = thang ?? now.Month;
        var selectedNam = nam ?? now.Year;
        var isAdmin = User.IsInRole("Admin");

        var query = _context.ChamCong
            .Include(c => c.NhanVien)
                .ThenInclude(nv => nv!.PhongBan)
            .Include(c => c.NhanVien)
                .ThenInclude(nv => nv!.ChucVu)
            .AsQueryable();

        if (!isAdmin)
        {
            var maNvClaim = User.FindFirst("MaNV")?.Value;
            if (int.TryParse(maNvClaim, out var currentMaNV))
            {
                query = query.Where(c => c.MaNV == currentMaNV);
            }
            else
            {
                query = query.Where(c => false);
            }
        }

        if (selectedThang > 0)
        {
            query = query.Where(c => c.Thang == selectedThang);
        }

        if (selectedNam > 0)
        {
            query = query.Where(c => c.Nam == selectedNam);
        }

        var danhSachChamCong = await query
            .OrderByDescending(c => c.Nam)
            .ThenByDescending(c => c.Thang)
            .ThenBy(c => c.NhanVien!.HoTen)
            .ToListAsync();

        var existingYears = await _context.ChamCong
            .Select(c => c.Nam)
            .Distinct()
            .ToListAsync();

        var minYear = Math.Min(now.Year - 3, existingYears.Any() ? existingYears.Min() : now.Year - 3);
        var maxYear = Math.Max(now.Year + 1, existingYears.Any() ? existingYears.Max() : now.Year + 1);
        var years = Enumerable.Range(minYear, maxYear - minYear + 1).Reverse().ToList();

        ViewBag.SelectedThang = selectedThang;
        ViewBag.SelectedNam = selectedNam;
        ViewBag.Years = years;
        ViewBag.TongQuyLuong = danhSachChamCong.Sum(c => c.TongLuong);

        return View(danhSachChamCong);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        var now = DateTime.Now;
        await PopulateNhanVienDataAsync();
        return View(new ChamCong
        {
            Thang = now.Month,
            Nam = now.Year,
            SoNgayCong = 26
        });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MaNV,Thang,Nam,SoNgayCong")] ChamCong chamCong)
    {
        if (chamCong.SoNgayCong < 0 || chamCong.SoNgayCong > 31)
        {
            ModelState.AddModelError(nameof(chamCong.SoNgayCong), "Số ngày công phải nằm trong khoảng từ 0 đến 31.");
        }

        if (chamCong.Nam < 2000 || chamCong.Nam > 2100)
        {
            ModelState.AddModelError(nameof(chamCong.Nam), "Năm không hợp lệ.");
        }

        var nhanVien = await _context.NhanVien
            .Include(nv => nv.ChucVu)
            .FirstOrDefaultAsync(nv => nv.MaNV == chamCong.MaNV);

        if (nhanVien == null)
        {
            ModelState.AddModelError(nameof(chamCong.MaNV), "Vui lòng chọn nhân viên hợp lệ.");
        }
        else
        {
            var isDuplicate = await _context.ChamCong.AnyAsync(c =>
                c.MaNV == chamCong.MaNV &&
                c.Thang == chamCong.Thang &&
                c.Nam == chamCong.Nam);

            if (isDuplicate)
            {
                ModelState.AddModelError(string.Empty, $"Nhân viên \"{nhanVien.HoTen}\" đã có bảng chấm công cho tháng {chamCong.Thang}/{chamCong.Nam}.");
            }
        }

        if (!ModelState.IsValid || nhanVien == null)
        {
            await PopulateNhanVienDataAsync(chamCong.MaNV);
            return View(chamCong);
        }

        var heSoPhuCap = nhanVien.ChucVu?.HeSoPhuCap ?? 1.0;
        chamCong.TongLuong = TinhTongLuong(nhanVien.LuongCoBan, chamCong.SoNgayCong, heSoPhuCap);

        _context.Add(chamCong);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Đã lưu chấm công tháng {chamCong.Thang}/{chamCong.Nam} cho \"{nhanVien.HoTen}\" (Tổng lương: {chamCong.TongLuong:N0} ₫).";
        return RedirectToAction(nameof(Index), new { thang = chamCong.Thang, nam = chamCong.Nam });
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var chamCong = await _context.ChamCong.FindAsync(id);
        if (chamCong == null)
        {
            return NotFound();
        }

        await PopulateNhanVienDataAsync(chamCong.MaNV);
        return View(chamCong);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("MaCC,MaNV,Thang,Nam,SoNgayCong")] ChamCong chamCong)
    {
        if (id != chamCong.MaCC)
        {
            return NotFound();
        }

        if (chamCong.SoNgayCong < 0 || chamCong.SoNgayCong > 31)
        {
            ModelState.AddModelError(nameof(chamCong.SoNgayCong), "Số ngày công phải nằm trong khoảng từ 0 đến 31.");
        }

        if (chamCong.Nam < 2000 || chamCong.Nam > 2100)
        {
            ModelState.AddModelError(nameof(chamCong.Nam), "Năm không hợp lệ.");
        }

        var nhanVien = await _context.NhanVien
            .Include(nv => nv.ChucVu)
            .FirstOrDefaultAsync(nv => nv.MaNV == chamCong.MaNV);

        if (nhanVien == null)
        {
            ModelState.AddModelError(nameof(chamCong.MaNV), "Vui lòng chọn nhân viên hợp lệ.");
        }
        else
        {
            var isDuplicate = await _context.ChamCong.AnyAsync(c =>
                c.MaCC != chamCong.MaCC &&
                c.MaNV == chamCong.MaNV &&
                c.Thang == chamCong.Thang &&
                c.Nam == chamCong.Nam);

            if (isDuplicate)
            {
                ModelState.AddModelError(string.Empty, $"Nhân viên \"{nhanVien.HoTen}\" đã có bảng chấm công khác cho tháng {chamCong.Thang}/{chamCong.Nam}.");
            }
        }

        if (!ModelState.IsValid || nhanVien == null)
        {
            await PopulateNhanVienDataAsync(chamCong.MaNV);
            return View(chamCong);
        }

        var heSoPhuCap = nhanVien.ChucVu?.HeSoPhuCap ?? 1.0;
        chamCong.TongLuong = TinhTongLuong(nhanVien.LuongCoBan, chamCong.SoNgayCong, heSoPhuCap);

        try
        {
            _context.Update(chamCong);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã cập nhật chấm công tháng {chamCong.Thang}/{chamCong.Nam} cho \"{nhanVien.HoTen}\" (Tổng lương: {chamCong.TongLuong:N0} ₫).";
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.ChamCong.AnyAsync(e => e.MaCC == chamCong.MaCC))
            {
                return NotFound();
            }
            throw;
        }

        return RedirectToAction(nameof(Index), new { thang = chamCong.Thang, nam = chamCong.Nam });
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var chamCong = await _context.ChamCong
            .Include(c => c.NhanVien)
                .ThenInclude(nv => nv!.PhongBan)
            .Include(c => c.NhanVien)
                .ThenInclude(nv => nv!.ChucVu)
            .FirstOrDefaultAsync(m => m.MaCC == id);

        if (chamCong == null)
        {
            return NotFound();
        }

        return View(chamCong);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var chamCong = await _context.ChamCong.FindAsync(id);
        if (chamCong == null)
        {
            TempData["ErrorMessage"] = "Không tìm thấy bản ghi chấm công cần xóa.";
            return RedirectToAction(nameof(Index));
        }

        var thang = chamCong.Thang;
        var nam = chamCong.Nam;

        _context.ChamCong.Remove(chamCong);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Đã xóa bản ghi chấm công tháng {thang}/{nam} thành công.";

        return RedirectToAction(nameof(Index), new { thang, nam });
    }

    private static decimal TinhTongLuong(decimal luongCoBan, double soNgayCong, double heSoPhuCap)
    {
        var tongLuong = (luongCoBan / 26m) * (decimal)soNgayCong * (decimal)heSoPhuCap;
        return Math.Round(tongLuong, 2, MidpointRounding.AwayFromZero);
    }

    private async Task PopulateNhanVienDataAsync(int? selectedMaNV = null)
    {
        var danhSachNhanVien = await _context.NhanVien
            .Include(nv => nv.PhongBan)
            .Include(nv => nv.ChucVu)
            .OrderBy(nv => nv.HoTen)
            .ToListAsync();

        var selectItems = danhSachNhanVien.Select(nv => new
        {
            nv.MaNV,
            DisplayText = $"{nv.HoTen} - {nv.PhongBan?.TenPB} ({nv.ChucVu?.TenCV})"
        }).ToList();

        ViewBag.MaNV = new SelectList(selectItems, "MaNV", "DisplayText", selectedMaNV);

        var salaryMap = danhSachNhanVien.ToDictionary(
            nv => nv.MaNV,
            nv => new
            {
                luongCoBan = nv.LuongCoBan,
                heSoPhuCap = nv.ChucVu?.HeSoPhuCap ?? 1.0,
                chucVu = nv.ChucVu?.TenCV ?? ""
            });

        ViewBag.SalaryDataJson = JsonSerializer.Serialize(salaryMap);
    }
}
