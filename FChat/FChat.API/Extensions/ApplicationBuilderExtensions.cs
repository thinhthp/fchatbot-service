using FChat.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FChat.Domain.Entities.Identity;

namespace FChat.API.Extensions
{
    public static class ApplicationBuilderExtensions
    {
        public static async Task ApplyMigrationsAsync(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var ctx = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await ctx.Database.MigrateAsync();
        }

        public static async Task SeedRolesAsync(this IApplicationBuilder app)
        {
            // Create a scope to retrieve scoped services
            using (IServiceScope scope = app.ApplicationServices.CreateScope())
            {
                // Retrieve the RoleManager from DI
                RoleManager<ApplicationRole> roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

                // Define the roles to seed
                string[] roleNames = { "Admin", "Student" };

                // Loop through each role and create it if it doesn't exist
                foreach (string roleName in roleNames)
                {
                    if (!await roleManager.RoleExistsAsync(roleName))
                    {
                        await roleManager.CreateAsync(new ApplicationRole { Name = roleName });
                    }
                }
            }
        }
    }
}
