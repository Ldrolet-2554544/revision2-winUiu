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

        public List<(Maison Maison, DateTime DateVisite)> GetMaisonsVisiteesParEnfant(int enfantId)
        {
            // TODO: Indice
            //.Select(v => new
            //    {
            //        Maison = v.Maison,
            //        DateVisite = v.DateVisite
            //    })

            throw new NotImplementedException();
        }
    }
}
