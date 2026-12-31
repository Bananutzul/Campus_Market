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

    private const int AnunturiPerPagina = 10;
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    public IWebHostEnvironment _env;

    public AnunturiController(ApplicationDbContext db, UserManager<ApplicationUser> userManager,
        IWebHostEnvironment env)
    {
        _db = db;
        _userManager = userManager;
        _env = env;
    }

    [HttpGet]
    [Authorize] // merge allowanonymous????
    public async Task<IActionResult> Index(
        int? categorieId,
        string? cautare,
        StareProdus? stareProdus,
        SortareAnunturi? sortare,
        int pagina = 1,
        bool doarPropriileAnunturi = false)
    {
        if (TempData.ContainsKey("message"))
        {
            ViewBag.Message = TempData["message"];
            ViewBag.Alert = TempData["alert"];
        }

        if (categorieId.HasValue)
        {
            var categorie = await _db.Categorii
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == categorieId.Value);

            if (categorie is null)
            {
                return NotFound();
            }

            ViewBag.CategorieSelectata = categorie;
        }

       IQueryable<Anunt> query = _db.Anunturi
            .Include(c => c.Vanzator)
            .Include(c => c.Categorie)
            .Include(c => c.Recenzii);

        if (doarPropriileAnunturi)
        {
            var userId = _userManager.GetUserId(User);

            if (userId == null)
                return Challenge();

            query = query.Where(a => a.VanzatorId == userId);
        }
        else
        {
            query = query.Where(a => a.StareAprobare == StareAprobare.Aprobat);
        }

        if (categorieId.HasValue)
        {
            query = query.Where(a => a.CategorieId == categorieId.Value);
        }

        cautare = cautare?.Trim();

        if (!string.IsNullOrEmpty(cautare))
        {
            query = query.Where(a => a.Nume.Contains(cautare));
        }

        if (stareProdus.HasValue)
        {
            query = query.Where(a => a.StareProdus == stareProdus.Value);
        }

        var totalAnunturi = await query.CountAsync();
        var totalPagini = Math.Max(1, (int)Math.Ceiling(totalAnunturi / (double)AnunturiPerPagina));
        pagina = Math.Clamp(pagina, 1, totalPagini);

        var anunturi = await Sorteaza(query, sortare)
            .Skip((pagina - 1) * AnunturiPerPagina)
            .Take(AnunturiPerPagina)
            .ToListAsync();

        var categorii = await _db.Categorii
            .AsNoTracking()
            .OrderBy(c => c.Nume)
            .ToListAsync();

        ViewBag.Anunturi = anunturi;
        ViewBag.Categorii = new SelectList(categorii, "Id", "Nume", categorieId);
        ViewBag.CategorieId = categorieId;
        ViewBag.Cautare = cautare;
        ViewBag.StareProdus = stareProdus;
        ViewBag.Sortare = sortare;
        ViewBag.DoarPropriileAnunturi = doarPropriileAnunturi;
        ViewBag.Pagina = pagina;
        ViewBag.TotalPagini = totalPagini;
        return View();
    }

    // ThenBy(Id) la final: fara o ordine unica, Skip/Take poate repeta sau sari anunturi
    private static IQueryable<Anunt> Sorteaza(IQueryable<Anunt> query, SortareAnunturi? sortare)
    {
        return sortare switch
        {
            SortareAnunturi.PretCrescator => query
                .OrderBy(a => a.Pret)
                .ThenBy(a => a.Id),
            SortareAnunturi.PretDescrescator => query
                .OrderByDescending(a => a.Pret)
                .ThenBy(a => a.Id),
            // anunturile fara recenzii raman la final in ambele sensuri
            SortareAnunturi.SteleCrescator => query
                .OrderBy(a => a.Recenzii.Any() ? 0 : 1)
                .ThenBy(a => a.Recenzii.Average(r => (double?)r.Scor))
                .ThenBy(a => a.Id),
            SortareAnunturi.SteleDescrescator => query
                .OrderBy(a => a.Recenzii.Any() ? 0 : 1)
                .ThenByDescending(a => a.Recenzii.Average(r => (double?)r.Scor))
                .ThenBy(a => a.Id),
            _ => query
                .OrderBy(a => a.Categorie!.Nume)
                .ThenBy(a => a.Nume)
                .ThenBy(a => a.Id)
        };
    }

    [HttpGet]
    [Authorize(Roles = $"{Roluri.Administrator},{Roluri.Vanzator}")] // TODO verifica daca ar merge cu [AllowAnonymous]
    public async Task<IActionResult> Show(int id)
    {
        var anunt = await _db.Anunturi
        .Include(a => a.Categorie)
        .Include(a => a.Vanzator)
        .Include(a => a.Recenzii)
            .ThenInclude(r => r.Utilizator)
        .FirstOrDefaultAsync(a => a.Id == id);

        if (anunt == null)
            return NotFound();

        var userId = _userManager.GetUserId(User);
        var esteProprietar = userId == anunt.VanzatorId;
        var esteAdministrator = User.IsInRole(Roluri.Administrator);

        if (anunt.StareAprobare != StareAprobare.Aprobat
            && !esteProprietar
            && !esteAdministrator)
        {
            return NotFound();
        }

        ViewBag.EsteProprietar = esteProprietar;
        return View(anunt);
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

        string? extensie = null;

        if (model.Imagine != null && model.Imagine.Length > 0)
        {
            var extensiiAcceptate = new[] {".jpg", ".jpeg", ".png", ".webp"};
            extensie = Path.GetExtension(model.Imagine.FileName).ToLowerInvariant();

            if (!extensiiAcceptate.Contains(extensie))
            {
                ModelState.AddModelError(nameof(model.Imagine), "Doar fisiere de tipul" +
                                                                ".jpg, .jpeg, .png si .webp sunt acceptate");
            }

            if (model.Imagine.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError(nameof(model.Imagine), "Fisierul depaseste limita de 5Mb");
            }
        }        
        
        if (!ModelState.IsValid)
        {
            var categorii = await _db.Categorii.OrderBy(c => c.Nume)
                .Select(c => new SelectListItem(c.Nume, c.Id.ToString()))
                .ToListAsync();

            model.Categorii = categorii;
            return View(model);
        }

        string? caleImagine = null;

        if (model.Imagine != null && model.Imagine.Length > 0)
        {
            string folderDestinatie = Path.Combine(_env.WebRootPath, "images", "anunturi");
            
            Directory.CreateDirectory(folderDestinatie);

            string numeFisierUnic = $"{Guid.NewGuid()}{extensie}";
            string caleCompleta = Path.Combine(folderDestinatie, numeFisierUnic);

            using (var fileStream = new FileStream(caleCompleta, FileMode.Create))
            {
                await model.Imagine.CopyToAsync(fileStream);
            }

            caleImagine = $"/images/anunturi/{numeFisierUnic}";
        }

        var esteAdministrator = User.IsInRole(Roluri.Administrator);
        var dataRaspuns = esteAdministrator ? DateTime.UtcNow : (DateTime?)null;

        var anunt = new Anunt
        {
            Nume = model.Nume.Trim(),
            Descriere = model.Descriere.Trim(),
            Imagine = caleImagine,
            Pret = model.Pret,
            Stoc = model.Stoc,
            CategorieId = model.CategorieId.Value,
            StareProdus = model.StareProdus,
            VanzatorId = userId,
            StareAprobare = esteAdministrator
                ? StareAprobare.Aprobat
                : StareAprobare.InAsteptare
        };

        var cerere = new CerereAnunt
        {
            Anunt = anunt,
            DataCreare = DateTime.UtcNow,
            DataRaspuns = dataRaspuns
        };
        
        _db.Anunturi.Add(anunt);
        _db.CereriAnunturi.Add(cerere);
        await _db.SaveChangesAsync();

        TempData["message"] = "Anuntul a fost adaugat si trimis spre aprobare";
        TempData["alert"] = "alert-success";
        return RedirectToAction("Index");
    }

    [HttpGet]
    [Authorize(Roles = $"{Roluri.Administrator},{Roluri.Vanzator}")]
    public async Task<IActionResult> Edit(int id)
    {
        var anunt = await _db.Anunturi.FirstOrDefaultAsync(c => c.Id == id);
        
        if (anunt == null)
        {
            return NotFound();
        }

        var userId = _userManager.GetUserId(User);

        if (userId == null)
            return Challenge();

        if (userId != anunt.VanzatorId && !User.IsInRole(Roluri.Administrator))
        {
            TempData["message"] = "Jhonule nu ai voie sa editezi un anunt ce nu iti apartine";
            TempData["alert"] = "alert-danger";
            return RedirectToAction(nameof(Index));
        }
        
        var anuntModel = new AnuntEditViewModel
        {
            Id = anunt.Id,
            Nume = anunt.Nume,
            Descriere = anunt.Descriere,
            ImagineCurenta = anunt.Imagine,
            Pret = anunt.Pret,
            Stoc = anunt.Stoc,
            CategorieId = anunt.CategorieId,
            StareProdus =  anunt.StareProdus,
            Categorii = await _db.Categorii.OrderBy(c => c.Nume)
                .Select(c => new SelectListItem(c.Nume, c.Id.ToString()))
                .ToListAsync()
        };

        return View(anuntModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = $"{Roluri.Administrator},{Roluri.Vanzator}")]
    public async Task<IActionResult> Edit(int id, AnuntEditViewModel model)
    {
        Anunt? anunt = await _db.Anunturi.FirstOrDefaultAsync(c => c.Id == id);

        if (anunt == null)
        {
            return NotFound();
        }
        
        var userId = _userManager.GetUserId(User);

        if (userId == null)
            return Challenge();

        if (userId != anunt.VanzatorId && !User.IsInRole(Roluri.Administrator))
        {
            TempData["message"] = "Jhonule nu ai voie sa editezi un anunt ce nu iti apartine";
            TempData["alert"] = "alert-danger";
            return RedirectToAction(nameof(Index));
        }
        
        if (!model.CategorieId.HasValue || !await _db.Categorii.AnyAsync(c => c.Id == model.CategorieId))
        {
            ModelState.AddModelError(nameof(model.CategorieId), "Categoria trebuie selectata");
        }

        if (!Enum.IsDefined(typeof(StareProdus), model.StareProdus))
        {
            ModelState.AddModelError(nameof(model.StareProdus), "Starea produsului trebuie selectata");
        }

        string? extensie = null;

        if (model.Imagine != null && model.Imagine.Length > 0)
        {
            var extensiiAcceptate = new[] {".jpg", ".jpeg", ".png", ".webp"};
            extensie = Path.GetExtension(model.Imagine.FileName).ToLowerInvariant();

            if (!extensiiAcceptate.Contains(extensie))
            {
                ModelState.AddModelError(nameof(model.Imagine), "Doar fisiere de tipul" +
                                                                ".jpg, .jpeg, .png si .webp sunt acceptate");
            }

            if (model.Imagine.Length > 5 * 1024 * 1024)
            {
                ModelState.AddModelError(nameof(model.Imagine), "Fisierul depaseste limita de 5Mb");
            }
        }

        if (!ModelState.IsValid)
        {
            model.Categorii = await _db.Categorii.OrderBy(c => c.Nume)
                .Select(c => new SelectListItem(c.Nume, c.Id.ToString()))
                .ToListAsync();

            model.ImagineCurenta = anunt.Imagine;
            
            return View(model);
        }
        
        if (model.Imagine != null && model.Imagine.Length > 0)
        {
            string folderDestinatie = Path.Combine(_env.WebRootPath, "images", "anunturi");
            
            Directory.CreateDirectory(folderDestinatie);

            string numeFisierUnic = $"{Guid.NewGuid()}{extensie}";
            string caleCompleta = Path.Combine(folderDestinatie, numeFisierUnic);

            using (var fileStream = new FileStream(caleCompleta, FileMode.Create))
            {
                await model.Imagine.CopyToAsync(fileStream);
            }

            if (!string.IsNullOrEmpty(anunt.Imagine))
            {
                string caleVeche = Path.Combine(_env.WebRootPath, anunt.Imagine.TrimStart('/'));

                if (System.IO.File.Exists(caleVeche))
                {
                    System.IO.File.Delete(caleVeche);
                }
            }

            anunt.Imagine = $"/images/anunturi/{numeFisierUnic}";
        }

        anunt.Nume = model.Nume.Trim();
        anunt.Descriere = model.Descriere.Trim();
        anunt.Pret = model.Pret;
        anunt.Stoc = model.Stoc;
        anunt.CategorieId = model.CategorieId.Value;
        anunt.StareProdus = model.StareProdus;

        if (!User.IsInRole(Roluri.Administrator))
        {
            bool existaCerereActiva = await _db.CereriAnunturi
                .AnyAsync(c => c.AnuntId == anunt.Id && c.DataRaspuns == null);

            if (!existaCerereActiva)
            {
                var cerereNoua = new CerereAnunt
                {
                    Anunt = anunt,
                    DataCreare = DateTime.UtcNow
                };
                
                _db.CereriAnunturi.Add(cerereNoua);
            }

            anunt.StareAprobare = StareAprobare.InAsteptare;
            
        }

        await _db.SaveChangesAsync();

        TempData["message"] = "Anuntul a fost editat";
        TempData["alert"] = "alert-success";
        return  RedirectToAction("Show", new {id = anunt.Id});
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = $"{Roluri.Administrator},{Roluri.Vanzator}")]
    public async Task<IActionResult> Delete(int id)
    {
        Anunt? anunt = await _db.Anunturi.FirstOrDefaultAsync(a => a.Id == id);

        if (anunt == null)
            return NotFound();
        
        var userId = _userManager.GetUserId(User);

        if (userId == null)
            return Challenge();

        if (userId != anunt.VanzatorId && !User.IsInRole(Roluri.Administrator))
        {
            TempData["message"] = "Nu ai voie sa stergi un anunt ce nu iti apartine";
            TempData["alert"] = "alert-danger";
            return RedirectToAction(nameof(Index));
        }

        _db.Remove(anunt);
        await _db.SaveChangesAsync();
        
        if (!string.IsNullOrEmpty(anunt.Imagine))
        {
            string caleImg = Path.Combine(_env.WebRootPath, anunt.Imagine.TrimStart('/'));

            if (System.IO.File.Exists(caleImg))
            {
                System.IO.File.Delete(caleImg);
            }
        }
        
        TempData["message"] = "Anuntul a fost sters";
        TempData["alert"] = "alert-success";
        return RedirectToAction(nameof(Index));
    }
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Profil(string id)
    {
        if(string.IsNullOrWhiteSpace(id))
        {
            return NotFound();
        }
        var vanzator = await _db.Users
        .AsNoTracking()
        .FirstOrDefaultAsync(u => u.Id == id);

        if (vanzator == null)
            return NotFound();
        var anunturi = await _db.Anunturi
            .AsNoTracking()
            .Include(a => a.Categorie)
            .Include(a => a.Recenzii)
            .Where(a => a.VanzatorId == id && a.StareAprobare == StareAprobare.Aprobat)
            .OrderByDescending(a => a.Id)
            .ToListAsync();
         var recenzii = anunturi.SelectMany(a => a.Recenzii).ToList();

        var model = new VanzatorProfileViewModel
        {
            Vanzator = vanzator,
            Anunturi = anunturi,
            ScorMediu = recenzii.Any()
                ? recenzii.Average(r => r.Scor)
                : null
        };
        return View(model);
    }
}