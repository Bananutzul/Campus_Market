using Campus_Market.Data;
using Campus_Market.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Campus_Market.Controllers;


public class CategoriiController : Controller
{
    private readonly ApplicationDbContext _db;
    
    public CategoriiController(ApplicationDbContext db) 
    {
        _db = db;
    }
    
    [HttpGet]
    [Authorize(Roles = Roluri.Administrator)]
    public async Task<IActionResult> Index()
    {
        if (TempData.ContainsKey("message"))
        {
            ViewBag.Message = TempData["message"];
        }
        
        var categories = await _db.Categorii
            .Include(c => c.Anunturi)
            .OrderBy(c => c.Nume)
            .ToListAsync();
        
        ViewBag.Categories = categories;
        return View();
    }

    [HttpGet]
    [Authorize(Roles = Roluri.Administrator)]
    public async Task<IActionResult> Show(int id)
    {
        Categorie? category = await _db.Categorii
            .Include(c => c.Anunturi)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category is null)
        {
            return NotFound();
        }

        ViewBag.Message = TempData["message"];
        return View(category);
    }

    [Authorize(Roles = Roluri.Administrator)]
    public IActionResult New()
    {
        return View();
    }

    [HttpPost]
    [Authorize(Roles = Roluri.Administrator)]
    public async Task<IActionResult> New(Categorie category)
    {
        if (ModelState.IsValid)
        {
            var nume = category.Nume.Trim();

            if (await _db.Categorii.AnyAsync(c => c.Nume == nume))
            {
                ModelState.AddModelError(nameof(Categorie.Nume), "Exista deja o categorie cu acest nume");
                return View(category);
            }
            
            _db.Categorii.Add(category);
            await _db.SaveChangesAsync();
            TempData["message"] = "Categoria a fost adaugata";
            return RedirectToAction("Index");
        }
        else
        {
            return View(category);
        }
    }

    [Authorize(Roles = Roluri.Administrator)]
    public async Task<IActionResult> Edit(int id)
    {
        Categorie? category = await _db.Categorii.FindAsync(id);

        if (category is null)
            return NotFound();

        return View(category);
    }

    [HttpPost]
    [Authorize(Roles = Roluri.Administrator)]
    public async Task<IActionResult> Edit(int id, Categorie requestCategory)
    {
        Categorie? category = await _db.Categorii.FindAsync(id);

        if (category is null)
            return NotFound();

        requestCategory.Id = id;

        if (ModelState.IsValid)
        {   
            var nume = requestCategory.Nume.Trim();

            if (await _db.Categorii.AnyAsync(c => c.Nume == nume && c.Id != id))
            {
                ModelState.AddModelError(nameof(Categorie.Nume), "Exista deja o categorie cu acest nume");
                return View(requestCategory);
            }
            
            category.Nume = requestCategory.Nume;
            category.Descriere = requestCategory.Descriere;
            await _db.SaveChangesAsync();
            TempData["message"] = "Categoria a fost editata";
            return RedirectToAction("Show", new { id = category.Id});
        }
        
        return View(requestCategory);
    }

    [HttpPost]
    [Authorize(Roles = Roluri.Administrator)]
    public async Task<IActionResult> Delete(int id)
    {
        Categorie? category = await _db.Categorii.FindAsync(id);

        if (category is null)
            return NotFound();

        _db.Categorii.Remove(category);
        await _db.SaveChangesAsync();
        TempData["message"] = "Categoria a fost stearsa";
        return RedirectToAction("Index");
    }
}