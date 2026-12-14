using Campus_Market.Data;
using Campus_Market.Models;
using Campus_Market.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class CerereVanzatorButtonViewComponent : ViewComponent
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public CerereVanzatorButtonViewComponent(
        ApplicationDbContext db,
        UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var userId = _userManager.GetUserId(HttpContext.User);

        if (userId == null)
            return View(false);

        var cerereInAsteptare = await _db.Cereri
            .AsNoTracking()
            .AnyAsync(c =>
                c.UserId == userId &&
                c.Status == StareAprobare.InAsteptare);

        return View(cerereInAsteptare);
    }
}