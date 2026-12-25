using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyFirstMVC.Data;
using MyFirstMVC.Models;

namespace MyFirstMVC.Controllers;

[Authorize(Roles = "GiaoVien")]
public class CauHoiController : Controller
{
    private readonly QuanLyKetQuaContext _context;
    public CauHoiController(QuanLyKetQuaContext context) => _context = context;

    public async Task<IActionResult> Index(int? maBaiThi)
    {
        var query = _context.CauHoi
            .Include(x => x.BaiThi)
            .Include(x => x.ChuanDauRa)
            .AsQueryable();
        if (maBaiThi.HasValue) query = query.Where(x => x.MaBaiThi == maBaiThi);
        await LoadOptionsAsync();
        ViewBag.MaBaiThi = maBaiThi;
        return View(await query.OrderBy(x => x.MaBaiThi).ThenBy(x => x.MaCauHoi).ToListAsync());
    }

    public async Task<IActionResult> Create(int? maBaiThi)
    {
        await LoadOptionsAsync();
        return View(new CauHoi { MaBaiThi = maBaiThi ?? 0 });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CauHoi model)
    {
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return View(model);
        }
        _context.CauHoi.Add(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã thêm câu hỏi.";
        return RedirectToAction(nameof(Index), new { maBaiThi = model.MaBaiThi });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await _context.CauHoi.FindAsync(id);
        if (model is null) return NotFound();
        await LoadOptionsAsync();
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CauHoi model)
    {
        if (id != model.MaCauHoi) return NotFound();
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return View(model);
        }
        _context.Update(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật câu hỏi.";
        return RedirectToAction(nameof(Index), new { maBaiThi = model.MaBaiThi });
    }

    public async Task<IActionResult> Delete(int id)
    {
        var model = await _context.CauHoi
            .Include(x => x.BaiThi)
            .Include(x => x.ChuanDauRa)
            .FirstOrDefaultAsync(x => x.MaCauHoi == id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var model = await _context.CauHoi.FindAsync(id);
        if (model is null) return NotFound();
        _context.CauHoi.Remove(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã xóa câu hỏi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadOptionsAsync()
    {
        ViewBag.BaiThiOptions = await _context.BaiThi
            .OrderBy(x => x.TenBaiThi)
            .Select(x => new SelectListItem { Value = x.MaBaiThi.ToString(), Text = x.TenBaiThi })
            .ToListAsync();
        ViewBag.CdrOptions = await _context.ChuanDauRa
            .Include(x => x.MonHoc)
            .OrderBy(x => x.MaMonHoc).ThenBy(x => x.MaCDR)
            .Select(x => new SelectListItem
            {
                Value = x.MaChuanDauRa.ToString(),
                Text = $"{x.MonHoc!.MaMon} - {x.MaCDR}: {x.TenChuanDauRa}"
            }).ToListAsync();
    }
}
