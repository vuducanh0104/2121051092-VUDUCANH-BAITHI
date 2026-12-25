using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyFirstMVC.Models;
using MyFirstMVC.Security;
using MyFirstMVC.Services;

namespace MyFirstMVC.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly KetQuaThiService _service;

    public HomeController(KetQuaThiService service)
    {
        _service = service;
    }

    public async Task<IActionResult> Index()
    {
        if (User.IsInRole(RoleNames.Student))
        {
            return RedirectToAction("Index", "KetQuaThi");
        }

        return View(await _service.GetDashboardAsync());
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
