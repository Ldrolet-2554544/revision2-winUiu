using HalloWinUI.Data;
using HalloWinUI.Data.Data;
using HalloWinUI.Data.Models;
using HalloWinUI.Data.Models.EnumPersonnalises;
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

        /// <summary>
        /// Ajoute une maison dans la base de données de test (un bonbon doit appartenir à une maison existante).
        /// </summary>
        /// <returns>La maison ajoutée, avec son Id généré.</returns>
        private Maison AjouterMaison(HalloWinUIDbContext context)
        {
            Maison maison = new Maison("123 Rue des Fantômes", "H2X 1Y7", "Montréal");
            context.Maisons.Add(maison);
            context.SaveChanges();
            return maison;
        }

        // ---------- Calcul de la quantité totale de bonbons d'une maison ----------

        [Fact]
        public void NombreBonbonsMaison_PlusieursBonbons_RetourneLaSommeDesQuantites()
        {
            // Arrange
            using HalloWinUIDbContext context = CreerContexte();
            Maison maison = AjouterMaison(context);
            Maison autreMaison = AjouterMaison(context);

            context.Bonbons.AddRange(
                new Bonbon { Nom = "Chocolat", Quantite = 13, Categorie = CategorieBonbon.Chocolat, MaisonId = maison.Id },
                new Bonbon { Nom = "Chips", Quantite = 8, Categorie = CategorieBonbon.Chips, MaisonId = maison.Id },
                new Bonbon { Nom = "Gomme", Quantite = 4, Categorie = CategorieBonbon.Gommes, MaisonId = maison.Id },
                // Bonbon d'une autre maison : ne doit pas être compté
                new Bonbon { Nom = "Sucette", Quantite = 100, Categorie = CategorieBonbon.Sucreries, MaisonId = autreMaison.Id });
            context.SaveChanges();

            MaisonDataProvider provider = new MaisonDataProvider(context);

            // Act
            int total = provider.NombreBonbonsMaison(maison.Id);

            // Assert
            Assert.Equal(25, total); // 13 + 8 + 4
        }

        [Fact]
        public void NombreBonbonsMaison_AucunBonbon_RetourneZero()
        {
            // Arrange
            using HalloWinUIDbContext context = CreerContexte();
            Maison maison = AjouterMaison(context);
            MaisonDataProvider provider = new MaisonDataProvider(context);

            // Act
            int total = provider.NombreBonbonsMaison(maison.Id);

            // Assert
            Assert.Equal(0, total);
        }

        // ---------- Ajout ----------

        [Fact]
        public void AjouterBonbon_BonbonValide_EstEnregistreDansLaBaseDeDonnees()
        {
            // Arrange
            using HalloWinUIDbContext context = CreerContexte();
            Maison maison = AjouterMaison(context);
            BonbonDataprovider provider = new BonbonDataprovider(context);

            Bonbon bonbon = new Bonbon { Nom = "Caramel", Quantite = 12, Categorie = CategorieBonbon.BonbonsDurs, MaisonId = maison.Id };

            // Act
            provider.AjouterBonbon(bonbon);

            // Assert
            List<Bonbon> bonbons = provider.GetBonbonsParMaison(maison.Id);
            Assert.Single(bonbons);
            Assert.NotEqual(0, bonbons[0].Id); // Id généré par la base de données
            Assert.Equal("Caramel", bonbons[0].Nom);
            Assert.Equal(12, bonbons[0].Quantite);
            Assert.Equal(CategorieBonbon.BonbonsDurs, bonbons[0].Categorie);
        }

        // ---------- Modification ----------

        [Fact]
        public void ModifierBonbon_NouvellesValeurs_SontEnregistreesDansLaBaseDeDonnees()
        {
            // Arrange
            using HalloWinUIDbContext context = CreerContexte();
            Maison maison = AjouterMaison(context);
            BonbonDataprovider provider = new BonbonDataprovider(context);

            Bonbon bonbon = new Bonbon { Nom = "Caramel", Quantite = 12, Categorie = CategorieBonbon.BonbonsDurs, MaisonId = maison.Id };
            provider.AjouterBonbon(bonbon);

            // Copie avec les nouvelles valeurs (comme le formulaire de modification)
            Bonbon modifications = new Bonbon
            {
                Id = bonbon.Id,
                Nom = "Caramel salé",
                Quantite = 30,
                Categorie = CategorieBonbon.Sucreries,
                MaisonId = maison.Id
            };

            // Act
            provider.ModifierBonbon(modifications);

            // Assert : on vide le suivi d'EF pour relire les valeurs directement dans la base de données
            context.ChangeTracker.Clear();
            Bonbon? bonbonModifie = context.Bonbons.Find(bonbon.Id);

            Assert.NotNull(bonbonModifie);
            Assert.Equal("Caramel salé", bonbonModifie.Nom);
            Assert.Equal(30, bonbonModifie.Quantite);
            Assert.Equal(CategorieBonbon.Sucreries, bonbonModifie.Categorie);
            Assert.Equal(maison.Id, bonbonModifie.MaisonId);
        }

        // ---------- Suppression ----------

        [Fact]
        public void SupprimerBonbon_BonbonExistant_EstRetireDeLaBaseDeDonnees()
        {
            // Arrange
            using HalloWinUIDbContext context = CreerContexte();
            Maison maison = AjouterMaison(context);
            BonbonDataprovider provider = new BonbonDataprovider(context);

            Bonbon aSupprimer = new Bonbon { Nom = "Réglisse", Quantite = 5, Categorie = CategorieBonbon.Autre, MaisonId = maison.Id };
            Bonbon aGarder = new Bonbon { Nom = "Chocolat", Quantite = 7, Categorie = CategorieBonbon.Chocolat, MaisonId = maison.Id };
            provider.AjouterBonbon(aSupprimer);
            provider.AjouterBonbon(aGarder);

            // Act
            provider.SupprimerBonbon(aSupprimer.Id);

            // Assert
            Assert.False(context.Bonbons.Any(b => b.Id == aSupprimer.Id));
            Assert.True(context.Bonbons.Any(b => b.Id == aGarder.Id));
        }

        [Fact]
        public void SupprimerBonbon_QuantiteTotaleMiseAJour()
        {
            // Arrange
            using HalloWinUIDbContext context = CreerContexte();
            Maison maison = AjouterMaison(context);
            BonbonDataprovider bonbonProvider = new BonbonDataprovider(context);
            MaisonDataProvider maisonProvider = new MaisonDataProvider(context);

            Bonbon bonbon1 = new Bonbon { Nom = "Chocolat", Quantite = 10, Categorie = CategorieBonbon.Chocolat, MaisonId = maison.Id };
            Bonbon bonbon2 = new Bonbon { Nom = "Chips", Quantite = 6, Categorie = CategorieBonbon.Chips, MaisonId = maison.Id };
            bonbonProvider.AjouterBonbon(bonbon1);
            bonbonProvider.AjouterBonbon(bonbon2);

            // Act
            bonbonProvider.SupprimerBonbon(bonbon1.Id);

            // Assert
            Assert.Equal(6, maisonProvider.NombreBonbonsMaison(maison.Id));
        }
    }
}
