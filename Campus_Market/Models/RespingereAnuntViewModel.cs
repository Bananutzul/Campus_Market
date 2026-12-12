using Microsoft.Build.Framework;
using System.ComponentModel.DataAnnotations;

namespace Campus_Market.Models;

public class RespingereAnuntViewModel
{
    public int Id { get; set; }
    
    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Motivul respingerii este obligatoriu!")]
    [StringLength(500)]
    public string MesajRespingere { get; set; } = string.Empty;
}