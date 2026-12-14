namespace Campus_Market.Models;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

public class ApplicationUser : IdentityUser
{
    [Required, StringLength(50)]
    public string Nume { get; set; } = string.Empty;
    
    [Required, StringLength(100)]
    public string Prenume { get; set; } = string.Empty;
    
    //lista anunturi
    public ICollection<Anunt> Anunturi { get; set; } = new List<Anunt>();
    public ICollection<Recenzie> Recenzii { get; set; } = new List<Recenzie>();
}