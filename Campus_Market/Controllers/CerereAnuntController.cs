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
        
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roluri.Administrator)]
    public async Task<IActionResult> Aproba(int id)
    {
        var cerere = await _db.CereriAnunturi.Include(c => c.Anunt)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (cerere == null || cerere.Anunt == null)
        {
            return NotFound();
        }

        if (cerere.DataRaspuns != null || cerere.Anunt.StareAprobare != StareAprobare.InAsteptare)
        {
            TempData["message"] = "Cererea deja a fost rezolvata";
            TempData["alert"] = "alert-danger";
            return RedirectToAction(nameof(Index));
        }

        cerere.Anunt.StareAprobare = StareAprobare.Aprobat;
        cerere.DataRaspuns = DateTime.UtcNow;

        TempData["message"] = "Anuntul a fost aprobat";
        TempData["alert"] = "alert-success";

        await _db.SaveChangesAsync();
        
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = Roluri.Administrator)]
    public async Task<IActionResult> Respinge(int id)
    {
        var cerere = await _db.CereriAnunturi.Include(c => c.Anunt)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (cerere == null || cerere.Anunt == null)
        {
            return NotFound();
        }

        if (cerere.DataRaspuns != null || cerere.Anunt.StareAprobare != StareAprobare.InAsteptare)
        {
            TempData["message"] = "Cererea deja a fost rezolvata";
            TempData["alert"] = "alert-danger";
            return RedirectToAction(nameof(Index));
        }

        var model = new RespingereAnuntViewModel
        {
            Id = cerere.Id
        };

        return View(model);
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roluri.Administrator)]
    public async Task<IActionResult> Respinge(RespingereAnuntViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var cerere = await _db.CereriAnunturi.Include(c => c.Anunt)
            .FirstOrDefaultAsync(c => c.Id == model.Id);
        
        if (cerere == null || cerere.Anunt == null)
            return NotFound();

        if (cerere.DataRaspuns != null || cerere.Anunt.StareAprobare != StareAprobare.InAsteptare)
        {
            TempData["message"] = "Cererea deja a fost rezolvata";
            TempData["alert"] = "alert-danger";
            return RedirectToAction(nameof(Index));
        }

        cerere.Anunt.StareAprobare = StareAprobare.Respins;
        cerere.DataRaspuns = DateTime.UtcNow;
        cerere.MesajRespingere = model.MesajRespingere.Trim();
        cerere.Anunt.FeedbackAdmin = model.MesajRespingere.Trim();
        
        await _db.SaveChangesAsync();

        TempData["message"] = "Anuntul a fost respins";
        TempData["alert"] = "alert-success";
        return RedirectToAction(nameof(Index));
    }
}