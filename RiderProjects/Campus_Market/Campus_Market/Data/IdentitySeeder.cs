namespace Campus_Market.Data;
using Microsoft.AspNetCore.Identity;
using Campus_Market.Models;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var rol in Roluri.Toate)
        {
            if (!await roleManager.RoleExistsAsync(rol))
                {
                await roleManager.CreateAsync(new IdentityRole(rol));
                }
        }

        var email = configuration["AdminSeed:Email"];
        var parola = configuration["AdminSeed:Parola"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(parola))
            throw new InvalidOperationException("Lipsesc AdminSeed:Email / AdminSeed:Parola din User Secrets");
        
        var admin = await userManager.FindByEmailAsync(email);
        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                Nume = "Admin",
                Prenume = "Campus Market"
            };
            
            var rezultat = await userManager.CreateAsync(admin, parola);

            if (!rezultat.Succeeded)
                throw new InvalidOperationException("Crearea adminului a esuat" + string.Join(", ", rezultat.Errors.Select(a => a.Description)));
        }
        
        if (!await userManager.IsInRoleAsync(admin, Roluri.Administrator))
            await userManager.AddToRoleAsync(admin, Roluri.Administrator);
        
    }
}