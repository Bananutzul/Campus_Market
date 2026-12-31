using Campus_Market.Data;
using Campus_Market.Models;
using Campus_Market.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Campus_Market.Controllers;

[Authorize]
public class ComandaController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public ComandaController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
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

        var comenzi = await _context.Comenzi.Include(c => c.Items)
            .ThenInclude(c => c.Anunt)
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.Data)
            .ToListAsync();

        return View(comenzi);
    }

    [HttpGet]
    public async Task<IActionResult> Show(int id)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
            return Challenge();
        
        var comanda = await _context.Comenzi.
            Include(c => c.Items)
                .ThenInclude(c => c.Anunt).
            FirstOrDefaultAsync(c => c.UserId == userId && c.Id == id);

        if (comanda is null)
            return NotFound();

        return View(comanda);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Plaseaza()
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
            return Challenge();

        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var cartItems = await _context.Rezervari.Include(c => c.Anunt)
                .Where(c => c.UserId == userId)
                .ToListAsync();

            if (cartItems.Count == 0)
            {
                TempData["Error"] = "Cosul este gol";
                return RedirectToAction("Index", "CartItem");
            }

            decimal total = 0;

            var comandaItems = new List<ComandaItem>();

            foreach (var item in cartItems)
            {
                if (item.Anunt is null)
                {
                    await transaction.RollbackAsync();
                    TempData["Error"] = "Unul dintre anunturi nu mai este valabil";
                    return RedirectToAction("Index", "CartItem");
                }

                if (item.Cantitate > item.Anunt.Stoc)
                {
                    await transaction.RollbackAsync();
                    TempData["Error"] = $"Stoc insuficient pentru anuntul {item.Anunt.Nume}";
                    return RedirectToAction("Index", "CartItem");
                }

                item.Anunt.Stoc -= item.Cantitate;

                total += item.Anunt.Pret * item.Cantitate;

                comandaItems.Add(new ComandaItem
                {
                    AnuntId = item.Anunt.Id,
                    PretUnitar = item.Anunt.Pret,
                    Cantitate = item.Cantitate
                });
            }

            var comanda = new Comanda
            {
                UserId = userId,
                Total = total,
                Data = DateTime.UtcNow,
                Status = StareComanda.Plasata,
                Items = comandaItems
            };

            _context.Comenzi.Add(comanda);
            _context.Rezervari.RemoveRange(cartItems);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            TempData["Message"] = "Comanda a fost plasata";
            return RedirectToAction("Index", "CartItem");
        }
        catch
        {
            await transaction.RollbackAsync();
            TempData["Error"] = "A aparut o eroare la plasarea comenzii";
            return RedirectToAction("Index", "CartItem");
        }
    }
}