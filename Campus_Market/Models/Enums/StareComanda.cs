using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Campus_Market.Models.Enums;

public enum StareComanda
{
    Plasata = 0,
    [Display(Name="In procesare")]
    In_Procesare = 1,
    Anulata = 2,
    Finalizata = 3
}