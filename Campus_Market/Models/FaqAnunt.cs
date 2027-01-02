using System.ComponentModel.DataAnnotations;

namespace Campus_Market.Models;

public class FaqAnunt
{
    public int Id { get; set; }
    
    public int AnuntId { get; set; }
    public Anunt? Anunt { get; set; }

    [Required]
    [StringLength(1500)]
    public string Intrebare { get; set; } = string.Empty;

    [Required]
    [StringLength(1500)]
    public string Raspuns { get; set; } = string.Empty;
}