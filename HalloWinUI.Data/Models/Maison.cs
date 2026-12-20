namespace HalloWinUI.Data.Models
{
    public class Maison
    {
        public int Id { get; set; }
        public string Adresse { get; set; } = string.Empty;
        public string CodePostal { get; set; } = string.Empty;
        public string Ville { get; set; } = string.Empty;
        public bool EstSignalee { get; set; }

        // TODO: Relation avec Bonbon (une maison propose plusieurs bonbons)
        public List<Bonbon> Bonbons { get; set; } = new List<Bonbon>();

        // Relation N:M avec Enfant, via la classe d'association Visite
        public List<Visite> Visites { get; set; } = new List<Visite>();

        public Maison(string adresse = "", string codePostal ="", string ville = "")
        {
            Adresse = adresse;
            CodePostal = codePostal;
            Ville = ville;
        }
    }
}
