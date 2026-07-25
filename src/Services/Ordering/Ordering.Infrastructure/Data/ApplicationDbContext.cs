using MassTransit;
using Microsoft.EntityFrameworkCore;
using Ordering.Application.Data;
using Ordering.Application.Sagas.OrderFulfillment;
using Ordering.Domain.Models;

namespace Ordering.Infrastructure.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options), IApplicationDbContext
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderFulfillmentSagaState> OrderFulfillmentSagaStates => Set<OrderFulfillmentSagaState>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // Tables backing the MassTransit EF Core transactional outbox (AddEntityFrameworkOutbox<>
        // in DependencyInjection.cs) — without these, outbox writes have nowhere to land.
        modelBuilder.AddInboxStateEntity();
        modelBuilder.AddOutboxMessageEntity();
        modelBuilder.AddOutboxStateEntity();
    }
}
