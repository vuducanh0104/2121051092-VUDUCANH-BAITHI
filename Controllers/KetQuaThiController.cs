using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyFirstMVC.Data;
using MyFirstMVC.Models;
using MyFirstMVC.Services;
using MyFirstMVC.ViewModels;

namespace MyFirstMVC.Controllers;

[Authorize]
public class KetQuaThiController : Controller
{
    private readonly QuanLyKetQuaContext _context;
    private readonly KetQuaThiService _service;

    public KetQuaThiController(QuanLyKetQuaContext context, KetQuaThiService service)
    {
        _context = context;
        _service = service;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.KetQuaThi
            .Include(x => x.SinhVien)
            .Include(x => x.BaiThi)
            .AsQueryable();

        if (User.IsInRole("SinhVien"))
        {
            var studentClaim = User.FindFirst("MaSinhVien")?.Value;
            if (!int.TryParse(studentClaim, out var studentId))
            {
                return Forbid();
            }

            query = query.Where(x => x.MaSinhVien == studentId);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x =>
                x.SinhVien!.HoTen.Contains(search) ||
                x.BaiThi!.TenBaiThi.Contains(search));
        }

        ViewBag.Search = search;
        return View(await query.OrderByDescending(x => x.NgayNhap).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        if (User.IsInRole("SinhVien"))
        {
            var studentClaim = User.FindFirst("MaSinhVien")?.Value;
            if (!int.TryParse(studentClaim, out var studentId) ||
                !await _context.KetQuaThi.AnyAsync(x => x.MaKetQuaThi == id && x.MaSinhVien == studentId))
            {
                return Forbid();
            }
        }

        try
        {
            return View(await _service.GetDetailsAsync(id));
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

    [Authorize(Roles = "GiaoVien")]
    public async Task<IActionResult> Create(int? maBaiThi)
    {
        var model = await BuildFormAsync();
        if (maBaiThi.HasValue)
        {
            model.MaBaiThi = maBaiThi.Value;
            await LoadQuestionsAsync(model);
        }
        return View(model);
    }

    [HttpPost]
    [Authorize(Roles = "GiaoVien")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(KetQuaThiFormViewModel model)
    {
        await LoadQuestionsAsync(model);
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync(model);
            return View(model);
        }

        try
        {
            var (total, status) = await _service.TinhKetQuaAsync(model.MaBaiThi, model.DiemCauHoi);
            var result = new KetQuaThi
            {
                MaSinhVien = model.MaSinhVien,
                MaBaiThi = model.MaBaiThi,
                NgayNhap = DateTime.Now,
                TongDiem = total,
                TrangThai = status
            };
            _context.KetQuaThi.Add(result);
            await _context.SaveChangesAsync();

            foreach (var input in model.DiemCauHoi)
            {
                _context.DiemCauHoi.Add(new DiemCauHoi
                {
                    MaKetQuaThi = result.MaKetQuaThi,
                    MaCauHoi = input.MaCauHoi,
                    DiemDat = input.DiemDat
                });
            }
            await _context.SaveChangesAsync();
            TempData["Success"] = "Đã lưu kết quả thi và đánh giá chuẩn đầu ra.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await LoadOptionsAsync(model);
            return View(model);
        }
    }

    [Authorize(Roles = "GiaoVien")]
    public async Task<IActionResult> Edit(int id)
    {
        var result = await _context.KetQuaThi
            .Include(x => x.DiemCauHoi)
            .FirstOrDefaultAsync(x => x.MaKetQuaThi == id);
        if (result is null) return NotFound();

        var model = await BuildFormAsync();
        model.MaKetQuaThi = result.MaKetQuaThi;
        model.MaSinhVien = result.MaSinhVien;
        model.MaBaiThi = result.MaBaiThi;
        model.NgayNhap = result.NgayNhap;
        await LoadQuestionsAsync(model);

        foreach (var input in model.DiemCauHoi)
        {
            input.DiemDat = result.DiemCauHoi.FirstOrDefault(x => x.MaCauHoi == input.MaCauHoi)?.DiemDat ?? 0;
        }
        return View(model);
    }

    [HttpPost]
    [Authorize(Roles = "GiaoVien")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, KetQuaThiFormViewModel model)
    {
        if (id != model.MaKetQuaThi) return NotFound();
        var result = await _context.KetQuaThi
            .Include(x => x.DiemCauHoi)
            .FirstOrDefaultAsync(x => x.MaKetQuaThi == id);
        if (result is null) return NotFound();

        await LoadQuestionsAsync(model);
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync(model);
            return View(model);
        }

        try
        {
            var (total, status) = await _service.TinhKetQuaAsync(model.MaBaiThi, model.DiemCauHoi);
            result.MaSinhVien = model.MaSinhVien;
            result.MaBaiThi = model.MaBaiThi;
            result.TongDiem = total;
            result.TrangThai = status;
            _context.DiemCauHoi.RemoveRange(result.DiemCauHoi);
            await _context.SaveChangesAsync();

            foreach (var input in model.DiemCauHoi)
            {
                _context.DiemCauHoi.Add(new DiemCauHoi
                {
                    MaKetQuaThi = result.MaKetQuaThi,
                    MaCauHoi = input.MaCauHoi,
                    DiemDat = input.DiemDat
                });
            }
            await _context.SaveChangesAsync();
            TempData["Success"] = "Đã cập nhật kết quả thi.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await LoadOptionsAsync(model);
            return View(model);
        }
    }

    [Authorize(Roles = "GiaoVien")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _context.KetQuaThi
            .Include(x => x.SinhVien)
            .Include(x => x.BaiThi)
            .FirstOrDefaultAsync(x => x.MaKetQuaThi == id);
        return result is null ? NotFound() : View(result);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "GiaoVien")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _context.KetQuaThi.FindAsync(id);
        if (result is null) return NotFound();
        _context.KetQuaThi.Remove(result);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã xóa kết quả thi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<KetQuaThiFormViewModel> BuildFormAsync()
    {
        var model = new KetQuaThiFormViewModel();
        await LoadOptionsAsync(model);
        return model;
    }

    private async Task LoadOptionsAsync(KetQuaThiFormViewModel model)
    {
        model.SinhVienOptions = await _context.SinhVien
            .OrderBy(x => x.HoTen)
            .Select(x => new SelectListItem { Value = x.MaSinhVien.ToString(), Text = $"{x.HoTen} - {x.Lop}" })
            .ToListAsync();
        model.BaiThiOptions = await _context.BaiThi
            .Include(x => x.MonHoc)
            .OrderBy(x => x.TenBaiThi)
            .Select(x => new SelectListItem { Value = x.MaBaiThi.ToString(), Text = $"{x.TenBaiThi} ({x.MonHoc!.MaMon})" })
            .ToListAsync();
    }

    private async Task LoadQuestionsAsync(KetQuaThiFormViewModel model)
    {
        await LoadOptionsAsync(model);
        if (model.MaBaiThi <= 0) return;

        var postedScores = model.DiemCauHoi.ToDictionary(x => x.MaCauHoi, x => x.DiemDat);
        model.DiemCauHoi = await _context.CauHoi
            .Include(x => x.ChuanDauRa)
            .Where(x => x.MaBaiThi == model.MaBaiThi)
            .OrderBy(x => x.MaCauHoi)
            .Select(x => new DiemCauHoiInputViewModel
            {
                MaCauHoi = x.MaCauHoi,
                NoiDung = x.NoiDung,
                MaCDR = x.ChuanDauRa!.MaCDR,
                DiemToiDa = x.DiemToiDa
            }).ToListAsync();

        foreach (var input in model.DiemCauHoi)
        {
            if (postedScores.TryGetValue(input.MaCauHoi, out var score))
                input.DiemDat = score;
        }
    }
}