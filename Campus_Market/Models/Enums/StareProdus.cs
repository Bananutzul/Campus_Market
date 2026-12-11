using System.ComponentModel.DataAnnotations;

namespace Campus_Market.Models.Enums;
public enum StareProdus
{
    Nou = 0,
    [Display(Name = "Foarte Bun")]
    FoarteBun = 1,
    Bun = 2,
    Uzat = 3
}