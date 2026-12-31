using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Campus_Market.Models;
using Campus_Market.Data;
using Campus_Market.Models.Enums;
namespace Campus_Market.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;
    public HomeController(ApplicationDbContext db)
    {
        _db = db;
    }
    public async Task<IActionResult> Index()
    {
        if (TempData.ContainsKey("message"))
        {
            ViewBag.Message = TempData["message"];
        }
         ViewBag.Anunturi = await _db.Anunturi
            .AsNoTracking()
            .Include(a => a.Vanzator)
            .Include(a => a.Categorie)
            .Include(a => a.Recenzii)
            .Where(a => a.StareAprobare == StareAprobare.Aprobat)
            .OrderByDescending(a => a.Id)
            .Take(4)
            .ToListAsync();

        return View();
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

    public IActionResult StatusCodePage(int code)
    {
        Response.StatusCode = code;
        ViewData["StatusCode"] = code;
        return View("StatusCode");
    }
}