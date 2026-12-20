namespace HalloWinUI.Data.Models
{
    public class Enfant
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;

        // Relation N:M avec Maison, via la classe d'association Visite
        public List<Visite> Visites { get; set; } = new List<Visite>();
    }
}
