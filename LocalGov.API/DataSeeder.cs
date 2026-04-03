using LocalGov.Entities.Models;
using Microsoft.AspNetCore.Identity;

namespace LocalGov.API
{
    public class DataSeeder
    {
        public static async Task SeedSuperAdminAsync(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<User>>();

            var existingUser = await userManager.FindByEmailAsync("superadmin@produqtedge.com");
            if (existingUser is not null) return;

            var superAdmin = new User
            {
                UserName = "superadmin@produqtedge.com",
                Email = "superadmin@produqtedge.com",
                FirstName = "Super",
                LastName = "Admin",
                IsActive = true,
                EmailConfirmed = true,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            };

            await userManager.CreateAsync(superAdmin, "Admin@1234");
            await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");
        }

    }
}
