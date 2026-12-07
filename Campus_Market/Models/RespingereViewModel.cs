using System.ComponentModel.DataAnnotations;
namespace Campus_Market.Models;

public class RespingereViewModel
{
    public int Id { get; set; }
    public string NumeUtilizator { get; set; } = string.Empty;

    [Required(ErrorMessage = "Motivul respingerii este obligatoriu!")]
    [StringLength(500)]
    public string Motiv { get; set; } = "";
}