using System.Text;
using System.Text.Json;
using Campus_Market.Data;
using Campus_Market.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Campus_Market.Controllers;

public class AssistantRequest
{
    public int AnuntId { get; set; }
    public string Intrebare { get; set; } = string.Empty;
}

public class FaqAnuntController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _config;

    public FaqAnuntController(ApplicationDbContext context, IConfiguration config, IHttpClientFactory httpClientFactory)
    {
        _context = context;
        _config = config;
        _httpClientFactory = httpClientFactory;
    }

    [HttpPost]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> Ask([FromBody] AssistantRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Intrebare))
        {
            return BadRequest(new { error = "Intrebarea nu poate fi goala" });
        }

        var anunt = await _context.Anunturi.Include(c => c.Categorie)
            .FirstOrDefaultAsync(a => a.Id == request.AnuntId);

        if (anunt is null)
            return NotFound(new { error = "Anuntul nu a fost gasit" });

        var intrebare = request.Intrebare.Trim().ToLower();

        var faqs = await _context.Intrebari.Where(f => f.AnuntId == request.AnuntId)
            .ToListAsync();

        var matchFaq = faqs.FirstOrDefault(f => f.Intrebare.ToLower().Contains(intrebare)
                                                || intrebare.Contains(f.Intrebare.ToLower()));

        if (matchFaq is not null)
        {
            return Ok(new { raspuns = matchFaq.Raspuns, sursa = "faq" });
        }

        var apiKey = _config["Gemini:ApiKey"];
        if (!string.IsNullOrWhiteSpace(apiKey))
        {   
            var raspunsAi = await IntreabaAI(anunt, faqs, intrebare, apiKey);

            if (!string.IsNullOrWhiteSpace(raspunsAi))
            {
                return Ok(new { raspuns = raspunsAi, sursa = "ai" });
            }
        }

        return Ok(new
            { raspuns = "Nu am gasit raspuns in FAQ. Va rugam sa contactati vanzatorul", sursa = "fallback" });
    }


    private async Task<string?> IntreabaAI(
        Anunt anunt,
        List<FaqAnunt> faqs,
        string intrebare,
        string apiKey)
    {
        var model = _config["Gemini:Model"] ?? "gemini-3.5-flash";
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}";
        
        var faqText = faqs.Count > 0 ? string.Join("\n", faqs.Select(f => $"{f.Intrebare}\n : {f.Raspuns}")) 
            : "Nu exista intrebari frecvente salvate.";
        
        var prompt = $"""
                      Ești asistentul de produs al aplicației Campus Market.
                      Răspunde scurt și politicos în limba română, strict pe baza datelor de mai jos.
                      Dacă informația nu există în datele anunțului, spune clar că nu știi și recomandă contactarea vânzătorului.

                      Anunț:
                      - Nume: {anunt.Nume}
                      - Categorie: {anunt.Categorie?.Nume ?? "nespecificată"}
                      - Preț: {anunt.Pret:0.00} lei
                      - Stoc: {anunt.Stoc}
                      - Stare: {anunt.StareProdus}
                      - Descriere: {anunt.Descriere}

                      FAQ anunț:
                      {faqText}

                      Întrebarea utilizatorului: {intrebare}
                      """;

        var body = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[] { new { text = prompt } }
                }
            }
        };

        try
        {
            var client = _httpClientFactory.CreateClient();
            var content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                var err = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Eroare Gemini ({response.StatusCode}): {err}");
                return null;
            }

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);

            return doc.RootElement.GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();
        }
        catch
        {
            return null;
        }
    }
}
