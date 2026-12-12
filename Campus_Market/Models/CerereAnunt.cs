namespace Campus_Market.Models;
using Campus_Market.Models.Enums;

public class CerereAnunt
{
    public int Id { get; set; }
    
    public string? MesajRespingere { get; set; } = string.Empty;

    public DateTime DataCreare { get; set; } = DateTime.UtcNow;
    public DateTime? DataRaspuns { get; set; }
    
    public int AnuntId { get; set; }
    public Anunt? Anunt { get; set; }
}