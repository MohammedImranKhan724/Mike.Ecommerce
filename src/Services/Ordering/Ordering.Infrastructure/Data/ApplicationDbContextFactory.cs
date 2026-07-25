using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Ordering.Infrastructure.Data;

/// <summary>
/// Lets `dotnet ef migrations` build the DbContext without the full Ordering.API host. Interceptors
/// aren't wired here — they only affect SaveChanges runtime behavior, not the schema, so they're
/// irrelevant for migration generation. Tooling only, never invoked at application runtime.
/// </summary>
public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ORDERING_DB_CONNECTION")
            ?? "Server=localhost,1433;Database=OrderDb;User Id=sa;Password=SwN12345678!;TrustServerCertificate=true";

        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new ApplicationDbContext(optionsBuilder.Options);
    }
}
