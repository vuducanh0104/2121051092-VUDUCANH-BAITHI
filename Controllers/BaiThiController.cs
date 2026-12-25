using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyFirstMVC.Data;
using MyFirstMVC.Models;

namespace MyFirstMVC.Controllers;

[Authorize(Roles = "GiaoVien")]
public class BaiThiController : Controller
{
    private readonly QuanLyKetQuaContext _context;
    public BaiThiController(QuanLyKetQuaContext context) => _context = context;

    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.BaiThi.Include(x => x.MonHoc).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.TenBaiThi.Contains(search));
        ViewBag.Search = search;
        return View(await query.OrderByDescending(x => x.NgayThi).ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        await LoadOptionsAsync();
        return View(new BaiThi { NgayThi = DateTime.Today });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BaiThi model)
    {
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return View(model);
        }
        _context.BaiThi.Add(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã thêm bài thi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await _context.BaiThi.FindAsync(id);
        if (model is null) return NotFound();
        await LoadOptionsAsync();
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BaiThi model)
    {
        if (id != model.MaBaiThi) return NotFound();
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return View(model);
        }
        _context.Update(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật bài thi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var model = await _context.BaiThi.Include(x => x.MonHoc).FirstOrDefaultAsync(x => x.MaBaiThi == id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var model = await _context.BaiThi.FindAsync(id);
        if (model is null) return NotFound();
        _context.BaiThi.Remove(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã xóa bài thi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadOptionsAsync()
    {
        ViewBag.MonHocOptions = await _context.MonHoc
            .OrderBy(x => x.MaMon)
            .Select(x => new SelectListItem { Value = x.MaMonHoc.ToString(), Text = $"{x.MaMon} - {x.TenMonHoc}" })
            .ToListAsync();
    }
}