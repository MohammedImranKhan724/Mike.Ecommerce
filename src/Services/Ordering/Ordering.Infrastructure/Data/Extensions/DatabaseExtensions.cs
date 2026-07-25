using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Ordering.Domain.Models;
using Ordering.Domain.ValueObjects;

namespace Ordering.Infrastructure.Data.Extensions;

public static class DatabaseExtensions
{
    public static async Task InitialiseDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await context.Database.MigrateAsync();
        await SeedAsync(context);
    }

    private static async Task SeedAsync(ApplicationDbContext context)
    {
        if (!await context.Customers.AnyAsync())
        {
            context.Customers.Add(Customer.Create(
                CustomerId.Of(Guid.Parse("58c49479-ec69-4681-b25d-995ff37bb4bd")),
                "Demo Customer",
                "demo@mike-ecommerce.local"));
        }

        if (!await context.Products.AnyAsync())
        {
            // Same product GUIDs seeded in Catalog.API — an intentional shared demo-data convention
            // so an order placed against seeded Catalog products has matching local Product rows here.
            context.Products.AddRange(
                Product.Create(ProductId.Of(Guid.Parse("5334c996-8457-4cf0-815c-ed2b77c4ff61")), "IPhone X", 950.00m),
                Product.Create(ProductId.Of(Guid.Parse("c67d6323-e8b1-4bdf-9a75-b0d0d2e7e914")), "Samsung 10", 840.00m));
        }

        await context.SaveChangesAsync();
    }
}
