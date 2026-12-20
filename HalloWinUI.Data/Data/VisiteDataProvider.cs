using HalloWinUI.Data.Models;

namespace HalloWinUI.Data.Data
{
    public class VisiteDataProvider : IVisiteDataProvider
    {
        private readonly HalloWinUIDbContext _context;

        public VisiteDataProvider(HalloWinUIDbContext context)
        {
            _context = context;
        }

        public List<(Maison? Maison, DateTime DateVisite)> GetMaisonsVisiteesParEnfant(int enfantId)
        {
            return _context.Visites
                .Where(v => v.EnfantId == enfantId)
                .Select(v => new
                {
                    Maison = v.Maison,
                    DateVisite = v.DateVisite
                })
                .AsEnumerable()
                .Select(v => (Maison: v.Maison, DateVisite: v.DateVisite))
                .ToList();
        }
    }
}
