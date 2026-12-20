using HalloWinUI.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace HalloWinUI.Data
{
    public class HalloWinUIDbContext : DbContext
    {
        public HalloWinUIDbContext(DbContextOptions<HalloWinUIDbContext> options) : base(options)
        {
        }

        public HalloWinUIDbContext() : base()
        {
        }

        public DbSet<Enfant> Enfants { get; set; }
        public DbSet<Maison> Maisons { get; set; }
        public DbSet<Visite> Visites { get; set; }
        public DbSet<Bonbon> Bonbons { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Chemin : C:\Users\<nom>\HalloWinUI\hallowinui.db
                //      Le même fichier est utilisé par la console (Update-Database)
                //      et par l'application empaquetée.
                string dossier = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                    "HalloWinUI");

                // Crée le dossier si nécessaire
                Directory.CreateDirectory(dossier);

                string dbPath = Path.Combine(dossier, "hallowinui.db");

                optionsBuilder
                    .UseSqlite($"Data Source={dbPath}")
                    .LogTo(
                    // Indiquer la sortie utilisée
                    delegate (string text) { Debug.WriteLine(text); },
                    // Indiquer les types de messages affichés (Array) si on veut filtrer
                    [DbLoggerCategory.Database.Command.Name],
                    // Filtrer par sévérité (niveau minimum)
                    Microsoft.Extensions.Logging.LogLevel.Information)
                    // Ajouter pour afficher toutes les données
                    .EnableSensitiveDataLogging();
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relation N:M Enfant – Maison avec attribut d'association (DateVisite), via la classe Visite
            //      Clé primaire composée : un enfant peut visiter la même maison plusieurs fois,
            //      mais pas deux fois au même moment.
            modelBuilder.Entity<Visite>()
                .HasKey(v => new { v.EnfantId, v.MaisonId, v.DateVisite });

            //      Cascade : supprimer un enfant ou une maison supprime seulement ses visites (les liens).
            modelBuilder.Entity<Enfant>()
                .HasMany(e => e.Visites)
                .WithOne(v => v.Enfant)
                .HasForeignKey(v => v.EnfantId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Maison>()
                .HasMany(m => m.Visites)
                .WithOne(v => v.Maison)
                .HasForeignKey(v => v.MaisonId)
                .OnDelete(DeleteBehavior.Cascade);

            // TODO: Relation 1:N Maison – Bonbon (voir le diagramme entité-relation)

            modelBuilder.Entity<Bonbon>()
                .HasOne(b => b.Maison)
                .WithMany(m => m.Bonbons)
                .HasForeignKey(b => b.MaisonId)
                .OnDelete(DeleteBehavior.Cascade);
        }

    }
}
