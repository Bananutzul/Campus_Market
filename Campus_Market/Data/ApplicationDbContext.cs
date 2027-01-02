using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Campus_Market.Models;
using Campus_Market.Models.Enums;
using Microsoft.AspNetCore.Identity;

namespace Campus_Market.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Categorie> Categorii => Set<Categorie>();
    public DbSet<Anunt> Anunturi => Set<Anunt>();
    public DbSet<CerereVanzator> Cereri => Set<CerereVanzator>();
    public DbSet<CerereAnunt> CereriAnunturi => Set<CerereAnunt>();
    public DbSet<Recenzie> Recenzii => Set<Recenzie>();
    public DbSet<CartItem> Rezervari => Set<CartItem>();
    public DbSet<Comanda> Comenzi => Set<Comanda>();
    public DbSet<ComandaItem> ComandaItems => Set<ComandaItem>();
    public DbSet<FaqAnunt> Intrebari => Set<FaqAnunt>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Anunt>().Property(a => a.Pret).HasPrecision(16, 2);

        modelBuilder.Entity<Anunt>()
            .HasOne(a => a.Categorie).WithMany(c => c.Anunturi).HasForeignKey(a => a.CategorieId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Anunt>()
            .HasOne(a => a.Vanzator).WithMany(u => u.Anunturi).HasForeignKey(a => a.VanzatorId)
            .OnDelete(DeleteBehavior.Restrict); // nu se sterge vanzatorul daca se sterg anunturile lui

        modelBuilder.Entity<Categorie>().HasIndex(c => c.Nume).IsUnique();
        
        modelBuilder.Entity<Categorie>().HasData(
            new Categorie { Id = 1, Nume = "Manuale și cursuri", Descriere = "Descriere Manuale"},
            new Categorie { Id = 2, Nume = "Electronice", Descriere = "Descriere Electronice" },
            new Categorie { Id = 3, Nume = "Mobilier de cămin" , Descriere = "Descriere Mobilier Camin"});

        modelBuilder.Entity<Recenzie>()
            .HasOne(r => r.Anunt)
            .WithMany(a => a.Recenzii)
            .HasForeignKey(r => r.AnuntId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Recenzie>()
            .HasOne(r => r.Utilizator)
            .WithMany(u => u.Recenzii)
            .HasForeignKey(r => r.UtilizatorId)
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Entity<CerereVanzator>().HasOne(c => c.User).WithMany().HasForeignKey(a => a.UserId);
        
        modelBuilder.Entity<CerereVanzator>().HasIndex(c => c.UserId).HasFilter("[Status] = 0").IsUnique();
        
        modelBuilder.Entity<CerereAnunt>().HasOne(c => c.Anunt).WithMany().HasForeignKey(a => a.AnuntId);
        
        modelBuilder.Entity<CerereAnunt>().HasIndex(c => c.AnuntId).HasFilter("[DataRaspuns] IS NULL").IsUnique();
        
        modelBuilder.Entity<CartItem>().HasOne(c => c.User).WithMany().HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Entity<CartItem>().HasOne(c => c.Anunt).WithMany().HasForeignKey(a => a.AnuntId)
            .OnDelete(DeleteBehavior.Restrict);
        
        modelBuilder.Entity<CartItem>().HasIndex(c => new {c.UserId, c.AnuntId}).IsUnique();

        modelBuilder.Entity<Comanda>().HasOne(c => c.User).WithMany().HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        
        modelBuilder.Entity<Comanda>().Property(c => c.Total).HasPrecision(16, 2);
        
        modelBuilder.Entity<ComandaItem>().HasOne(c => c.Comanda).WithMany(c => c.Items)
            .HasForeignKey(c => c.ComandaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ComandaItem>().HasOne(c => c.Anunt).WithMany().HasForeignKey(a => a.AnuntId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<FaqAnunt>().HasOne(c => c.Anunt)
            .WithMany().HasForeignKey(a => a.AnuntId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}