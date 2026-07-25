using Inventory.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Inventory.API.Data;

public static class InventoryDbContextSeeder
{
    public static async Task SeedAsync(InventoryDbContext dbContext)
    {
        if (await dbContext.ProductStocks.AnyAsync())
        {
            return;
        }

        // Same product GUIDs seeded in Catalog.API and Ordering.Infrastructure.
        dbContext.ProductStocks.AddRange(
            new ProductStock { ProductId = Guid.Parse("5334c996-8457-4cf0-815c-ed2b77c4ff61"), QuantityOnHand = 100 },
            new ProductStock { ProductId = Guid.Parse("c67d6323-e8b1-4bdf-9a75-b0d0d2e7e914"), QuantityOnHand = 100 });

        await dbContext.SaveChangesAsync();
    }
}
