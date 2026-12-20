using HalloWinUI.Data.Models;

namespace HalloWinUI.Data.Data
{
    public class BonbonDataprovider : IBonbonDataprovider
    {
        private readonly HalloWinUIDbContext _context;

        public BonbonDataprovider(HalloWinUIDbContext context)
        {
            _context = context;
        }

        public List<Bonbon> GetBonbonsParMaison(int maisonId)
        {
            return _context.Bonbons.Where(b => b.MaisonId == maisonId).ToList();
        }

        /// <summary>
        /// Ajoute un bonbon dans la base de données.
        /// L'Id est généré par la base de données.
        /// </summary>
        /// <param name="bonbon">Le bonbon à ajouter (son MaisonId doit être celui d'une maison existante)</param>
        public void AjouterBonbon(Bonbon bonbon)
        {
            _context.Bonbons.Add(bonbon);
            _context.SaveChanges();
        }

        /// <summary>
        /// Modifie le nom, la quantité et la catégorie d'un bonbon existant.
        /// Le bonbon reste associé à la même maison.
        /// </summary>
        /// <param name="bonbon">Le bonbon contenant les nouvelles valeurs (son Id identifie le bonbon à modifier)</param>
        public void ModifierBonbon(Bonbon bonbon)
        {
            Bonbon? bonbonExistant = _context.Bonbons.Find(bonbon.Id);

            if (bonbonExistant != null)
            {
                bonbonExistant.Nom = bonbon.Nom;
                bonbonExistant.Quantite = bonbon.Quantite;
                bonbonExistant.Categorie = bonbon.Categorie;
                _context.SaveChanges();
            }
        }

        public void SupprimerBonbon(int bonbonId)
        {

            Bonbon? bonbon = _context.Bonbons.Find(bonbonId);

            if (bonbon!= null)
            {
                _context.Bonbons.Remove(bonbon);
                _context.SaveChanges();
            }
        }

    }
}
