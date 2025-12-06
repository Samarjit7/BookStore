using System;
using Microsoft.AspNetCore.Identity;

namespace BookStore.Web.Infrastructure.Seed;

public static class AppDbInitializer
{
    public static async Task SeedRolesAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var config = serviceProvider.GetRequiredService<IConfiguration>();
        
        if (roleManager == null || userManager == null)
            throw new InvalidOperationException("Identity services are not registered.");

        // ensure roles exist
        var roles = new[] { "Admin", "User" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var admins = config.GetSection("Seed:Admins").Get<List<SeedAdmin>>() ?? new List<SeedAdmin>();

        foreach (var a in admins)
        {
            if (await userManager.FindByEmailAsync(a.Email) == null)
            {
                // Create new admin
                var user = new IdentityUser
                {
                    UserName = a.Email, // Currently supports login via email only 
                    Email = a.Email,
                    EmailConfirmed = true
                };

                var createResult = await userManager.CreateAsync(user, a.Password);
                if (createResult.Succeeded)
                    await userManager.AddToRoleAsync(user, "Admin");
            }
            else
            {
                // Update existing admin
                var adminUser = await userManager.FindByEmailAsync(a.Email);
                if (adminUser != null)
                {
                    adminUser.UserName = a.Email;
                    adminUser.Email = a.Email;
                    await userManager.UpdateAsync(adminUser);
                }
            }
        }

        // Note: ensure your registration flow assigns the "User" role to new customers (this seed only creates the roles).
    }
}

public class SeedAdmin
{
    public string UserName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
}
