using BuildingBlocks.Auth.Constants;
using Identity.Infrastructure.Managers;
using Identity.Infrastructure.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Identity.Infrastructure.Data;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;

        var dbContext = provider.GetRequiredService<IdentityDbContext>();
        await dbContext.Database.MigrateAsync();

        var roleManager = provider.GetRequiredService<RoleManager<ApplicationRole>>();
        var userManager = provider.GetRequiredService<ApplicationUserManager>();

        foreach (var roleName in new[] { ApplicationRoleNames.Admin, ApplicationRoleNames.Customer })
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new ApplicationRole(roleName));
            }
        }

        const string adminEmail = "admin@mike-ecommerce.local";

        var admin = await userManager.FindByEmailAsync(adminEmail);

        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FirstName = "Store",
                LastName = "Admin"
            };

            var result = await userManager.CreateAsync(admin, "ChangeMe!123");

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, ApplicationRoleNames.Admin);
            }
            else
            {
                return;
            }
        }

        // Reconciled on every startup (ConfigurePermissionAsync is a no-op if already granted), not
        // just at first creation — otherwise a permission added here later never reaches an admin
        // account that was seeded before the change.
        foreach (var permission in new[]
                 {
                     Permissions.CatalogRead, Permissions.CatalogWrite, Permissions.CatalogCategoryManage,
                     Permissions.OrdersRead, Permissions.OrdersWrite,
                     Permissions.InventoryRead, Permissions.InventoryWrite,
                     Permissions.PaymentProcess, Permissions.DiscountManage
                 })
        {
            await userManager.ConfigurePermissionAsync(admin, permission, isAllowed: true);
        }
    }
}
