using System.ComponentModel.DataAnnotations;

namespace  Campus_Market.Models;

public class Recenzie
{
    public int Id { get; set; }
    [Range(1, 5, ErrorMessage = "Scorul trebuie să fie între 1 și 5.")]
    public int Scor { get; set; }
     [StringLength(1000)]
    public string Comentariu { get; set; } = string.Empty;

    public DateTime DataCreare { get; set; } = DateTime.UtcNow;

    public int AnuntId { get; set; }
    public Anunt? Anunt { get; set; }

    public string UtilizatorId { get; set; } = string.Empty;
    public ApplicationUser? Utilizator { get; set; }
}