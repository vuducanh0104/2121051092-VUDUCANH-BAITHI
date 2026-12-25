using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyFirstMVC.Data;
using MyFirstMVC.Models;

namespace MyFirstMVC.Controllers;

[Authorize(Roles = "GiaoVien")]
public class ChuanDauRaController : Controller
{
    private readonly QuanLyKetQuaContext _context;
    public ChuanDauRaController(QuanLyKetQuaContext context) => _context = context;

    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.ChuanDauRa.Include(x => x.MonHoc).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.MaCDR.Contains(search) || x.TenChuanDauRa.Contains(search));
        ViewBag.Search = search;
        return View(await query.OrderBy(x => x.MaMonHoc).ThenBy(x => x.MaCDR).ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        await LoadOptionsAsync();
        return View(new ChuanDauRa());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ChuanDauRa model)
    {
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return View(model);
        }
        _context.ChuanDauRa.Add(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã thêm chuẩn đầu ra.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var model = await _context.ChuanDauRa.FindAsync(id);
        if (model is null) return NotFound();
        await LoadOptionsAsync();
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ChuanDauRa model)
    {
        if (id != model.MaChuanDauRa) return NotFound();
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return View(model);
        }
        _context.Update(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã cập nhật chuẩn đầu ra.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var model = await _context.ChuanDauRa.Include(x => x.MonHoc).FirstOrDefaultAsync(x => x.MaChuanDauRa == id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var model = await _context.ChuanDauRa.FindAsync(id);
        if (model is null) return NotFound();
        _context.ChuanDauRa.Remove(model);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã xóa chuẩn đầu ra.";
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