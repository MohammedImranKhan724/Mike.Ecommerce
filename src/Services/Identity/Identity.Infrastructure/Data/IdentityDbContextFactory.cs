using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Identity.Infrastructure.Data;

/// <summary>
/// Lets `dotnet ef migrations` build the DbContext without spinning up the full Identity.API host
/// (which pulls in Carter's Roslyn-analyzer dependency chain and conflicts with EF's own design-time
/// Roslyn dependency). Only used by tooling — never invoked at application runtime.
/// </summary>
public class IdentityDbContextFactory : IDesignTimeDbContextFactory<IdentityDbContext>
{
    public IdentityDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("IDENTITY_DB_CONNECTION")
            ?? "Server=localhost;Port=5434;Database=IdentityDb;User Id=postgres;Password=postgres;Include Error Detail=true";

        var optionsBuilder = new DbContextOptionsBuilder<IdentityDbContext>();
        optionsBuilder.UseNpgsql(connectionString);

        return new IdentityDbContext(optionsBuilder.Options);
    }
}
