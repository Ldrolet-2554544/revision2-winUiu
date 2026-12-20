using HalloWinUI.Data.Models;

namespace HalloWinUI.Data.Data
{
    public interface IBonbonDataprovider
    {
        /// <summary>
        /// Retourne les bonbons proposés par une maison
        /// </summary>
        public List<Bonbon> GetBonbonsParMaison(int maisonId);

        /// <summary>
        /// Ajoute un bonbon dans la base de données
        /// </summary>
        public void AjouterBonbon(Bonbon bonbon);

        /// <summary>
        /// Modifie le nom, la quantité et la catégorie d'un bonbon existant
        /// </summary>
        public void ModifierBonbon(Bonbon bonbon);

        /// <summary>
        /// Supprime un bonbon de la base de données
        /// </summary>
        public void SupprimerBonbon(int bonbonId);
    }
}
