using Campus_Market.Data;
using Campus_Market.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Campus_Market.Controllers;

[Authorize]
public class CartItemController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public CartItemController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
            return Challenge();

        var items = await _context.Rezervari
            .Include(c => c.Anunt)
            .ThenInclude(c => c.Categorie)
            .Where(c => c.UserId == userId)
            .ToListAsync();

        ViewBag.Total = items.Sum(i => (i.Anunt?.Pret ?? 0) * i.Cantitate);
        return View(items);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int anuntId, int cantitate = 1)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
            return Challenge();

        if (cantitate < 1)
        {
            TempData["Error"] = "Cantitatea aleasa trebuie sa fie mai mare decat 0";
            return RedirectToAction("Index");
        }

        var anunt = await _context.Anunturi.FindAsync(anuntId);

        if (anunt is null)
            return NotFound();

        if (anunt.VanzatorId == userId)
        {
            TempData["Error"] = "Nu iti poti rezerva propriul produs";
            return RedirectToAction("Index");
        }

        var itemExistent = await _context.Rezervari
            .FirstOrDefaultAsync(c => c.UserId == userId && c.AnuntId == anuntId);

        var nouaCantitate = (itemExistent?.Cantitate ?? 0) + cantitate;

        if (nouaCantitate > anunt.Stoc)
        {
            TempData["Error"] = "Cantitatea rezervata depaseste stocul valabil";
            return RedirectToAction("Index");
        }

        if (itemExistent != null)
            itemExistent.Cantitate = nouaCantitate;
        else
            _context.Add(new CartItem
            {
                UserId = userId,
                AnuntId = anuntId,
                Cantitate = cantitate
            });

        await _context.SaveChangesAsync();
        TempData["Message"] = "Produsul a fost adaugat in cosul de rezervari";
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateCantitate(int id, int cantitate)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null) 
            return Challenge();

        var item = await _context.Rezervari.Include(c => c.Anunt)
            .FirstOrDefaultAsync(c => c.AnuntId == id && c.UserId == userId);

        if (item is null) return NotFound();

        if (cantitate <= 0)
        {
            TempData["Error"] = "Cantitatea noua nu este un numar valid (trebuie sa fie un nr strict pozitiv)";
            return RedirectToAction("Index");
        }

        if (item.Anunt is null || cantitate > item.Anunt.Stoc)
        {
            TempData["Error"] = "Stoc insuficient";
            return RedirectToAction("Index");
        }

        item.Cantitate = cantitate;
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
            return Challenge();
        
        var item = await _context.Rezervari.Include(c => c.Anunt)
            .FirstOrDefaultAsync(c => c.AnuntId == id && c.UserId == userId);
        
        if (item is null) return NotFound();
        
        _context.Rezervari.Remove(item);
        await _context.SaveChangesAsync();

        TempData["Message"] = "Rezervarea a fost stearsa din cos";
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Clear()
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
            return Challenge();

        var items = await _context.Rezervari
            .Where(c => c.UserId == userId).ToListAsync();

        if (items.Count > 0)
        {
            _context.Rezervari.RemoveRange(items);
            await _context.SaveChangesAsync();
        }

        TempData["Message"] = "Cosul de rezervari a fost golit";
        return RedirectToAction("Index");
    }
}