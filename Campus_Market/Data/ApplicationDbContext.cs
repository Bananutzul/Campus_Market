using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Campus_Market.Models;

namespace Campus_Market.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Categorie> Categorii => Set<Categorie>();
    public DbSet<Anunt> Anunturi => Set<Anunt>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Anunt>().Property(a => a.Pret).HasPrecision(16, 2);

        modelBuilder.Entity<Anunt>()
            .HasOne(a => a.Categorie).WithMany(c => c.Anunturi).HasForeignKey(a => a.CategorieId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Anunt>()
            .HasOne(a => a.Vanzator).WithMany(u => u.Anunturi).HasForeignKey(a => a.VanzatorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Categorie>().HasIndex(c => c.Nume).IsUnique();

        modelBuilder.Entity<Categorie>().HasData(
            new Categorie { Id = 1, Nume = "Manuale și cursuri", Descriere = "Descriere Manuale"},
            new Categorie { Id = 2, Nume = "Electronice", Descriere = "Descriere Electronice" },
            new Categorie { Id = 3, Nume = "Mobilier de cămin" , Descriere = "Descriere Mobilier Camin"});
    }
}