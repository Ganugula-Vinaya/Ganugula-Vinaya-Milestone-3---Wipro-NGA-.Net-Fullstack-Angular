
using Microsoft.AspNetCore.Identity;

namespace RoleProductApp.Seed
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            var roleMgr = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userMgr = services.GetRequiredService<UserManager<IdentityUser>>();

            // Ensure roles exist
            foreach (var role in new[] { "Admin", "Manager" })
            {
                if (!await roleMgr.RoleExistsAsync(role))
                    await roleMgr.CreateAsync(new IdentityRole(role));
            }

            // Create default admin user (if not exists)
            var adminUser = await userMgr.FindByNameAsync("admin");
            if (adminUser == null)
            {
                adminUser = new IdentityUser { UserName = "admin", Email = "admin@example.com", EmailConfirmed = true };
                await userMgr.CreateAsync(adminUser, "Admin@123");     // fits password policy
                await userMgr.AddToRoleAsync(adminUser, "Admin");
            }

            // Create default manager user
            var managerUser = await userMgr.FindByNameAsync("manager1");
            if (managerUser == null)
            {
                managerUser = new IdentityUser { UserName = "manager1", Email = "manager1@example.com", EmailConfirmed = true };
                await userMgr.CreateAsync(managerUser, "Manager@123"); // fits policy
                await userMgr.AddToRoleAsync(managerUser, "Manager");
            }
        }
    }
}
