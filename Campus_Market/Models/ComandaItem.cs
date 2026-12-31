namespace Campus_Market.Models;

public class ComandaItem
{
    public int Id { get; set; }
    
    public int ComandaId { get; set; }
    public Comanda? Comanda { get; set; }
    
    public int AnuntId { get; set; }
    public Anunt? Anunt { get; set; }
    
    public decimal PretUnitar { get; set; }
    public int Cantitate { get; set; }
}