using HalloWinUI.Data.Models;

namespace HalloWinUI.Data.Data
{
    public class EnfantDataProvider : IEnfantsDataProvider
    {
        private readonly HalloWinUIDbContext _context;

        public EnfantDataProvider(HalloWinUIDbContext context)
        {
            _context = context;
        }

        public List<Enfant> GetEnfants()
        {
            return _context.Enfants
                .OrderBy(e => e.Nom)
                .ToList();
        }
    }
}
