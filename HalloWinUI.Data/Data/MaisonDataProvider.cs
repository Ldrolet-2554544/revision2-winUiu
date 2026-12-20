using HalloWinUI.Data.Models;
using HalloWinUI.Data.Models.EnumPersonnalises;

namespace HalloWinUI.Data.Data
{
    public class MaisonDataProvider : IMaisonDataProvider
    {
        private readonly HalloWinUIDbContext _context;

        public MaisonDataProvider(HalloWinUIDbContext context)
        {
            _context = context;
        }

        public Maison? GetMaisonParId(int id)
        {
            return _context.Maisons.Find(id);
        }

        public List<Maison> GetMaisons(FiltreMaisonStatut filtre)
        {
            // TODO: Filtre de maisons fonctionnel
            return _context.Maisons.ToList();
        }

        public void AjouterMaison(Maison maison)
        {
            _context.Maisons.Add(maison);
            _context.SaveChanges();
        }

        public void ModifierMaison(Maison maison)
        {
            // TODO: Modification d'une maison
        }

        public void SupprimerMaison(int maisonId)
        {
            // TODO: Suppression d'une maison
        }

        public void MettreAJourSignalement(int maisonId, bool estSignalee)
        {
            // TODO: Mise à jour de EstSignalee dans la base de données
        }
    }
}
