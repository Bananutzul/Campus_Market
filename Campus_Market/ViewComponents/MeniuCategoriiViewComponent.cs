using Campus_Market.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Campus_Market.ViewComponents;

public class MeniuCategoriiViewComponent(ApplicationDbContext dbContext) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var categorii = await dbContext.Categorii
            .AsNoTracking()
            .OrderBy(c => c.Nume)
            .ToListAsync();

        return View(categorii);
    }
}
