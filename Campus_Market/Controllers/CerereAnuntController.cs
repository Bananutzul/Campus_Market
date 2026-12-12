using Campus_Market.Data;
using Microsoft.AspNetCore.Mvc;
using Campus_Market.Models;
using Campus_Market.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Campus_Market.Controllers;

public class CerereAnuntController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public CerereAnuntController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    [HttpGet]
    [Authorize(Roles = Roluri.Administrator)]
    public async Task<IActionResult> Index()
    {
        if (TempData["message"] != null)
        {
            ViewBag.Message = TempData["message"];
            ViewBag.Alert = TempData["alert"];
        }
        
        var cereri = await _db.CereriAnunturi.Include(c => c.Anunt)
            .AsNoTracking()
            .ToListAsync();

        var model = new CereriAnuntViewModel
        {
            InAsteptare = cereri
                .Where(c => c.DataRaspuns == null)
                .OrderBy(c => c.DataCreare)
                .ToList(),
            IstoricAnunt = cereri
                .Where(c => c.DataRaspuns != null)
                .OrderBy(c => c.DataRaspuns)
                .ToList()
        };

        ViewBag.Cereri = model;
        
        return View();
    }
}