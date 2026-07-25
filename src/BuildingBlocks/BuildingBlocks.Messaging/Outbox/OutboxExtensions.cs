using System.Reflection;
using MassTransit;
using MassTransit.EntityFrameworkCoreIntegration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Messaging.Outbox;

public static class OutboxExtensions
{
    /// <summary>
    /// Same as <see cref="Extensions.AddMessageBroker"/> but additionally wires the MassTransit
    /// EF Core transactional outbox against <typeparamref name="TDbContext"/>, so a command
    /// handler's SaveChangesAsync and its IPublishEndpoint.Publish(...) commit atomically.
    /// Use for services where a lost/duplicated event has real business cost (Ordering, Payment,
    /// Inventory) — not for Marten-backed services (Catalog, Basket), which publish directly.
    /// <paramref name="configureOutboxStore"/> must match the DbContext's provider — SQL Server
    /// needs <c>o.UseSqlServer()</c>, Postgres needs <c>o.UsePostgres()</c> — MassTransit's row
    /// locking query is dialect-specific and errors at runtime (not compile time) if mismatched.
    /// </summary>
    public static IServiceCollection AddOutboxedMessageBroker<TDbContext>(
        this IServiceCollection services,
        IConfiguration configuration,
        Action<IEntityFrameworkOutboxConfigurator>? configureOutboxStore = null,
        Assembly? assembly = null,
        Action<IBusRegistrationConfigurator>? configureBus = null)
        where TDbContext : DbContext
    {
        services.AddMassTransit(config =>
        {
            config.SetKebabCaseEndpointNameFormatter();

            if (assembly is not null)
            {
                config.AddConsumers(assembly);
            }

            config.AddEntityFrameworkOutbox<TDbContext>(o =>
            {
                configureOutboxStore?.Invoke(o);
                o.UseBusOutbox();
            });

            configureBus?.Invoke(config);

            config.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(new Uri(configuration["MessageBroker:Host"]!), h =>
                {
                    h.Username(configuration["MessageBroker:UserName"] ?? "guest");
                    h.Password(configuration["MessageBroker:Password"] ?? "guest");
                });

                cfg.ConfigureEndpoints(context);
            });
        });

        return services;
    }
}
