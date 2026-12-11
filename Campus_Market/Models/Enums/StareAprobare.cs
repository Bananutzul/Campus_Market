using System.ComponentModel.DataAnnotations;

namespace Campus_Market.Models.Enums;

public enum StareAprobare
{   
    [Display(Name = "In asteptare")]
    InAsteptare = 0,
    Aprobat = 1,
    Respins = 2
}