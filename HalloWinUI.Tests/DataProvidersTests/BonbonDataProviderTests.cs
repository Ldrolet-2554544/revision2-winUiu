using HalloWinUI.Data;
using Microsoft.EntityFrameworkCore;

namespace HalloWinUI.Tests.DataProvidersTests
{
    public class BonbonDataProviderTests
    {
        /// <summary>
        /// Permet de créer un contexte de base de données en mémoire pour les tests.
        /// Créez ensuite votre fournisseur de données avec ce contexte.
        /// </summary>
        /// <returns>Le contexte de base de données en mémoire.</returns>
        private HalloWinUIDbContext CreerContexte()
        {
            DbContextOptions<HalloWinUIDbContext> options = new DbContextOptionsBuilder<HalloWinUIDbContext>()
                .UseSqlite("DataSource=:memory:")
                .Options;

            HalloWinUIDbContext context = new HalloWinUIDbContext(options);
            context.Database.OpenConnection();
            context.Database.EnsureCreated();

            return context;
        }

        // TODO : Écrire les tests demandés
        //  - Le calcul de la quantité totale de bonbons d'une maison
        //  - Au moins un ajout, une modification et une suppression de bonbon
    }
}
