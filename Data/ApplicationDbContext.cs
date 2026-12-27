using GestionBibliotheque.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionBibliotheque.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Livre> Livres { get; set; }
    public DbSet<Exemplaire> Exemplaires { get; set; }
    public DbSet<Etudiant> Etudiants { get; set; }
    public DbSet<Emprunt> Emprunts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // La base refuse les doublons.
        modelBuilder.Entity<Livre>().HasIndex(l => l.Isbn).IsUnique();
        modelBuilder.Entity<Exemplaire>().HasIndex(e => e.Code).IsUnique();
        modelBuilder.Entity<Etudiant>().HasIndex(e => e.Email).IsUnique();

        // Un exemplaire ne peut avoir qu'un seul emprunt non rendu.
        modelBuilder.Entity<Emprunt>().HasIndex(e => e.ExemplaireId).IsUnique()
            .HasFilter("[DateRetour] IS NULL");

        // Restrict : interdit de supprimer un exemplaire ou un étudiant qui a un emprunt.
        modelBuilder.Entity<Emprunt>().HasOne(e => e.Exemplaire).WithMany().OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Emprunt>().HasOne(e => e.Etudiant).WithMany().OnDelete(DeleteBehavior.Restrict);
    }
}
