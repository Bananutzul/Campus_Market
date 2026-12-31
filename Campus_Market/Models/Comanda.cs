using System.ComponentModel;
using Campus_Market.Models.Enums;

namespace Campus_Market.Models;

public class Comanda
{
    public int Id { get; set; }
    
    public string UserId { get; set; }
    public ApplicationUser? User { get; set; }

    public DateTime Data { get; set; } = DateTime.UtcNow;

    public decimal Total { get; set; }

    public StareComanda Status { get; set; } = StareComanda.Plasata;

    public ICollection<ComandaItem> Items { get; set; } = new List<ComandaItem>();
}