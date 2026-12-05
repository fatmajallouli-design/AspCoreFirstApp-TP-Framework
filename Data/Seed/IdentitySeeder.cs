using ASPCoreFirstApp.Models;
using Microsoft.AspNetCore.Identity;

namespace ASPCoreFirstApp.Data.Seed;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
    {
        using var scope = services.CreateScope();

        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var roleName in new[] { "Admin", "Customer" })
        {
            if (!await roles.RoleExistsAsync(roleName))
                Verify(await roles.CreateAsync(new IdentityRole(roleName)));
        }

        var email = config["Admin:Email"];
        if (string.IsNullOrWhiteSpace(email))
            throw new InvalidOperationException("Configure Admin:Email avant de démarrer.");

        var admin = await users.FindByEmailAsync(email);

        if (admin != null)
        {
            if (!await users.IsInRoleAsync(admin, "Admin"))
                throw new InvalidOperationException(
                    "L'adresse configurée est déjà utilisée par un compte sans rôle Admin.");

            return;
        }

        var password = config["Admin:Password"];
        if (string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("Configure Admin:Password avant de démarrer.");

        admin = new ApplicationUser
        {
            UserName = email,
            Email = email
        };

        Verify(await users.CreateAsync(admin, password));

        var roleResult = await users.AddToRoleAsync(admin, "Admin");
        if (!roleResult.Succeeded)
        {
            Verify(await users.DeleteAsync(admin));
            Verify(roleResult);
        }
    }

    private static void Verify(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException(errors);
        }
    }
}