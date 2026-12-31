using System.ComponentModel.DataAnnotations;

namespace Campus_Market.Models;

public class CartItem
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }
    
    public int AnuntId { get; set; }
    public Anunt? Anunt { get; set; }

    [Range(1, 1000000, ErrorMessage = "Cantitatea trebuie sa fie un numar pozitiv")]
    public int Cantitate { get; set; } = 0;
}