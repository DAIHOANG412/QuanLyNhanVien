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

        var maNvClaim = User.FindFirst("MaNV")?.Value;
        int.TryParse(maNvClaim, out var currentMaNV);

        var query = _context.ChamCong
            .Include(c => c.NhanVien)
                .ThenInclude(nv => nv!.PhongBan)
            .Include(c => c.NhanVien)
                .ThenInclude(nv => nv!.ChucVu)
            .AsQueryable();

        if (!isAdmin)
        {
            if (currentMaNV > 0)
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

        // Kiểm tra trạng thái tự chấm công hôm nay của người đang đăng nhập
        var daChamCongHomNay = false;
        DateTime? thoiGianChamCongHomNay = null;
        if (currentMaNV > 0)
        {
            var banGhiThangNay = await _context.ChamCong
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.MaNV == currentMaNV && c.Thang == now.Month && c.Nam == now.Year);

            if (banGhiThangNay?.NgayChamCongGanNhat?.Date == now.Date)
            {
                daChamCongHomNay = true;
                thoiGianChamCongHomNay = banGhiThangNay.NgayChamCongGanNhat;
            }
        }

        ViewBag.SelectedThang = selectedThang;
        ViewBag.SelectedNam = selectedNam;
        ViewBag.Years = years;
        ViewBag.TongQuyLuong = danhSachChamCong.Sum(c => c.TongLuong);
        ViewBag.DaChamCongHomNay = daChamCongHomNay;
        ViewBag.ThoiGianChamCongHomNay = thoiGianChamCongHomNay;

        return View(danhSachChamCong);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChamCongHomNay()
    {
        var maNvClaim = User.FindFirst("MaNV")?.Value;
        if (!int.TryParse(maNvClaim, out var currentMaNV) || currentMaNV <= 0)
        {
            TempData["ErrorMessage"] = "Không xác định được hồ sơ nhân viên của tài khoản đang đăng nhập.";
            return RedirectToAction(nameof(Index));
        }

        var nhanVien = await _context.NhanVien
            .Include(nv => nv.ChucVu)
            .FirstOrDefaultAsync(nv => nv.MaNV == currentMaNV);

        if (nhanVien == null)
        {
            TempData["ErrorMessage"] = "Không tìm thấy thông tin nhân viên trong hệ thống.";
            return RedirectToAction(nameof(Index));
        }

        var now = DateTime.Now;
        var heSoPhuCap = nhanVien.ChucVu?.HeSoPhuCap ?? 1.0;

        var chamCong = await _context.ChamCong
            .FirstOrDefaultAsync(c => c.MaNV == currentMaNV && c.Thang == now.Month && c.Nam == now.Year);

        if (chamCong != null)
        {
            if (chamCong.NgayChamCongGanNhat?.Date == now.Date)
            {
                TempData["ErrorMessage"] = $"Bạn đã chấm công ngày hôm nay ({now:dd/MM/yyyy}) lúc {chamCong.NgayChamCongGanNhat:HH:mm} rồi.";
                return RedirectToAction(nameof(Index), new { thang = now.Month, nam = now.Year });
            }

            if (chamCong.SoNgayCong >= 31)
            {
                TempData["ErrorMessage"] = $"Số ngày công tháng {now.Month}/{now.Year} đã đạt giới hạn tối đa (31 ngày).";
                return RedirectToAction(nameof(Index), new { thang = now.Month, nam = now.Year });
            }

            chamCong.SoNgayCong += 1;
            chamCong.NgayChamCongGanNhat = now;
            chamCong.TongLuong = TinhTongLuong(nhanVien.LuongCoBan, chamCong.SoNgayCong, heSoPhuCap);
            _context.Update(chamCong);
        }
        else
        {
            chamCong = new ChamCong
            {
                MaNV = currentMaNV,
                Thang = now.Month,
                Nam = now.Year,
                SoNgayCong = 1,
                NgayChamCongGanNhat = now,
                TongLuong = TinhTongLuong(nhanVien.LuongCoBan, 1, heSoPhuCap)
            };
            _context.Add(chamCong);
        }

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Chấm công thành công ngày {now:dd/MM/yyyy} lúc {now:HH:mm}! Tổng ngày công tháng {now.Month}/{now.Year}: {chamCong.SoNgayCong:0.##} ngày (Tổng lương tạm tính: {chamCong.TongLuong:N0} ₫).";
        return RedirectToAction(nameof(Index), new { thang = now.Month, nam = now.Year });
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

        var existingChamCong = await _context.ChamCong.FirstOrDefaultAsync(c => c.MaCC == id);
        if (existingChamCong == null)
        {
            return NotFound();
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
        existingChamCong.MaNV = chamCong.MaNV;
        existingChamCong.Thang = chamCong.Thang;
        existingChamCong.Nam = chamCong.Nam;
        existingChamCong.SoNgayCong = chamCong.SoNgayCong;
        existingChamCong.TongLuong = TinhTongLuong(nhanVien.LuongCoBan, chamCong.SoNgayCong, heSoPhuCap);

        try
        {
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đã cập nhật chấm công tháng {existingChamCong.Thang}/{existingChamCong.Nam} cho \"{nhanVien.HoTen}\" (Tổng lương: {existingChamCong.TongLuong:N0} ₫).";
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.ChamCong.AnyAsync(e => e.MaCC == existingChamCong.MaCC))
            {
                return NotFound();
            }
            throw;
        }

        return RedirectToAction(nameof(Index), new { thang = existingChamCong.Thang, nam = existingChamCong.Nam });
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
