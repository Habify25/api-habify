using Microsoft.AspNetCore.Identity;

namespace Habify.Api.Auth
{
    /// <summary>
    /// Ensures required roles exist in the database.
    /// This runs on application startup.
    /// </summary>
    public static class RoleSeeder
    {
        private static readonly string[] Roles = new[] { "User", "Admin" };

        public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            foreach (var role in Roles)
            {
                // If role does not exist, create it
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }
    }
}