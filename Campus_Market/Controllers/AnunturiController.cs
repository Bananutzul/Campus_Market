using Campus_Market.Data;
using Microsoft.AspNetCore.Mvc;
using Campus_Market.Models;
using Campus_Market.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Campus_Market.Controllers;

public class AnunturiController : Controller
{

    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public AnunturiController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        if (TempData.ContainsKey("message"))
        {
            ViewBag.Message = TempData["message"];
        }

        var anunturi = await _db.Anunturi
            .OrderBy(c => c.Nume)
            .ToListAsync();

        ViewBag.Anunturi = anunturi;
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

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = $"{Roluri.Administrator},{Roluri.Vanzator}")]
    public async Task<IActionResult> New(AnuntCreareViewModel model)
    {
        var userId = _userManager.GetUserId(User);

        if (userId == null)
        {
            return Challenge();
        }

        if (!model.CategorieId.HasValue || !await _db.Categorii.AnyAsync(c => c.Id == model.CategorieId))
        {
            ModelState.AddModelError(nameof(model.CategorieId), "Categoria trebuie selectata");
        }

        if (!Enum.IsDefined(typeof(StareProdus), model.StareProdus))
        {
            ModelState.AddModelError(nameof(model.StareProdus), "Starea produsului trebuie selectata");
        }

        if (!ModelState.IsValid)
        {
            var categorii = await _db.Categorii.OrderBy(c => c.Nume)
                .Select(c => new SelectListItem(c.Nume, c.Id.ToString()))
                .ToListAsync();

            model.Categorii = categorii;
            return View(model);
        }

        var anunt = new Anunt
        {
            Nume = model.Nume.Trim(),
            Descriere = model.Descriere.Trim(),
            Pret = model.Pret,
            Stoc = model.Stoc,
            CategorieId = model.CategorieId.Value,
            StareProdus = model.StareProdus,
            VanzatorId = userId,
            StareAprobare = StareAprobare.InAsteptare
        };
        
        _db.Anunturi.Add(anunt);
        await _db.SaveChangesAsync();
        
        return RedirectToAction("Index");
    } }