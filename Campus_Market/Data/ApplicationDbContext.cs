using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Campus_Market.Models;

namespace Campus_Market.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{
    public DbSet<Categorie> Categorii => Set<Categorie>();
    public DbSet<Anunt> Anunturi => Set<Anunt>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {   
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Anunt>().Property(a => a.Pret).HasPrecision(16, 2);
        
        modelBuilder.Entity<Anunt>()
            .HasOne(a => a.Categorie).WithMany(c => c.Anunturi).HasForeignKey(a => a.CategorieId)
            .OnDelete(DeleteBehavior.Restrict);
        
        modelBuilder.Entity<Anunt>().HasOne(a => a.Vanzator).WithMany(u => u.Anunturi).HasForeignKey(a => a.VanzatorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}