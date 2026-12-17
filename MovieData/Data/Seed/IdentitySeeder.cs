using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using MovieCore.Models;

namespace MovieData.Data.Seed
{
    public class IdentitySeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<ApplicationRole>>();

            var roles = new[] { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new ApplicationRole(role));
                }
            }

            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            var adminUserName = "admin";
            var adminEmail = "admin@movieapi.local";
            var adminFullName = "Administrator";
            var adminPassword = "Password1";
            var adminUser = await userManager.FindByNameAsync(adminUserName);
            if (adminUser == null)
            {
                adminUser = new()
                {
                    UserName = adminUserName,
                    Email = adminEmail,
                    FullName = adminFullName,
                    EmailConfirmed = true,
                };
                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
        }
    }
}