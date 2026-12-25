using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using MyFirstMVC.Data;
using MyFirstMVC.Models;

namespace MyFirstMVC.Controllers;

[Authorize(Roles = "GiaoVien")]
public class SinhVienController : Controller
{
    private readonly QuanLyKetQuaContext _context;
    public SinhVienController(QuanLyKetQuaContext context) => _context = context;

    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.SinhVien.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.HoTen.Contains(search) || x.Lop.Contains(search));
        ViewBag.Search = search;
        return View(await query.OrderBy(x => x.HoTen).ToListAsync());
    }

    public IActionResult Create() => View(new SinhVien());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SinhVien model)
    {
        if (!ModelState.IsValid) return View(model);
        _context.SinhVien.Add(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã thêm sinh viên.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await _context.SinhVien.FindAsync(id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SinhVien model)
    {
        if (id != model.MaSinhVien) return NotFound();
        if (!ModelState.IsValid) return View(model);
        _context.Update(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật sinh viên.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var model = await _context.SinhVien.FindAsync(id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var model = await _context.SinhVien.FindAsync(id);
        if (model is null) return NotFound();
        _context.SinhVien.Remove(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã xóa sinh viên.";
        return RedirectToAction(nameof(Index));
    }
}