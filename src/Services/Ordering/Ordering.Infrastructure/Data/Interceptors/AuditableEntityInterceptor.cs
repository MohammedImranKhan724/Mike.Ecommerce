using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Ordering.Domain.Abstractions;

namespace Ordering.Infrastructure.Data.Interceptors;

public class AuditableEntityInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        UpdateAuditableEntities(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        UpdateAuditableEntities(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private static void UpdateAuditableEntities(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        var utcNow = DateTime.UtcNow;

        foreach (var entry in context.ChangeTracker.Entries<IEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                SetProperty(entry, nameof(IEntity.CreatedAtUtc), utcNow);
                SetProperty(entry, nameof(IEntity.CreatedBy), "system");
            }

            if (entry.State is EntityState.Added or EntityState.Modified)
            {
                SetProperty(entry, nameof(IEntity.LastModifiedAtUtc), utcNow);
                SetProperty(entry, nameof(IEntity.LastModifiedBy), "system");
            }
        }
    }

    private static void SetProperty(EntityEntry<IEntity> entry, string propertyName, object value) =>
        entry.Property(propertyName).CurrentValue = value;
}
