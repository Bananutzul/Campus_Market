namespace Campus_Market.Models;

public class VanzatorProfileViewModel
{
    public ApplicationUser Vanzator { get; set; } = new ApplicationUser();
    public List<Anunt> Anunturi { get; set; } = new List<Anunt>();
    public double? ScorMediu { get; set; }
    // public List<Recenzie> Recenzii { get; set; } = new List<Recenzie>();
}