using Campus_Market.Data;
using Microsoft.AspNetCore.Mvc;
using Campus_Market.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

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
    public IActionResult Index()
    {
        if (TempData["message"] != null)
        {
            ViewBag.Message = TempData["message"];
            ViewBag.Alert = TempData["alert"];
        }
        
        return View();
    }
}