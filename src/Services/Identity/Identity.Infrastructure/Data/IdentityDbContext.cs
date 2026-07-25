using Identity.Infrastructure.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Data;

public class IdentityDbContext(DbContextOptions<IdentityDbContext> options)
    : IdentityDbContext<
        ApplicationUser, ApplicationRole, Guid,
        ApplicationUserClaim, ApplicationUserRole, ApplicationUserLogin,
        ApplicationRoleClaim, ApplicationUserToken>(options)
{
    public DbSet<ApplicationUserHistory> ApplicationUserHistories => Set<ApplicationUserHistory>();
    public DbSet<ApplicationUserAudit> ApplicationUserAudits => Set<ApplicationUserAudit>();
    public DbSet<ApplicationUserInstallation> ApplicationUserInstallations => Set<ApplicationUserInstallation>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(IdentityDbContext).Assembly);
    }
}
