using HalloWinUI.Data.Models;
using HalloWinUI.Data.Models.EnumPersonnalises;

namespace HalloWinUI.Data.Data
{
    public interface IMaisonDataProvider
    {
        Maison? GetMaisonParId(int id);

        /// <summary>
        /// Retourne les maisons selon le filtre de statut (toutes, signalées ou non signalées)
        /// </summary>
        List<Maison> GetMaisons(FiltreMaisonStatut filtre);

        void AjouterMaison(Maison maison);

        /// <summary>
        /// Modifie l'adresse, le code postal et la ville d'une maison existante
        /// </summary>
        void ModifierMaison(Maison maison);

        void SupprimerMaison(int maisonId);

        /// <summary>
        /// Enregistre le statut signalé (ou non) d'une maison
        /// </summary>
        void MettreAJourSignalement(int maisonId, bool estSignalee);


        int NombreBonbonsMaison(int maisonId);
    }
}
