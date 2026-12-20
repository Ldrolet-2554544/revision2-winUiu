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
