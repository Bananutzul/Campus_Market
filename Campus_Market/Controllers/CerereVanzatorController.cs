using System.Security.Cryptography.X509Certificates;
using Campus_Market.Data;
using Microsoft.AspNetCore.Mvc;
using Campus_Market.Models;
using Campus_Market.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Campus_Market.Controllers;

public class CerereVanzatorController : Controller
{
    public CerereVanzatorController(ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _db = context;
        _userManager = userManager;
    }
    
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    [HttpGet]
    [Authorize(Roles = Roluri.Administrator)]
    public async Task<IActionResult> Index()
    {
        if (TempData.ContainsKey("message"))
        {
            ViewBag.Message = TempData["message"];
        }

        var cereri = await _db.Cereri.Include(c => c.User)
            .OrderBy(c => c.Status)
            .ThenBy(c => c.DataCerere)
            .ToListAsync();

        ViewBag.Cereri = cereri;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Trimite()
    {
        if (User.IsInRole(Roluri.Administrator) || User.IsInRole(Roluri.Vanzator))
        {
            TempData["message"] = "Aveti deja permisiuni de vanzator";
            return RedirectToAction("Index", "Home");
        }

        var userId = _userManager.GetUserId(User);

        if (userId == null)
            return Challenge();

        if (await _db.Cereri.AnyAsync(c => c.UserId == userId && c.Status == StareAprobare.InAsteptare))
        {
            TempData["message"] = "Aveti deja o cerere trimisa in asteptare";
            return RedirectToAction("Index", "Home");
        }

        _db.Cereri.Add(new CerereVanzator { UserId = userId });
        await _db.SaveChangesAsync();
        TempData["message"] = "Cererea a fost trimisa";
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [Authorize(Roles = Roluri.Administrator)]
    public async Task<IActionResult> Aproba(int id)
    {
        var cerere = await _db.Cereri.Include(c => c.User)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (cerere is null || cerere.User is null)
            return NotFound();

        if (cerere.Status == StareAprobare.Aprobat)
        {
            TempData["message"] = "Cererea deja a fost aprobata";
            return RedirectToAction("Index");
        }

        if (!await _userManager.IsInRoleAsync(cerere.User, Roluri.Vanzator))
        {
            var rezultat = await _userManager.AddToRoleAsync(cerere.User, Roluri.Vanzator);

            if (!rezultat.Succeeded)
            {
                TempData["message"] = "Rolul nu a putut fi acordat";
                return RedirectToAction("Index");
            }
        }

        cerere.Status = StareAprobare.Aprobat;
        cerere.DataRaspuns = DateTime.UtcNow;
        if (cerere.MotivRespingere != null)
            cerere.MotivRespingere = "";
        
        await _db.SaveChangesAsync();

        TempData["message"] = "Cererea a fost aprobata";
        return RedirectToAction("Index", "CerereVanzator");
    }

    [HttpGet]
    [Authorize(Roles = Roluri.Administrator)]
    public async Task<IActionResult> Respinge(int id)
    {
        var cerere = await _db.Cereri.Include(c => c.User)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (cerere is null || cerere.User is null) return NotFound();

        var model = new RespingereViewModel
        {
            Id = cerere.Id,
            NumeUtilizator = $"{cerere.User.Prenume} {cerere.User.Nume}"
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = Roluri.Administrator)]
    public async Task<IActionResult> Respinge(RespingereViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var cerere = await _db.Cereri.FindAsync(model.Id);
        if (cerere is null) return NotFound();

        cerere.Status = StareAprobare.Respins;
        cerere.MotivRespingere = model.Motiv.Trim();
        cerere.DataRaspuns = DateTime.UtcNow;
        
        var user = await _userManager.FindByIdAsync(cerere.UserId);

        if (user != null)
        {
            if (await _userManager.IsInRoleAsync(user, Roluri.Vanzator))
            {
                var scoateRol = await _userManager.RemoveFromRoleAsync(user, Roluri.Vanzator);

                if (!scoateRol.Succeeded)
                {
                    TempData["message"] = "Rolul de vanzator nu a putut fi eliminat";
                    return RedirectToAction("Index", "CerereVanzator");
                }
            }

            if (!await _userManager.IsInRoleAsync(user, Roluri.Utilizator))
            {
                var rezultat = await _userManager.AddToRoleAsync(user, Roluri.Utilizator);

                if (!rezultat.Succeeded)
                {
                    TempData["message"] = "Rolul nu a putut fi acordat";
                    return RedirectToAction("Index");
                }
            }
        }

        await _db.SaveChangesAsync();

        TempData["message"] = "Cererea a fost respinsa"; 
        return RedirectToAction("Index", "CerereVanzator");
        
    }
}

