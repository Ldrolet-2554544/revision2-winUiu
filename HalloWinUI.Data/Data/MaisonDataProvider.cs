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

            if (filtre == FiltreMaisonStatut.NonSignalees) 
            {
                return _context.Maisons.Where(m => !m.EstSignalee).ToList();
            }
            else if (filtre == FiltreMaisonStatut.Signalees)
            {
                return _context.Maisons.Where(m => m.EstSignalee).ToList();
            }

            return _context.Maisons.ToList();

        }

        public void AjouterMaison(Maison maison)
        {
            _context.Maisons.Add(maison);
            _context.SaveChanges();
        }

        public void ModifierMaison(Maison maison)
        {
            Maison? maisonmodification = _context.Maisons.Find(maison.Id);
            if (maisonmodification != null)
            {
                maisonmodification.Adresse = maison.Adresse;
                maisonmodification.Ville = maison.Ville;
                maisonmodification.CodePostal = maison.CodePostal;
                _context.SaveChanges();
            }

        }

        public void SupprimerMaison(int maisonId)
        {

            Maison? maison = _context.Maisons.Find(maisonId);

            if (maison != null)
            {
                _context.Maisons.Remove(maison);
                _context.SaveChanges();
            }
        }

        public void MettreAJourSignalement(int maisonId, bool estSignalee)
        {
            Maison? maisonmodification = _context.Maisons.Find(maisonId);

            if (maisonmodification != null)
            {
                maisonmodification.EstSignalee = estSignalee;
                _context.SaveChanges();
            }


        }
        /// <summary>
        /// Calcule le nombre de bonbon dans la maison spécifié avec son Id
        /// </summary>
        /// <param name="maisonId">Le Id de la maison à calculer les bonbons</param>
        /// <returns></returns>
        public int NombreBonbonsMaison(int maisonId)
        {
            return _context.Bonbons
                .Where(b => b.MaisonId == maisonId)
                .Sum(b => b.Quantite);
        }
    }
}
