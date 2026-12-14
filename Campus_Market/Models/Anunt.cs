namespace Campus_Market.Models;
using System.ComponentModel.DataAnnotations;
using Campus_Market.Models.Enums;

public class Anunt
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Numele anuntului e obligatoriu")]
    [StringLength(500)]
    public string Nume { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Descrierea e obligatorie")]
    [StringLength(2000)]
    public string Descriere { get; set; } = string.Empty;

    public string? Imagine { get; set; } = string.Empty; // calea fisierului
    
    [Range(0.01, 100000, ErrorMessage = "Pretul trebuie sa fie un numar pozitiv")]
    public decimal Pret { get; set; }
    
    public int Stoc { get; set; }
    
    public StareProdus StareProdus { get; set; }
    
    public StareAprobare StareAprobare { get; set; } = StareAprobare.InAsteptare;

    public string? FeedbackAdmin { get; set; } // in caz de respingere
    
    public string VanzatorId { get; set; } = string.Empty;
    public ApplicationUser? Vanzator { get; set; }
    
    public int CategorieId { get; set; }
    public Categorie? Categorie { get; set; }

    public ICollection<Recenzie> Recenzii { get; set; } = new List<Recenzie>();
}