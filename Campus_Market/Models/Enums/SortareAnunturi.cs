using System.ComponentModel.DataAnnotations;

namespace Campus_Market.Models.Enums;

public enum SortareAnunturi
{
    [Display(Name = "Pret crescator")]
    PretCrescator = 1,
    
    [Display(Name = "Pret descrescator")]
    PretDescrescator = 2,
    
    [Display(Name = "Stele crescator")]
    SteleCrescator = 3,
    
    [Display(Name = "Stele descrescator")]
    SteleDescrescator = 4
}