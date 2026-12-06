namespace Campus_Market.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Campus_Market.Models;

public static class IdentitySeeder
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
                using (var context = new ApplicationDbContext(
                   serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
        {
            if (context.Roles.Any())
                return;

            context.Roles.AddRange(
                new IdentityRole { Id = "2c5e174e-3b0e-446f-86af-483d56fd7210", Name = Roluri.Administrator, NormalizedName = Roluri.Administrator.ToUpper() },
                new IdentityRole { Id = "2c5e174e-3b0e-446f-86af-483d56fd7211", Name = Roluri.Vanzator, NormalizedName = Roluri.Vanzator.ToUpper() },
                new IdentityRole { Id = "2c5e174e-3b0e-446f-86af-483d56fd7212", Name = Roluri.Utilizator, NormalizedName = Roluri.Utilizator.ToUpper() });
            
            var hasher = new PasswordHasher<ApplicationUser>();

            context.Users.AddRange(
                new ApplicationUser
                {
                    Id = "8e445865-a24d-4543-a6c6-9443d048cdb0",
                    UserName = "admin@test.com",
                    EmailConfirmed = true,
                    NormalizedEmail = "ADMIN@TEST.COM",
                    Email = "admin@test.com",
                    NormalizedUserName = "ADMIN@TEST.COM",
                    PasswordHash = hasher.HashPassword(null!, "Admin1!"),
                    SecurityStamp = Guid.NewGuid().ToString(),
                    Nume = "Admin",
                    Prenume = "Test"
                },
                new ApplicationUser
                {
                    Id = "8e445865-a24d-4543-a6c6-9443d048cdb1",
                    UserName = "vanzator@test.com",
                    EmailConfirmed = true,
                    NormalizedEmail = "VANZATOR@TEST.COM",
                    Email = "vanzator@test.com",
                    NormalizedUserName = "VANZATOR@TEST.COM",
                    PasswordHash = hasher.HashPassword(null!, "Vanzator1!"),
                    SecurityStamp = Guid.NewGuid().ToString(),
                    Nume = "Vanzator",
                    Prenume = "Test"
                },
                new ApplicationUser
                {
                    Id = "8e445865-a24d-4543-a6c6-9443d048cdb2",
                    UserName = "user@test.com",
                    EmailConfirmed = true,
                    NormalizedEmail = "USER@TEST.COM",
                    Email = "user@test.com",
                    NormalizedUserName = "USER@TEST.COM",
                    PasswordHash = hasher.HashPassword(null!, "User1!"),
                    SecurityStamp = Guid.NewGuid().ToString(),
                    Nume = "User",
                    Prenume = "Test"
                }
                );
            
            context.UserRoles.AddRange(
                new IdentityUserRole<string>
                {
                    RoleId = "2c5e174e-3b0e-446f-86af-483d56fd7210",
                    UserId = "8e445865-a24d-4543-a6c6-9443d048cdb0"
                },
                new IdentityUserRole<string>
                {
                    RoleId = "2c5e174e-3b0e-446f-86af-483d56fd7211",
                    UserId = "8e445865-a24d-4543-a6c6-9443d048cdb1"
                },
                new IdentityUserRole<string>
                {
                    RoleId = "2c5e174e-3b0e-446f-86af-483d56fd7212",
                    UserId = "8e445865-a24d-4543-a6c6-9443d048cdb2"
                }
                );
            
            context.SaveChanges();
        }
    }
}