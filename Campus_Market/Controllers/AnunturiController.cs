using Campus_Market.Data;
using Microsoft.AspNetCore.Mvc;
using Campus_Market.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Campus_Market.Controllers;

public class AnunturiController : Controller
{
    
    private readonly ApplicationDbContext _db;

    public AnunturiController(ApplicationDbContext db)
    {
        _db = db;
    }
    
    public IActionResult Index()
    {
        return View();
    }
    
    [HttpGet]
    [Authorize(Roles = $"{Roluri.Administrator},{Roluri.Vanzator}")]
    public async Task<IActionResult> New()
    {
        var anuntModel = new AnuntCreareViewModel
        {
            Categorii = await _db.Categorii.OrderBy(c => c.Nume)
                .Select(c => new SelectListItem(c.Nume, c.Id.ToString()))
                .ToListAsync()
        };
        
        return View(anuntModel);
    }
}