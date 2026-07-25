using Microsoft.EntityFrameworkCore;

namespace Discount.Grpc.Data;

public static class DataExtensions
{
    public static async Task UseMigrationAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<DiscountContext>();
        await dbContext.Database.MigrateAsync();
    }
}
