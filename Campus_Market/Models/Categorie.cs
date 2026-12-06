namespace Campus_Market.Models;
using System.ComponentModel.DataAnnotations;

public class Categorie
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Numele categoriei e obligatoriu")]
    [StringLength(75)]
    public string Nume { get; set; } =  string.Empty;
    
    [Required(ErrorMessage = "Descrierea categoriei e obligatorie")]
    [StringLength(1000)]
    public string Descriere { get; set; } = string.Empty;

    public ICollection<Anunt> Anunturi { get; set; } = new List<Anunt>();

}