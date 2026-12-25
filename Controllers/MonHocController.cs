using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using MyFirstMVC.Data;
using MyFirstMVC.Models;

namespace MyFirstMVC.Controllers;

[Authorize(Roles = "GiaoVien")]
public class MonHocController : Controller
{
    private readonly QuanLyKetQuaContext _context;
    public MonHocController(QuanLyKetQuaContext context) => _context = context;

    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.MonHoc.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.MaMon.Contains(search) || x.TenMonHoc.Contains(search));
        ViewBag.Search = search;
        return View(await query.OrderBy(x => x.MaMon).ToListAsync());
    }

    public IActionResult Create() => View(new MonHoc());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MonHoc model)
    {
        if (!ModelState.IsValid) return View(model);
        _context.MonHoc.Add(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã thêm môn học.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await _context.MonHoc.FindAsync(id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MonHoc model)
    {
        if (id != model.MaMonHoc) return NotFound();
        if (!ModelState.IsValid) return View(model);
        _context.Update(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật môn học.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var model = await _context.MonHoc.FindAsync(id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var model = await _context.MonHoc.FindAsync(id);
        if (model is null) return NotFound();
        _context.MonHoc.Remove(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã xóa môn học.";
        return RedirectToAction(nameof(Index));
    }
}