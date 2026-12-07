using System.ComponentModel.DataAnnotations;

namespace Campus_Market.Models;
using Campus_Market.Models.Enums;

public class CerereVanzator
{
    public int Id { get; set; }
    
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public DateTime DataCerere { get; set; } = DateTime.UtcNow;
    public DateTime? DataRaspuns { get; set; }
    [StringLength(500)]
    public string? MotivRespingere { get; set; } = string.Empty;
    
    public StareAprobare Status { get; set; } = StareAprobare.InAsteptare;
}