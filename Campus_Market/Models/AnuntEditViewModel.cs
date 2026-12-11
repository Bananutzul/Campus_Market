using System.ComponentModel.DataAnnotations;
using Campus_Market.Models.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Campus_Market.Models;

public class AnuntEditViewModel
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Numele anuntului e obligatoriu")]
    [StringLength(500)]
    public string Nume { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Descrierea e obligatorie")]
    [StringLength(2000)]
    public string Descriere { get; set; } = string.Empty;
    
    [Range(0.01, 100000, ErrorMessage = "Pretul trebuie sa fie un numar pozitiv")]
    public decimal Pret { get; set; }
    
    public int Stoc { get; set; }
    
    public StareProdus StareProdus { get; set; }
    
    public IFormFile? Imagine { get; set; }
    
    public string? ImagineCurenta { get; set; }
    
    [Required(ErrorMessage = "Alege o categorie")]
    public int? CategorieId { get; set; }
    
    public List<SelectListItem> Categorii { get; set; } = new ();
}