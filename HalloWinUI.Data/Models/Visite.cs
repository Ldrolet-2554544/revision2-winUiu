namespace HalloWinUI.Data.Models
{
    // Classe d'association : lien entre un enfant et une maison.
    // La clé primaire composée (EnfantId, MaisonId, DateVisite) est configurée avec la Fluent API (OnModelCreating).
    public class Visite
    {
        public int EnfantId { get; set; }
        public int MaisonId { get; set; }

        // Propriétés de navigation : remplies seulement avec Include
        public Enfant? Enfant { get; set; }
        public Maison? Maison { get; set; }

        // Attribut de relation : il appartient au couple enfant-maison
        public DateTime DateVisite { get; set; }
    }
}
